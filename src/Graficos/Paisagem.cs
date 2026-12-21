using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;

namespace EcoDaLua
{
    partial class Jogo
    {
        Bitmap horizonte,meio,frente,capa,nevoaCripta;
        int folgaArte;
        Graphics TelaCenario(Bitmap imagem) {
            Graphics g=TelaDe(imagem);
            if(folgaArte>0)g.TranslateTransform(folgaArte,0);
            return g;
        }
        int faseDesenhada=-1;
        readonly List<Bitmap> pisos=new List<Bitmap>();
        static Color C(int rgb){return Color.FromArgb(255,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
        static Color A(Color c,float alpha){return Color.FromArgb((int)Lim(alpha,0,255),c);}
        static Color Mix(Color a,Color b,float f) {
            f=Lim(f,0,1);
            return Color.FromArgb((int)(a.R+(b.R-a.R)*f),(int)(a.G+(b.G-a.G)*f),(int)(a.B+(b.B-a.B)*f));
        }
        static Bitmap Lona(int w,int h){return new Bitmap(w,h,PixelFormat.Format32bppPArgb);}
        static Graphics TelaDe(Bitmap b){
            Graphics g=Graphics.FromImage(b);g.SmoothingMode=SmoothingMode.AntiAlias;return g;
        }
        static void Caixa(Graphics g,Color c,float x,float y,float w,float h){
            using(SolidBrush b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);
        }
        static void Oval(Graphics g,Color c,float x,float y,float rx,float ry) {
            using(SolidBrush b=new SolidBrush(c))g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
        }
        static void Aro(Graphics g,Color c,float w,float x,float y,float r){
            using(Pen p=new Pen(c,w))g.DrawEllipse(p,x-r,y-r,2*r,2*r);
        }
        static void L(Graphics g,Color c,float w,float x1,float y1,float x2,float y2) {
            using(Pen p=new Pen(c,w)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x1,y1,x2,y2);}
        }
        static PointF[] Pontos(float[] pts){
            PointF[] res=new PointF[pts.Length/2];
            for(int i=0;i<res.Length;i++)res[i]=new PointF(pts[i*2],pts[i*2+1]);
            return res;
        }
        static void P(Graphics g,Color c,params float[] pts){
            using(SolidBrush b=new SolidBrush(c))g.FillPolygon(b,Pontos(pts));
        }
        static void Curva(Graphics g,Color c,float w,params float[] pts) {
            using(Pen p=new Pen(c,w)){p.StartCap=p.EndCap=LineCap.Round;g.DrawCurve(p,Pontos(pts));}
        }
        static void Grad(Graphics g,float px,float py,float w,float h,Color topo,Color baseCor,bool horizontal=false) {
            if(w<=0 || h<=0)return;
            using(LinearGradientBrush b=new LinearGradientBrush(new RectangleF(px-1,py-1,w+2,h+2),topo,baseCor,
                  horizontal?LinearGradientMode.Horizontal:LinearGradientMode.Vertical))
                g.FillRectangle(b,px,py,w,h);
        }
        static void Luz(Graphics g,float x,float y,float r,Color c){
            using(GraphicsPath p=new GraphicsPath()){
                p.AddEllipse(x-r,y-r,r*2,r*2);
                using(PathGradientBrush b=new PathGradientBrush(p)){
                    b.CenterColor=c;b.SurroundColors=new Color[]{A(c,0)};g.FillPath(b,p);
                }
            }
        }
        static void Estrela(Graphics g,float x,float y,float r,Color c){
            P(g,c,x,y-r,x+r*.16f,y-r*.17f,x+r*.76f,y,x+r*.16f,y+r*.17f,x,y+r,x-r*.16f,y+r*.17f,x-r*.76f,y,x-r*.16f,y-r*.17f);
        }
        static GraphicsState Em(Graphics g,float x,float y,float sx=1,float sy=1,float a=0){
            GraphicsState st=g.Save();g.TranslateTransform(x,y);if(a!=0)g.RotateTransform(a);g.ScaleTransform(sx,sy);return st;
        }
        static void Descartar(ref Bitmap b) {if(b!=null){b.Dispose();b=null;}}
        void LiberarArte(){
            LimparImagens();faseDesenhada=-1;
            Descartar(ref horizonte);Descartar(ref meio);Descartar(ref frente);Descartar(ref capa);Descartar(ref logotipo);
            Descartar(ref nevoaCripta);
            foreach(Bitmap b in pisos)b.Dispose();pisos.Clear();
        }
        void RecriarPaisagem(){
            if(fase==faseDesenhada && pisos.Count==ilhas.Count && folgaArte>=margem)return;
            LiberarArte();
            folgaArte=((margem+127)/128)*128;
            int baseArte=W+2*folgaArte;
            horizonte=Lona(baseArte,H);
            meio=Lona(baseArte+(int)Math.Ceiling((largura-W)*.21f)+2,H);
            frente=Lona(baseArte+(int)Math.Ceiling((largura-W)*.51f)+2,H);
            using(Graphics g=TelaCenario(horizonte)) Ceu(g);
            using(Graphics g=TelaCenario(meio)) Montanhas(g);
            using(Graphics g=TelaCenario(frente)) Floresta(g);
            if(fase==0){
                capa=Lona(baseArte,H);
                using(Graphics g=TelaCenario(capa)) {
                    g.DrawImageUnscaled(horizonte,-folgaArte,0);g.DrawImageUnscaled(meio,-folgaArte,0);
                    Random r=new Random(149);
                    for(int j=0;j<95;j++) {
                        int d=r.Next(7,48);float xx=r.Next(1280);
                        Pinheiro(g,xx,594+S(xx/113)*28,d*2.2f,C(0x122844));
                    }
                    Arvore(g,1320,697,560,85,new Random(22),C(0x091425),C(0x184052));
                    Arvore(g,42,674,655,97,new Random(5),C(0x091425),C(0x164050));
                    P(g,C(0x060e20),-folgaArte,H,-folgaArte,476,0,543,170,623,534,673,695,620,809,569,944,559,1000,572,1047,608,1110,625,W,534,W+folgaArte,469,W+folgaArte,H);
                    for(int j=0;j<190;j++) {
                        float xx=r.Next(781,1016),yy=568+(xx-878)*(xx-878)*.00165f;
                        L(g,j%3==0?C(0x446567):C(0x112338),2,xx,yy+7,xx+r.Next(-12,5),yy-r.Next(4,24));
                    }
                    if(folgaArte>0) Caixa(g,A(C(0x061124),246),-folgaArte,0,folgaArte,H);
                    Grad(g,0,0,834,720,A(C(0x061124),246),A(C(0x061124),0),true);
                    Grad(g,-folgaArte,530,baseArte,190,A(C(0x060e20),0),C(0x060e20));
                    DecorarCapa(g);
                }
                CriarLogo();
            }
            Random rnd=new Random(fase+23);
            foreach(Ilha p in ilhas) pisos.Add(PintarPiso(p,rnd));
            faseDesenhada=fase;
            anterior=cronometro.Elapsed.TotalSeconds;
        }
        void Ceu(Graphics g) {
            Random r=new Random(37);
            Color topo=new[]{C(0x060e28),C(0x091130),C(0x1b102c),C(0x140f20),C(0x0a0916),C(0x210f25),C(0x090d2c),C(0x200d29)}[fase];
            Color ceu=new[]{C(0x32779c),C(0x435999),C(0x89416a),C(0x834036),C(0x474256),C(0xaa493f),C(0x483989),C(0xa63b57)}[fase];
            Color neblina=new[]{C(0x91e1db),C(0xa5c8e0),C(0xffac72),C(0xf7ba6f),C(0x9990a2),C(0xffad54),C(0xd494d9),C(0xff8362)}[fase];
            Grad(g,-folgaArte,0,horizonte.Width,330,topo,ceu);Grad(g,-folgaArte,330,horizonte.Width,230,ceu,neblina);
            Grad(g,-folgaArte,560,horizonte.Width,160,neblina,topo);
            int mx=Arena?640:900,my=Arena?194:175;
            Color luar=fase<2 || fase==4 || fase==6?C(0xe7fff0):C(0xffd7a0);
            Luz(g,mx,my,375,A(neblina,132));Luz(g,mx,my,196,A(luar,140));
            for(int i=0;i<360;i++) {
                float xx=r.Next(W),yy=r.Next(398);
                if(i%24==0)Estrela(g,xx,yy,3+r.Next(4),A(luar,161));
                else Oval(g,A(luar,r.Next(49,198)),xx,yy,1,1);
            }
            int raio=fase==Eclipse?131:94;
            Oval(g,luar,mx,my,raio,raio);
            for(int i=0;i<46;i++){
                int a=r.Next(-77,78),b=r.Next(-73,74);
                if(a*a+b*b<5400)Oval(g,A(ceu,12),mx+a,my+b,r.Next(3,17),r.Next(2,10));
            }
            if(fase==6)Oval(g,C(0x373273),mx-28,my-19,90,90);
            if(fase==Eclipse)Oval(g,C(0x37172f),mx+1,my-4,126,126);
            Aro(g,A(luar,122),1,mx,my,raio+12);
            Aro(g,A(luar,63),1,mx,my,raio+17);
            for(int i=0;i<43;i++) {
                int xx=r.Next(-150,1300),yy=r.Next(150,395);
                for(int j=0;j<9;j++)Oval(g,A(neblina,10),xx+r.Next(-103,105),yy+r.Next(15),r.Next(24,152),r.Next(1,12));
            }
            for(int i=0;i<folgaArte/2;i++){
                float xx=r.Next(folgaArte);
                Oval(g,A(luar,r.Next(50,185)),i%2==0?-xx:W+xx,r.Next(380),1,1);
            }
        }
        void Montanhas(Graphics g) {
            Random r=new Random(454);
            Color longe=fase<2?C(0x294664):C(0x622f4e),perto=fase<2?C(0x112744):C(0x271836);
            if(fase==4){longe=C(0x463e56);perto=C(0x1e1b2c);}
            if(fase==5){longe=C(0x823538);perto=C(0x35152b);}
            if(fase==6){longe=C(0x422f73);perto=C(0x161a41);}
            for(int j=0;j<3;j++) {
                Color c=Mix(longe,perto,j*.34f);float baseY=360+j*89;
                List<PointF> ps=new List<PointF>();ps.Add(new PointF(-folgaArte,H));
                for(int i=-folgaArte;i<0;i+=10)
                    ps.Add(new PointF(i,baseY+53*S(i*.011f+j)+34*Co(i*.031f+.7f*j)));
                for(int i=0;i<=2720;i+=10) {
                    float yy=baseY+53*S(i*.011f+j)+34*Co(i*.031f+.7f*j)+r.Next(13);
                    ps.Add(new PointF(i,yy));
                    if(j>0 && r.Next(2)==0)Pinheiro(g,i,yy+18,r.Next(24,61),c);
                }
                for(int i=2730;i<=2730+folgaArte;i+=10)
                    ps.Add(new PointF(i,baseY+53*S(i*.011f+j)+34*Co(i*.031f+.7f*j)));
                ps.Add(new PointF(2730+folgaArte,H));
                using(SolidBrush b=new SolidBrush(A(c,173+j*32)))g.FillPolygon(b,ps.ToArray());
                if(j==0) {
                    if(!Arena) {
                        Castelo(g,905,407,1,r,perto);
                        Castelo(g,1820,423,1.21f,r,perto);
                        Castelo(g,127,419,.69f,r,perto);
                    }
                    for(int q=0;q<27;q++) {
                        int z=r.Next(2680),alt=r.Next(30,100);
                        Torre(g,z,483,alt,r.Next(16,40),r,Mix(longe,perto,.58f));
                    }
                }
                Grad(g,-folgaArte,baseY-72,meio.Width,157,A(longe,0),A(fase<2?C(0x79c7cc):C(0xf88c6a),66));
            }
            if(fase>0) for(int i=-500;i<meio.Width;i+=250) Arcada(g,i,300+(fase==Eclipse?3:fase)*13,250,perto);
            Grad(g,-folgaArte,535,meio.Width,185,A(perto,0),perto);
        }
        static void Torre(Graphics g,int x,int y,int h,int w,Random r,Color c){
            Color sombra=Mix(c,C(0x060c24),.46f),borda=Mix(c,C(0x9bbcc8),.24f);
            Caixa(g,c,x-w/2,y-h,w,h);Caixa(g,sombra,x,y-h,w/2,h);
            P(g,sombra,x-w*.69f,y-h+3,x,y-h-w*1.91f,x+w*.69f,y-h+3);
            P(g,c,x-w*.69f,y-h+3,x,y-h-w*1.91f,x-w*.14f,y-h+3);
            L(g,borda,1,x-w*.69f,y-h+3,x,y-h-w*1.91f);
            L(g,c,2,x,y-h-w,x,y-h-w*2.14f);
            if(h>108) {
                int t=(int)(y-h-w*2.14);
                P(g,C(0x93304a),x,t,x+18,t+3,x+38,t-1,x+23,t+8,x+30,t+11,x,t+10);
            }
            for(int j=y-h+6;j<y;j+=31) {
                Caixa(g,sombra,x-w/2-2,j,w+4,3);
                L(g,borda,1,x-w/2-2,j,x+w/2,j);
                for(int k=x-w/2+5;k<x+w/2-2;k+=9) {
                    Color luz=r.Next(5)==0?C(0xffc176):borda;
                    Caixa(g,luz,k,j+6,2.5f,9);
                    if(luz.R>199)Luz(g,k,j+11,9,A(luz,88));
                }
            }
        }
        static void Castelo(Graphics g,int x,int y,float s,Random r,Color c) {
            GraphicsState st=Em(g,x,y,s,s);
            P(g,c,-220,143,-153,-20,-71,-34,118,-37,207,160);
            int[] pos={-105,-66,-28,13,57,94,-84,-25,34,72};
            int[] h={91,135,158,205,149,86,68,103,69,96};
            for(int i=0;i<h.Length;i++) {
                int w=i==3?49:r.Next(22,43);
                Torre(g,pos[i],0,h[i],w,r,i<6?Mix(c,C(0x50728a),.17f):c);
            }
            g.Restore(st);
        }
        static void Arcada(Graphics g,float x,float y,float w,Color cor) {
            GraphicsState st=Em(g,x,y,w/250,w/250);
            using(GraphicsPath p=new GraphicsPath()) {
                p.AddLine(0,500,0,0);p.AddLine(0,0,251,0);p.AddLine(251,0,251,500);
                p.AddLine(251,500,227,500);p.AddLine(227,500,227,177);
                p.AddBezier(227,177,227,110,192,60,125,36);p.AddBezier(125,36,58,60,23,110,23,177);
                p.AddLine(23,177,23,500);p.CloseFigure();
                using(SolidBrush b=new SolidBrush(cor))g.FillPath(b,p);
            }
            Caixa(g,cor,-2,-12,253,18);
            L(g,A(Marfim,80),2,0,-12,250,-12);
            for(int j=0;j<250;j+=24) Caixa(g,cor,j,-21,13,10);
            g.Restore(st);
        }
        static void Pinheiro(Graphics g,float x,float y,float h,Color c) {
            Caixa(g,c,x-h*.016f,y-h*.89f,h*.032f,h*.9f);
            for(int i=0;i<5;i++) {
                float a=y-h+i*h*.14f,w=h*(.07f+.03f*i);
                P(g,c,x,a,x+w*.5f,a+h*.19f,x+w,a+h*.27f,x+w*.2f,a+h*.25f,x+w*.43f,a+h*.3f,x,a+h*.26f,
                    x-w*.86f,a+h*.29f,x-w*.61f,a+h*.233f,x-w,a+h*.24f,x-w*.32f,a+h*.14f);
            }
        }
        const int PassoArcos=445, NivelCanal=496, AlturaBica=161;
        void Aqueduto(Graphics g,Random r) {
            // Quedas de água e reflexos fixos são pintados só ao entrar na fase.
            for(int i=-PassoArcos;i<frente.Width;i+=PassoArcos) {
                Arcada(g,i,173,PassoArcos,C(0x192442));
                Caixa(g,C(0x192442),i-59,106,118,57);
                int cx=i+82;
                Caixa(g,C(0x101c36),cx-52,142,104,25);
                Caixa(g,C(0x54708a),cx-56,141,112,5);
                Grad(g,cx-49,AlturaBica,98,NivelCanal-AlturaBica,
                     A(C(0x69dee5),167),A(C(0x408cc0),125));
                for(int j=0;j<26;j++) {
                    int x0=cx+r.Next(-48,47);
                    Grad(g,x0,AlturaBica,r.Next(2,10),NivelCanal-AlturaBica,
                         A(C(0xb5ffff),r.Next(18,99)),A(C(0x97dffd),r.Next(5,66)));
                }
                L(g,A(Marfim,160),2,cx-48,AlturaBica,cx+48,AlturaBica);
                Estandarte(g,i,155,45,135);
            }
            Grad(g,-folgaArte,NivelCanal,frente.Width,H-NivelCanal,C(0x297998),C(0x07172e));
            for(int i=-PassoArcos;i<frente.Width;i+=PassoArcos) {
                for(int y=NivelCanal;y<H;y+=3) {
                    float d=y-NivelCanal;
                    float desvio=S(d*.22f)*10+r.Next(-7,8);
                    Caixa(g,A(Tinta,125),i-45+desvio,y,r.Next(70,112),3);
                    Caixa(g,A(Gelo,98-d*.37f),i+35+desvio,y,r.Next(48,112),3);
                    if(r.Next(3)==0)
                        Caixa(g,A(Marfim,117-d*.45f),i+82+desvio-r.Next(50),y,r.Next(16,95),1);
                }
                Luz(g,i+82,NivelCanal,108,A(C(0x8cfff6),106));
                for(int j=0;j<42;j++) {
                    int x0=i+82+r.Next(-73,74);
                    int y0=NivelCanal+r.Next(-9,9);
                    Oval(g,A(C(0xb1f8ff),r.Next(42,142)),x0,y0,r.Next(4,23),r.Next(2,11));
                }
            }
            for(int j=0;j<frente.Width/3;j++) {
                int y=r.Next(NivelCanal,H);
                Caixa(g,A(C(0xa3e9ff),r.Next(16,93)),r.Next(-folgaArte,frente.Width),y,r.Next(6,60),1);
            }
        }

        // A textura é periódica no eixo horizontal para rolar sem emendas.
        static float RuidoNevoa(float[,] grade,float u,float v,int periodo) {
            int coluna=(int)Math.Floor(u),linha=(int)Math.Floor(v);
            float tx=Suave(u-coluna),ty=Suave(v-linha);
            int a=coluna&(periodo-1),b=(coluna+1)&(periodo-1);
            int c=linha&63,d=(linha+1)&63;
            float cima=grade[a,c]*(1-tx)+grade[b,c]*tx;
            float baixo=grade[a,d]*(1-tx)+grade[b,d]*tx;
            return cima*(1-ty)+baixo*ty;
        }
        static Bitmap CriarNevoa() {
            Random r=new Random(821);
            float[,] grade=new float[128,64];
            for(int i=0;i<128;i++)
                for(int j=0;j<64;j++)grade[i,j]=(float)r.NextDouble();
            using(Bitmap amostra=Lona(512,180)) {
                for(int j=0;j<amostra.Height;j++)for(int i=0;i<amostra.Width;i++) {
                    float u=i/128f,v=j/35f;
                    float curva=RuidoNevoa(grade,u,v,4);
                    float altura=v+curva*1.65f;
                    float densidade=0,peso=.56f;
                    for(int k=1;k<=32;k*=2) {
                        densidade+=peso*RuidoNevoa(grade,u*k,altura*k,4*k);
                        peso*=.48f;
                    }
                    float borda=Suave((densidade-.2f)*2+j/96f-1)*Suave(j/24f);
                    float luz=Suave((densidade-.38f)*3)*(1-j/180f);
                    int tom=(int)(luz*54);
                    amostra.SetPixel(i,j,Color.FromArgb((int)(borda*255),3+tom,3+tom,8+tom*5/4));
                }
                Bitmap faixa=Lona(1024,360);
                using(Graphics g=Graphics.FromImage(faixa))
                using(ImageAttributes bordas=new ImageAttributes()) {
                    bordas.SetWrapMode(WrapMode.TileFlipY);
                    g.PixelOffsetMode=PixelOffsetMode.Half;
                    g.DrawImage(amostra,new Rectangle(0,0,faixa.Width,faixa.Height),
                                0,0,amostra.Width,amostra.Height,GraphicsUnit.Pixel,bordas);
                }
                return faixa;
            }
        }
        void Floresta(Graphics g) {
            Random r=new Random(43);
            if(fase==0) {
                for(int j=0;j<2;j++) for(int i=0;i<4380;i+=r.Next(26,87)) {
                    float yy=613+S(i*.008f+j)*35;
                    Pinheiro(g,i,yy,r.Next(95,288)-j*41,j==0?C(0x15364a):C(0x0d2739));
                }
                for(int i=0;i<4380;i+=r.Next(566,772)) {
                    Arvore(g,i+35,638,r.Next(337,491),r.Next(34,63),r,C(0x0c202e),C(0x1a5457));
                }
            }
            else if(fase==1) {
                Aqueduto(g,r);
                return;
            }
            else if(Mini) {
                Color ferro=C(0x261b29);
                for(int i=0;i<=1280;i+=80) {
                    Caixa(g,ferro,i-13,322,26,301);
                    P(g,ferro,i-24,326,i,255,i+24,326);
                    L(g,A(Ouro,48),3,i-9,324,i-9,567);
                }
                for(int j=-1;j<=1;j+=2) {
                    float cx=640+491*j;
                    Caixa(g,ferro,cx-57,0,114,610);
                    for(int k=0;k<9;k++)Caixa(g,C(0x42242c),cx-67,k*72,134,11);
                    Estandarte(g,cx,111,74,187);
                    for(int k=0;k<15;k++)Aro(g,ferro,8,cx-j*19*k,84+18*k,16);
                }
                Aro(g,A(Ouro,143),5,640,194,116);
                Aro(g,ferro,7,640,194,126);
            }
            else if(fase==4) {
                Color rocha=C(0x161420);
                for(int i=-folgaArte;i<frente.Width;i+=r.Next(28,86)) {
                    int h=r.Next(45,184);
                    P(g,rocha,i-61,0,i+8,h,i+51,0);
                    P(g,C(0x2d2939),i+8,h,i+34,0,i+49,0);
                }
                for(int i=0;i<frente.Width;i+=470){
                    Arcada(g,i,145,470,rocha);
                    Luz(g,i+235,435,199,A(C(0xbbaed9),100));
                    Estandarte(g,i,164,52,129);
                    for(int j=0;j<6;j++){
                        int cx=i+75+j*56,yy=r.Next(480,559);
                        Caixa(g,rocha,cx,yy,39,173);Oval(g,rocha,cx+19,yy,19,23);
                        L(g,A(Gelo,138),2,cx+19,yy-8,cx+19,yy+14);
                        L(g,A(Gelo,138),2,cx+13,yy,cx+25,yy);
                    }
                }
                nevoaCripta=CriarNevoa();
                Grad(g,-folgaArte,412,frente.Width,308,A(Color.Black,0),Color.Black);
                return;
            }
            else if(fase==5) {
                for(int i=0;i<frente.Width;i+=r.Next(66,178)){
                    int yy=r.Next(256,462);
                    Caixa(g,C(0x321828),i,yy,55,558);
                    Caixa(g,C(0x321828),i-6,yy-11,67,12);
                    for(int j=0;j<3;j++)Grad(g,i+10+14*j,yy+21,6,47,A(Ouro,148),A(Rubi,40));
                }
                for(int i=35;i<frente.Width;i+=618)
                    Arvore(g,i,640,r.Next(348,495),r.Next(32,48),r,C(0x211322),C(0x702735));
                Grad(g,0,540,frente.Width,150,A(Rubi,0),A(C(0xff6d31),181));
            }
            else if(fase==6) {
                Color pedra=C(0x151334);
                for(int i=0;i<frente.Width;i+=570){
                    Arcada(g,i,232,570,pedra);
                    Caixa(g,pedra,i-52,111,104,128);
                    P(g,pedra,i-61,128,i,12,i+61,128);
                    Estandarte(g,i,163,57,153);
                    float cx=i+285,cy=210+S(i)*50;
                    Aro(g,A(Violeta,119),3,cx,cy,105);
                    Aro(g,A(Ouro,159),1,cx,cy,89);
                    for(int j=0;j<12;j++){
                        float a=j*.523599f;
                        Estrela(g,cx+105*Co(a),cy+105*S(a),j%3==0?13:6,Ouro);
                        L(g,A(Violeta,108),1,cx+89*Co(a),cy+89*S(a),cx+89*Co(a+2.0944f),cy+89*S(a+2.0944f));
                    }
                    Estrela(g,cx,cy,33,Marfim);
                }
            }
            else {
                Color parede=fase==2?C(0x28192f):C(0x1a1025);
                for(int i=-62;i<4520;i+=475) {
                    if(fase==Eclipse && i>150 && i<1000)continue;
                    Caixa(g,parede,i-58,0,116,680);
                    for(int j=-55;j<=54;j+=20) {
                        L(g,A(Ouro,46),3,i+j,0,i+j,673);
                        L(g,A(C(0x0e0b1d),128),7,i+j+9,0,i+j+9,673);
                    }
                    Caixa(g,parede,i-79,96,158,28);Caixa(g,parede,i-68,480,136,200);
                    Estandarte(g,i,127,62,170);
                    if(fase==2) {
                        using(Pen p=new Pen(parede,25)) {
                            g.DrawBezier(p,i+48,300,i+55,137,i+108,67,i+239,-5);
                            g.DrawBezier(p,i+239,-5,i+371,67,i+420,137,i+427,300);
                        }
                        for(int j=1;j<4;j++) L(g,A(parede,145),8,i+56+90*j,100,i+56+90*j,665);
                        float cx=i+238;
                        Oval(g,A(C(0x821d42),150),cx,196,88,88);
                        for(int j=0;j<12;j++) {
                            GraphicsState a=Em(g,cx,196,1,1,j*30);
                            P(g,A(Ouro,123),0,12,14,43,0,78,-14,43);
                            g.Restore(a);
                        }
                        Aro(g,parede,14,cx,196,91);Aro(g,A(Ouro,105),2,cx,196,88);
                    }
                }
            }
            Color nevoa=fase==0?C(0x397d80):C(0x923556);
            if(fase==6)nevoa=C(0x614dba);
            Grad(g,0,374,frente.Width,241,A(nevoa,0),A(nevoa,101));
            Grad(g,0,615,frente.Width,105,A(nevoa,101),A(C(0x07112a),231));
        }
        static void Estandarte(Graphics g,float x,float y,float w,float h) {
            GraphicsState st=Em(g,x,y,w/60,h/150);
            P(g,C(0x631d3c),-30,0,30,0,30,113,19,103,21,122,0,150,-30,118);
            P(g,C(0x972c4a),-27,0,-3,0,-9,132,-27,115);
            L(g,A(Ouro,141),1.6f,-25,3,-25,113);
            L(g,A(Ouro,141),1.6f,25,3,25,106);
            Aro(g,A(Ouro,155),2,0,63,18);Estrela(g,0,63,22,Ouro);
            g.Restore(st);
        }
        static void Arvore(Graphics g,float x,float y,float h,float w,Random r,Color tronco,Color folha) {
            float v=r.Next(-40,41);
            for(int i=0;i<6;i++) {
                float ponta=x+r.Next(-125,126);
                P(g,tronco,x-w*.4f,y,x+v*.27f,y-h*.3f,ponta*.6f+x*.4f,y-28,ponta,y,x+w*.42f,y);
            }
            P(g,tronco,x-w*.83f,y,x-w*.45f+v*.45f,y-h*.34f,x+v-w*.37f,y-h*.62f,x+v*.36f,y-h*.85f,
                x+v+w*.35f,y-h*.6f,x+v*.45f+w*.41f,y-h*.34f,x+w*.76f,y);
            for(int i=0;i<6;i++) {
                float borda=w*(i/7f-.45f);
                Curva(g,A(folha,91),r.Next(1,4),x+borda*1.5f,y,x+borda+v*.46f,y-h*.34f,x+borda*.72f+v,y-h*.59f);
            }
            for(int j=-2;j<3;j++) {
                float raizY=y-h*(.65f-Math.Abs(j)*.067f+r.Next(-6,7)*.008f);
                float ang=-1.57f+j*.43f+r.Next(-10,11)*.017f;
                Ramo(g,x+v*(1-Math.Abs(j)*.18f),raizY,ang,h*(.192f+r.Next(-4,4)*.009f),w*.35f,3,r,tronco,folha);
            }
        }
        static void Ramo(Graphics g,float x,float y,float ang,float len,float w,int ordem,Random r,Color t,Color f) {
            float u=x+Co(ang)*len,v=y+S(ang)*len,dx=Co(ang+1.57f)*w/2,dy=S(ang+1.57f)*w/2;
            P(g,t,x-dx,y-dy,x+dx,y+dy,u+dx*.58f,v+dy*.58f,u-dx*.58f,v-dy*.58f);
            L(g,A(f,103),1.3f,x+dx,y+dy,u+dx*.6f,v+dy*.6f);
            if(ordem>0) {
                if(ordem==2 && r.Next(4)==1) {
                    int h=r.Next(26,99);
                    Curva(g,t,2,u,v,u-4,v+h*.6f,u+1,v+h);
                    for(int j=13;j<h;j+=10)P(g,f,u-3,v+j,u-13,v+j+1,u-9,v+j+10);
                }
                Ramo(g,u,v,ang-.22f-r.Next(32)*.012f,len*.7f,w*.65f,ordem-1,r,t,f);
                Ramo(g,u,v,ang+.22f+r.Next(32)*.012f,len*.73f,w*.65f,ordem-1,r,t,f);
            } else {
                float rad=len*1.44f;
                for(int j=0;j<9;j++) {
                    float a=j*.83f;
                    Oval(g,Mix(t,f,j*.071f),u+Co(a)*rad*.72f,v+S(a)*rad*.41f-j*2,rad*.7f,rad*.43f);
                }
                for(int i=0;i<35;i++) {
                    float xx=u+r.Next(-45,46)*rad/34,yy=v+r.Next(-42,9)*rad/34;
                    float a=r.Next(2,9),b=r.Next(-5,7);
                    P(g,i%6==0?Mix(f,C(0x54b69c),.3f):Mix(t,f,r.Next(3,11)*.1f),xx-a,yy+b,xx,yy-4,xx+a,yy-b,xx+1,yy+2);
                }
            }
        }
        Bitmap PintarPiso(Ilha p,Random r) {
            int w=(int)p.w,h=p.tipo==Piso.Terra?H-(int)p.oy+8:56;
            Bitmap b=Lona(w+40,h+72);
            using(Graphics g=TelaDe(b)){
                g.TranslateTransform(20,36);
                Color pedra=fase==0?C(0x263f4a):fase==1?C(0x354367):C(0x553248);
                Color fundo=C(0x0b1124),lima=fase==0?C(0x9cd679):fase==1?C(0x94cce1):C(0xffb579);
                if(fase==4){pedra=C(0x3c394b);lima=C(0xb6d4cf);}
                if(fase==5){pedra=C(0x633039);lima=C(0xffac54);}
                if(fase==6){pedra=C(0x39315a);lima=C(0xc4b5ff);}
                if(p.tipo==Piso.Barca)lima=Gelo;
                if(p.tipo==Piso.Vidro) {
                    P(g,A(C(0xb65898),195),0,0,w,0,w-9,25,w/2,32,10,23);
                    for(int i=0;i<w-20;i+=18)P(g,A(C(0xffdafa),125),i,0,i+21,0,i+9,23);
                    Caixa(g,C(0xffcdfc),0,0,w,5);return b;
                }
                if(p.tipo==Piso.Terra)Caixa(g,fundo,0,0,w,h);
                else {
                    P(g,fundo,0,2,w,2,w-6,30,w*.77f,39,w*.5f,50,w*.13f,40,4,27);
                    P(g,PedraLuz(pedra),4,18,w-4,18,w-9,29,w*.5f,42,11,30);
                }
                int fiadas=p.tipo==Piso.Terra?h/26+1:1;
                for(int j=0;j<fiadas;j++) {
                    int ini=0;
                    while(ini<w) {
                        int fim=Math.Min(w,ini+r.Next(43,91)),yy=j*26;
                        Color c=Mix(pedra,fundo,Lim(.08f*j+r.Next(4)*.09f,0,.89f));
                        P(g,c,ini,yy+4,ini+5,yy+1,fim-2,yy+1,fim-2,yy+22,fim-6,yy+25,ini,yy+23);
                        L(g,A(lima,Math.Max(0,38-4*j)),1,ini+3,yy+3,fim-5,yy+3);
                        if(fim-ini>27) for(int k=0;k<6;k++){
                            int xx=r.Next(ini+4,fim-8);
                            Caixa(g,A(fundo,60),xx,yy+r.Next(5,23),r.Next(2,9),r.Next(1,4));
                        }
                        ini=fim;
                    }
                }
                if(fase==0) for(int i=0;i<w;i+=r.Next(4,13)) {
                    int alt=r.Next(3,16);
                    P(g,C(0x377560),i-4,0,i+7,0,i+4,alt+3,i,alt);
                    P(g,C(0x78aa63),i-3,1,i-6,-alt,i+1,-3,i+7,-alt*.62f,i+5,2);
                    if(i%7==0) {
                        int t=r.Next(21,Math.Min(96,h+16));
                        L(g,C(0x26554e),2,i,0,i-2,t);
                        for(int j=4;j<t;j+=7) {
                            float xx=i+r.Next(-4,3);
                            P(g,C(0x44816a),xx,j,xx-7,j-2,xx-4,j+7,xx+6,j);
                        }
                    }
                    if(r.Next(8)==0) {
                        L(g,C(0x92ad75),1,i,0,i-3,-17);
                        Estrela(g,i-3,-18,4,r.Next(2)==0?Ouro:Marfim);
                    }
                } else {
                    Caixa(g,Mix(pedra,lima,.28f),0,2,w,10);
                    for(int i=14;i<w;i+=42) {
                        P(g,fundo,i-6,10,i,5,i+6,10,i,16);
                        Estrela(g,i,10,4,lima);
                    }
                }
                Caixa(g,lima,0,0,w,4);Caixa(g,A(Marfim,215),0,0,w,1.8f);
                if(p.tipo==Piso.Barca) {
                    L(g,lima,2,12,29,w-12,29);
                    Estrela(g,w/2,32,10,lima);
                }
            }
            return b;
        }
        static Color PedraLuz(Color c) {return Mix(c,C(0x090e1c),.52f);}
    }
}
