using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
namespace EcoDaLua
{
    partial class Jogo
    {
        void Desenhar(Graphics g) {
            g.SmoothingMode=SmoothingMode.None;
            if(configAberta){MenuOpcoes(g);return;}
            if(tela==Tela.Inicio){Titulo(g);return;}
            PaisagemVisivel(g);
            float vistaX=Camera,esquerda=vistaX-margem,direita=vistaX+W+margem;
            Ambiente(g);
            if(fase==2) for(int j=0;j<7;j++) {
                float a=(j%2==0?1:-1)*arte*11;
                Roda(g,215+j*730-vistaX*.65f,445+S(j*5)*77,114,a);
            }
            if(fase==Eclipse)Roda(g,640,194,167,arte*6);
            if(fase==1) Correnteza(g,vistaX);
            if(fase==4) NevoaPreta(g,vistaX);
            int particulas=fase==4?12:48;
            for(int i=0;i<particulas;i++){
                float xx=(i*379-vistaX*.36f+Vista*2)%Vista-margem+S(arte+i)*23,yy=287+(i*199)%405+Co(arte+i)*26;
                float r=1.8f+S(2*arte+i);
                Oval(g,A(fase==0?Ouro:Marfim,135+98*Co(i+arte*2)),xx,yy,r,r);
            }
            if(fase==5)for(int j=0;j<45;j++){
                float xx=(j*431+arte*49+Vista*5-vistaX*.32f)%Vista-margem,yy=710-(j*73+arte*(41+j%5*12))%625;
                L(g,A(Ouro,146),1.7f,xx,yy,xx+4,yy-6);
            }
            if(fase==6)for(int j=0;j<3;j++){
                float t=(arte*.26f+j*.34f)%1;
                float xx=W+110-t*1650,yy=55+j*43+t*219;
                L(g,A(Violeta,105),2,xx,yy,xx+120,yy-16);
                Estrela(g,xx,yy,6,Marfim);
            }
            float deslocX=-vistaX+treme*S(tempo*159),deslocY=treme*Co(tempo*126);
            GraphicsState world=Em(g,deslocX,deslocY);
            if(!Arena) {
                if(EncontroX>esquerda-100 && EncontroX<direita+100)Viajante(g,EncontroX,EncontroY,1);
                if(direita>portal-220)Portao(g);
            }
            for(int j=0;j<ilhas.Count;j++) {
                Ilha t=ilhas[j];if(t.x+t.w<esquerda-30 || t.x>direita+30)continue;
                if(t.Sumiu){
                    for(int i=0;i<t.w;i+=21)Caixa(g,A(Marfim,75),t.x+i,t.y,10,2);
                    continue;
                }
                float vib=t.quebra>0?S(tempo*73)*2:0;
                Bitmap b=Imagem(pisos[j]);
                if(t.tipo==Piso.Barca) {
                    L(g,A(Gelo,75),2,t.ox+t.w*.5f-t.dx,t.oy+30-t.dy,t.ox+t.w*.5f+t.dx,t.oy+30+t.dy);
                    for(int i=-1;i<=1;i+=2) Aro(g,Gelo,1,t.ox+t.w*.5f+t.dx*i,t.oy+30+t.dy*i,4);
                }
                g.ResetTransform();
                g.DrawImageUnscaled(b,Pixel(margem+t.x-20+vib+deslocX),Pixel(t.y-36+deslocY));
                OrigemCena(g);
                g.TranslateTransform(deslocX,deslocY);
                if(t.quebra>0){
                    for(int i=12;i<t.w-20;i+=30)
                        Curva(g,Tinta,2,t.x+i,t.y+2,t.x+i+8,t.y+8,t.x+i+3,t.y+11,t.x+i+12,t.y+19);
                    Caixa(g,Ouro,t.x,t.y-5,t.w*Lim(1-t.quebra/.78f,0,1),3);
                }
            }
            if(escala>=.75f)g.SmoothingMode=SmoothingMode.AntiAlias;
            for(int i=0;i<grelhas.Count;i++){
                PointF p=grelhas[i];if(p.X<esquerda-90 || p.X>direita+90)continue;
                float h=Jato(i);bool alerta=CicloFogo(i)>1.4f;
                Caixa(g,Tinta,p.X-43,p.Y-4,86,11);
                for(int j=-3;j<=3;j++){
                    float cx=p.X+11*j;
                    Caixa(g,alerta?Ouro:C(0xac5648),cx-3,p.Y-2,6,7);
                    if(h>0) {
                        float t=h*(1-.052f*Math.Abs(j))*(.94f+.06f*S(arte*27+j));
                        P(g,Rubi,cx-12,p.Y,cx+S(j+tempo*13)*9,p.Y-t,cx+11,p.Y);
                        P(g,Ouro,cx-7,p.Y,cx,p.Y-t*.71f,cx+7,p.Y);
                    } else if(alerta)Estrela(g,cx,p.Y-12-(tempo*60+13*j+72)%45,4,Ouro);
                }
                if(alerta)Halo(g,p.X,p.Y-17,83,A(Ouro,138));
            }
            foreach(Trecho t in espinhos) {
                if(t.x+t.w<esquerda-20 || t.x>direita+20)continue;
                for(int j=0;j<t.w-4;j+=16) {
                    float a=t.x+j;
                    P(g,Tinta,a,t.y,a+8,t.y-37,a+17,t.y);
                    P(g,Rubi,a+2,t.y,a+8,t.y-33,a+13,t.y);
                    L(g,Marfim,1.5f,a+8,t.y-31,a+5,t.y-14);
                }
            }
            foreach(Pendulo m in macas) {
                if(Math.Abs(m.x-vistaX-W/2)>990+margem)continue;
                L(g,Tinta,8,m.x,m.y,m.px,m.py);Aro(g,Ouro,4,m.x,m.y,14);Oval(g,Tinta,m.x,m.y,10,10);
                for(int j=0;j<22;j++)Aro(g,C(0xa78286),1.8f,m.x+(m.px-m.x)*j/22,m.y+(m.py-m.y)*j/22,4);
                for(int i=0;i<8;i++) {
                    GraphicsState sp=Em(g,m.px,m.py,1,1,i*45+arte*90);
                    P(g,Rubi,-9,-19,0,-40,9,-19);g.Restore(sp);
                }
                Oval(g,Tinta,m.px,m.py,25,25);Aro(g,C(0xe49789),3,m.px,m.py,22);Estrela(g,m.px,m.py,13,Rubi);
            }
            if(!Arena){
                for(int j=0;j<fogos.Count;j++) {
                    PointF f=fogos[j];if(f.X<esquerda-83 || f.X>direita+83)continue;
                    Chama(g,f.X,f.Y,j<=posto);
                }
                foreach(Alvo sino in sinos) if(sino.x>esquerda-44 && sino.x<direita+44)Sininho(g,sino.x,sino.y,sino.tocou,1);
                if(fase!=Passarela && !PortalLivre && gemaX>esquerda-82 && gemaX<direita+82) Cristal(g,gemaX,gemaY+S(arte*3)*6,1);
            }
            foreach(Criatura m in monstros)if(m.vida>0 && m.x>esquerda-100 && m.x<direita+100)CriaturaArte(g,m);
            if(Mini && vidaChefe>0)Carcereiro(g);
            if(fase==Eclipse && tela!=Tela.Final) Sombra(g);
            if(queda<=0 && y<H+55) {
                if(noChao) Oval(g,A(Tinta,165),x,y,24,5);
                Heroi(g,x,y,1,false);
            }
            foreach(Tiro t in tiros) {
                if(t.x<esquerda-85 || t.x>direita+85)continue;
                if(t.tipo==0)Flecha(g,t.x,t.y,(float)(Math.Atan2(t.vy,t.vx)*180/Math.PI),t.forte);
                else if(t.tipo==3 || t.tipo==4) {
                    Color cor=t.tipo==3?Violeta:Gelo;
                    Halo(g,t.x,t.y,61,A(cor,198));
                    L(g,A(cor,136),12,t.x,t.y,t.x-t.vx*.084f,t.y-t.vy*.084f);
                    Aro(g,cor,2,t.x,t.y,20+S(arte*18)*2);
                    Oval(g,cor,t.x,t.y,13,13);Estrela(g,t.x,t.y,17,Marfim);
                }
                else {
                    Halo(g,t.x,t.y,44,A(Rubi,126));
                    if(t.tipo==2) {
                        for(int j=0;j<4;j++) {
                            float xx=t.x-j*Dir(t.vx)*10;
                            P(g,Rubi,xx-12,584,xx+8,523+j*9,xx+14,584);
                        }
                    } else {
                        L(g,A(Rubi,112),12,t.x,t.y,t.x-t.vx*.085f,t.y-t.vy*.085f);
                        Oval(g,Rubi,t.x,t.y,13,13);Estrela(g,t.x,t.y,12,Marfim);
                    }
                }
            }
            g.SmoothingMode=SmoothingMode.None;
            foreach(Poeira fp in faíscas) {
                if(fp.x<esquerda-25 || fp.x>direita+25 || fp.y< -25 || fp.y>H+25)continue;
                float z=fp.vida/fp.dur;
                L(g,A(fp.cor,z*247),fp.tam,fp.x,fp.y,fp.x-fp.u*.035f,fp.y-fp.v*.035f);
            }
            g.Restore(world);
            if(tela==Tela.Dialogo){JanelaDialogo(g);return;}
            if(tela==Tela.Final){Fim(g);return;}
            if(dano>0) {
                Grad(g,-margem,0,145,H,A(Rubi,dano*275),A(Rubi,0),true);
                Grad(g,W+margem-145,0,145,H,A(Rubi,0),A(Rubi,dano*275),true);
            }
            if(ilumina>0)Caixa(g,A(Gelo,ilumina*210),-margem,0,Vista,H);
            Hud(g);
            if(tela==Tela.Pausa || tela==Tela.Derrota) Painel(g);
            if(tela==Tela.Jogo){
                if(arcoPreso) {
                float xx=x-vistaX, yy=y-35;
                    for(int j=58;j<Math.Min(950,Dist(miraX-xx,miraY-yy));j+=21)
                        Oval(g,A(puxada>.78f?Gelo:Marfim,183),xx+j*Co(angulo),yy+j*S(angulo),2.1f,2.1f);
                    Aro(g,Tinta,3,miraX,miraY,19);Aro(g,Marfim,1,miraX,miraY,19);
                    if(puxada>=1) Aro(g,Gelo,4,miraX,miraY,23);
                    else FaixaCircular(g,miraX,miraY,21,25,-90,360*puxada,puxada>=.78f?Gelo:Ouro);
                }
                float preto=Math.Max(queda>0?.8f:0,Math.Max(transicao>0?1-transicao/.64f:0,respira/.54f));
                if(preto>0)Caixa(g,A(Tinta,preto*255),-margem,0,Vista,H);
            }
        }
        void Correnteza(Graphics g,float vistaX) {
            float deslocamento=vistaX*.51f;
            using(Pen agua=new Pen(A(C(0xcaffff),113),1.5f))
            using(Pen chuva=new Pen(A(Gelo,53),1)) {
                for(float cx=82-deslocamento;cx<W+margem+100;cx+=PassoArcos) {
                    if(cx< -margem-100)continue;
                    for(int j=0;j<17;j++) {
                        float px=cx-46+j*37%92;
                        float py=AlturaBica+(j*117+arte*(315+j%4*40))%(NivelCanal-AlturaBica);
                        g.DrawLine(agua,px,py,px,Math.Min(py+12+j%5*7,NivelCanal));
                        float t=(arte*1.7f+j*.417f)%1;
                        float gotaX=px+(px-cx)*t;
                        float gotaY=NivelCanal-4*t*(1-t)*(13+j%5*6);
                        g.DrawLine(agua,gotaX,gotaY,gotaX+2,gotaY-2);
                    }
                }
                for(int j=0;j<100;j++) {
                    float px=(j*397+Vista*10-arte*132%Vista)%Vista-margem;
                    float py=(j*136+arte*616)%NivelCanal;
                    g.DrawLine(chuva,px,py,px-3,py+15);
                    float onda=(j*313+arte*(45+j%4*12)+Vista*4-deslocamento)%(Vista+80)-margem-40;
                    float altura=NivelCanal+8+j*79%203+S(arte*3+j)*2;
                    g.DrawLine(j%3==0?agua:chuva,onda,altura,onda+12+10*Co(j+arte*2),altura);
                }
            }
        }
        void NevoaPreta(Graphics g,float vistaX) {
            Bitmap faixa=Imagem(nevoaCripta);
            GraphicsState estado=g.Save();
            g.ResetTransform();
            int inicio=Pixel(vistaX*.65f+arte*19-margem+nevoaCripta.Width)%faixa.Width;
            for(int px=-inicio;px<quadro.Width;px+=faixa.Width)
                g.DrawImageUnscaled(faixa,px,quadro.Height-faixa.Height);
            g.Restore(estado);
        }
        void Ambiente(Graphics g) {
            if(fase!=1) {
                for(int j=0;j<12;j++){
                    float xx=1370-(arte*32+j*37)%1500,yy=188+S(j*32)*41+S(arte*.9f)*17;
                    float asa=S(arte*6+j)*6;
                    Curva(g,A(Tinta,185),1.7f,xx-8,yy+asa,xx,yy+1,xx+8,yy+asa);
                }
            }
            for(int j=0;j<16;j++)Estrela(g,(j*367)%W,24+(j*197)%250,2+S(arte*2+j)*1.9f,A(Marfim,175));
        }
        static void Roda(Graphics g,float px,float py,float raio,float angulo){
            if(px<-200 || px>1480)return;
            GraphicsState st=Em(g,px,py,raio/100,raio/100,angulo);
            Color bronze=C(0x411f39);
            for(int i=0;i<24;i++) {
                g.RotateTransform(15);
                Caixa(g,bronze,-6,92,12,16);if(i%3==0)L(g,bronze,7,0,12,0,88);
            }
            Aro(g,bronze,15,0,0,92);Aro(g,A(Ouro,132),1,0,0,87);
            Aro(g,bronze,7,0,0,22);g.Restore(st);
        }
        void PortaoDoEclipse(Graphics g) {
            GraphicsState origem=Em(g,portal,chaoPorta);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Color pedra=C(0x393454),relevo=C(0x72628c),bronze=C(0xb87a4c);
            Color energia=PortalLivre?Gelo:Rubi;
            float abertura=0;
            if(transicao>0)abertura=Suave((DuracaoPortao-transicao)/.86f);

            // O arco conserva o contorno ao abrir as duas folhas.
            P(g,Breu,-160,0,-160,-172,-108,-229,0,-323,108,-229,160,-172,160,0);
            Grad(g,-96,-192,192,192,C(0x160e2e),C(0x823355));
            Halo(g,0,-91,105,A(Violeta,198));
            if(abertura>0) {
                Halo(g,0,-60,91,A(Gelo,176));
                for(int j=0;j<20;j++) {
                    float px=80*S(j*4.5f);
                    float py=-(j*43+arte*73)%175;
                    Estrela(g,px,py,3+S(j+arte*4),Marfim);
                }
            }
            for(int lado=-1;lado<=1;lado+=2) {
                GraphicsState metade=Em(g,0,0,lado,1);
                GraphicsState folha=Em(g,96*abertura,0,1-.96f*abertura,1);
                Caixa(g,C(0x17152b),0,-191,99,191);
                P(g,pedra,7,-184,85,-184,85,-26,45,-7,7,-26);
                P(g,C(0x221c39),12,-153,44,-179,80,-153,80,-32,44,-14,12,-32);
                L(g,bronze,2,7,-184,7,-8);
                L(g,bronze,2,45,-168,45,-31);
                P(g,bronze,17,-96,45,-138,73,-96,45,-54);
                P(g,Breu,20,-96,45,-133,70,-96,45,-59);
                Aro(g,Ouro,2,45,-96,13);
                Estrela(g,45,-96,12,energia);
                g.Restore(folha);

                // Contrafortes, pináculos e nervuras da arquivolta.
                P(g,pedra,0,-305,108,-229,143,-167,92,-173,0,-219);
                P(g,relevo,0,-307,118,-224,144,-171,109,-218,0,-291);
                L(g,Ouro,2,0,-306,111,-225);
                P(g,Breu,0,-239,91,-203,98,-180,0,-181);
                L(g,bronze,3,0,-239,96,-196);
                Caixa(g,Breu,93,-210,71,210);
                Caixa(g,pedra,101,-210,52,210);
                Caixa(g,relevo,104,-200,7,188);
                Caixa(g,C(0x24213c),123,-205,19,202);
                P(g,Breu,94,-207,124,-309,164,-207);
                P(g,relevo,100,-209,124,-291,124,-209);
                P(g,pedra,124,-291,155,-209,124,-209);
                L(g,Ouro,2,124,-309,124,-281);
                Estrela(g,124,-306,8,Ouro);
                P(g,Breu,147,-7,147,-166,166,-234,179,-164,179,-7);
                P(g,pedra,150,-7,166,-211,172,-7);
                L(g,bronze,2,166,-221,166,-149);
                for(int j=0;j<4;j++) {
                    float py=-17-j*62;
                    Caixa(g,Breu,92,py,70,15);
                    Caixa(g,relevo,94,py,66,5);
                    L(g,bronze,1,96,py+6,158,py+6);
                }
                Caixa(g,Breu,83,-18,101,18);
                Caixa(g,bronze,85,-18,97,3);
                L(g,energia,2,95,-180,95,-20);
                g.Restore(metade);
            }
            if(abertura<1)L(g,A(energia,210*(1-abertura)),3,0,-184,0,0);
            Halo(g,0,-264,106,A(Rubi,133));
            for(int j=0;j<16;j++) {
                GraphicsState raio=Em(g,0,-264,1,1,j*22.5f+arte*4);
                P(g,bronze,-7,-44,0,j%4==0?-79:-62,7,-44);
                L(g,Ouro,1,0,-46,0,-57);
                g.Restore(raio);
            }
            Oval(g,Breu,0,-264,52,52);
            Aro(g,Ouro,2,0,-264,51);
            Aro(g,bronze,1,0,-264,44);
            Oval(g,C(0xf17045),0,-264,36,36);
            Oval(g,C(0x130e26),-4,-268,34,34);
            Estrela(g,19,-235,11+S(arte*3)*3,Marfim);
            for(int j=0;j<3;j++) {
                float px=(j-1)*43,py=j==1?-202:-187;
                P(g,Breu,px-17,py,px,py-25,px+17,py,px,py+25);
                if(j<cristais) {
                    Halo(g,px,py,32,A(Gelo,147));
                    Cristal(g,px,py,.61f);
                } else {
                    P(g,relevo,px-10,py,px,py-16,px+10,py,px,py+16);
                    P(g,Tinta,px-7,py,px,py-12,px+7,py,px,py+12);
                }
            }
            g.Restore(origem);
        }
        void Portao(Graphics g) {
            if(fase==Passarela) {
                PortaoDoEclipse(g);
                return;
            }
            GraphicsState st=Em(g,portal,chaoPorta);
            Color c=PortalLivre?Gelo:Ouro;
            Halo(g,0,-85,166,A(c,78));Oval(g,Tinta,0,-104,62,75);Caixa(g,Tinta,-62,-107,124,107);
            Grad(g,-53,-105,106,105,A(c,11),A(c,PortalLivre?156:47));
            for(int i=-1;i<=1;i+=2) {
                GraphicsState lateral=Em(g,0,0,i,1);
                Caixa(g,C(0x3a3752),56,-149,34,149);
                P(g,C(0x43435b),53,-104,0,-174,0,-218,83,-146,87,-94);
                P(g,Tinta,57,-141,73,-211,91,-141);
                L(g,c,2,54,-109,0,-177);L(g,A(Ouro,180),2,61,-114,61,-7);
                for(int k=0;k<4;k++)Caixa(g,C(0x787080),50,-13-42*k,46,10);
                g.Restore(lateral);
            }
            Aro(g,c,2,0,-164,26);Estrela(g,0,-164,21,c);
            for(int j=0;j<3;j++) {
                Color cor=j<cristais?Gelo:C(0x706079);
                Estrela(g,(j-1)*25,-116,10,cor);
            }
            if(PortalLivre)for(int j=0;j<16;j++)
                Estrela(g,43*S(j*41),-(arte*48+j*73)%118,3+S(j+arte)*2,Marfim);
            g.Restore(st);
        }
        void Chama(Graphics g,float px,float py,bool acesa) {
            GraphicsState st=Em(g,px,py);
            Caixa(g,Tinta,-18,-10,36,10);Caixa(g,C(0x56465b),-8,-37,16,32);
            P(g,C(0xb27957),-21,-46,21,-46,10,-32,-10,-32);
            L(g,Ouro,3,-18,-44,18,-44);
            if(acesa) {
                Halo(g,0,-57,76,A(Ouro,135+9*(int)Math.Round(3*S(arte*7))));
                for(int i=0;i<5;i++){
                    float a=S(arte*9+i*3);
                    P(g,i<3?C(0xff7d42):Ouro,-11+i*4,-45,1+i*3,-45,a*9,-72+i*3+a*10);
                }
                Oval(g,Marfim,0,-49,5,7);
            } else Estrela(g,0,-64,9,Marfim);
            g.Restore(st);
        }
        void Sininho(Graphics g,float px,float py,bool aceso,float escala) {
            GraphicsState st=Em(g,px,py,escala,escala,escala==1?S(arte*3+px)*7:0);
            Color b=aceso?C(0x766575):Ouro;
            if(!aceso && escala==1) {Halo(g,0,0,45,A(Ouro,99));Aro(g,A(Ouro,154),1.3f,0,0,26);}
            Aro(g,b,3,0,-15,5);Oval(g,b,0,13,4,5);
            P(g,Tinta,-22,13,-16,1,-13,-12,0,-18,13,-12,16,1,22,13);
            P(g,b,-18,10,-13,0,-10,-10,0,-15,10,-10,13,0,18,10);
            L(g,Tinta,2,-13,6,13,6);Estrela(g,0,-3,7,aceso?Gelo:C(0x935635));
            g.Restore(st);
        }
        void Cristal(Graphics g,float px,float py,float k) {
            GraphicsState s=Em(g,px,py,k,k);
            if(k>=.8f) {Halo(g,0,0,70,A(Gelo,105));Aro(g,A(Gelo,129),1.6f,0,0,33+S(arte*3)*3);}
            P(g,Gelo,0,-27,17,-3,0,26,-17,-3);
            P(g,C(0x228491),-17,-3,0,26,3,0);
            P(g,C(0x28c0c5),0,26,17,-3,3,0);
            P(g,Marfim,-17,-3,0,-27,3,0);
            Estrela(g,5,-6,10,Color.White);g.Restore(s);
        }
    }
}
