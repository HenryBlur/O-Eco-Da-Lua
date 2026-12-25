using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

// O Eco da Lua • partituras originais e renderização offline
class Partitura {
    const int Rate=24000;
    const double tau=2*Math.PI;
    static double[] tabela=new double[32768];
    static double S(double a){return tabela[(int)(a*32768)&32767];}
    static double F(double midi){return 440*Math.Pow(2,(midi-69)/12.0);}
    static double Lim(double x){return x<0?0:x>1?1:x;}
    static double[] mix;
    static double beat;
    static int n;
    static Random human=new Random(754);
    static readonly Dictionary<long,float[]> banco=new Dictionary<long,float[]>();
    enum V { Harpa, Flauta, Cordas, Sino, Cello, Orgao, Cravo, Metal, Coro, Spiccato, Grave, Tambor, Marcha, Prato, Tic, Pulso }
    static void Inicio(int bpm,int tempos, int compassos){
        beat=60.0/bpm; n=(int)Math.Round(Rate*beat*tempos*compassos);mix=new double[n];banco.Clear();
    }
    static double Lor(double f,double centro,double banda) {
        double a=(f-centro)/banda;return 1/(1+a*a);
    }
    static double[] Timbre(V voz,double f){
        double[] h=new double[29];double soma=0;
        for(int k=1;k<h.Length;k++){
            double freq=f*k;
            if(freq>10000)break;
            double ganho=1;
            switch(voz){
                case V.Coro: ganho=(.23+2.5*Lor(freq,715,112)+1.6*Lor(freq,1190,144)+.48*Lor(freq,2630,190))/Math.Pow(k,.8);break;
                case V.Metal: ganho=(.55+1.3*Lor(freq,545,298)+.20*Lor(freq,1600,390))/Math.Pow(k,.81);break;
                case V.Spiccato:
                case V.Cello:
                case V.Cordas: ganho=(.58+.7*Lor(freq,403,170)+.35*Lor(freq,2100,430))/Math.Pow(k,voz==V.Cordas?1.12:.92);break;
                case V.Cravo: ganho=Math.Abs(Math.Sin(k*1.14))/Math.Pow(k,.88);break;
                default: ganho=1.0/k;break;
            }
            h[k]=ganho;soma+=ganho*ganho;
        }
        for(int j=1;j<h.Length;j++)h[j]/=Math.Sqrt(soma);
        return h;
    }
    static double[] Onda(V v,double f){
        double[] h=Timbre(v,f),wave=new double[4096];
        for(int j=1;j<h.Length;j++)if(h[j]!=0)
            for(int i=0;i<wave.Length;i++)wave[i]+=h[j]*S(j*i/4096.0+.13*S(.33*j));
        return wave;
    }
    static double W(double[] wave,double a){return wave[(int)(4096*a)&4095];}
    static float[] Instrumento(V v,int nota,int durMs){
        long chave=((long)v<<32)+nota*100000+durMs;
        float[] old;if(banco.TryGetValue(chave,out old))return old;
        double f=F(nota),dur=durMs*.001, attack=.016,rel=.12;
        switch(v){
            case V.Cordas:attack=.22;rel=.72;break;
            case V.Coro:attack=.16;rel=.52;break;
            case V.Cello:attack=.083;rel=.35;break;
            case V.Flauta:attack=.06;rel=.19;break;
            case V.Harpa:attack=.004;rel=.5;break;
            case V.Sino:attack=.006;rel=.82;break;
            case V.Metal:attack=.052;rel=.148;break;
            case V.Orgao:attack=.025;rel=.29;break;
            case V.Cravo:attack=.003;rel=.11;break;
            case V.Spiccato:attack=.012;rel=.085;break;
            default:attack=.001;rel=.07;break;
        }
        attack=Math.Min(attack,dur*.37);
        var a=new float[(int)(Rate*(dur+rel))];
        bool wav=v==V.Cello||v==V.Cordas||v==V.Coro||v==V.Metal||v==V.Cravo||v==V.Spiccato;
        double[] onda=wav?Onda(v,f):null;
        double low=0,band=0;
        var r=new Random(nota*971+(int)v+539);
        for(int i=0;i<a.Length;i++){
            double t=i/(double)Rate,env=Lim(t/attack)*Math.Pow(Lim((dur+rel-t)/rel),2);
            double rnd=2*r.NextDouble()-1;
            low+=.175*(rnd-low);band+=.031*(low-band);
            double x=t*f, vibrato=.03*S(5.18*t+nota*.71)*Lim(t*4.2),p=x+vibrato;
            double y=0;
            switch(v){
                case V.Flauta:
                    p+=.018*S(4.97*t)*Lim(t*4)-.055*(1-Lim(t*15));
                    y=(S(p)+.21*S(2*p)+.084*S(3*p)+.026*low)*(.89+.049*S(t*4.96))+.034*low;break;
                case V.Harpa:
                    y=(S(x)+.36*S(x*2.001)+.22*S(3.002*x)+.11*S(x*4.008)+.16*low*Lim(1-t*60))/(1+3*t+3*t*t);
                    break;
                case V.Sino:
                    y=(.72*S(x)+.44*S(x*1.002)+.31*S(2.004*x)+(.35*S(x*2.715)+.24*S(x*4.12))/(1+6*t))/(1+1.8*t+1.6*t*t);
                    break;
                case V.Cello:
                    y=.73*W(onda,p)+.23*W(onda,x*.998+.07)+.038*low; break;
                case V.Cordas:
                case V.Coro:
                    y=(.34*W(onda,p)+.33*W(onda,x*.9963+.2-.02*S(t*4.43))+.32*W(onda,x*1.0048+.08+.047*S(t*5.5))+.24*W(onda,x*.992+.34))*(.85+.13*S(.71*t-.21));
                    break;
                case V.Orgao:
                    y=.73*S(x)+.43*S(x*2.001)+.17*S(x*2.999)+.25*S(4*x)+.085*S(x*6.002)+.06*S(8*x);
                    break;
                case V.Cravo:
                    y=(W(onda,x)+.21*S(x*2.003)+.18*low*Lim(1-30*t))/(1+7*t);break;
                case V.Metal:
                    p=x-.12*Lim(1-16*t)+.009*S(5*t);
                    y=(.56*W(onda,p)+.34*W(onda,p*1.0025+.06)+.27*W(onda,p*.998+.11)+.12*S(p))*(.79+.21*Lim(2-t*5));break;
                case V.Spiccato:
                    y=(.68*W(onda,x)+.26*W(onda,x*1.005+.034)+.25*low*Lim(1-t*24))/(1+5.5*t);break;
                case V.Grave:
                    y=(S(x)+.32*S(2*x)+.16*S(3*x)+.095*S(5*x))/(1+.56*t);break;
                case V.Tambor:
                    p=x+2.4*(1-1/(1+29*t));
                    y=(S(p)+.50*S(p*1.498)+.27*S(p*2.01)+low*.43/(1+44*t))/(1+5*t+25*t*t);
                    break;
                case V.Marcha:
                    y=(.46*S(174*t)+.27*S(293*t)+1.9*(low-band)+.48*(rnd-low))/(1+11*t+39*t*t);
                    break;
                case V.Prato:
                    y=((rnd-low)*.81+.19*S(3501*t)*S(6916*t)+.17*S(6011*t))/(1+6*t);break;
                case V.Tic:
                    y=(S(x)+.7*S(x*1.52)+.4*low)/(1+t*95);break;
                case V.Pulso:
                    y=(S(62*t+.7*Lim(t*19))+.35*low)/(1+6*t+45*t*t);break;
            }
            a[i]=(float)(y*env);
        }
        banco[chave]=a;return a;
    }
    static void T(V v,double pos,int nota,double dur,double ganho) {
        if(nota<=0)return;
        float[] a=Instrumento(v,nota,(int)Math.Round(Math.Max(.02,dur*beat)*1000));
        int id=(int)Math.Round(pos*beat*Rate+human.Next(55))%n;
        ganho*=.95+.1*human.NextDouble();
        for(int i=0;i<a.Length;i++) {
            mix[id]+=a[i]*ganho;
            if(++id==n)id=0;
        }
    }
    static void Frase(V voz,double pos,double passo,int[] notas,double ganho,int delta=0){
        for(int j=0;j<notas.Length;j++) {
            if(notas[j]<=0)continue;
            int k=j+1;while(k<notas.Length && notas[k]==-1)k++;
            T(voz,pos+j*passo,notas[j]+delta,(k-j)*passo*.92,ganho*(j==0?1:.89));
        }
    }
    static int[] Acorde(int raiz,int t) {
        return new int[]{raiz,raiz+7,raiz+12,raiz+12+t,raiz+19,raiz+24,raiz+24+t};
    }
    static void Cama(V voz,int[] acorde,double pos,double dur,double v){
        T(voz,pos,acorde[1],dur,v*.76);T(voz,pos+.021,acorde[2],dur,v*.87);T(voz,pos+.043,acorde[3],dur,v);
    }
    static void Bosque(){
        Inicio(92,3,24);
        int[] raiz={38,31,36,33,34,41,31,33, 41,36,38,34,31,38,40,33, 38,31,36,33,34,31,33,38};
        int[][] mel={
            new[]{74,-1,77,81,-1,79},new[]{83,-1,-1,81,79,74},new[]{76,-1,79,84,-1,83},new[]{81,-1,-1,76,-1,0},
            new[]{77,-1,81,82,-1,81},new[]{79,77,72,69,-1,72},new[]{74,-1,79,77,76,74},new[]{73,-1,76,81,-1,0},
            new[]{84,-1,81,77,76,77},new[]{79,-1,-1,76,72,0},new[]{69,74,77,81,84,81},new[]{82,-1,-1,77,-1,74},
            new[]{79,-1,74,71,-1,74},new[]{77,76,74,69,72,74},new[]{76,-1,79,83,-1,86},new[]{85,-1,-1,81,-1,0},
            new[]{86,-1,84,81,77,74},new[]{83,-1,81,79,-1,74},new[]{76,79,84,86,84,79},new[]{81,-1,-1,76,77,79},
            new[]{82,-1,81,77,-1,74},new[]{79,-1,77,74,71,74},new[]{76,74,73,69,-1,73},new[]{74,-1,-1,-1,0,0}};
        for(int i=0;i<24;i++) {
            int b=raiz[i];int[] a=Acorde(b,b==38||b==40||(b==33 && i%8==3)?3:4);int p=i*3;
            T(V.Grave,p,b,2.72,.24);Cama(V.Cordas,a,p,2.84,.145);
            int[] seq=i%2==0?new[]{1,3,4,5,4,3}:new[]{2,4,5,6,5,4};
            for(int j=0;j<6;j++)T(V.Harpa,p+j*.5,a[seq[j]],1.65,j==0?.39:.26);
            Frase(V.Flauta,p,.5,mel[i],.249);
            if(i%4==0 || i>=16)T(V.Sino,p,a[4]+12,2.6,.112);
            if(i>=8) {T(V.Pulso,p,1,.75,.158);T(V.Tic,p+1.5,80,.26,.096);}
        }
        Gravar("01 - A estrada de Lyra",.115);
    }
    static void Canal(){
        Inicio(76,4,16);
        int[] raiz={40,36,43,38,33,40,36,35, 36,38,40,35,33,36,35,40};
        int[][] mel={
            new[]{64,-1,-1,67,71,-1,69,67},new[]{64,-1,60,-1,-1,59,60,62},new[]{59,-1,62,67,-1,-1,71,69},
            new[]{66,-1,-1,62,57,-1,-1,0}, new[]{57,60,64,-1,-1,67,69,72},new[]{71,-1,67,-1,64,-1,-1,59},
            new[]{60,-1,67,64,-1,-1,62,60},new[]{59,-1,63,66,71,-1,-1,0},
            new[]{72,-1,71,67,64,-1,-1,60},new[]{62,66,69,-1,74,-1,-1,72},new[]{71,-1,67,64,59,-1,62,64},
            new[]{63,-1,-1,59,66,-1,71,-1},new[]{69,-1,72,71,69,67,64,62},new[]{64,-1,60,-1,55,-1,59,60},
            new[]{63,-1,66,69,71,-1,69,66},new[]{64,-1,-1,-1,-1,-1,0,0}};
        for(int i=0;i<16;i++) {
            int p=i*4,b=raiz[i];int[] a=Acorde(b,b==40||b==33?3:4);
            Cama(V.Coro,a,p,3.84,.155);T(V.Grave,p,b-12,3.67,.32);
            Frase(V.Cello,p,.5,mel[i],.223,-12);
            for(int j=0;j<4;j++) {
                int nota=a[new[]{3,4,5,2}[j]]+12;
                T(V.Sino,p+.75+j,nota,1.74,.168);
                T(V.Harpa,p+1.125+j,nota,1.5,.106);
                if(i>3)T(V.Prato,p+.5+j,1,.25,.053);
            }
            T(V.Pulso,p,1,.94,.239); T(V.Pulso,p+2.75,1,.78,.15);
            if(i%2==1 || i>=8) T(V.Marcha,p+2,1,.66,.093);
            if(i>=8) Frase(V.Flauta,p,.5,mel[i],.132,12);
        }
        Gravar("02 - Vozes sob as aguas",.119);
    }
    static void Torre(){
        Inicio(126,3,24);
        int[] raiz={33,40,41,38,35,40,33,40,41,43,36,40,38,33,41,40,33,40,41,38,35,40,33,40};
        int[][] mel={
            new[]{76,-1,81,80,81,83},new[]{80,-1,76,71,-1,74},new[]{72,-1,76,77,-1,81},new[]{74,-1,77,81,84,81},
            new[]{83,-1,77,74,71,74},new[]{76,80,83,86,83,80},new[]{81,-1,-1,-1,76,72},new[]{71,74,76,80,-1,83},
            new[]{84,-1,81,77,76,77},new[]{83,-1,79,74,71,74},new[]{76,79,84,-1,-1,83},new[]{80,-1,83,86,-1,88},
            new[]{89,-1,88,86,84,81},new[]{84,-1,83,81,76,72},new[]{77,81,84,81,77,72},new[]{76,-1,80,83,-1,0}};
        for(int i=0;i<24;i++) {
            int p=3*i,b=raiz[i];int[] a=Acorde(b,b==33||b==38||b==35?3:4);
            if(b==35){a[1]--;a[4]--;}
            T(V.Orgao,p,b,2.8,.207);
            for(int j=0;j<3;j++){
                T(V.Tic,p+j,j==0?82:75,.18,.12);
                T(V.Cravo,p+j,a[1+j],.42,.235);
                T(V.Cravo,p+j+.5,a[4+j%2],.39,.176);
                if(j>0)Cama(V.Orgao,a,p+j,.34,.134);
            }
            Frase(V.Orgao,p,.5,mel[i%16],.194,-12);
            if(i>=16)Frase(V.Spiccato,p,.5,mel[i%16],.154);
            if(i%4==0)T(V.Sino,p,b+24,4.6,.345);
            if(i>=8) {T(V.Tambor,p,38,.88,.32);T(V.Marcha,p+2.5,1,.4,.137);}
        }
        Gravar("03 - A valsa do ultimo sino",.133);
    }
    static void Batalha(){
        Inicio(144,4,32);
        int[] raiz={38,34,41,36,31,34,33,33,38,36,34,41,31,38,34,33,
                    34,36,38,33,34,31,40,33,38,34,41,36,31,34,33,33};
        int[][] tema={
            new[]{62,-1,62,65,69,-1,-1,67},new[]{65,-1,62,-1,-1,60,62,65},
            new[]{72,-1,-1,69,65,-1,69,72},new[]{67,-1,-1,-1,64,-1,60,-1},
            new[]{58,-1,62,65,67,-1,-1,69},new[]{70,-1,69,65,62,-1,-1,65},
            new[]{64,-1,61,64,69,-1,70,-1},new[]{69,-1,-1,64,61,-1,57,0},
            new[]{74,-1,72,69,65,-1,62,65},new[]{67,-1,64,-1,-1,67,69,72},
            new[]{70,-1,-1,69,65,-1,62,65},new[]{69,-1,-1,-1,72,-1,69,-1},
            new[]{67,-1,65,62,58,-1,62,65},new[]{69,-1,67,65,62,-1,65,69},
            new[]{70,-1,69,65,62,-1,58,-1},new[]{61,-1,64,69,73,-1,69,0},
            new[]{65,-1,-1,-1,62,-1,65,-1},new[]{64,-1,-1,67,72,-1,-1,69},
            new[]{74,-1,-1,-1,69,-1,65,-1},new[]{64,-1,61,-1,-1,64,67,69},
            new[]{70,-1,-1,-1,65,-1,62,-1},new[]{67,-1,65,62,58,-1,62,67},
            new[]{68,-1,71,74,76,-1,74,71},new[]{73,-1,69,64,61,-1,57,0}};
        int[] ost={2,2,1,2,3,2,1,2,4,3,2,1,3,2,1,2};
        for(int i=0;i<32;i++){
            int p=i*4,b=raiz[i];int[] a=Acorde(b,b==38||b==31?3:4);
            bool ponte=i>=16&&i<24;
            int[] m=tema[i%24];
            Cama(V.Cordas,a,p,3.9,.191);
            T(V.Grave,p,b,2.92,.374);T(V.Grave,p+3,b,.79,.292);
            for(int j=0;j<16;j+=ponte?2:1)
                T(V.Spiccato,p+j*.25,a[ost[j]],.235,j%4==0?.39:.241);
            Frase(ponte?V.Coro:V.Metal,p,.5,m,ponte?.48:.398);
            Frase(V.Cello,p,.5,m,.207,-12);
            if(i>=8||i%4==0)T(V.Coro,p,a[4]+12,3.54,.258);
            if(i%4==0) {T(V.Prato,p,1,3,.316);T(V.Sino,p,a[2],4,.325);}
            T(V.Tambor,p,34,1.53,.71);T(V.Tambor,p+1.5,41,1,.48);
            T(V.Tambor,p+2,34,1.34,.57);T(V.Tambor,p+3.5,38,.86,.45);
            if(!ponte){T(V.Marcha,p+1,1,.74,.34);T(V.Marcha,p+3,1,.75,.42);}
            if(i%4==3)for(int j=0;j<6;j++)T(V.Marcha,p+3+j/6.0,1,.4,.13+j*.047);
        }
        Gravar("04 - Coroa do Eclipse",.155);
        // A mesma linha do tempo permite mudar a orquestração em qualquer batida.
        for(int i=0;i<32;i++){
            int p=i*4,b=raiz[i];int[] a=Acorde(b,b==38||b==31?3:4);
            Frase(V.Metal,p,.5,tema[i%24],.228,12);
            T(V.Coro,p,a[3]+12,3.75,.281);
            for(int j=0;j<8;j++){
                T(V.Spiccato,p+j*.5,a[new[]{4,5,6,5}[j%4]],.35,.253);
                T(V.Prato,p+j*.5,1,.42,j%2==0?.105:.164);
                if(j%2==0)T(V.Pulso,p+j*.5,1,.9,.467);
                else T(V.Tambor,p+j*.5,46,.6,.335);
            }
            if(i%2==1)for(int j=0;j<4;j++)T(V.Marcha,p+3+j*.25,1,.6,.26+j*.06);
        }
        Gravar("05 - A furia do sineiro",.166);
    }
    static void Gravar(string nome,double rms){
        // Reflexões circulares preservam a cauda da última nota no início do loop.
        double[] sala=(double[])mix.Clone();
        foreach(int ms in new[]{43,67,89,137,191,271}){
            int d=ms*Rate/1000,k=n-d;
            double v=.176*Math.Exp(-ms/164.0);
            for(int j=0;j<n;j++){sala[j]+=mix[k]*v;if(++k==n)k=0;}
        }
        double energia=0;
        foreach(double x in sala)energia+=x*x;
        if(energia<=0)throw new InvalidDataException(nome);
        double ganho=rms/Math.Sqrt(energia/n);
        using(var w=new BinaryWriter(File.Create(Path.Combine("Trilhas",nome+".wav")))){
            w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(36+n*2);
            w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);
            w.Write((short)1);w.Write((short)1);w.Write(Rate);w.Write(Rate*2);w.Write((short)2);w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data"));w.Write(n*2);
            foreach(double x in sala)w.Write((short)Math.Round(29490*Math.Tanh(x*ganho/.9)));
        }
        Console.WriteLine("{0}  {1:F2} s",nome,n/(double)Rate);
    }
    // Prelúdio em si menor. Os sinos apresentam o motivo, que volta na flauta.
    static void Preludio(){
        Inicio(84,4,20);
        int[] raiz={35,31,38,33, 35,31,40,30, 43,38,33,35, 40,38,31,30, 35,31,33,30};
        int[][] canto={
            new[]{71,-1,-1,74,78,-1,76,74},new[]{71,-1,-1,-1,67,-1,69,-1},
            new[]{69,-1,74,-1,-1,76,78,81},new[]{76,-1,-1,-1,-1,73,74,76},
            new[]{78,-1,-1,76,74,-1,71,74},new[]{79,-1,78,74,71,-1,-1,69},
            new[]{67,-1,71,74,76,-1,74,71},new[]{70,-1,-1,73,78,-1,-1,0},
            new[]{79,-1,-1,78,74,-1,71,74},new[]{81,-1,-1,78,74,-1,76,78},
            new[]{76,-1,73,76,81,-1,-1,83},new[]{83,-1,-1,-1,78,-1,76,74},
            new[]{79,-1,78,76,71,-1,74,76},new[]{78,-1,-1,74,69,-1,71,74},
            new[]{71,-1,-1,74,79,-1,78,76},new[]{73,-1,70,-1,66,-1,-1,0},
            new[]{71,-1,-1,74,78,-1,76,74},new[]{71,-1,-1,-1,67,-1,71,74},
            new[]{76,-1,-1,73,69,-1,73,76},new[]{78,-1,-1,-1,70,-1,0,0}};
        int[] ordem={0,1,3,4,5,4,3,1};
        for(int i=0;i<raiz.Length;i++){
            int b=raiz[i],p=i*4;
            int[] a=Acorde(b,b==35||b==40?3:4);
            for(int j=0;j<8;j++)
                T(V.Harpa,p+j*.5,a[ordem[j]],2.2,j==0?.43:j%2==0?.25:.18);
            Cama(V.Cordas,a,p,3.88,i<4?.089:.148);
            if(i<4 || i>=16){
                Frase(V.Sino,p,.5,canto[i],.226);
                Frase(V.Harpa,p,.5,canto[i],.202,-12);
            }else{
                Frase(V.Flauta,p,.5,canto[i],.231);
                T(V.Sino,p,a[4]+12,3.4,.126);
            }
            if(i>=4 && i<18)T(V.Cello,p,b,3.65,.211);
            if(i>=8 && i<16){
                T(V.Coro,p,a[3]+12,3.76,.168);
                T(V.Coro,p+2,a[4],1.88,.164);
                T(V.Tambor,p,35,1.74,.208);
                if(i%2==0)T(V.Prato,p,1,2,.077);
            }
            if(i%4==3)T(V.Sino,p+3,a[4],2.8,.15);
        }
        Gravar("06 - Preludio de Vespera",.107);
    }
    static void AlemDaTorre(){
        int[][] baixos={
            new[]{35,35,31,30,35,38,40,30,31,33,35,30,31,40,35,30},
            new[]{40,36,31,38,40,33,36,35,36,38,31,40,33,40,36,35},
            new[]{33,36,38,40,41,36,38,40,38,33,41,36,38,41,35,40},
            new[]{38,34,41,36,31,38,34,33,34,36,38,41,31,34,36,33}};
        int[][] motivos={
            new[]{5,0,4,2,3,0,2,1},new[]{4,0,0,5,6,0,5,3},
            new[]{3,4,5,4,0,3,2,1},new[]{5,6,0,5,4,3,0,4}};
        for(int faixa=0;faixa<4;faixa++){
            Inicio(new[]{124,81,112,136}[faixa],4,16);
            for(int i=0;i<16;i++){
                int p=i*4,b=baixos[faixa][i];
                bool menor=faixa==0?b==35||b==40:faixa==1?b==40||b==33:faixa==2?b==33||b==38:b==38||b==31;
                int[] a=Acorde(b,menor?3:4);
                Cama(faixa==0?V.Orgao:V.Cordas,a,p,3.88,.15);
                T(faixa==1?V.Cello:V.Grave,p,b,3.7,.27);
                for(int j=0;j<8;j++){
                    int k=motivos[faixa][j];double t=p+j*.5;
                    if(k!=0)T(new[]{V.Metal,V.Sino,V.Cravo,V.Flauta}[faixa],t,a[k]+(faixa==0?0:12),
                        faixa==1?2.5:faixa==2?.36:.58,j==0?.31:.189);
                    int arpejo=a[new[]{1,2,3,4,5,4,3,2}[(i/4%2==1?7-j:j)]];
                    T(faixa==1||faixa==3?V.Harpa:V.Spiccato,t,arpejo,faixa==1?2:.43,.169);
                    if(faixa==0 && (j==0||j==3||j==4||j==7))T(V.Tambor,t,35+j,1.1,.56);
                    if(faixa==0 && j%4==2)T(V.Marcha,t,1,.75,.35);
                    if(faixa==2 && j%3==0)T(V.Pulso,t,1,.94,.26);
                    if(faixa==3 && j%2==0)T(V.Tambor,t,41,.75,j==0?.44:.23);
                }
                if(i%4==0)T(V.Sino,p,a[4],4,.32);
                if(i>=8)T(faixa==2?V.Cello:V.Coro,p,a[4],3.7,.22);
                if(faixa==3 && i%2==1)Frase(V.Spiccato,p,.5,new[]{a[4],a[5],a[6],a[4],a[3],-1,a[2],a[1]},.23);
            }
            Gravar(new[]{"07 - Correntes de bronze","08 - Mare de vidro","09 - Rosas de carvao","10 - Orbita de Vespera"}[faixa],
                new[]{.148,.106,.122,.132}[faixa]);
        }
    }
    static void Main(){
        Directory.CreateDirectory("Trilhas");
        for(int i=0;i<tabela.Length;i++)tabela[i]=Math.Sin(i*tau/tabela.Length);
        Bosque();Canal();Torre();Batalha();
        // A abertura e as quatro faixas finais foram gravadas em sessões separadas.
        human=new Random(754);
        Preludio();
        human=new Random(754);
        AlemDaTorre();
    }
}
