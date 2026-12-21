using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EcoDaLua
{
    partial class Jogo
    {
        // A região central de 1280 x 720 é mantida inteira. Em janelas largas
        // o cenário ganha espaço dos dois lados, sem distorcer os personagens.
        const int MaxMargem=384;
        int margem;
        int Vista {get{return W+2*margem;}}
        float Camera {get{return Arena?0:Lim(cam,margem,largura-W-margem);}}
        Rectangle destinoJogo;
        static Rectangle Enquadrar(Rectangle area,bool expandir,out int lateral) {
            lateral=0;
            if(area.Width<=0 || area.Height<=0)return Rectangle.Empty;
            double larguraReal=area.Width*(double)H/area.Height;
            if(expandir)lateral=Math.Max(0,Math.Min(MaxMargem,(int)Math.Round((larguraReal-W)/2)));
            int larguraCena=W+2*lateral;
            double k=Math.Min(area.Width/(double)larguraCena,area.Height/(double)H);
            int w=(int)Math.Round(larguraCena*k),h=(int)Math.Round(H*k);
            if(Math.Abs(w-area.Width)<=2)w=area.Width;
            if(Math.Abs(h-area.Height)<=2)h=area.Height;
            return new Rectangle(area.X+(area.Width-w)/2,area.Y+(area.Height-h)/2,w,h);
        }
        protected override void WndProc(ref Message m) {
            const int WM_DISPLAYCHANGE=0x007E, WM_DPICHANGED=0x02E0, WM_SETTINGCHANGE=0x001A;
            base.WndProc(ref m);
            if(m.Msg!=WM_DISPLAYCHANGE && m.Msg!=WM_DPICHANGED && m.Msg!=WM_SETTINGCHANGE)return;
            if(!IsHandleCreated || IsDisposed || Disposing)return;
            // O Windows pode mover a barra de tarefas ou trocar o monitor sem
            // notificar uma mudança no tamanho do cliente naquele instante.
            BeginInvoke((MethodInvoker)delegate {
                if(IsDisposed || Disposing || WindowState==FormWindowState.Minimized)return;
                if(cheio)Bounds=Screen.FromControl(this).Bounds;
                AjustarJanela();
            });
        }
        void AjustarJanela() {
            if(WindowState==FormWindowState.Minimized)return;
            Rectangle area=ClientRectangle;
            bool maximizada=WindowState==FormWindowState.Maximized && !cheio;
            if(maximizada && IsHandleCreated) {
                Rectangle util=RectangleToClient(Screen.FromControl(this).WorkingArea);
                Rectangle visivel=Rectangle.Intersect(area,util);
                if(!visivel.IsEmpty && visivel.Width>0 && visivel.Height>0)area=visivel;
            }
            if(area.Width<=0 || area.Height<=0)return;
            destinoJogo=Enquadrar(area,maximizada || cheio,out margem);
            Invalidate();
        }
        void OrigemCena(Graphics g) {
            g.ResetTransform();
            g.ScaleTransform(escala,escala);
            if(margem>0)g.TranslateTransform(margem,0);
        }
        [StructLayout(LayoutKind.Sequential)]
        struct CabecalhoDib {
            public uint tamanho;
            public int largura,altura;
            public ushort planos, bits;
            public uint compressao, bytes;
            public int dpiX,dpiY;
            public uint cores,importantes;
        }
        [DllImport("gdi32.dll")] static extern int StretchDIBits(IntPtr dc,int x,int y,int w,int h,
            int sx,int sy,int sw,int sh,IntPtr fonte,ref CabecalhoDib dados,uint uso,uint rop);
        [DllImport("gdi32.dll")] static extern int SetStretchBltMode(IntPtr dc,int modo);
        [DllImport("gdi32.dll")] static extern bool SetBrushOrgEx(IntPtr dc,int x,int y,out Point anterior);

        CabecalhoDib info;
        IntPtr pixels;
        Bitmap quadro, fundoFixo;
        Graphics pincel;
        int salaFixa=-1, ultimaMontanha=-1, ultimaArvore=-1;
        readonly Dictionary<Bitmap,Bitmap> reduzidas=new Dictionary<Bitmap,Bitmap>();
        readonly Dictionary<long,Bitmap> luzes=new Dictionary<long,Bitmap>();
        readonly PointF[] pontoLuz=new PointF[1];
        // Para halos de cor constante, apenas a posição muda durante a animação.
        void Halo(Graphics g,float x,float y,int raio,Color c) {
            int r=Pixel(raio);
            long chave=((long)r<<32) | (uint)c.ToArgb();
            Bitmap sprite;
            if(!luzes.TryGetValue(chave,out sprite)) {
                sprite=Lona(r*2,r*2);
                using(Graphics gfx=Graphics.FromImage(sprite)) Luz(gfx,r,r,r,c);
                luzes.Add(chave,sprite);
            }
            pontoLuz[0]=new PointF(x,y);
            g.TransformPoints(CoordinateSpace.Device,CoordinateSpace.World,pontoLuz);
            GraphicsState estado=g.Save();
            g.ResetTransform();g.SmoothingMode=SmoothingMode.None;
            g.DrawImageUnscaled(sprite,(int)Math.Round(pontoLuz[0].X)-r,(int)Math.Round(pontoLuz[0].Y)-r);
            g.Restore(estado);
        }
        static readonly string[] RotulosVideo={"Automático","Leve","Médio","Alta"};
        static readonly int[] AlturasVideo={H,450,540,H};
        int modoVideo, alturaVideo=H;
        float escala=1;
        int quadros, fps, lentos;
        double inicioAmostra, msDesenho;
        bool exibirTaxa;
        double avisoVideo;
        void ReiniciarRelogio() {
            anterior=inicioAmostra=cronometro.Elapsed.TotalSeconds;
            acumulado=msDesenho=0;quadros=lentos=0;
            if(timer.Enabled) timer.Interval=tela==Tela.Jogo?15:32;
        }
        void LimparImagens() {
            foreach(Bitmap b in luzes.Values)b.Dispose();
            luzes.Clear();
            foreach(Bitmap b in reduzidas.Values)b.Dispose();
            reduzidas.Clear();Descartar(ref fundoFixo);
            salaFixa=ultimaArvore=ultimaMontanha=-1;
            LimparInterface();
        }
        void LiberarVideo() {
            LimparImagens();
            if(pincel!=null) {pincel.Dispose();pincel=null;}
            Descartar(ref quadro);
            if(pixels!=IntPtr.Zero){Marshal.FreeHGlobal(pixels);pixels=IntPtr.Zero;}
        }
        void SelecionarVideo(int modo) {
            modoVideo=modo;
            alturaVideo=AlturasVideo[modo];
            avisoVideo=configAberta?0:cronometro.Elapsed.TotalSeconds+2.3;
            ReiniciarRelogio();Invalidate();
        }
        void AlternarVideo() {
            SelecionarVideo((modoVideo+1)%RotulosVideo.Length);
            if(!configAberta)SalvarOpcoes();
        }
        void PrepararQuadro() {
            if(destinoJogo.IsEmpty)AjustarJanela();
            if(margem>folgaArte)RecriarPaisagem();
            int h=tela==Tela.Inicio || tela==Tela.Dialogo || configAberta?H:alturaVideo;
            int w=(int)Math.Round(Vista*h/(double)H);
            if(quadro!=null && quadro.Height==h && quadro.Width==w)return;
            LiberarVideo();
            escala=h/(float)H;
            info=new CabecalhoDib {tamanho=(uint)Marshal.SizeOf(typeof(CabecalhoDib)),largura=w,altura=-h,planos=1,bits=32};
            pixels=Marshal.AllocHGlobal(w*h*4);
            quadro=new Bitmap(w,h,w*4,PixelFormat.Format32bppPArgb,pixels);
            pincel=Graphics.FromImage(quadro);
            pincel.InterpolationMode=InterpolationMode.NearestNeighbor;
            pincel.TextRenderingHint=TextRenderingHint.AntiAlias;
            pincel.CompositingQuality=CompositingQuality.HighSpeed;
            OrigemCena(pincel);
            ReiniciarRelogio();
        }
        int Pixel(float n){return (int)Math.Round(n*escala);}
        Bitmap Imagem(Bitmap orig) {
            if(escala==1)return orig;
            Bitmap b;
            if(reduzidas.TryGetValue(orig,out b))return b;
            b=Lona(Pixel(orig.Width),Pixel(orig.Height));
            using(Graphics gs=Graphics.FromImage(b)) {
                gs.CompositingMode=CompositingMode.SourceCopy;
                gs.InterpolationMode=InterpolationMode.Bilinear;
                gs.PixelOffsetMode=PixelOffsetMode.Half;
                gs.DrawImage(orig,new Rectangle(0,0,b.Width,b.Height),0,0,orig.Width,orig.Height,GraphicsUnit.Pixel);
            }
            reduzidas.Add(orig,b);
            return b;
        }
        // Copia somente as colunas que entram no campo de visão, sem interpolação.
        void FaixaVisivel(Graphics g,Bitmap b,int inicio) {
            int w=quadro.Width,h=quadro.Height;
            inicio+=Pixel(folgaArte-margem);
            inicio=Math.Min(b.Width-w,Math.Max(0,inicio));
            g.DrawImage(b,new Rectangle(0,0,w,h),inicio,0,w,h,GraphicsUnit.Pixel);
        }
        void Camadas(Graphics g,int a,int b) {
            g.CompositingMode=CompositingMode.SourceCopy;
            FaixaVisivel(g,Imagem(horizonte),0);
            g.CompositingMode=CompositingMode.SourceOver;
            FaixaVisivel(g,Imagem(meio),a);
            FaixaVisivel(g,Imagem(frente),b);
        }
        void PaisagemVisivel(Graphics g) {
            int a=Pixel(Camera*.21f),b=Pixel(Camera*.51f);
            g.ResetTransform();
            if(a!=ultimaMontanha || b!=ultimaArvore) {
                salaFixa=-1;Camadas(g,a,b);
            } else {
                if(salaFixa!=fase) {
                    if(fundoFixo==null)fundoFixo=Lona(quadro.Width,quadro.Height);
                    using(Graphics plano=Graphics.FromImage(fundoFixo)) Camadas(plano,a,b);
                    salaFixa=fase;
                }
                g.CompositingMode=CompositingMode.SourceCopy;
                g.DrawImageUnscaled(fundoFixo,0,0);
                g.CompositingMode=CompositingMode.SourceOver;
            }
            ultimaMontanha=a;ultimaArvore=b;
            OrigemCena(g);
        }
        void Apresentar(Graphics destino) {
            int cw=ClientSize.Width,ch=ClientSize.Height;
            int w=destinoJogo.Width,h=destinoJogo.Height,esq=destinoJogo.Left,topo=destinoJogo.Top;
            if(w<=0 || h<=0)return;
            if(w<cw){destino.FillRectangle(Brushes.Black,0,0,esq,ch);destino.FillRectangle(Brushes.Black,esq+w,0,cw-esq-w,ch);}
            if(h<ch){destino.FillRectangle(Brushes.Black,0,0,cw,topo);destino.FillRectangle(Brushes.Black,0,topo+h,cw,ch-h-topo);}
            pincel.Flush(FlushIntention.Sync);
            // Não descarte linhas inteiras de texto e bordas ao reduzir a janela.
            bool reduzir=w<quadro.Width || h<quadro.Height;
            if(reduzir && (configAberta || controlesAbertos || tela==Tela.Pausa || tela==Tela.Dialogo || tela==Tela.Derrota)) {
                destino.InterpolationMode=InterpolationMode.HighQualityBilinear;
                destino.PixelOffsetMode=PixelOffsetMode.Half;
                destino.DrawImage(quadro,new Rectangle(esq,topo,w,h),0,0,quadro.Width,quadro.Height,GraphicsUnit.Pixel);
                return;
            }
            IntPtr dc=destino.GetHdc();int linhas;
            try {
                const int Halftone=4,ColorOnColor=3;
                int anteriorModo=SetStretchBltMode(dc,reduzir?Halftone:ColorOnColor);
                Point origem=Point.Empty;
                bool restaurar=reduzir && SetBrushOrgEx(dc,0,0,out origem);
                linhas=StretchDIBits(dc,esq,topo,w,h,0,0,quadro.Width,quadro.Height,pixels,ref info,0,0x00CC0020);
                if(anteriorModo!=0)SetStretchBltMode(dc,anteriorModo);
                if(restaurar)SetBrushOrgEx(dc,origem.X,origem.Y,out origem);
            } finally {destino.ReleaseHdc(dc);}
            if(linhas==0 || linhas==-1) {
                destino.InterpolationMode=InterpolationMode.HighQualityBilinear;
                destino.DrawImage(quadro,esq,topo,w,h);
            }
        }
        void Amostrar(double inicio) {
            if(tela!=Tela.Jogo || transicao>0 || respira>0 || queda>0)return;
            double agora=cronometro.Elapsed.TotalSeconds;
            if(quadros==0)inicioAmostra=inicio;
            msDesenho+=Math.Min(75,(agora-inicio)*1000);quadros++;
            double duracao=agora-inicioAmostra;
            if(duracao<.92)return;
            fps=(int)Math.Round(quadros/duracao);
            // Exigir janelas lentas consecutivas evita mudar por um único pico.
            if(modoVideo==0 && alturaVideo>450 && msDesenho/quadros>(alturaVideo==H?19:25))lentos++;
            else lentos=0;
            if(lentos>=2){alturaVideo=alturaVideo==H?540:450;lentos=0;}
            quadros=0;msDesenho=0;
        }
        protected override void OnPaint(PaintEventArgs e) {
            if(ClientSize.Width<1 || ClientSize.Height<1 || WindowState==FormWindowState.Minimized)return;
            PrepararQuadro();
            double inicio=cronometro.Elapsed.TotalSeconds;
            Desenhar(pincel);
            if(!configAberta && ((exibirTaxa && tela==Tela.Jogo) || inicio<avisoVideo)) {
                string taxa=exibirTaxa && tela==Tela.Jogo && fps>0?fps+" FPS    ":"";
                string resolucao=tela==Tela.Inicio?"": "   "+quadro.Height+"p";
                Faixa(pincel,980,101,275,36,A(Noite,231),A(Ouro,145));
                Texto(pincel,taxa+RotulosVideo[modoVideo]+resolucao,1118,119,17,Marfim,1,true,251);
            }
            Apresentar(e.Graphics);
            Amostrar(inicio);
        }
    }
}
