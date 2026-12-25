using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace EcoDaLua
{
    // Um fluxo PCM para toda a partida. O som dos efeitos se soma à partitura.
    sealed class Som : IDisposable
    {
        const int Hz = 24000, Bloco = 480;
        const double Tau = 2 * Math.PI;
        [StructLayout(LayoutKind.Sequential, Pack=2)]
        struct Formato { public ushort tag, canais; public uint taxa, bytes; public ushort passo, bits, extra; }
        [StructLayout(LayoutKind.Sequential)]
        struct Cabecalho { public IntPtr dados; public uint tamanho, usados; public IntPtr usuario; public uint flags, voltas; public IntPtr proximo, reservado; }
        [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr d,uint id,ref Formato formato,IntPtr cb,IntPtr obj,uint flags);
        [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr d,IntPtr cab,int n);
        [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr d,IntPtr cab,int n);
        [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr d,IntPtr cab,int n);
        [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr d);
        [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr d);
        class Voz { public float[] onda; public int pos; }
        readonly Dictionary<string,float[]> sons = new Dictionary<string,float[]>();
        readonly List<Voz> vozes = new List<Voz>();
        readonly Thread thread;
        volatile bool fechar;
        public volatile int Volume=100;
        public volatile bool Pausa;
        public bool Mudo {get{return Volume==0;}}
        public const int Titulo=5, Final=10;
        public volatile int Area=Titulo;
        int tocando=-1, cursor;
        float volume=1;
        readonly float[] tema = new float[Hz*32];
        readonly Stream[] trilhas = new Stream[Final];
        readonly float[] niveis = new float[Final+1];
        readonly byte[] bytes = new byte[Bloco*2];
        readonly short[] pcm = new short[Bloco];
        readonly float[] soma = new float[Bloco];

        public Som()
        {
            thread = new Thread(Tocar);
            thread.IsBackground = true;
            thread.Start();
        }
        public void Fx(string nome)
        {
            lock(vozes) {
                float[] som;
                if(!Mudo && sons.TryGetValue(nome, out som) && vozes.Count < 24)
                    vozes.Add(new Voz {onda=som});
            }
        }
        static double Tom(int nota) { return 440*Math.Pow(2,(nota-69)/12.0); }
        static readonly double[] seno = CriarSeno();
        static double[] CriarSeno() {
            double[] tabela = new double[8192];
            for(int i=0;i<tabela.Length;i++) tabela[i]=Math.Sin(i*Tau/tabela.Length);
            return tabela;
        }
        static double Onda(double ciclos) { return seno[(int)(ciclos*8192)&8191]; }
        // As caudas atravessam o ponto de repetição, sem cortar uma nota no fim do compasso.
        static void Nota(float[] faixa,double inicio,int nota,double dur,double nivel,double ataque,double queda)
        {
            int ini=(int)(inicio*Hz), n=(int)(Hz*dur);
            double f=Tom(nota);
            for(int i=0;i<n;i++) {
                double t=i/(double)Hz,u=t/dur;
                double env=Math.Min(1,t/ataque)*(1-u)*(1-u)/(1+queda*t);
                double a=f*t;
                faixa[(ini+i)%faixa.Length]+=(float)(nivel*env*(Onda(a)+.19*Onda(a*2.001)+.105*Onda(a*3.005)));
            }
        }
        void Compor()
        {
            int[] baixo={38,34,41,36,38,31,34,33,38,34,41,36,31,34,33,33};
            int[] canto={74,77,81,79,77,74,72,69, 74,81,84,81,79,76,73,69,
                         77,81,86,84,81,79,76,72, 70,74,77,74,76,73,69,0};
            for(int i=0;i<16;i++) {
                int raiz=baixo[i], inicio=i*2;
                int[] arp={12,19,(raiz==38 || raiz==31)? 27:28,19};
                Nota(tema,inicio,raiz,3.9,.116,.18,.13);
                Nota(tema,inicio+.18,raiz+7,3.4,.046,.36,.12);
                for(int j=0;j<4;j++) {
                    Nota(tema,inicio+.5*j,raiz+arp[j],2.1,.07,.012,1.3);
                }
                for(int j=0;j<2;j++) {
                    int m=canto[2*i+j]; if(m==0) continue;
                    Nota(tema,inicio+j,m,2.6,.116,.045,.76);
                    Nota(tema,inicio+j+.375,m+12,1.7,.022,.035,1.8);
                }
            }
        }
        void Efeito(string id,double dur,double de,double ate,double ruido,double vol)
        {
            float[] a=new float[(int)(Hz*dur)];
            Random r=new Random(465);
            double filtro=0;
            for(int i=0;i<a.Length;i++) {
                double t=i/(double)Hz, u=t/dur;
                filtro=.53*filtro+.47*(r.NextDouble()*2-1);
                double fase=t*(de+(ate-de)*u*.5);
                a[i]=(float)(vol*Math.Min(1,t*300)*(1-u)*(1-u)*((1-ruido)*Onda(fase)+ruido*filtro*2));
            }
            lock(vozes) sons[id]=a;
        }
        void Acorde(string id,params int[] notas)
        {
            float[] a=new float[(int)((1.2+notas.Length*.14)*Hz)];
            for(int i=0;i<notas.Length;i++) Nota(a,i*.14,notas[i],1.16,.21,.008,.85);
            lock(vozes) sons[id]=a;
        }
        // WAV PCM gerado por Partitura.cs. Lemos só 20 ms do recurso por vez.
        void LerBloco(Stream faixa)
        {
            int pos=0;
            while(pos<bytes.Length) {
                if(faixa.Position==faixa.Length) faixa.Position=44;
                int lidos=faixa.Read(bytes,pos,bytes.Length-pos);
                if(lidos==0) {Array.Clear(bytes,pos,bytes.Length-pos);break;}
                pos+=lidos;
            }
        }
        void Trilha()
        {
            int destino=Area;
            if(destino<0 || destino>=Final || trilhas[destino]==null) destino=Final;
            if(destino!=tocando) {
                // Os arranjos da arena e da fúria têm a mesma duração e pulsação.
                if(destino==4 && tocando==3) trilhas[4].Position=trilhas[3].Position;
                else if(niveis[destino]==0) {
                    if(destino==Final)cursor=0;
                    else trilhas[destino].Position=44;
                }
                tocando=destino;
            }
            Array.Clear(soma,0,Bloco);
            float passo=destino==3?1f/12:destino==4?1f/22:1f/32;
            for(int k=0;k<niveis.Length;k++) {
                float nivel=niveis[k];
                if(k!=destino && nivel==0)continue;
                float fim=k==destino?Math.Min(1,nivel+passo):Math.Max(0,nivel-passo);
                float inc=(fim-nivel)/Bloco;
                niveis[k]=fim;
                if(k==Final) {
                    for(int i=0;i<Bloco;i++,nivel+=inc) {
                        soma[i]+=tema[cursor]*nivel;
                        if(++cursor==tema.Length)cursor=0;
                    }
                } else {
                    LerBloco(trilhas[k]);
                    for(int i=0,j=0;i<Bloco;i++,j+=2,nivel+=inc) {
                        short valor=unchecked((short)(bytes[j]|(bytes[j+1]<<8)));
                        soma[i]+=valor*(nivel/32768f);
                    }
                }
            }
        }
        void Misturar()
        {
            float ganho=Volume*.01f;
            float alvo=ganho*ganho*(Pausa?.35f:1f);
            Trilha();
            lock(vozes) for(int k=vozes.Count-1;k>=0;k--) {
                Voz v=vozes[k];
                for(int i=0;i<Bloco && v.pos<v.onda.Length;i++) soma[i]+=v.onda[v.pos++];
                if(v.pos>=v.onda.Length) vozes.RemoveAt(k);
            }
            for(int i=0;i<Bloco;i++) {
                volume+=(alvo-volume)*.002f;
                double s=soma[i]*volume*1.13;
                pcm[i]=(short)(31000*s/(1+Math.Abs(s)*.73));
            }
        }
        void Tocar()
        {
            // O driver sinaliza quando um bloco termina. A thread fica ociosa entre os blocos.
            const uint CallbackEvento=0x00050000;
            using(AutoResetEvent pronto=new AutoResetEvent(false)) {
            IntPtr dispositivo=IntPtr.Zero;
            const int total=4;
            IntPtr[] blocos=new IntPtr[total];
            int n=Marshal.SizeOf(typeof(Cabecalho)), preparados=0;
            try {
                Efeito("salto",.22,280,610,.03,.15);
                Efeito("passo",.085,96,57,.7,.09);
                Efeito("espada",.235,690,130,.88,.27);
                Efeito("arco",.26,430,105,.54,.29);
                Efeito("golpe",.24,148,51,.52,.35);
                Efeito("dano",.46,186,38,.3,.37);
                Efeito("pedra",.32,125,68,.76,.26);
                Efeito("aviso",.54,152,367,.06,.16);
                Efeito("magia",.52,470,106,.35,.2);
                Efeito("trom",.79,105,36,.45,.5);
                Acorde("sino",74,81,86);
                Acorde("luz",69,74,77,81,86);
                Acorde("inicio",62,69,74);
                Acorde("fim",62,69,74,77,81,86,89,93);
                Compor();
                for(int i=0;i<trilhas.Length;i++)
                    trilhas[i]=typeof(Som).Assembly.GetManifestResourceStream("Musica"+i);
                Formato f=new Formato {tag=1,canais=1,taxa=Hz,bytes=Hz*2,passo=2,bits=16};
                bool evento=waveOutOpen(out dispositivo,uint.MaxValue,ref f,pronto.SafeWaitHandle.DangerousGetHandle(),IntPtr.Zero,CallbackEvento)==0;
                if(!evento && waveOutOpen(out dispositivo,uint.MaxValue,ref f,IntPtr.Zero,IntPtr.Zero,0)!=0) return;
                for(int i=0;i<total;i++) {
                    blocos[i]=Marshal.AllocHGlobal(n+Bloco*2);
                    Cabecalho h=new Cabecalho {dados=IntPtr.Add(blocos[i],n),tamanho=Bloco*2};
                    Marshal.StructureToPtr(h,blocos[i],false);
                    if(waveOutPrepareHeader(dispositivo,blocos[i],n)!=0) return;
                    preparados++;
                }
                int status=Marshal.OffsetOf(typeof(Cabecalho),"flags").ToInt32();
                int proximo=0;
                while(!fechar) {
                    IntPtr bloco=blocos[proximo];
                    if((Marshal.ReadInt32(bloco,status)&16)!=0) {
                        if(evento) pronto.WaitOne(25);else Thread.Sleep(5);
                        continue;
                    }
                    Misturar();
                    Marshal.Copy(pcm,0,IntPtr.Add(bloco,n),Bloco);
                    if(waveOutWrite(dispositivo,bloco,n)!=0) break;
                    proximo=(proximo+1)%total;
                }
            }
            catch(DllNotFoundException) { }
            finally {
                foreach(Stream faixa in trilhas) if(faixa!=null) faixa.Dispose();
                if(dispositivo!=IntPtr.Zero) {
                    waveOutReset(dispositivo);
                    for(int i=0;i<preparados;i++) waveOutUnprepareHeader(dispositivo,blocos[i],n);
                    waveOutClose(dispositivo);
                }
                foreach(IntPtr bloco in blocos) if(bloco!=IntPtr.Zero) Marshal.FreeHGlobal(bloco);
            }
            }
        }
        public void Dispose() { fechar=true; thread.Join(600); }
    }
}
