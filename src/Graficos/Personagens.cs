using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EcoDaLua
{
    partial class Jogo
    {
        static readonly Color Tinta=C(0x090e23),Capa=C(0xb82749),Metal=C(0xc1ddde);
        static void Espada(Graphics g,float x,float y,float ang,float escala,bool escura,bool dourada=false) {
            GraphicsState s=Em(g,x,y,escala,escala,ang);
            Color c=escura?Rubi:dourada?C(0xffe568):Gelo;
            L(g,Tinta,8,-13,0,49,0);
            L(g,C(0x864437),4,-12,0,6,0);
            Oval(g,Ouro,-12,0,3.7f,3.7f);
            P(g,Tinta,4,-6,47,-5,62,0,47,5,4,6);
            P(g,escura?C(0xb9436b):dourada?C(0xe78111):C(0x6fb8cd),5,-4,46,-3.5f,60,0,46,3,5,4);
            P(g,escura?C(0xffabb5):dourada?C(0xffed75):Color.White,6,-4,46,-3.5f,60,0,6,.5f);
            L(g,c,1.4f,12,1.5f,48,.4f);
            if(dourada) {
                L(g,C(0xfffbcc),1.4f,12,-3,45,-2.8f);
                Estrela(g,47,-2,6,Marfim);
                Estrela(g,18,-1,3,Marfim);
            }
            P(g,Ouro,4,-4,1,-13,6,-10,10,-2,10,2,6,10,1,13,4,4);
            Oval(g,Tinta,6,0,5,5);Estrela(g,6,0,5,c);
            g.Restore(s);
        }
        // A mesma faixa serve para o rastro da espada e o indicador do arco.
        // Não envie setores quase nulos ao GDI+ no primeiro quadro de um golpe.
        const int SegmentosLuz=40;
        readonly PointF[] faixaLuz=new PointF[2*(SegmentosLuz+1)];
        readonly SolidBrush tintaLuz=new SolidBrush(Color.Transparent);
        void FaixaCircular(Graphics g,float cx,float cy,float interno,float externo,
                           float inicio,float abertura,Color cor) {
            if(cor.A==0 || !(Math.Abs(abertura)>=1f && Math.Abs(abertura)<=360f))return;
            const float rad=(float)(Math.PI/180);
            for(int i=0;i<=SegmentosLuz;i++) {
                float a=(inicio+abertura*i/SegmentosLuz)*rad;
                float dx=Co(a),dy=S(a);
                faixaLuz[i]=new PointF(cx+dx*externo,cy+dy*externo);
                faixaLuz[faixaLuz.Length-1-i]=new PointF(cx+dx*interno,cy+dy*interno);
            }
            tintaLuz.Color=cor;
            g.FillPolygon(tintaLuz,faixaLuz);
        }
        void Heroi(Graphics g,float px,float py,float escala,bool pose) {
            int f=pose?-1:espada>0?olhar:lado;
            bool usando=!pose && (arcoPreso || arco>0);
            float mov=pose?0:Lim(Math.Abs(vx)/275,0,1);
            float passada=pose?0:noChao?S(passos)*mov:.72f;
            float corpo=pose?0:noChao?-Math.Abs(passada)*3:-2;
            float respiracao=S(arte*3.5f)*1.25f;
            GraphicsState st=Em(g,px,py,escala*f,escala);
            if(invencivel>0 && !pose && tela==Tela.Jogo && ((int)(invencivel*14))%2==0)
                Aro(g,A(Gelo,113),1.6f,0,-33,41);
            for(int i=-1;i<=1;i+=2) {
                float ponta=i*(8+passada*10),yy=-4-(pose || noChao?Math.Max(0,i*passada*6):i>0?10:3);
                L(g,Tinta,12,i*5,-22+corpo,ponta,yy);
                L(g,C(0x4b4150),6,i*6,-20+corpo,ponta,yy);
                L(g,Tinta,7,ponta-2,yy,ponta+6,yy);
                L(g,C(0xbd8861),2,ponta-2,yy-8,ponta+3,yy-8);
            }
            g.TranslateTransform(0,corpo+respiracao);
            float tail=5*S(arte*5)+mov*8;
            P(g,C(0x651b3a),-9,-47,-23,-42,-31-mov*16,-25+tail,-47-mov*16,-18+tail,-25,-13+tail,-24,-8+tail,4,-20,9,-42);
            P(g,Capa,-7,-46,-20,-41,-33-mov*16,-23+tail,-41-mov*16,-18+tail,-20,-18+tail,-7,-23);
            P(g,C(0xff624b),-8,-45,-21,-43,-41,-48+tail,-62,-41+tail,-48,-40+tail,-55,-36+tail,-32,-42+tail,-7,-36);
            L(g,C(0x765234),5,-17,-45,-23,-25);
            for(int i=0;i<3;i++) {
                L(g,Ouro,1.6f,-18,-38,-25-i*4,-58+i*3);
                P(g,Marfim,-21-i*4,-51+i*3,-27-i*4,-61+i*3,-30-i*4,-56+i*3);
            }
            P(g,Tinta,-14,-43,12,-44,18,-15,1,-12,-18,-14);
            P(g,C(0x227881),-11,-41,10,-42,14,-17,0,-14,-14,-17);
            P(g,C(0x49b6ae),1,-38,9,-41,13,-17,5,-19);
            L(g,C(0x512b35),5,-12,-25,12,-27);
            Caixa(g,Ouro,1,-29,6,6);
            Oval(g,Tinta,0,-55,17,16);
            Oval(g,C(0xf0b187),5,-53,11,11);
            P(g,C(0x21223c),-15,-46,-21,-57,-16,-66,-9,-73,5,-75,17,-67,21,-57,13,-60,8,-55,7,-61,-4,-54,-6,-45);
            P(g,C(0x454065),-18,-61,-10,-71,5,-73,15,-66,4,-68,-10,-61,-6,-66);
            P(g,C(0x81adbc),-15,-65,-7,-72,3,-72,-5,-70);
            L(g,Tinta,2.7f,10,-55,10,-52);Oval(g,Marfim,10,-55,1,1);
            P(g,Capa,-17,-50,4,-45,17,-48,15,-41,4,-37,-16,-43);
            L(g,C(0xff955a),2,-14,-48,4,-44);Estrela(g,-8,-42,4,Ouro);
            if(usando) {
                float pux=arcoPreso?puxada:0;
                GraphicsState s=Em(g,0,-35,1,1,(float)(Math.Atan2(S(angulo),f*Co(angulo))*180/Math.PI));
                L(g,Tinta,9,0,3,25,0);L(g,Metal,5,1,3,25,0);
                Curva(g,Tinta,6,17,-30,22,-19,29,-10,29,10,22,19,17,30);
                Curva(g,Ouro,3,17,-30,22,-19,29,-10,29,10,22,19,17,30);
                float mao=8-pux*19;
                L(g,Marfim,1,17,-30,mao,0);L(g,Marfim,1,17,30,mao,0);
                if(arcoPreso){Flecha(g,mao+45,0,0,pux>.78f);Oval(g,C(0xf9b387),mao,0,4,4);}
                Oval(g,C(0xf9b387),27,0,4,4);g.Restore(s);
            } else {
                float u=pose?0:Lim(1-espada/DuracaoGolpe,0,1);
                bool golpeando=!pose && espada>0;
                float progresso=Suave(u*1.38f);
                float ang=golpeando?(-115+175*progresso)*(segundo?-1:1):pose?30:-38+S(arte*4)*3;
                float maoX=golpeando?23:17, maoY=golpeando?-34:-30;
                if(golpeando) {
                    float abertura=(segundo?143f:-143f)*progresso;
                    float brilho=1-u;
                    Color rastro=EspadaDourada?C(0xffb324):Gelo;
                    FaixaCircular(g,maoX,maoY,71,75,ang,abertura,A(rastro,78*brilho));
                    FaixaCircular(g,maoX,maoY,75,78,ang,abertura,A(rastro,172*brilho));
                    FaixaCircular(g,maoX,maoY,78,82,ang,abertura,A(Marfim,245*brilho));
                }
                L(g,Tinta,10,-3,-35,maoX,maoY);L(g,Metal,6,0,-35,maoX,maoY);
                Espada(g,maoX,maoY,ang,1,false,!pose && EspadaDourada);
                Oval(g,Tinta,maoX-1,maoY,6,6);Oval(g,C(0xffbd83),maoX-1,maoY,4,4);
            }
            g.Restore(st);
        }
        static void Flecha(Graphics g,float x,float y,float graus,bool forte) {
            GraphicsState st=Em(g,x,y,1,1,graus);
            Color linha=forte?Gelo:Ouro;
            L(g,Tinta,4,-45,0,0,0);L(g,linha,2,-46,0,0,0);
            P(g,Marfim,4,0,-9,-5,-6,0,-9,5);
            P(g,linha,-36,0,-46,-5,-50,-5,-46,0,-50,5,-45,5);
            if(forte)Estrela(g,-1,0,8,Gelo);
            g.Restore(st);
        }
        static readonly Color Breu=C(0x070c16), Couro=C(0x37292a), Bronze=C(0xa77c49),
            Zinabre=C(0x46777b), AcoFrio=C(0x7895a2), LuarFrio=C(0xc7e6df);

        // O rosto fica sob a aba. A luz da lamparina alcança a face pela esquerda.
        static void RostoBarqueiro(Graphics g,bool retrato) {
            P(g,Breu,-20,-78,4,-87,12,-73,10,-62,15,-52,5,-53,-5,-41,-17,-50,-19,-65);
            P(g,C(0x465563),2,-79,9,-76,10,-66,15,-56,10,-60,11,-55,4,-59,-1,-67);
            P(g,AcoFrio,5,-76,8,-75,9,-66,13,-59,8,-64);
            P(g,C(0x704e46),-18,-78,5,-80,5,-66,-3,-55,-14,-56,-18,-63);
            P(g,C(0xae7960),-17,-71,-11,-70,-14,-65,-9,-63,-1,-69,-3,-61,-11,-57,-17,-60);
            P(g,C(0x3c2d31),-11,-63,1,-69,-4,-63,-8,-60);
            P(g,C(0xdca37d),-14,-70,-11,-64,-16,-64,-17,-61,-21,-63);
            L(g,LuarFrio,.85f,-20,-63,-16,-69);
            P(g,C(0x131621),-20,-78,6,-81,7,-72,1,-69,-7,-66,-11,-67,-13,-70,-16,-67,-19,-67);
            P(g,C(0x60717a),-13,-71,-5,-74,0,-73,-6,-72,-10,-70);
            P(g,C(0x84e9de),-12,-69,-5,-70,-8,-68,-11,-68);
            Oval(g,C(0xe4fff7),-10,-69,1,1);
            P(g,C(0x763638),-3,-74,-5,-68,-4,-66,-8,-60,-6,-66,-7,-68);
            L(g,C(0xe4ad94),.55f,-4,-66,-6,-63);
            P(g,C(0x8a5b48),2,-68,6,-71,8,-69,5,-62,2,-63);
            Aro(g,Bronze,1.1f,5,-61,2.1f);
            // Barba afilada em camadas, com mechas em contraluz.
            P(g,C(0x293542),-19,-61,-12,-59,-4,-61,3,-69,4,-57,0,-47,-1,-51,-9,-40,-9,-44,-16,-37,-20,-53);
            P(g,C(0x536574),-18,-60,-13,-57,-4,-59,2,-66,-1,-55,-5,-49,-4,-54,-13,-43,-15,-46,-16,-40,-20,-52);
            P(g,C(0x93a6ac),-20,-60,-14,-57,-7,-57,-14,-54,-17,-45,-20,-52);
            P(g,Breu,-19,-57,-14,-58,-8,-56,-15,-55);
            P(g,C(0xa7bab9),-16,-62,-11,-62,-5,-60,0,-62,-4,-57,-9,-57,-14,-60,-22,-57);
            P(g,LuarFrio,-19,-62,-13,-62,-9,-60,-16,-61,-22,-57);
            P(g,LuarFrio,-20,-56,-18,-53,-17,-46,-20,-51);
            if(retrato){
                L(g,AcoFrio,.6f,-9,-55,-14,-48);L(g,AcoFrio,.7f,-2,-58,-6,-51);
                L(g,LuarFrio,.7f,-16,-53,-14,-54);
                L(g,C(0xc68c75),.6f,-10,-66,-8,-66.5f);
                L(g,Bronze,.65f,4,-70,6,-69);
            }
            // Chapéu de couro encerado, fivela de bronze e aba assimétrica.
            P(g,Breu,-34,-72,-19,-82,-17,-95,-10,-99,6,-97,13,-90,15,-85,29,-78,18,-76,2,-78,-24,-71,-34,-71);
            P(g,C(0x1b2935),-18,-81,-15,-94,-9,-97,5,-95,11,-90,13,-83);
            P(g,C(0x324556),-18,-81,-15,-94,-9,-97,5,-95,-10,-93,-11,-89,-14,-84);
            P(g,Breu,-10,-92,5,-95,10,-90,5,-91,-4,-89);
            P(g,Couro,-18,-87,3,-89,12,-87,14,-83,4,-85,-19,-82);
            L(g,Bronze,.8f,-18,-87,1,-89);
            P(g,Bronze,-3,-89,2,-91,5,-87,0,-84);
            P(g,Breu,-1,-88,2,-89,3,-87,0,-86);
            P(g,C(0x2d4251),-34,-72,-19,-82,4,-85,16,-84,28,-78,8,-81);
            P(g,C(0x152330),-34,-72,-14,-81,4,-84,25,-79,6,-80);
            L(g,AcoFrio,.9f,-33,-72,-19,-81);
            L(g,Zinabre,.8f,-18,-81,3,-84);
            L(g,AcoFrio,.65f,15,-84,27,-79);
            L(g,C(0x694739),1.5f,-28,-72,8,-80);
        }

        void Barqueiro(Graphics g,bool retrato) {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            float t=retrato?0:arte,vento=S(t*2.2f);
            Oval(g,A(Breu,140),-1,-1,30,3);
            for(int i=-1;i<=1;i+=2) {
                int b=i*10;
                P(g,Breu,b-5,-24,b+6,-24,b+5,0,b-12,0,b-10,-4,b-6,-7);
                L(g,Couro,2,b-5,-10,b+4,-9);
            }
            GraphicsState corpo=Em(g,0,.7f*vento);
            P(g,Breu,-23,-9,-17,-34,-20,-55,0,-65,19,-58,25,-45,21,-37,30,-9,19,-12,21,-6,8,-12,3,-20,-7,-10,-8,-14);
            P(g,C(0x172e3c),-20,-11,-15,-46,-6,-52,-7,-29,-13,-15);
            P(g,C(0x223947),2,-51,14,-54,17,-35,26,-13,16,-17,18,-10,9,-17);
            P(g,Breu,11,-41,19,-19,13,-24,12,-14,8,-25);
            P(g,Couro,-3,-23,2,-51,10,-52,2,-21,-5,-12);
            L(g,Bronze,.9f,-5,-15,7,-47);
            L(g,C(0x503638),4,-15,-27,16,-32);
            Caixa(g,Bronze,-5,-32,7,5);Caixa(g,Breu,-4,-31,5,3);
            P(g,C(0x361821),-12,-53,1,-67,21,-66,17,-60,33,-58+vento*3,17,-55,-4,-45);
            P(g,C(0x823038),-14,-56,-2,-62,18,-65,12,-59,1,-52,-6,-51);
            P(g,C(0x521720),10,-61,28,-63,39,-57+vento*4,29,-58+vento*3,34,-54+vento*4,11,-57);
            // Ombreira com rebites e correia atravessada.
            P(g,C(0x293544),-18,-51,12,-59,20,-56,25,-42,19,-46,18,-41,2,-48,-12,-41);
            P(g,C(0x435361),4,-55,14,-59,21,-53,23,-47,13,-51);
            L(g,AcoFrio,1,6,-55,14,-58);
            L(g,Bronze,1,3,-51,19,-46);
            for(int j=0;j<3;j++)Oval(g,Bronze,7+j*5,-52+j*1.4f,.85f,.85f);
            L(g,Breu,10,-17,-49,-26,-36);L(g,Zinabre,2,-19,-51,-29,-39);
            L(g,Couro,5,-23,-42,-29,-40);
            P(g,C(0x84614b),-34,-43,-29,-44,-26,-40,-30,-37,-34,-39);
            // Lanterna de ferro presa por uma corrente.
            GraphicsState lampiao=Em(g,-31,-40,1,1,5*S(1.8f*t));
            L(g,Bronze,1,0,1,0,10);
            Aro(g,Bronze,1,0,8,2.6f);
            P(g,Breu,-10,16,0,9,10,16,7,31,0,35,-7,31);
            P(g,C(0x248588),-6,17,6,17,4,29,-4,29);
            Luz(g,0,23,31,A(Gelo,127+30*S(t*6)));
            P(g,C(0xcdfff0),-4,26,2*S(t*5),18,1,23,3,21,3,26,0,29);
            L(g,Bronze,1,-8,16,8,16);L(g,Bronze,1,-6,30,6,30);
            for(int i=-1;i<=1;i+=2)L(g,Breu,1.2f,i*5,17,i*3,30);
            g.Restore(lampiao);
            // Remo longo com ponta lascada e amarras gastas.
            L(g,Breu,5,19,-2,34,-87);L(g,C(0x82583e),2.6f,19,-2,34,-87);
            P(g,Breu,28,-56,26,-78,32,-98,36,-94,42,-97,39,-71,31,-54);
            P(g,C(0x573d36),30,-60,28,-77,32,-95,35,-91,40,-94,37,-72);
            P(g,C(0x97704a),29,-74,32,-94,35,-89,31,-67);
            L(g,AcoFrio,.8f,27,-77,32,-97);
            L(g,Zinabre,1.4f,29,-80,38,-77);
            for(int j=0;j<4;j++)L(g,Bronze,1,27,-58+j*2,32,-57+j*2);
            L(g,Breu,10,17,-38,25,-41);L(g,Couro,6,18,-39,24,-42);
            P(g,C(0x966549),23,-44,29,-46,31,-43,29,-39,23,-39);
            L(g,Bronze,1,25,-43,30,-43);
            RostoBarqueiro(g,retrato);
            g.Restore(corpo);
        }
        void Lyra(Graphics g) {
            float vento=S(arte*2);
            Color manto=C(0x253765),prata=C(0xcad6e8),sombra=C(0x7586aa);
            P(g,Breu,-38,0,-22,-53,-10,-65,12,-63,26,-43,24,-17,34,0);
            P(g,manto,-33,-2,-20,-51,0,-63,17,-48,28,-3,5,-7,-4,-2);
            P(g,C(0x111d40),-23,-8,-8,-43,-13,-6,0,-12,5,-46,13,-4,2,-9);
            P(g,C(0x5263a2),-32,-4,-19,-52,-7,-50,-16,-26);
            L(g,Bronze,1.3f,-29,-3,-14,-9);
            L(g,Ouro,1,5,-47,17,-5);
            // O cabelo se move sobre o manto, com o rosto em três quartos.
            P(g,sombra,-38+vento*3,-20,-24,-53,-22,-81,-13,-95,3,-99,17,-91,20,-71,26,-37,20,-45,21,-26,6,-54,-12,-36,-10,-22,-21,-31);
            P(g,prata,-33+vento*3,-26,-22,-61,-21,-81,-13,-94,3,-98,17,-89,19,-76,11,-53,0,-70,-17,-48,-17,-39,-22,-44);
            P(g,C(0x986959),-11,-83,3,-93,16,-84,16,-70,20,-66,16,-65,13,-58,5,-55,-7,-64);
            P(g,C(0xdba889),-5,-82,10,-89,15,-81,14,-72,18,-66,13,-65,10,-59,5,-58,-4,-67);
            P(g,C(0x553747),-5,-75,7,-73,10,-76,16,-76,13,-71,7,-71,-2,-70);
            L(g,Gelo,1.4f,0,-72,5,-72);
            L(g,Marfim,1,-4,-77,6,-75);
            L(g,C(0x754644),1,6,-62,12,-63);
            L(g,C(0x955f50),.8f,0,-68,4,-69);
            L(g,C(0x955f50),.8f,0,-66,3,-67);
            P(g,Marfim,-19,-79,-11,-93,3,-97,14,-91,3,-90,-9,-77,-14,-60,-19,-50,-16,-69);
            P(g,sombra,-15,-75,-9,-78,-10,-60,-16,-45,-18,-39,-17,-53);
            L(g,Ouro,1.3f,-14,-86,8,-81);L(g,Ouro,1.3f,8,-81,17,-86);
            Estrela(g,8,-82,5,Gelo);
            Aro(g,Ouro,1,-9,-63,2.6f);
            P(g,C(0x1b2955),-19,-54,-2,-61,8,-54,17,-57,19,-47,4,-38);
            L(g,Ouro,1,-17,-52,3,-39);L(g,Ouro,1,3,-39,17,-51);
            Estrela(g,4,-43,5,Ouro);
            L(g,Breu,5,28,-1,33,-76);L(g,Bronze,2.5f,28,-1,33,-76);
            L(g,manto,12,14,-47,24,-32);L(g,prata,3,24,-36,28,-43);
            L(g,C(0xbb886c),6,28,-39,33,-41);
            Aro(g,Ouro,2,34,-86,10);
            Luz(g,34,-86,24,A(Gelo,150+40*vento));Cristal(g,34,-86,.43f);
        }
        void Aldren(Graphics g) {
            float soluco=1.2f*S(arte*3)+.6f*S(arte*12);
            Color couro=C(0x834333),pele=C(0xc58260),barba=C(0xd8d6ca);
            // Joelho no chão e martelo de fundição apoiado pela cabeça.
            P(g,Breu,-40,-1,-37,-12,-25,-20,-27,-32,1,-34,22,-31,30,-21,29,-12,36,-2,14,-1,6,-13,-10,-2);
            P(g,Couro,2,-20,9,-31,21,-29,26,-24,25,-12,15,-14);
            L(g,Bronze,2,-32,-6,-14,-6);
            GraphicsState torso=Em(g,0,soluco);
            P(g,Breu,-34,-7,-32,-42,-23,-55,-4,-60,19,-50,25,-29,11,-12);
            P(g,couro,-20,-47,-8,-53,12,-43,12,-24,2,-10,-26,-12);
            L(g,Bronze,2,-26,-22,7,-19);
            P(g,C(0x522629),-25,-11,-18,-30,-5,-23,-14,-12);
            P(g,pele,-33,-39,-27,-48,-18,-48,-11,-41,-13,-31,-24,-24,-34,-30);
            L(g,Couro,4,-32,-31,-15,-37);L(g,Bronze,1,-32,-29,-15,-35);
            L(g,C(0xa26048),10,-26,-26,-5,-17);
            L(g,pele,10,15,-45,25,-35);
            P(g,C(0x73514b),-20,-58,-19,-73,-11,-82,5,-84,17,-77,20,-63,14,-46,-4,-48);
            P(g,pele,-16,-66,-14,-76,-7,-81,5,-82,16,-76,19,-62,12,-52,-3,-55);
            P(g,C(0xf2b183),-12,-73,-5,-80,5,-81,13,-76,1,-78);
            L(g,C(0x995944),.8f,1,-72,13,-70);
            P(g,C(0x858b98),-21,-72,-16,-66,-12,-66,-7,-54,3,-52,19,-56,22,-40,17,-42,12,-28,7,-33,1,-27,-6,-34,-12,-39,-18,-53,-23,-51);
            P(g,barba,-22,-73,-17,-67,-14,-70,-14,-55,-20,-49,-18,-62,-23,-59);
            P(g,barba,-12,-57,-2,-50,11,-50,18,-54,18,-43,14,-46,11,-34,7,-42,3,-34,0,-42,-5,-38);
            P(g,Marfim,-10,-56,-1,-51,3,-50,1,-42,-4,-48,-6,-45);
            P(g,C(0x7f4638),10,-64,19,-55,9,-54);
            L(g,Breu,1.5f,-5,-63,4,-61);L(g,Breu,1.4f,13,-61,17,-61);
            L(g,barba,2.6f,-7,-65,5,-68);L(g,barba,2,13,-66,18,-63);
            P(g,Marfim,10,-56,15,-54,21,-49,11,-51,7,-49,-3,-50,3,-55);
            L(g,Breu,1.2f,7,-48,13,-48);
            L(g,C(0x87cee4),1.5f,-1,-61,1,-52);
            float gota=(arte*15+4)%22;
            Oval(g,C(0xc6f4ff),1,-52+gota,1.35f,2.3f);
            g.Restore(torso);
            L(g,Breu,6,29,-10,33,-60);L(g,Bronze,3,29,-10,33,-60);
            P(g,Breu,9,-3,9,-17,14,-22,44,-21,51,-16,51,-3,44,0,15,0);
            P(g,C(0x596073),12,-17,43,-18,49,-14,15,-11);
            Caixa(g,C(0x333746),14,-10,31,7);
            L(g,Ouro,1,13,-18,44,-19);Caixa(g,Bronze,26,-19,7,17);
            L(g,pele,7,25,-36+soluco,34,-39+soluco);
            L(g,C(0x7b4034),1,29,-37+soluco,34,-38+soluco);
        }
        void Oswald(Graphics g) {
            float tremor=.8f*S(arte*24)+.5f*S(arte*13);
            Color pano=C(0x435456),musgo=C(0x728376);
            L(g,Breu,9,-9,-33,-16,-5);L(g,Breu,10,7,-29,12,-5);
            L(g,Couro,5,-20,-3,-9,-3);L(g,Couro,5,8,-3,19,-3);
            P(g,Breu,-26,-15,-19,-58,-4,-78,16,-57,24,-19,12,-28,10,-16,-4,-23,-11,-13,-15,-25);
            P(g,pano,-23,-21,-17,-56,-9,-62,2,-54,-15,-29,-14,-41);
            L(g,Couro,4,-14,-34,16,-41);
            Aro(g,Bronze,1,7,-38,3);
            GraphicsState capuz=Em(g,tremor,-S(arte*4));
            P(g,Breu,-25,-50,-18,-78,-5,-95,9,-99,23,-83,28,-59,12,-51,3,-44);
            P(g,pano,-24,-53,-16,-78,-4,-94,9,-96,21,-83,11,-87,-1,-76,-10,-57);
            P(g,musgo,-17,-77,-4,-94,8,-96,17,-88,4,-91);
            P(g,C(0x94745e),-5,-70,9,-81,20,-76,19,-68,23,-61,17,-62,14,-53,7,-52,-2,-59);
            P(g,C(0xc79b73),12,-72,16,-68,22,-62,12,-64);
            P(g,Breu,-6,-71,8,-81,23,-75,18,-67,11,-69,7,-66,-1,-66);
            Oval(g,Marfim,5,-70,2.4f,2.6f);Oval(g,Marfim,16,-71,1.7f,2);
            Oval(g,Breu,6,-70,1,1.8f);Oval(g,Breu,17,-71,.8f,1.5f);
            L(g,Breu,1.8f,7,-56,13,-57);
            P(g,C(0x464341),-4,-64,5,-56,15,-54,9,-46,5,-51,-1,-52);
            P(g,pano,-22,-57,-7,-63,3,-50,21,-55,9,-43,-13,-47);
            L(g,musgo,1.3f,-14,-55,5,-48);
            g.Restore(capuz);
            L(g,Breu,5,-32,-18,-23,-81);L(g,Bronze,2,-32,-18,-23,-81);
            Aro(g,Couro,3,-22,-86,6);
            P(g,Breu,-42,-25,-20,-22,-23,-8,-34,0,-42,-10);
            P(g,AcoFrio,-40,-22,-23,-20,-25,-9,-34,-2,-39,-11);
            P(g,C(0x554644),-39,-21,-32,-20,-34,-4,-39,-12);
            L(g,pano,9,-14,-52,-25,-42);L(g,C(0xb88f68),5,-29,-44,-23,-42);
            GraphicsState vela=Em(g,tremor*1.7f,tremor);
            L(g,pano,9,12,-44,31,-38);
            Caixa(g,C(0xe9cf9a),28,-57,6,18);
            L(g,Bronze,3,22,-40,38,-40);
            L(g,C(0xb88f68),5,26,-39,32,-37);
            Luz(g,31,-62,23,A(Ouro,130+38*S(arte*16)));
            P(g,Ouro,28,-58,31+tremor*2,-71,35,-61,32,-57);
            Oval(g,Marfim,31,-60,1.6f,3);
            g.Restore(vela);
        }
        void PlacaDoJardim(Graphics g) {
            Color marmore=C(0xb7a69a);
            P(g,Breu,-42,0,-39,-12,-33,-14,-33,-81,-15,-91,3,-87,14,-92,34,-81,34,-14,40,-12,43,0);
            P(g,C(0x655463),-31,-10,-31,-79,-13,-88,3,-84,13,-89,31,-80,31,-10);
            P(g,marmore,-31,-79,-13,-88,3,-84,13,-89,31,-80,27,-74,12,-81,-19,-72);
            Caixa(g,C(0x483c4d),-26,-71,52,55);
            Aro(g,Bronze,1,0,-56,11);
            for(int j=0;j<6;j++){
                GraphicsState flor=Em(g,0,-56,1,1,60*j);
                P(g,Ouro,0,-10,2,-4,0,0,-2,-4);
                g.Restore(flor);
            }
            for(int j=0;j<4;j++)L(g,Bronze,1,-17,-39+5*j,17-j%2*9,-39+5*j);
            P(g,Tinta,3,-86,-5,-73,0,-67,-11,-53,-3,-66,-8,-73);
            Caixa(g,C(0x897b78),-37,-13,74,5);
            for(int i=-1;i<=1;i+=2) {
                GraphicsState lado=Em(g,0,0,i,1);
                Curva(g,Couro,4,14,0,29,-24,21,-42,32,-63);
                Curva(g,Bronze,1,12,0,28,-24,20,-42,31,-63);
                for(int j=0;j<3;j++) {
                    int px=26+7*j,py=-12-9*j;
                    L(g,C(0x665542),1.6f,px-5,0,px,py);
                    Oval(g,C(0xa85c50),px,py,4,2);
                    P(g,C(0xd19261),px-4,py,px+4,py,px+2,py+6);
                }
                g.Restore(lado);
            }
        }
        void Elara(Graphics g) {
            float respiracao=1.6f*S(arte*2.8f);
            float vento=4*S(arte*3.1f);
            Color aco=C(0x879db4),rubro=C(0x992239);
            P(g,C(0x571d33),-15,-59,14,-55,50,-35+vento,42,-33,62,-12+vento,40,-18,44,-10,30,-17,26,-7,3,-19);
            P(g,rubro,4,-54,19,-54,53,-32+vento,34,-39,50,-22+vento,18,-35);
            P(g,Breu,-19,-33,12,-38,27,-13,36,-9,32,0,8,-3,-3,-20,-9,-4,-24,-2,-20,-12);
            P(g,aco,6,-28,14,-30,24,-13,19,-8,12,-10);
            P(g,Metal,-19,-26,-9,-23,-14,-9,-21,-6);
            GraphicsState corpo=Em(g,0,respiracao);
            P(g,C(0x43546d),-24,-50,-17,-65,11,-61,20,-50,7,-25,-12,-22);
            P(g,aco,-21,-48,-10,-53,12,-47,6,-31,-10,-26);
            P(g,Metal,-21,-48,-12,-53,-7,-32,-16,-37);
            L(g,Breu,4,-13,-26,8,-30);L(g,Ouro,1,-12,-28,8,-32);
            P(g,rubro,-24,-65,14,-68,21,-53,-3,-46,-22,-57);
            P(g,Capa,-20,-60,10,-62,16,-57,-7,-51);
            P(g,Metal,1,-53,14,-64,25,-57,29,-45,17,-46);
            P(g,aco,3,-53,18,-56,27,-46,16,-48);
            P(g,Breu,16,-60,14,-54,19,-53,15,-48,21,-54,16,-55);
            L(g,aco,9,18,-44,4,-37);L(g,Couro,7,4,-37,-10,-41);
            // Cabelo preso, rosto inclinado e corte na face.
            P(g,aco,-30,-80,-24,-94,-9,-100,9,-95,17,-83,26,-88,38,-77,42,-58+vento,32,-65,38,-52,20,-69,10,-70,15,-53,-3,-64);
            P(g,Marfim,14,-82,25,-86,35,-76,39,-65,28,-74,32,-66,19,-75);
            L(g,Capa,4,15,-87,19,-78);
            P(g,C(0xac6c5e),-26,-82,-4,-90,7,-76,-5,-62,-16,-57,-24,-63,-23,-68,-29,-69);
            P(g,C(0xffc99e),-25,-79,-6,-83,-5,-73,-11,-64,-16,-59,-23,-64,-22,-68,-28,-69);
            P(g,Breu,-23,-74,-12,-77,-16,-73,-21,-72);
            L(g,Gelo,1,-21,-73,-17,-74);
            L(g,C(0x9c4d51),1.2f,-10,-74,-16,-65);
            L(g,C(0x773d42),1,-21,-64,-17,-64);
            P(g,Marfim,-32,-80,-24,-94,-10,-99,4,-95,14,-85,9,-66,5,-73,-1,-58,-4,-70,-10,-63,-5,-86,-18,-79,-13,-88);
            P(g,Metal,0,-93,12,-84,9,-66,4,-75,-2,-63,1,-78,-6,-70);
            L(g,Color.White,1,-25,-91,-11,-96);
            Aro(g,Ouro,1,2,-68,2.2f);
            g.Restore(corpo);
            Espada(g,-33,-57,88,1,false);
            L(g,aco,9,-18,-48+respiracao,-28,-52);
            L(g,Couro,7,-28,-54,-34,-59);
            L(g,Metal,2,-30,-51,-24,-55);
            if(!gema) {
                Luz(g,-11,-42,22,A(Gelo,163));
                Cristal(g,-11,-43,.45f);
            }
        }
        void Viajante(Graphics g,float px,float py,float tamanho) {
            GraphicsState estado=Em(g,px,py,tamanho,tamanho);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            if(fase!=1) Oval(g,A(Breu,150),0,-1,34,4);
            switch(fase) {
                case 0: Lyra(g);break;
                case 1: Barqueiro(g,tamanho>1);break;
                case 2: Aldren(g);break;
                case 4: Oswald(g);break;
                case Jardim: PlacaDoJardim(g);break;
                case Passarela: Elara(g);break;
            }
            g.Restore(estado);
        }
        void CriaturaArte(Graphics g,Criatura m) {
            GraphicsState s=Em(g,m.x,m.y,m.lado,1);
            Color brilho=m.ferido>0?Marfim:m.acao==1?Ouro:Rubi;
            Color pele=m.ferido>0?C(0xfab59b):C(0x472e53);
            float osc=S(arte*6+m.a);
            if(m.tipo==Tipo.Asa) {
                float asa=S(arte*15+m.a)*22;
                for(int i=-1;i<=1;i+=2) {
                    GraphicsState a=Em(g,0,-22,i,1);
                    P(g,Tinta,0,0,18,-18+asa,48,-28+asa,41,-6+asa,32,-12+asa,25,5+asa*.55f,19,0,8,12);
                    P(g,pele,9,-2,19,-16+asa,44,-24+asa,23,-8+asa,17,1);
                    L(g,brilho,1.5f,19,-18+asa,46,-27+asa);
                    g.Restore(a);
                }
                P(g,Tinta,-15,-41,0,-28,15,-41,11,-12,0,0,-11,-11);
                L(g,brilho,3,-7,-21,-3,-19);L(g,brilho,3,7,-21,3,-19);
            } else if(m.tipo==Tipo.Fera) {
                float a=m.acao==1?7:osc*1.6f;
                for(int i=-1;i<=1;i+=2)L(g,Tinta,7,i*14,-18,i*13+osc*6,-4);
                g.TranslateTransform(0,a);
                P(g,Tinta,-18,-13,-40,-29,-54,-46,-24,-34,-13,-46,-8,-35,10,-31,20,-49,23,-37,38,-24,26,-13,8,-7,-12,-10);
                P(g,pele,-42,-39,-17,-23,-9,-35,15,-29,0,-23,-1,-16,-26,-29);
                L(g,brilho,3,17,-30,24,-27);P(g,Marfim,22,-16,30,-20,25,-11);
            } else if(m.tipo==Tipo.Monge) {
                g.TranslateTransform(0,-4+osc*4);
                P(g,Tinta,-29,0,-15,-35,-18,-48,-9,-65,6,-71,18,-50,15,-33,24,-4,3,-11,-5,-2,-12,-8);
                P(g,pele,-23,-9,-12,-36,-15,-52,6,-68,14,-52,-2,-49,-2,-24,6,-15);
                L(g,Ouro,2,-12,-40,2,-32);L(g,Ouro,2,2,-32,15,-39);
                L(g,brilho,3,5,-47,12,-47);
                L(g,C(0xa76c58),3,23,-57,16,-4);
                float r=m.acao==1?9+m.tempo*9:6;
                Oval(g,brilho,23,-52,r,r);Luz(g,23,-52,r*3,A(brilho,175));
            } else {
                for(int i=-1;i<=1;i+=2)L(g,Tinta,12,i*8,-22,i*13,-5);
                P(g,C(0x732343),-12,-59,-34,-18,-40,-4,9,-21);
                P(g,Tinta,-19,-56,21,-52,18,-11,-21,-12);
                P(g,pele,-17,-56,14,-51,-3,-18,-18,-21);
                P(g,Tinta,-16,-51,-16,-70,3,-82,18,-68,19,-50,3,-42);
                P(g,C(0x7c7396),-15,-65,2,-79,15,-68,-4,-68,-7,-52);
                L(g,brilho,3,2,-60,16,-62);
                Espada(g,14,-35,m.acao==2?2:m.acao==1?-92:-58,1.3f,true);
                if(m.acao==0) {
                    P(g,Tinta,8,-48,19,-55,35,-47,32,-22,22,-9,8,-18);
                    P(g,C(0x626281),11,-45,20,-52,32,-45,29,-23,21,-14,12,-22);
                    Estrela(g,21,-33,11,Ouro);
                }
            }
            if(m.acao==1) {
                float yy=-m.Altura-26;
                Estrela(g,0,yy,11,Marfim);Aro(g,Ouro,1,0,yy,13+osc*2);
            }
            g.Restore(s);
        }
        static readonly Color Violeta=Color.FromArgb(201,126,255);
        void Carcereiro(Graphics g) {
            Color bronze=chefeHit>0?Marfim:C(0xb97942),metal=C(0x553039),fogo=Furia?Rubi:Ouro;
            float X=chefeX,Y=chefeY,sub=S(arte*3)*3;
            if(acao==Acao.Preparar){
                float inicio=Math.Min(X,avisoX),larg=Math.Abs(avisoX-X);
                Grad(g,inicio,503,larg,81,A(Rubi,15),A(Rubi,165));
                L(g,Rubi,2,inicio,545,inicio+larg,545);
                for(int j=55;j<larg;j+=65){
                    float xx=X+direcaoChefe*j;
                    P(g,Ouro,xx,534,xx+14*direcaoChefe,545,xx,556);
                }
            }
            if(acao==Acao.Onda)Grad(g,0,520,W,64,A(Rubi,0),A(Rubi,199));
            if(acao==Acao.Magia)for(int i=-1;i<=1;i++){
                float a=AnguloMagia(i);
                L(g,A(i==0?Violeta:Rubi,183),i==0?3:1.5f,X,496,X+Co(a)*1280,496+S(a)*1280);
            }
            Oval(g,A(Tinta,183),X,Y,81,10);
            GraphicsState st=Em(g,X,Y,direcaoChefe,1);
            P(g,Tinta,-36,-112,40,-97,54,-3,-53,-3,-79,0);
            P(g,C(0x74313b),-39,-98,-8,-86,-29,-20,-67,-9);
            for(int i=-1;i<=1;i+=2) {
                GraphicsState lado=Em(g,0,0,i,1);
                P(g,metal,8,-60,39,-61,50,-14,60,-3,12,-3);
                P(g,bronze,11,-46,41,-53,42,-32,13,-26);
                L(g,Ouro,2,13,-45,39,-51);
                g.Restore(lado);
            }
            g.TranslateTransform(0,sub);
            P(g,metal,-56,-118,1,-147,48,-118,41,-44,-37,-44);
            for(int j=0;j<4;j++){
                float py=-114+j*15;
                P(g,bronze,-39,py,2,py+9,44,py,38,py+13,3,py+20,-36,py+12);
                L(g,Ouro,1,4,py+10,38,py+2);
            }
            for(int i=-1;i<=1;i+=2) {
                GraphicsState lado=Em(g,0,0,i,1);
                P(g,Tinta,24,-108,33,-136,59,-122,80,-85,47,-81);
                P(g,bronze,27,-109,36,-130,56,-119,73,-91,48,-90);
                P(g,metal,36,-117,53,-113,66,-96,50,-94);
                L(g,Ouro,3,34,-128,57,-117);
                g.Restore(lado);
            }
            // Elmo de sino com viseira de ferro e argola no topo.
            Aro(g,bronze,6,1,-166,11);
            P(g,Tinta,-36,-112,-26,-153,-11,-166,13,-166,29,-150,40,-110);
            P(g,bronze,-30,-116,-20,-151,-10,-159,12,-159,24,-149,33,-116);
            P(g,metal,-29,-116,-18,-148,-4,-156,-11,-118);
            Caixa(g,Tinta,-11,-144,38,20);
            L(g,fogo,4,-6,-136,21,-138);
            for(int j=0;j<3;j++)L(g,bronze,3,1+j*9,-144,2+j*9,-124);
            L(g,Ouro,4,-34,-115,37,-115);
            Oval(g,Tinta,2,-85,19,19);Aro(g,Ouro,2,2,-85,19);
            Estrela(g,2,-85,17,acao==Acao.Magia?Violeta:fogo);
            Oval(g,metal,55,-74,19,19);Aro(g,bronze,4,55,-74,16);
            g.Restore(st);
            float bx=BolaX,by=acao==Acao.Preparar?501:acao==Acao.Onda?462:545;
            float fx=X+direcaoChefe*55,fy=Y-74+sub;
            L(g,Tinta,9,fx,fy,bx,by);
            int elos=1+(int)(Dist(fx-bx,fy-by)/20);
            for(int j=0;j<elos;j++)Aro(g,bronze,2,fx+(bx-fx)*j/elos,fy+(by-fy)*j/elos,5);
            GraphicsState bola=Em(g,bx,by,1,1,tempo*(acao==Acao.Investida?320:38));
            for(int j=0;j<8;j++){g.RotateTransform(45);P(g,bronze,-9,-23,0,-43,9,-23);}
            Oval(g,Tinta,0,0,28,28);Aro(g,bronze,4,0,0,26);
            Estrela(g,0,0,20,fogo);Estrela(g,0,0,10,Marfim);g.Restore(bola);
        }
        void Sombra(Graphics g) {
            Color luz=Furia?Rubi:C(0xd293ff), metal=chefeHit>0?Marfim:C(0x65527e);
            float voo=Lim((584-chefeY)/180,0,1);
            float sub=S(arte*3)*6+voo*S(arte*8)*5;
            bool atordoado=acao==Acao.Atordoado;
            if(atordoado)sub=0;
            if(acao==Acao.Invocar || acao==Acao.Raios) {
                bool raio=acao==Acao.Raios;
                float t=raio?1:1-relogio/Invocacao;
                for(int i=-1;i<=1;i++) {
                    float cx=avisoX+i*IntervaloColunas;
                    if(cx<0 || cx>W)continue;
                    Grad(g,cx-RaioColuna,120,2*RaioColuna,464,A(Rubi,52+65*t),A(Rubi,90+95*t));
                    L(g,Rubi,3,cx-RaioColuna,582,cx+RaioColuna,582);
                    Aro(g,Rubi,2,cx,140,15+(1-t)*31);
                    Estrela(g,cx,140,raio?40:18,Marfim);
                    if(raio) {
                        for(int camada=0;camada<2;camada++) {
                            float ant=cx;
                            for(int k=1;k<=12;k++) {
                                float prox=cx+S(k*57+i*11+arte*48)*19;
                                L(g,camada==0?Rubi:Marfim,camada==0?17:6,ant,103+k*37,prox,140+k*37);
                                ant=prox;
                            }
                        }
                    } else {
                        L(g,A(Rubi,186),2,cx,160,cx,584);
                        Estrela(g,cx,160+t*424,12,Marfim);
                    }
                }
            }
            if(acao==Acao.Mirar || acao==Acao.Mergulho) {
                float r=RaioQueda,resta=acao==Acao.Mirar?relogio/Mira:0;
                Grad(g,avisoX-r,484,r*2,100,A(Rubi,48),A(Rubi,210));
                L(g,Rubi,4,avisoX-r,582,avisoX+r,582);
                for(int i=-1;i<=1;i+=2){
                    float borda=avisoX+i*r;
                    L(g,Rubi,2,borda,484,borda,583);
                    L(g,Marfim,3,borda,582,avisoX+i*r*resta,582);
                }
                for(int k=0;k<3;k++) {
                    float py=386+k*43+25*S(arte*8);
                    P(g,Rubi,avisoX-25,py,avisoX,py+13,avisoX+25,py,avisoX,py+27);
                }
            }
            if(acao==Acao.Preparar) {
                float a=Math.Min(chefeX,avisoX),w=Math.Abs(chefeX-avisoX);
                Grad(g,a,493,w,91,A(Rubi,0),A(Rubi,133));
                for(int i=18;i<w;i+=51) {
                    float u=chefeX+i*direcaoChefe;
                    P(g,Rubi,u,565,u+14*direcaoChefe,571,u,577);
                }
            }
            if(acao==Acao.Magia)for(int i=-raiosLeque;i<=raiosLeque;i++) {
                float a=AnguloMagia(i),py=chefeY-88;
                float alcance=S(a)>.01f?Math.Min(1100,(584-py)/S(a)):1100;
                Color cor=i==0?Violeta:Rubi;
                L(g,A(cor,i==0?235:168),i==0?3:1.5f,chefeX,py,chefeX+Co(a)*alcance,py+S(a)*alcance);
                float dist=118+39*(1-relogio);
                Estrela(g,chefeX+Co(a)*dist,py+S(a)*dist,i==0?16:9,cor);
            }
            if(acao==Acao.Onda)Grad(g,0,525,W,59,A(Rubi,0),A(Rubi,180));
            if(atordoado) {
                for(int i=0;i<3;i++) {
                    float a=arte*5+2.094f*i;
                    Estrela(g,chefeX+54*Co(a),chefeY-156+9*S(a),11,Gelo);
                }
            }
            GraphicsState st=Em(g,chefeX,chefeY+sub,direcaoChefe,atordoado?.72f:1);
            Halo(g,0,-83,177,A(luz,112));
            Aro(g,A(luz,143),2,0,-126,73);
            for(int i=-1;i<=1;i+=2) {
                GraphicsState s=Em(g,0,0,i,1);
                float batida=acao==Acao.Mergulho?-31:atordoado?37:voo*23*S(arte*8);
                GraphicsState asa=Em(g,10,-84,1+.35f*voo,1,batida);
                g.TranslateTransform(-10,84);
                P(g,Tinta,10,-84,62,-110,123,-158+sub,101,-87,151,-111+sub,107,-51,71,-25,87,-69,24,-23);
                P(g,C(0x632452),31,-77,75,-100,111,-142+sub,90,-78,114,-87,51,-40);
                L(g,A(luz,182),2,62,-110,123,-158+sub);
                L(g,A(luz,145),2,101,-87,151,-111+sub);
                P(g,A(luz,105),111,-142+sub,79,-86,51,-40);
                g.Restore(asa);
                P(g,Tinta,0,-105,46,-102,73,-49,92,-3,57,-21,44,-3,25,-19,18,-3,0,-14);
                P(g,metal,38,-97,79,-119,63,-86,24,-67);
                P(g,C(0x302745),36,-95,74,-114,45,-88);
                P(g,Ouro,13,-129,28,-152,41,-191,43,-153,23,-113);
                g.Restore(s);
            }
            P(g,C(0x473652),-41,-96,4,-114,49,-88,22,-43,1,-22,-29,-52);
            P(g,metal,-27,-117,-25,-139,-11,-154,5,-142,21,-153,35,-123,19,-98,1,-91);
            P(g,Tinta,-13,-123,8,-116,32,-126,17,-102,3,-101);
            L(g,luz,4,6,-114,22,-119);
            for(int j=0;j<3;j++) {
                L(g,metal,4,-29+j*4,-79+j*12,1,-65+j*12);
                L(g,metal,4,1,-65+j*12,32-j*4,-79+j*12);
            }
            Estrela(g,1,-76,21,luz);Estrela(g,1,-76,11,Marfim);
            Espada(g,45,-67,acao==Acao.Investida?12:acao==Acao.Preparar?-93:acao==Acao.Onda?67:acao==Acao.Mergulho?83:-35,1.85f,true);
            Oval(g,Tinta,42,-66,15,15);Oval(g,metal,42,-67,10,9);
            if(acao==Acao.Magia) {
                Halo(g,0,-88,91,A(Violeta,205));
                Aro(g,Violeta,3,0,-88,15+42*relogio);
                Estrela(g,0,-88,21,Marfim);
            }
            g.Restore(st);
        }
    }
}
