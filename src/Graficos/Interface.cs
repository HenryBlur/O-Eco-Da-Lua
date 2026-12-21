using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Collections.Generic;
namespace EcoDaLua
{
    partial class Jogo
    {
        static readonly Color Noite=C(0x091226),Prata=C(0xd3e4f0);
        readonly Dictionary<int,Font> fontes=new Dictionary<int,Font>();
        Font TipoLetra(int tam,int peso) {
            int id=tam*3+peso;
            Font fonte;
            if(!fontes.TryGetValue(id,out fonte)){
                fonte=new Font(peso==2?"Cambria":"Verdana",tam,peso==0?FontStyle.Regular:FontStyle.Bold,GraphicsUnit.Pixel);
                fontes.Add(id,fonte);
            }
            return fonte;
        }
        void Texto(Graphics g,string s,float x,float y,int tam,Color c,int peso=0,bool centro=true,float limite=0,bool sombra=true) {
            Font f=TipoLetra(tam,peso);
            using(StringFormat fmt=new StringFormat()) {
                fmt.Alignment=centro?StringAlignment.Center:StringAlignment.Near;
                fmt.LineAlignment=StringAlignment.Center;
                fmt.FormatFlags=StringFormatFlags.NoWrap|StringFormatFlags.NoClip;
                if(limite>0) {
                    float largura=g.MeasureString(s,f).Width;
                    while(largura>limite && tam>12) {
                        tam=Math.Max(12,Math.Min(tam-1,(int)(tam*limite/largura)));
                        f=TipoLetra(tam,peso);
                        largura=g.MeasureString(s,f).Width;
                    }
                }
                if(sombra)using(SolidBrush b=new SolidBrush(A(Noite,c.A*.7f)))
                    g.DrawString(s,f,b,x,y+1.5f,fmt);
                using(SolidBrush b=new SolidBrush(c))g.DrawString(s,f,b,x,y,fmt);
            }
        }
        static void Faixa(Graphics g,float x,float y,float w,float h,Color cor,Color borda) {
            float t=9;
            PointF[] a=Pontos(new float[]{x+t,y,x+w-t,y,x+w,y+t,x+w,y+h-t,x+w-t,y+h,x+t,y+h,x,y+h-t,x,y+t});
            using(SolidBrush b=new SolidBrush(cor))g.FillPolygon(b,a);
            using(Pen p=new Pen(borda,1.4f))g.DrawPolygon(p,a);
        }
        static void Filete(Graphics g,float x,float y,float w) {
            for(int i=-1;i<=1;i+=2) {
                L(g,A(Ouro,164),1,x+i*21,y,x+i*w/2,y);
                Estrela(g,x+i*w/2,y,5,Ouro);Estrela(g,x+i*16,y,4,Ouro);
            }
            Estrela(g,x,y,11,Ouro);
        }
        const float BotaoX=640;
        float BotaoY {get{return tela==Tela.Final?553:443;}}
        const int DialogoX=913,DialogoY=462,LarguraContinuar=238,AlturaContinuar=56;
        bool SobreContinuar(){return Sobre(DialogoX,DialogoY,LarguraContinuar,AlturaContinuar);}
        bool BotaoAtivo(){
            if(tela==Tela.Dialogo)return SobreContinuar();
            return tela!=Tela.Jogo && tela!=Tela.Inicio && Math.Abs(miraX-BotaoX)<167 && Math.Abs(miraY-BotaoY)<29;
        }
        void Botao(Graphics g,string nome) {
            float px=BotaoX,py=BotaoY;
            bool hot=BotaoAtivo();
            Faixa(g,px-173,py-33,346,66,A(Noite,182),A(Ouro,hot?243:126));
            Faixa(g,px-167,py-27,334,54,hot?Marfim:C(0xf4c477),Marfim);
            Texto(g,nome,px,py,20,Noite,2,true,264,false);
            for(int i=-1;i<=1;i+=2)Estrela(g,px+143*i,py,7,Noite);
        }
        static void Coracao(Graphics g,float x,float y,bool cheio){
            Color c=cheio?C(0xff596b):C(0x465064);
            P(g,c,x-12,y-1,x-12,y-6,x-8,y-10,x-3,y-10,x,y-6,x+3,y-10,x+8,y-10,x+12,y-6,x+12,y-1,x,y+12);
            if(cheio)L(g,C(0xffb1a0),2,x-9,y-5,x-6,y-7);
        }
        Bitmap cabecalho,legenda;
        int codigoCabecalho=-1;
        string legendaAnterior;
        void LimparInterface() {
            Descartar(ref cabecalho);Descartar(ref legenda);
            codigoCabecalho=-1;legendaAnterior=null;
        }
        void Topo(Graphics g) {
            Grad(g,-margem,0,Vista,130,A(Noite,222),A(Noite,0));
            for(int j=0;j<maxVida;j++)Coracao(g,45+31*j,41,j<coracoes);
            if(hardcore)Texto(g,"HARDCORE",128,41,17,Rubi,1);
            Cristal(g,45,82,.49f);Texto(g,""+cristais+" / 3",86,81,17,Gelo,1);
            Sininho(g,149,82,false,.64f);Texto(g,tesouros+" / "+TotalSinos,192,81,17,Ouro,1);
            if(EspadaDourada) {
                Espada(g,250,88,-32,.60f,false,true);
                Texto(g,"×2",304,81,17,Ouro,1);
            }
            if(!Arena) {
                Texto(g,"0"+NumeroFase+"    "+Nome[fase].ToUpperInvariant(),640,38,21,Marfim,2,true,510);
                if(!PortalLivre && x>gemaX+65 && !PertoDoEncontro)
                    Texto(g,fase==Passarela?"←   Elara":"←   Cristal",1160,72,18,Gelo,1);
            } else {
                Texto(g,Mini?"CARCEREIRO DE BRONZE":"SOMBRA DO ECLIPSE",640,37,23,Marfim,2);
                Faixa(g,403,61,474,18,Noite,Ouro);
                Texto(g,Mini?"Portão de Bronze":Furia?"Fúria da Sombra":"Guardião da torre",1100,42,18,Ouro,1);
            }
        }
        void DesenhoFixo(Graphics g,Bitmap b,int py) {
            g.ResetTransform();
            g.DrawImageUnscaled(b,0,Pixel(py));
            OrigemCena(g);
        }
        Graphics PainelFixo(Bitmap b) {
            Graphics g=TelaDe(b);
            g.TextRenderingHint=TextRenderingHint.AntiAlias;
            g.Clear(Color.Transparent);
            OrigemCena(g);
            return g;
        }
        void Hud(Graphics g) {
            int codigo=fase<<19 | cristais<<22 | coracoes<<2 | maxVida<<6 | tesouros<<10 |
                (gema?1<<15:0) | (x>gemaX+65 && !PertoDoEncontro?1<<16:0) | (Furia?1<<17:0) | (hardcore?1<<18:0);
            if(codigoCabecalho!=codigo) {
                if(cabecalho==null)cabecalho=Lona(quadro.Width,Pixel(130));
                using(Graphics topo=PainelFixo(cabecalho)) Topo(topo);
                codigoCabecalho=codigo;
            }
            DesenhoFixo(g,cabecalho,0);
            if(tela!=Tela.Jogo)return;
            if(!Arena) {
                L(g,A(Prata,145),2,460,68,820,68);
                L(g,Ouro,2,460,68,460+360*x/largura,68);
                foreach(PointF pt in fogos)Oval(g,A(Ouro,171),460+360*pt.X/largura,68,3,3);
                foreach(Alvo a in sinos) {
                    float sx=460+360*a.x/largura;
                    if(a.tocou)Aro(g,Ouro,1.5f,sx,68,5);else Estrela(g,sx,68,8,Ouro);
                }
                if(TemCristal)Estrela(g,460+360*gemaX/largura,68,8,gema?Prata:Gelo);
                Oval(g,Marfim,460+360*x/largura,68,4,4);
                if(PertoDaPorta() && transicao<=0) {
                    float centro=Lim(portal-Camera,126-margem,W+margem-126);
                    float altura=chaoPorta-(fase==Passarela?383:254);
                    string comando=PortalLivre?"E    Atravessar":"E    Ver selo";
                    if(fase==Passarela && PortalLivre)comando="E    Coroa do Eclipse";
                    Faixa(g,centro-116,altura-19,232,39,Noite,Ouro);
                    Texto(g,comando,centro,altura,18,Marfim,1,true,206);
                }
                else if(PertoDoEncontro) {
                    float centro=EncontroX-Camera;
                    float sy=EncontroY-154;
                    Faixa(g,centro-88,sy,176,39,Noite,Ouro);
                    Texto(g,fase==Jardim?"E    Ler":"E    Conversar",centro,sy+19,18,Marfim,1,true,154);
                }
            } else {
                Caixa(g,Rubi,413,66,454*vidaChefe/VidaDaArena,8);
                Estrela(g,640,70,9,Ouro);
            }
            string dica="";
            if(fase==0 && x>450 && x<780 && y>550 && tempo<14 && noChao)dica="Espaço   Pular";
            if(fase==0 && x>1880 && x<2590 && tesouros==0 && tempo<28 && !arcoPreso)
                dica="Segure o botão direito para mirar. Solte para atirar.";
            if(Arena && vidaChefe>0) {
                switch(acao) {
                    case Acao.Preparar:dica=Mini?"Cuidado com a volta do mangual!":"Investida!";break;
                    case Acao.Onda:dica="Pule!";break;
                    case Acao.Invocar:dica="Saia das colunas de luz!";break;
                    case Acao.Mirar:dica="Saia da marca vermelha!";break;
                }
                if(tempo<8 && (acao==Acao.Magia || acao==Acao.Pairar || acao==Acao.Recuperar)) {
                    bool orbe=acao==Acao.Magia;
                    foreach(Tiro tiro in tiros)if(tiro.tipo==3)orbe=true;
                    if(orbe)dica="A espada rebate o orbe violeta.";
                }
            }
            if(!Arena && PertoDaPorta() && PortalLivre && transicao<=0) {
                int faltam=0;
                foreach(Alvo sino in sinos)if(!sino.tocou)faltam++;
                if(faltam==1)dica="Falta tocar um sino. Se atravessar, não dá pra voltar.";
                else if(faltam>1)dica="Dois sinos ficaram pra trás. Se atravessar, não dá pra voltar.";
            }
            if(aviso>0 || relIntro>0 || dica!="") {
                string linha=dica!=""?dica:aviso>0?mensagem:relIntro>0 && (x<480 || Arena)?Historia[fase]:"";
                if(string.IsNullOrEmpty(linha))return;
                if(legendaAnterior!=linha) {
                    if(legenda==null)legenda=Lona(quadro.Width,Pixel(64));
                    using(Graphics l=PainelFixo(legenda)) {
                        float larguraTxt=Math.Min(1220,l.MeasureString(linha,TipoLetra(21,0)).Width+76);
                        Faixa(l,640-larguraTxt/2,7,larguraTxt,47,A(Noite,231),A(Ouro,147));
                        Texto(l,linha,640,30,21,Marfim,0,true,larguraTxt-44);
                    }
                    legendaAnterior=linha;
                }
                DesenhoFixo(g,legenda,640);
            }
        }
        void Retrato(Graphics g,float cx,float cy,Color brilho) {
            GraphicsState estado=g.Save();
            g.TranslateTransform(cx,cy);
            using(GraphicsPath recorte=new GraphicsPath()) {
                recorte.AddEllipse(-103,-103,206,206);
                g.SetClip(recorte,CombineMode.Intersect);
            }
            Grad(g,-105,-105,210,210,C(0x0b1732),Mix(Noite,brilho,.58f));
            Luz(g,0,4,121,A(brilho,115));
            if(fase==1) {
                Luz(g,-58,-39,79,A(C(0xa33035),140));
                Oval(g,C(0xd58067),-58,-39,32,32);
                Oval(g,C(0x282333),-48,-44,30,30);
            } else Oval(g,A(Marfim,202),-46,-51,23,23);
            for(int i=0;i<26;i++) {
                float px=i*71%194-97,py=i*39%93-98;
                Estrela(g,px,py,i%4==0?4:2,A(Marfim,195));
            }
            if(fase==0) {
                for(int j=0;j<11;j++)Pinheiro(g,-105+j*21,86,65+41*Co(j*1.8f),C(0x142942));
            } else {
                for(int j=-2;j<=1;j++)Arcada(g,j*67,12,67,C(0x152540));
            }
            switch(fase) {
                case 0: Viajante(g,-27,190,2.62f);break;
                case 1: Viajante(g,8,175,2.66f);break;
                case 2: Viajante(g,-8,154,2.84f);break;
                case 4: Viajante(g,-4,184,2.68f);break;
                case Jardim: Viajante(g,0,91,1.95f);break;
                case Passarela: Viajante(g,18,192,2.73f);break;
            }
            g.Restore(estado);
            Aro(g,Ouro,2,cx,cy,104);Aro(g,A(Ouro,100),1,cx,cy,111);
            for(int i=-1;i<=1;i+=2)Estrela(g,cx,cy+i*111,9,Marfim);
        }
        void JanelaDialogo(Graphics g) {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Color brilho=Ouro;
            if(fase==0 || fase==4)brilho=Gelo;
            if(fase==1)brilho=C(0x598b96);
            if(fase==Passarela)brilho=Violeta;
            Caixa(g,A(Noite,158),-margem,0,Vista,H);
            Faixa(g,173,194,934,348,A(Tinta,160),A(Tinta,125));
            Faixa(g,173,184,934,348,C(0x091428),Ouro);
            Faixa(g,181,192,918,332,C(0x101e34),A(Ouro,90));
            Luz(g,340,354,165,A(brilho,38));
            Retrato(g,336,358,brilho);
            Texto(g,Titulos[fase],494,216,15,Prata,1,false,544);
            Texto(g,Locutores[fase],492,252,41,Ouro,2,false,550);
            L(g,A(Ouro,135),1,500,285,1032,285);
            Estrela(g,500,285,6,Ouro);Estrela(g,1032,285,6,Ouro);
            string fala=Falas[fase][pagina];
            RectangleF area=new RectangleF(494,300,554,126);
            using(StringFormat formato=new StringFormat())
            using(SolidBrush tinta=new SolidBrush(Marfim)) {
                formato.Trimming=StringTrimming.Word;
                int tam=25;
                while(tam>18 && g.MeasureString(fala,TipoLetra(tam,0),(int)area.Width,formato).Height>area.Height)tam--;
                g.DrawString(fala,TipoLetra(tam,0),tinta,area,formato);
            }
            for(int i=0;i<Falas[fase].Length;i++){
                float px=504+i*23;
                if(i==pagina)Estrela(g,px,DialogoY,10,Ouro);
                else Oval(g,i<pagina?Ouro:C(0x546077),px,DialogoY,3.4f,3.4f);
            }
            bool ativo=SobreContinuar();
            Faixa(g,DialogoX-LarguraContinuar/2,DialogoY-AlturaContinuar/2,LarguraContinuar,AlturaContinuar,ativo?Marfim:Ouro,Marfim);
            string botao=pagina+1==Falas[fase].Length?"Fechar":"Continuar";
            if(EntregaDeElara)botao="Receber";
            Texto(g,botao,DialogoX-25,DialogoY,23,Noite,2,true,165,false);
            Faixa(g,DialogoX+54,DialogoY-17,40,34,Noite,Noite);
            Texto(g,"E",DialogoX+74,DialogoY,18,Marfim,1);
        }
        const int XOpcoes=480,XInicio=800,YPausa=518,LarguraAcao=294;
        void AcaoPausa(Graphics g,int cx,bool inicio,bool ativo) {
            Color tinta=ativo?Marfim:Ouro;
            Faixa(g,cx-LarguraAcao/2,YPausa-25,LarguraAcao,50,ativo?C(0x27435a):C(0x101f34),A(Ouro,ativo?255:145));
            int px=cx-110,py=YPausa;
            if(inicio) {
                L(g,tinta,2,px-12,py,px,py-11);
                L(g,tinta,2,px,py-11,px+12,py);
                P(g,tinta,px-9,py,px,py-8,px+9,py,px+9,py+10,px+3,py+10,px+3,py+2,px-3,py+2,px-3,py+10,px-9,py+10);
            } else IconeMenu(g,1,px,py,tinta);
            L(g,A(tinta,80),1,cx-80,py-13,cx-80,py+13);
            Texto(g,inicio?"Tela de início":"Configurações",cx+25,py,21,tinta,2,true,194);
        }
        void Painel(Graphics g) {
            bool pausa=tela==Tela.Pausa;
            Caixa(g,A(Noite,163),-margem,0,Vista,H);
            Faixa(g,222,124,836,pausa?492:455,A(Noite,237),A(Ouro,177));Filete(g,640,182,337);
            Texto(g,pausa?"Pausa":hardcore?"Fim da jornada":posto<0?"Você caiu":"A chama ainda arde",640,243,46,Marfim,2);
            Texto(g,(hardcore?"HARDCORE   •   ":"")+Nome[fase],640,299,23,Ouro,2);
            if(pausa) {
                for(int i=0;i<TotalSinos;i++) {
                    float cx=413+i*42;
                    Sininho(g,cx,363,false,.78f);
                    if(i>=tesouros)Caixa(g,A(Noite,204),cx-19,344,38,37);
                }
                L(g,A(Ouro,104),1,756,345,756,381);
                for(int i=0;i<3;i++) {
                    float cx=807+i*42;
                    Cristal(g,cx,363,.69f);
                    if(i>=cristais)Caixa(g,A(Noite,204),cx-17,342,34,42);
                }
            } else {
                Texto(g,hardcore?"A próxima jornada começa no bosque.":Arena?"Você volta à arena com a vida cheia.":posto<0?"Você volta ao início deste trecho.":"Você volta à última chama que acendeu.",640,364,20,Prata,0,true,764);
            }
            Botao(g,pausa?"CONTINUAR":hardcore?"RECOMEÇAR DO INÍCIO":"TENTAR NOVAMENTE");
            if(pausa) {
                int item=ItemSobMouse();
                AcaoPausa(g,XOpcoes,false,item==BotaoConfig);
                AcaoPausa(g,XInicio,true,item==BotaoInicio);
                if(item==BotaoInicio)
                    Texto(g,"Se voltar ao título, você perde o progresso desta partida.",640,577,17,Ouro);
                else Texto(g,"Esc   Voltar ao jogo",640,577,17,Prata);
            } else Texto(g,"Enter   Tentar de novo       Esc   Voltar ao título",640,522,17,Marfim);
        }
        void Fim(Graphics g) {
            float t=desfecho;
            if(t<5) {
                float u=Suave(t/3.6f);
                Luz(g,640,194,260,A(Ouro,210*u));Oval(g,A(Marfim,u*255),640,194,127,127);
                for(int j=0;j<3;j++) {
                    float a=arte*2+j*2.0944f;
                    Cristal(g,chefeX+(640-chefeX)*u+Co(a)*(99-87*u),493-299*u+S(a)*(47-33*u),1);
                }
                Caixa(g,A(Marfim,Math.Max(0,1-Math.Abs(t-3.65f)*1.5f)*210),-margem,0,Vista,H);
                Texto(g,"Os três cristais rompem a maldição.",640,651,24,Marfim,2);
                Texto(g,"Enter para avançar",1132,683,15,Prata); return;
            }
            float a1=Suave((t-5)*1.2f);
            Caixa(g,A(Noite,115+a1*81),-margem,0,Vista,H);
            Filete(g,640,135,416);Texto(g,hardcore?"HARDCORE CONCLUÍDO":"FIM DA JORNADA",640,187,17,Ouro,1);
            Texto(g,EspadaDourada?"O canto dos oito sinos":"Amanhecer",640,264,56,Marfim,2);
            string epilogo="A Sombra se desfaz. Pela primeira vez em cem anos, o sol nasce em Véspera.";
            string destino=ouviuBarqueiro?"Silas desamarra o barco. Desta vez, dá pra ver o fundo do canal.":
                "Na passagem, Elara finca a espada no chão e descansa ao sol.";
            if(EspadaDourada) {
                epilogo="Os oito sinos cantam juntos. Na torre, Aldren ri entre as lágrimas.";
                destino="A água volta a correr no Jardim Sagrado. Entre as cinzas, Lyra colhe a primeira flor.";
            }
            Texto(g,epilogo,640,350,21,Marfim,0,true,1140);
            Texto(g,destino,640,389,21,Marfim,0,true,1140);
            Texto(g,"Cristais   "+cristais+"/3       •       Sinos   "+tesouros+"/"+TotalSinos+"       •       Mortes   "+mortes,640,460,23,Ouro,1,true,1140);
            Botao(g,"JOGAR NOVAMENTE");Texto(g,"Esc para voltar ao título",640,624,17,Prata);
        }
    }
}
