using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EcoDaLua {
    partial class Jogo {
        static readonly string[] ItensTitulo={"Iniciar jogo","Configurações","Controles","Modo Hardcore"};
        const int CentroMenu=321, PrimeiroY=354, PassoMenu=69, LarguraMenu=396;
        const int VoltarControles=4, SomTitulo=5;
        int focoTitulo;
        bool controlesAbertos;
        Bitmap logotipo;

        int ItemTitulo(){
            if(controlesAbertos)return Sobre(640,596,244,50)?VoltarControles:-1;
            for(int i=0;i<4;i++)
                if(Sobre(CentroMenu,PrimeiroY+i*PassoMenu,LarguraMenu,56))return i;
            if(Sobre(1135,669,206,48))return SomTitulo;
            return -1;
        }
        void EscolherTitulo(int item){
            switch(item){
                case 0:case 3:
                    hardcore=item==3;
                    Confirmar();
                    return;
                case 1:AbrirOpcoes();return;
                case 2:case VoltarControles:
                    controlesAbertos=item==2;
                    avisoVideo=0;focoTitulo=2;
                    Cursor=Cursors.Default;ReiniciarRelogio();Invalidate();return;
                case SomTitulo:AlternarSom();return;
            }
        }
        bool TeclaTitulo(Keys tecla){
            bool confirmar=tecla==Keys.Enter || tecla==Keys.Space;
            if(controlesAbertos){
                if(confirmar || tecla==Keys.Escape)EscolherTitulo(VoltarControles);
                return tecla!=Keys.F11 && tecla!=Keys.M;
            }
            if(tecla==Keys.Down || tecla==Keys.Up || tecla==Keys.W || tecla==Keys.S || tecla==Keys.Tab){
                int passo=tecla==Keys.Up || tecla==Keys.W || (tecla==Keys.Tab && (ModifierKeys&Keys.Shift)!=0)?-1:1;
                focoTitulo=(focoTitulo+passo+4)%4;Invalidate();return true;
            }
            if(confirmar){EscolherTitulo(focoTitulo);keys.Add(tecla);return true;}
            return false;
        }
        // Cabeçalho vetorial rasterizado uma vez por visita ao bosque.
        void Inscricao(Graphics g,string texto,int tam,float y,float largura,Color topo,Color baixo){
            using(GraphicsPath p=new GraphicsPath()){
                p.AddString(texto,TipoLetra(tam,2).FontFamily,(int)FontStyle.Bold,tam,PointF.Empty,StringFormat.GenericTypographic);
                RectangleF r=p.GetBounds();
                float escalaTexto=Math.Min(largura/r.Width,(tam==86?64f:78f)/r.Height),h=r.Height*escalaTexto;
                largura=r.Width*escalaTexto;
                using(Matrix m=new Matrix(escalaTexto,0,0,escalaTexto,CentroMenu-largura/2-r.X*escalaTexto,y-h/2-r.Y*escalaTexto))
                    p.Transform(m);
                using(Pen sombra=new Pen(A(Tinta,200),6){LineJoin=LineJoin.Round})g.DrawPath(sombra,p);
                GraphicsState st=g.Save();
                g.TranslateTransform(0,3);
                using(SolidBrush b=new SolidBrush(C(0x804328)))g.FillPath(b,p);
                g.Restore(st);
                using(LinearGradientBrush b=new LinearGradientBrush(new PointF(0,y-h/2-2),new PointF(0,y+h/2+2),topo,baixo))
                    g.FillPath(b,p);
                using(Pen p1=new Pen(A(Marfim,174),.9f){LineJoin=LineJoin.Round})g.DrawPath(p1,p);
            }
        }
        void CriarLogo(){
            logotipo=Lona(610,315);
            using(Graphics g=TelaDe(logotipo)){
                g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias;
                float cx=CentroMenu;
                Luz(g,cx,60,86,A(Ouro,30));
                Aro(g,A(Ouro,96),1,cx,59,31);
                Aro(g,A(Ouro,168),1,cx,59,26);
                Oval(g,Ouro,cx,59,18,18);Oval(g,C(0x101d30),cx+6,54,16,16);
                Estrela(g,cx+7,53,10,Marfim);
                for(int d=-1;d<=1;d+=2){
                    L(g,A(Ouro,144),1,cx+34*d,59,cx+171*d,59);
                    P(g,Ouro,cx+36*d,59,cx+48*d,56,cx+96*d,59,cx+48*d,62);
                    Estrela(g,cx+119*d,59,6,Ouro);Estrela(g,cx+171*d,59,3,Ouro);
                    L(g,A(Ouro,127),1,cx+154*d,284,cx+208*d,284);
                    Estrela(g,cx+154*d,284,5,Ouro);
                }
                Inscricao(g,"O ECO",86,135,271,C(0xffffff),C(0xffe0a1));
                Inscricao(g,"DA LUA",110,218,436,C(0xfff6cd),C(0xeba850));
                Texto(g,"OS SINOS DE VÉSPERA",cx,284,21,C(0xffe7ad),1,true,292);
            }
        }
        static void Lanterna(Graphics g,float x,float y,float tam){
            GraphicsState s=Em(g,x,y,tam,tam);
            L(g,Tinta,4,0,-320,0,-20);
            L(g,A(Ouro,175),1,0,-320,0,-20);
            for(int j=1;j<=5;j++) {
                Aro(g,Tinta,3,0,-15-j*22,4);
                Aro(g,A(Ouro,184),1,0,-15-j*22,3);
            }
            Luz(g,0,0,83,A(C(0xffbc55),102));
            Aro(g,Ouro,2,0,-23,5);
            P(g,Tinta,0,-23,18,-9,13,15,0,30,-13,15,-18,-9);
            P(g,C(0xe49140),0,-17,14,-7,10,12,0,22,-10,12,-14,-7);
            P(g,Marfim,0,-13,7,-6,5,11,0,18,-5,11,-7,-6);
            L(g,Ouro,2,-17,-9,17,-9);L(g,Ouro,2,-13,13,13,13);
            L(g,Ouro,1,0,26,0,44);Estrela(g,0,45,6,Ouro);
            Luz(g,0,0,40,A(Ouro,119));g.Restore(s);
        }
        void DecorarCapa(Graphics g){
            Grad(g,0,0,650,H,A(C(0x050c1c),197),A(C(0x050c1c),0),true);
            Grad(g,-folgaArte,599,W+2*folgaArte,121,A(C(0x050b19),0),C(0x050b19));
            // Constelação, anéis lunares e sinos de luz suspensos nos galhos.
            for(int j=0;j<3;j++){
                int r=129+7*j;
                using(Pen p=new Pen(A(Marfim,j==0?99:46),1))
                    g.DrawArc(p,900-r,175-r,r*2,r*2,134,179);
            }
            for(int j=0;j<=12;j++){
                float a=2.39f+j*.255f;
                float x0=900+136*Co(a),y0=175+136*S(a);
                Estrela(g,x0,y0,j%3==0?7:3,A(Marfim,215));
            }
            Lanterna(g,1194,209,1.12f);Lanterna(g,1111,124,.65f);
            Lanterna(g,71,146,.74f);
            Luz(g,878,488,158,A(Gelo,78));
            Random r1=new Random(59);
            for(int i=0;i<116;i++){
                float x0=r1.Next(659,1201),y0=568+(x0-878)*(x0-878)*.0016f;
                if(y0>622)continue;
                float u=r1.Next(-12,10);
                L(g,C(0x164451),1.7f,x0,y0+5,x0+u,y0-9);
                if(i%4==0){
                    Estrela(g,x0+u,y0-10,4,i%3==0?Ouro:Gelo);
                    Luz(g,x0+u,y0-10,12,A(Gelo,92));
                }
            }
            L(g,A(Ouro,92),1,52,625,1228,625);
            for(int d=-1;d<=1;d+=2){
                Estrela(g,640+588*d,625,5,Ouro);
                P(g,A(Ouro,184),640+12*d,625,640+23*d,622,640+78*d,625,640+23*d,628);
            }
            Estrela(g,640,625,10,Ouro);
        }
        static void IconeMenu(Graphics g,int id,float x,float y,Color cor){
            GraphicsState s=Em(g,x,y);
            if(id==0) {
                g.RotateTransform(-45);
                L(g,cor,3,-15,0,-6,0);
                L(g,cor,2,-7,-6,-7,6);
                P(g,cor,-4,-3,10,-3,16,0,10,3,-4,3);
                Oval(g,cor,-15,0,2.5f,2.5f);
            } else if(id==1) {
                for(int i=0;i<8;i++) {
                    g.RotateTransform(45);
                    L(g,cor,3,0,-10,0,-13);
                }
                Aro(g,cor,2.7f,0,0,9);Aro(g,cor,2,0,0,3.5f);
            } else if(id==2) {
                using(Pen p=new Pen(cor,2))g.DrawRectangle(p,-14,-9,28,18);
                for(int j=0;j<2;j++)for(int i=0;i<5;i++)Caixa(g,cor,i*5-11,j*4-5,2.3f,2);
                L(g,cor,1.8f,-6,5,6,5);
            } else {
                P(g,cor,-12,-1,-12,-6,-8,-10,-3,-10,0,-6,3,-10,8,-10,12,-6,12,-1,0,12);
            }
            g.Restore(s);
        }
        void Opcao(Graphics g,int id){
            int x0=CentroMenu-LarguraMenu/2,y0=PrimeiroY+id*PassoMenu;
            bool ativo=focoTitulo==id, dificil=id==3;
            Color destaque=dificil?C(0xff8591):Ouro;
            Color borda=ativo?Marfim:dificil?A(Rubi,172):C(0x60778c);
            Color tinta=ativo?C(0x11172b):dificil?C(0xff9da0):Marfim;
            Color fundo=ativo?destaque:dificil?C(0x2b1425):C(0x101f34);
            if(ativo)Faixa(g,x0-5,y0-33,LarguraMenu+10,66,A(Tinta,180),A(destaque,190));
            Faixa(g,x0,y0-28,LarguraMenu,56,fundo,borda);
            L(g,A(ativo?Tinta:destaque,91),1,x0+61,y0-14,x0+61,y0+14);
            IconeMenu(g,id,x0+31,y0,ativo?tinta:destaque);
            Texto(g,ItensTitulo[id],x0+76,y0,24,tinta,2,false,dificil?190:262,!ativo);
            if(dificil)Texto(g,"1 coração",x0+310,y0,16,tinta,1,true,92,!ativo);
            if(ativo) {
                float ponta=x0+369+S(arte*3)*3;
                L(g,tinta,2,ponta-6,y0-7,ponta+1,y0);L(g,tinta,2,ponta+1,y0,ponta-6,y0+7);
                Estrela(g,x0-22,y0,9+S(arte*3)*2,destaque);
            } else Estrela(g,x0+368,y0,5,A(destaque,175));
        }
        void Titulo(Graphics g){
            g.DrawImageUnscaled(capa,-folgaArte,0);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            if(controlesAbertos){PainelControles(g);return;}
            Ambiente(g);
            Heroi(g,883,572,2.40f,true);
            for(int j=0;j<42;j++){
                float xx=604+j*73%663+S(arte+j)*21,yy=603-(arte*13+j*41)%269;
                float r=1.45f+S(arte*2+j),a=146+95*Co(j+arte*3);
                if(j%5==0)Estrela(g,xx,yy,r*3,A(Marfim,a));
                else Oval(g,A(j%3==0?Gelo:Ouro,a),xx,yy,r,r);
            }
            float reflexo=Suave((arte%5-1)*1.2f);
            if(reflexo>0 && reflexo<1)
                Estrela(g,835-reflexo*105,503+reflexo*60+S(arte*3.5f)*3,13*S(reflexo*3.14159f),Marfim);
            g.DrawImageUnscaled(logotipo,0,0);
            Estrela(g,328,53,9+S(arte*2)*3,Marfim);
            for(int i=0;i<4;i++)Opcao(g,i);
            TeclaVisual(g,90,669,68,"↑  ↓");Texto(g,"Navegar",135,668,17,Prata,1,false);
            TeclaVisual(g,297,669,84,"Enter");Texto(g,"Selecionar",352,668,17,Prata,1,false);
            bool somAtivo=ItemTitulo()==SomTitulo;
            TeclaVisual(g,1071,669,42,"M");
            Texto(g,som.Mudo?"Ativar som":"Silenciar",1105,668,18,somAtivo?Ouro:Prata,1,false,147);
        }
        void TeclaVisual(Graphics g,float x,float y,float w,string nome){
            Faixa(g,x-w/2,y-17,w,34,C(0x17283d),A(Prata,126));
            Texto(g,nome,x,y,17,Marfim,1,true,w-12);
        }
        void LinhaControle(Graphics g,int x,int y,string tecla,string acao){
            TeclaVisual(g,x,y,174,tecla);
            Texto(g,acao,x+104,y,19,Marfim,0,false,279);
        }
        void PainelControles(Graphics g){
            Caixa(g,A(Noite,165),-margem,0,Vista,H);
            Faixa(g,106,49,1068,622,A(Noite,249),A(Ouro,175));
            Faixa(g,114,57,1052,606,A(C(0x14253a),107),A(Ouro,60));
            Texto(g,"Controles",640,111,43,Marfim,2);
            Filete(g,640,154,340);
            Texto(g,"JORNADA E COMBATE",382,190,18,Ouro,2);
            Texto(g,"MENUS E SISTEMA",898,190,18,Ouro,2);
            L(g,A(Prata,49),1,640,187,640,501);
            LinhaControle(g,240,230,"A / D   ou   ← / →","Andar");
            LinhaControle(g,240,294,"Espaço / W / ↑","Pular");
            LinhaControle(g,240,358,"Clique esquerdo","Atacar na direção da mira");
            LinhaControle(g,240,422,"Botão direito","Mirar e soltar para atirar");
            LinhaControle(g,240,486,"E","Interagir ou usar o portal");
            LinhaControle(g,762,230,"Esc","Pausar ou voltar");
            LinhaControle(g,762,281,"Enter","Confirmar");
            LinhaControle(g,762,332,"M","Alternar som");
            LinhaControle(g,762,383,"F11","Alternar tela cheia");
            LinhaControle(g,762,434,"F6","Ajustar os gráficos");
            LinhaControle(g,762,485,"F3","Exibir FPS");
            Texto(g,"Quando a mira ficar turquesa, solte o botão direito para um tiro mais forte.",640,534,18,Gelo);
            Faixa(g,518,571,244,50,ItemTitulo()==VoltarControles?C(0x354966):C(0x17283d),Ouro);
            Texto(g,"Voltar",620,595,20,Marfim,2);Texto(g,"Esc",714,596,15,Ouro,1);
        }
    }
}
