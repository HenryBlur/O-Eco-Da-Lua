using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace EcoDaLua
{
    sealed partial class Jogo : Form
    {
        const int W=1280,H=720,VidaTotal=26;
        const float DuracaoPortao=1.48f;
        const float DT=1f/120, DuracaoGolpe=.31f;
        static readonly Color Ouro=C(0xffd489), Gelo=C(0x70fff0), Rubi=C(0xff6676), Marfim=C(0xfff4d2);
        readonly Som som=new Som();
        readonly HashSet<Keys> keys=new HashSet<Keys>();
        readonly Random rng=new Random(331);
        readonly Timer timer=new Timer();
        readonly Stopwatch cronometro=Stopwatch.StartNew();
        double anterior,acumulado;
        Tela tela=Tela.Inicio;
        bool cheio, janelaMax, arcoPreso, segundo, noChao, hardcore;
        Rectangle antiga;
        Ilha apoio;
        float x,y,vx,vy,cam,tempo,arte,passos,salto,tolerancia,bloqueio,queda,invencivel;
        float miraX=850,miraY=400,angulo,puxada,arco,recarga,espada,fila,combo;
        float dano,treme,parada,aviso,relIntro,desfecho,transicao,respira,ilumina;
        int lado=1,golpe,olhar=1,ladoNaFila=1;
        string mensagem="";
        bool avisoEscudo, ouviuLyra, ouviuBarqueiro;
        int pagina;
        bool EntregaDeElara {
            get {return fase==Passarela && pagina==PaginaEntrega && !gema;}
        }
        static float Lim(float n,float a,float b){return Math.Max(a,Math.Min(n,b));}
        static float S(float n){return (float)Math.Sin(n);}
        static float Co(float n){return (float)Math.Cos(n);}
        static float Dist(float a,float b){return (float)Math.Sqrt(a*a+b*b);}
        static int Dir(float a){return a<0?-1:1;}
        static float Ir(float a,float b,float max){return a+Lim(b-a,-max,max);}
        static float Suave(float t){t=Lim(t,0,1);return t*t*(3-2*t);}
        public Jogo()
        {
            Text="O Eco da Lua  •  Os sinos de Véspera";
            Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            AutoScaleMode=AutoScaleMode.None;
            StartPosition=FormStartPosition.CenterScreen;
            Rectangle area=Screen.PrimaryScreen.WorkingArea;
            Size moldura=SizeFromClientSize(Size.Empty);
            int livreX=Math.Max(1,area.Width-moldura.Width-24);
            int livreY=Math.Max(1,area.Height-moldura.Height-24);
            int w=Math.Min(W,Math.Min(livreX,livreY*16/9));
            ClientSize=new Size(w,w*9/16);
            MinimumSize=new Size(Math.Min(680,area.Width),Math.Min(430,area.Height));
            BackColor=C(0x060c19); KeyPreview=ResizeRedraw=true;
            SetStyle(ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint,true);
            Resize+=delegate {AjustarJanela();};
            LocationChanged+=delegate {if(WindowState==FormWindowState.Maximized)AjustarJanela();};
            ResizeEnd+=delegate {AjustarJanela();};
            LerOpcoes();
            maxVida=hardcore?1:5; Construir(0,true); tela=Tela.Inicio;
            KeyDown+=Tecla;
            KeyPress+=delegate(object o,KeyPressEventArgs e){e.Handled=true;};
            KeyUp+=delegate(object o, KeyEventArgs e){keys.Remove(e.KeyCode);};
            MouseDown+=Pressionar;
            MouseMove+=delegate(object o,MouseEventArgs e){
                int anteriorItem=ItemSobMouse();
                float mx=miraX,my=miraY;
                Local(e);
                if(tela==Tela.Inicio && !configAberta && !controlesAbertos && (mx!=miraX || my!=miraY)) {
                    int id=ItemSobMouse();
                    if(id>=0 && id<4)focoTitulo=id;
                }
                if(arrastandoVolume) VolumePeloMouse();
                else if(anteriorItem!=ItemSobMouse())Invalidate();
            };
            MouseWheel+=delegate(object o,MouseEventArgs e) {
                if(!configAberta)return;
                Local(e);
                if(ItemSobMouse()==0){focoConfig=0;AjustarVolume(som.Volume+Math.Sign(e.Delta)*5);}
            };
            MouseCaptureChanged+=delegate{if(!Capture)arrastandoVolume=false;};
            MouseUp+=delegate(object o,MouseEventArgs e) {
                if(e.Button==MouseButtons.Left && arrastandoVolume) {
                    Local(e);VolumePeloMouse();arrastandoVolume=false;Capture=false;
                }
                if(configAberta)return;
                if(e.Button==MouseButtons.Right && arcoPreso) {
                    Local(e); arcoPreso=false;
                    if(tela==Tela.Jogo && transicao<=0 && queda<=0) Disparar();
                }
            };
            Deactivate+=delegate {if(tela==Tela.Jogo) Pausar();else Cancelar();};
            FormClosed+=delegate {
                if(configAberta)SalvarOpcoes();
                timer.Stop(); timer.Dispose(); LiberarVideo(); LiberarArte(); som.Dispose();
                tintaLuz.Dispose();
                foreach(Font f in fontes.Values) f.Dispose();
            };
            Shown+=delegate {AjustarJanela();anterior=cronometro.Elapsed.TotalSeconds;timer.Start();};
            timer.Interval=15; timer.Tick+=Ciclo;
        }
        void Ciclo(object obj,EventArgs args)
        {
            double agora=cronometro.Elapsed.TotalSeconds;
            bool oculto=WindowState==FormWindowState.Minimized || !Visible;
            int intervalo=oculto?180:tela==Tela.Jogo || tela==Tela.Final?15:tela==Tela.Inicio?32:90;
            if(timer.Interval!=intervalo)timer.Interval=intervalo;
            if(oculto || configAberta || controlesAbertos || tela==Tela.Pausa || tela==Tela.Dialogo || tela==Tela.Derrota) {
                anterior=agora; acumulado=0; return;
            }
            acumulado+=Math.Min(.125,agora-anterior); anterior=agora;
            if(acumulado<DT) return;
            while(acumulado>=DT){Atualizar();acumulado-=DT;}
            Invalidate();
        }
        void Local(MouseEventArgs e)
        {
            if(destinoJogo.IsEmpty)AjustarJanela();
            miraX=(e.X-destinoJogo.Left)*Vista/(float)Math.Max(1,destinoJogo.Width)-margem;
            miraY=(e.Y-destinoJogo.Top)*H/(float)Math.Max(1,destinoJogo.Height);
            Cursor novo=tela==Tela.Jogo?Cursors.Cross:ItemSobMouse()>=0 || (!configAberta && BotaoAtivo())?Cursors.Hand:Cursors.Default;
            if(Cursor!=novo) {Cursor=novo;if(tela!=Tela.Jogo)Invalidate();}
        }
        void Pressionar(object sender,MouseEventArgs e)
        {
            Local(e);
            if(configAberta) {
                if(e.Button==MouseButtons.Left)CliqueConfig();
                return;
            }
            if(tela==Tela.Inicio) {
                if(e.Button==MouseButtons.Left)EscolherTitulo(ItemSobMouse());
                return;
            }
            if(tela==Tela.Dialogo) {
                if(e.Button==MouseButtons.Left && destinoJogo.Contains(e.Location)) AvancarDialogo();
                return;
            }
            if(tela!=Tela.Jogo) {
                if(e.Button==MouseButtons.Left) {
                    int item=ItemSobMouse();
                    if(item==BotaoConfig)AbrirOpcoes();
                    else if(item==BotaoInicio)VoltarAoTitulo();
                    else if(BotaoAtivo())Confirmar();
                }
                return;
            }
            if(transicao>0 || queda>0 || !destinoJogo.Contains(e.Location)) return;
            if(e.Button==MouseButtons.Left && !arcoPreso) {
                // Cada golpe guarda o lado do clique, mesmo se o mouse mudar durante o combo.
                float dx=miraX+Camera-x;
                ladoNaFila=dx==0?(espada>0?olhar:lado):Dir(dx);
                fila=.16f;
                if(espada<=0) Cortar();
            }
            if(e.Button==MouseButtons.Right && !arcoPreso && recarga<=0 && espada<.1f) {
                arcoPreso=true; puxada=0; fila=0; arco=0; Mirar();
            }
        }
        void Cancelar() {
            if(arrastandoVolume){arrastandoVolume=false;Capture=false;}
            keys.Clear(); arcoPreso=false; puxada=fila=salto=0;
        }
        void MudarDialogo(bool abrir) {
            Cancelar();
            tela=abrir?Tela.Dialogo:Tela.Jogo;
            som.Pausa=abrir;
            if(abrir) {
                avisoVideo=0;relIntro=0;aviso=0;
                pagina=fase==Passarela && gema ? PaginaEntrega+1 : 0;
            }
            Cursor=abrir?(SobreContinuar()?Cursors.Hand:Cursors.Default):Cursors.Cross;
            ReiniciarRelogio();Invalidate();
        }
        void AvancarDialogo() {
            if(EntregaDeElara) ReceberCristal();
            if(pagina+1==Falas[fase].Length) {
                MudarDialogo(false);
                return;
            }
            pagina++;
            if(fase==0 && pagina==2) ouviuLyra=true;
            if(fase==1 && pagina==3) ouviuBarqueiro=true;
            Invalidate();
        }
        void Pausar() {
            Cancelar(); tela=tela==Tela.Pausa?Tela.Jogo:Tela.Pausa; som.Pausa=tela==Tela.Pausa;
            Cursor=tela==Tela.Jogo?Cursors.Cross:Cursors.Default;
            ReiniciarRelogio();Invalidate();
        }
        void VoltarAoTitulo() {
            tela=Tela.Inicio;NovaJornada(true);ReiniciarRelogio();Invalidate();
        }
        void NovaJornada(bool titulo=false) {
            if(titulo) {hardcore=false;focoTitulo=0;Cursor=Cursors.Default;}
            mortes=tesouros=cristais=0;maxVida=hardcore?1:5;
            avisoEscudo=ouviuLyra=ouviuBarqueiro=false;segundo=false;som.Pausa=false;Construir(0,titulo);
        }
        void Confirmar() {
            if(tela==Tela.Pausa){Pausar();return;}
            if(tela==Tela.Final && desfecho<5){desfecho=5;return;}
            if(tela==Tela.Derrota && !hardcore) {
                Recuperar(true);som.Area=MusicaEtapa[fase];
                aviso=relIntro=0;
            }
            else NovaJornada();
            tela=Tela.Jogo; Cursor=Cursors.Cross; som.Fx("inicio"); Cancelar();ReiniciarRelogio();Invalidate();
        }
        void Tecla(object sender,KeyEventArgs e)
        {
            if(e.Alt && e.KeyCode==Keys.F4) return;
            e.Handled=true;
            if(configAberta && e.KeyCode!=Keys.F11) {
                bool repetir=e.KeyCode==Keys.Left || e.KeyCode==Keys.Right;
                if(keys.Add(e.KeyCode) || repetir) TeclaConfig(e.KeyCode);
                return;
            }
            if(!keys.Add(e.KeyCode)) return;
            if(tela==Tela.Dialogo && e.KeyCode!=Keys.F11 && e.KeyCode!=Keys.M) {
                if(e.KeyCode==Keys.Escape) MudarDialogo(false);
                else if(e.KeyCode==Keys.E || e.KeyCode==Keys.Enter) AvancarDialogo();
                keys.Add(e.KeyCode);
                return;
            }
            if(tela==Tela.Inicio && TeclaTitulo(e.KeyCode))return;
            switch(e.KeyCode) {
                case Keys.F6: AlternarVideo();return;
                case Keys.F3: exibirTaxa=!exibirTaxa;Invalidate();return;
                case Keys.F11:
                    if(!cheio) {
                        janelaMax=WindowState==FormWindowState.Maximized;
                        antiga=janelaMax?RestoreBounds:Bounds;
                        Rectangle area=Screen.FromControl(this).Bounds;
                        WindowState=FormWindowState.Normal;
                        FormBorderStyle=FormBorderStyle.None; Bounds=area;
                    } else {
                        FormBorderStyle=FormBorderStyle.Sizable;Bounds=antiga;
                        if(janelaMax) WindowState=FormWindowState.Maximized;
                    }
                    cheio=!cheio;AjustarJanela();return;
                case Keys.M: AlternarSom();return;
                case Keys.Escape:
                    if(tela==Tela.Inicio) {Close();return;}
                    if(tela==Tela.Jogo || tela==Tela.Pausa) Pausar();
                    else VoltarAoTitulo();
                    keys.Add(Keys.Escape);
                    return;
            }
            if(tela!=Tela.Jogo) {
                if(e.KeyCode==Keys.Enter || e.KeyCode==Keys.Space) {Confirmar();keys.Add(e.KeyCode);}
                return;
            }
            if(transicao>0 || queda>0) return;
            if(e.KeyCode==Keys.Space || e.KeyCode==Keys.Up || e.KeyCode==Keys.W) salto=.145f;
            if(e.KeyCode==Keys.E && !Arena) {
                if(PertoDaPorta()) {
                    if(!PortalLivre) {
                        Mostrar(fase==Passarela?"Elara guarda o cristal na plataforma acima do elevador.":"O selo só se abre com o cristal.",3);
                        return;
                    }
                    transicao=fase==Passarela?DuracaoPortao:.64f;
                    if(fase==Passarela)som.Fx("trom");
                    som.Fx("luz"); Cancelar();
                }
                else if(PertoDoEncontro) {MudarDialogo(true);keys.Add(Keys.E);}
                else if(posto>=0 && Math.Abs(x-fogos[posto].X)<75) Mostrar(hardcore?"A chama não pode trazer você de volta.":"Se cair em combate, você volta aqui.",2);
            }
        }
        bool PertoDaPorta(){return Math.Abs(x-portal)<112 && Math.Abs(y-chaoPorta)<96;}
        void Mostrar(string s,float dur) {mensagem=s;aviso=dur;relIntro=0;}
        void Recuperar(bool vidaCheia) {
            Cancelar(); apoio=null;
            x=Retorno.X;y=Retorno.Y;cam=Lim(x-380,0,largura-W);
            noChao=true;lado=olhar=1;
            if(vidaCheia)coracoes=maxVida;
            vy=vx=bloqueio=queda=recarga=espada=combo=arco=parada=dano=treme=transicao=desfecho=ilumina=0;
            respira=.54f;invencivel=hardcore?0:.95f;tiros.Clear();faíscas.Clear();
            if(Arena) {
                vidaChefe=VidaDaArena;chefeX=957;chefeY=584;direcaoChefe=-1;
                acao=Acao.Espera;padrao=0;relogio=1.25f;chefeHit=0;marcaChefe=golpe;
                som.Area=MusicaEtapa[fase];
            }
        }
        void Atualizar()
        {
            if(tela==Tela.Pausa || tela==Tela.Dialogo) return;
            arte+=DT;
            if(tela==Tela.Inicio || tela==Tela.Derrota) return;
            if(tela==Tela.Final) {
                desfecho+=DT; AtualizarFaiscas(); espada=Ir(espada,0,DT);
                if(desfecho<3 && rng.Next(5)==1) Explosao(chefeX,495-desfecho*105,3,Ouro,120);
                return;
            }
            if(transicao>0) {if(Mini)AtualizarFaiscas();transicao-=DT; if(transicao<=0) Construir(fase+1);return;}
            if(parada>0){parada-=DT;return;}
            tempo+=DT; aviso-=DT; relIntro-=DT; respira=Ir(respira,0,DT);
            treme=Ir(treme,0,DT*31); dano=Ir(dano,0,DT); ilumina=Ir(ilumina,0,DT);
            AtualizarFaiscas(); Plataformas();
            if(queda>0) {
                queda-=DT;
                if(queda<=0) {x=Retorno.X;y=Retorno.Y;vx=vy=0;apoio=null;
                    cam=Lim(x-380,0,largura-W);invencivel=1.45f;noChao=true;tiros.Clear();respira=.32f;}
                return;
            }
            Movimento();
            if(y>H+60) {Ferir(0,true);return;}
            if(arcoPreso) {puxada=Math.Min(1,puxada+DT*1.8f);Mirar();}
            if(fila>0 && espada<=0 && !arcoPreso) Cortar();
            if(!Arena) Explorar();
            foreach(Criatura m in monstros) if(m.vida>0 && Math.Abs(m.x-x)<945) CriaturaPasso(m);
            if(tela!=Tela.Jogo)return;
            if(Mini) CarcereiroPasso();
            else if(fase==Eclipse) ChefePasso();
            if(tela!=Tela.Jogo || transicao>0)return;
            Projetis();
        }
        void Plataformas()
        {
            foreach(Ilha p in ilhas) {
                float ox=p.x,oy=p.y; p.Posicao(tempo);
                if(p.quebra>0) {
                    float antesQuebra=p.quebra; p.quebra+=DT;
                    if(antesQuebra<=.78f && p.Sumiu) {
                        som.Fx("pedra"); Explosao(p.x+p.w/2,p.y,18,Gelo,145);
                    }
                    if(p.quebra>3.15f)p.quebra=0;
                }
                if(apoio==p && !p.Sumiu) {x+=p.x-ox;y+=p.y-oy;}
            }
            foreach(Pendulo p in macas) {
                float a=.68f*S(tempo*2.23f+p.fase);
                p.px=p.x+S(a)*p.r;p.py=p.y+Co(a)*p.r;
            }
        }
        void Movimento()
        {
            salto-=DT; bloqueio-=DT; invencivel-=DT; fila-=DT; combo-=DT; arco-=DT;recarga-=DT;
            espada=Ir(espada,0,DT);
            int dir=(keys.Contains(Keys.D)||keys.Contains(Keys.Right)?1:0)-(keys.Contains(Keys.A)||keys.Contains(Keys.Left)?1:0);
            if(dir!=0 && espada<=.05f && arco<=0 && !arcoPreso) lado=dir;
            if(noChao)tolerancia=.108f;else tolerancia-=DT;
            if(salto>0 && tolerancia>0 && bloqueio<=0) {
                vy=-790;noChao=false;apoio=null;salto=tolerancia=0;som.Fx("salto");
                Explosao(x,y,7,C(0xa5cbbe),76);
            }
            if(bloqueio<=0) vx=Ir(vx,dir*335,DT*(noChao?3000:2150));
            float antesX=x;
            x=Lim(x+vx*DT,24,largura-24);
            foreach(Ilha p in ilhas) {
                if(p.tipo!=Piso.Terra || y<=p.y+2) continue;
                if(antesX+13<=p.x && x+13>p.x){ x=p.x-13;vx=0; }
                if(antesX-13>=p.x+p.w && x-13<p.x+p.w){ x=p.x+p.w+13;vx=0; }
            }
            float antesY=y; vy=Math.Min(1050,vy+1890*DT); y+=vy*DT;
            bool estava=noChao; noChao=false;apoio=null;
            foreach(Ilha p in ilhas) {
                if(p.Sumiu || x+13<=p.x || x-13>=p.x+p.w) continue;
                if(vy>=0 && antesY<=p.y+2 && y>=p.y-.01f) {
                    if(!estava && vy>390) {Explosao(x,p.y,6,C(0xb4cbba),80);som.Fx("passo");}
                    y=p.y;vy=0;noChao=true;apoio=p;
                    if(p.tipo==Piso.Vidro && p.quebra==0){p.quebra=DT;som.Fx("pedra");}
                    break;
                }
            }
            if(noChao) passos+=Math.Abs(vx)*DT*.056f;
            float alvoCamera=Lim(x-490+vx*.24f,0,largura-W);
            cam+=(alvoCamera-cam)*DT*7.35f;
        }
        void Explorar() {
            for(int i=0;i<grelhas.Count;i++){
                PointF p=grelhas[i];float h=Jato(i);
                if(h>0 && Math.Abs(x-p.X)<40 && y>p.Y-h && y<p.Y+55)Ferir(p.X,false);
            }
            foreach(Trecho t in espinhos)
                if(x>t.x-9 && x<t.x+t.w+9 && y>t.y-29 && y<t.y+20) Ferir(t.x+t.w/2,false);
            foreach(Pendulo p in macas)
                if(Dist(x-p.px,Lim(p.py,y-50,y-10)-p.py)<37) Ferir(p.px,false);
            if(tela!=Tela.Jogo)return;
            for(int i=posto+1;i<fogos.Count;i++) {
                if(Math.Abs(x-fogos[i].X)<78 && Math.Abs(y-fogos[i].Y)<180) {
                    posto=i;
                    int cura=hardcore?0:Math.Min(2,maxVida-coracoes);
                    coracoes+=cura;
                    som.Fx("inicio");Explosao(fogos[i].X,fogos[i].Y-40,18,Ouro,124);
                    if(!hardcore)Mostrar(cura==0?"Chama acesa":cura==1?"+1 coração":"+2 corações",1.5f);
                }
            }
            if(fase!=Passarela && !PortalLivre && Math.Abs(x-gemaX)<42 && Math.Abs(y-33-gemaY)<54)
                ReceberCristal();
            foreach(Alvo a in sinos) if(!a.tocou && Math.Abs(a.x-x)<38 && Math.Abs(a.y-y+32)<45) Soar(a);
        }
        void ReceberCristal() {
            if(PortalLivre)return;
            gema=true;
            cristais++;
            ilumina=.36f;
            som.Fx("luz");
            Explosao(gemaX,gemaY,40,Gelo,200);
            Mostrar(fase==Passarela?"Elara entregou o último cristal.":"O selo se rompeu.",2);
        }
        const int TotalSinos=8;
        bool EspadaDourada {get{return tesouros==TotalSinos;}}
        int DanoEspada(bool contraChefe) {
            int baseGolpe=contraChefe?2:1;
            return EspadaDourada?baseGolpe*2:baseGolpe;
        }
        void Soar(Alvo a) {
            if(a.tocou || tela!=Tela.Jogo)return;
            a.tocou=true;tesouros++;som.Fx("sino");Explosao(a.x,a.y,23,Ouro,160);
            bool bonus=!hardcore && (tesouros==3 || tesouros==6 || EspadaDourada);
            if(bonus)maxVida++;
            if(EspadaDourada) {
                som.Fx("fim"); Explosao(x,y-32,46,Ouro,201);
                Mostrar(ouviuLyra?"Os oito sinos cantam, como Lyra pediu.":"Ao som do último sino, a lâmina virou ouro.",3);
            }
        }
        void Ferir(float origem,bool abismo) {
            if(tela!=Tela.Jogo || queda>0 || (!abismo && invencivel>0)) return;
            coracoes--;dano=.39f;treme=6;som.Fx("dano");invencivel=1.46f;
            arcoPreso=false;arco=espada=fila=salto=tolerancia=0;
            Explosao(x,y-35,17,Rubi,158);
            if(abismo || coracoes<=0)mortes++;
            if(coracoes<=0) {tela=Tela.Derrota;Cancelar();Cursor=Cursors.Default;return;}
            if(abismo){queda=.42f;apoio=null;return;}
            bloqueio=.14f;vx=Dir(x-origem)*260;vy=-315;noChao=false;apoio=null;
        }
        void Explosao(float px,float py,int n,Color cor,float forca) {
            for(int i=0;i<n;i++) {
                float ang=(float)rng.NextDouble()*6.283f, vel=forca*(.25f+(float)rng.NextDouble());
                float dur=.31f+(float)rng.NextDouble()*.58f;
                faíscas.Add(new Poeira{x=px,y=py,u=Co(ang)*vel,v=S(ang)*vel-75,dur=dur,vida=dur,tam=1+rng.Next(4),cor=cor});
            }
        }
        void AtualizarFaiscas() {
            for(int i=faíscas.Count-1;i>=0;i--) {
                Poeira p=faíscas[i];p.vida-=DT;p.x+=p.u*DT;p.y+=p.v*DT;p.v+=341*DT;
                if(p.vida<=0)faíscas.RemoveAt(i);
            }
        }
        void Mirar() {
            float dx=miraX+Camera-x,dy=miraY-y+35;
            angulo=(float)Math.Atan2(dy,dx);lado=Dir(dx);
        }
        void Disparar() {
            Mirar();arco=.22f;recarga=.32f;som.Fx("arco");
            float v=1040+puxada*350;
            tiros.Add(new Tiro {x=x+Co(angulo)*30,y=y-35+S(angulo)*30,vx=v*Co(angulo),vy=v*S(angulo),t=1.32f,tipo=0,
                forte=puxada>=.78f});
        }
        void Cortar() {
            segundo=combo>0 && !segundo;combo=.68f;espada=DuracaoGolpe;fila=0;golpe++;
            lado=olhar=ladoNaFila;arco=0;som.Fx("espada");
        }
        bool Alcance(float px,float py,float raio) {
            float dx=(px-x)*olhar;
            return espada<.265f && espada>.094f && dx>=-raio && dx<=88+raio && Math.Abs(py-y+35)<53+raio;
        }
        void Atingir(Criatura m,int valor,int dir,bool flecha) {
            if(m.vida<=0)return;
            if(m.tipo==Tipo.Vigia && flecha && m.acao==0 && dir==-m.lado) {
                som.Fx("pedra"); Explosao(m.x+m.lado*24,m.y-30,5,Ouro,100);
                if(!avisoEscudo && aviso<=0) {
                    Mostrar("Ele baixa o escudo pra atacar.",2.4f);
                    avisoEscudo=true;
                }
                return;
            }
            m.vida-=valor;m.ferido=.18f;
            if(m.b>m.a) m.x=Lim(m.x+dir*13,m.a,m.b);
            if(m.vida<=0) Explosao(m.x,m.y-22,20,C(0xb88aff),177);
            Explosao(m.x,m.y-29,9,Ouro,135);som.Fx("golpe");treme=2.2f;
            if(!flecha)parada=.045f;
        }
        void Lancar(float px,float py,float dx,float dy,float vel,int tipo) {
            float d=Math.Max(1,Dist(dx,dy));
            tiros.Add(new Tiro{x=px,y=py,vx=dx*vel/d,vy=dy*vel/d,tipo=tipo,t=4.6f});
        }
        void Projetis()
        {
            foreach(Alvo a in sinos) if(!a.tocou && Alcance(a.x,a.y,16)) Soar(a);
            for(int i=tiros.Count-1;i>=0;i--) {
                Tiro t=tiros[i];
                if(t.tipo==4) {
                    float dx=chefeX-t.x,dy=chefeY-75-t.y,d=Dist(dx,dy);
                    if(d<37) {
                        Explosao(t.x,t.y,21,Gelo,210);BaterChefe(3);
                        if(tela==Tela.Final || transicao>0)return;
                        tiros.RemoveAt(i);continue;
                    }
                    t.vx=920*dx/d;t.vy=920*dy/d;
                }
                t.x+=t.vx*DT;t.y+=t.vy*DT;t.t-=DT;
                bool remove=t.t<=0 || t.x<0 || t.x>largura || t.y<0 || t.y>H;
                if(t.tipo==0) {
                    foreach(Alvo a in sinos) if(!a.tocou && Dist(t.x-a.x,t.y-a.y)<27) {Soar(a);remove=true;break;}
                    if(!remove) foreach(Criatura m in monstros) {
                        if(m.vida>0 && Math.Abs(t.x-m.x)<25 && t.y>m.y-m.Altura-6 && t.y<m.y+5) {
                            Atingir(m,t.forte?2:1,Dir(t.vx),true);remove=true;break;
                        }
                    }
                    if(Arena && Math.Abs(t.x-chefeX)<47 && t.y>chefeY-142 && t.y<chefeY+3) {
                        BaterChefe(t.forte?2:1);remove=true;
                        if(tela==Tela.Final || transicao>0)return;
                    }
                }
                else if(t.tipo==3 && Alcance(t.x,t.y,17)) {
                    t.tipo=4;t.t=2;som.Fx("sino");Explosao(t.x,t.y,17,Gelo,180);
                    parada=.045f;
                }
                else if(t.tipo!=4) {
                    if(t.tipo==1 && Alcance(t.x,t.y,10)) {Explosao(t.x,t.y,12,Gelo,126);remove=true;som.Fx("golpe");}
                    else if(Math.Abs(t.x-x)<(t.tipo==2?33:25) && t.y>y-67 && t.y<y+8) {
                        Ferir(t.x,false);if(tela!=Tela.Jogo)return;remove=true;
                    }
                }
                if(!remove && t.tipo!=2 && t.tipo!=4) foreach(Ilha p in ilhas) {
                    if(p.tipo==Piso.Terra && t.x>p.x && t.x<p.x+p.w && t.y>p.y) {remove=true;break;}
                }
                if(remove) tiros.RemoveAt(i);
            }
        }
        void CriaturaPasso(Criatura m)
        {
            if(tela!=Tela.Jogo)return;
            m.ferido-=DT;m.espera-=DT;m.tempo+=DT;
            if(m.ultimo!=golpe && Alcance(m.x,m.y-m.Altura/2,23)) {
                m.ultimo=golpe;Atingir(m,DanoEspada(false),olhar,false);
                if(m.vida<=0) return;
            }
            float dx=x-m.x, dy=y-m.y, d=Math.Abs(dx);
            if(m.tipo==Tipo.Asa) {
                if(m.acao==0) {
                    m.x=Lim(m.x+m.lado*63*DT,m.a,m.b);
                    if(m.x==m.a || m.x==m.b)m.lado*=-1;
                    m.y=m.origem+S(4*tempo+m.a)*17;
                    if(d<305 && m.espera<=0) {
                        m.acao=1;m.tempo=0;m.alvoX=x;m.alvoY=y-16;m.lado=Dir(dx);
                    }
                } else if(m.acao==1) {
                    m.y-=DT*57;
                    if(m.tempo>.46f){m.acao=2;m.tempo=0;}
                } else if(m.acao==2) {
                    float dist=Math.Max(1,Dist(m.alvoX-m.x,m.alvoY-m.y));
                    m.x+=(m.alvoX-m.x)*Math.Min(1,455*DT/dist);
                    m.y+=(m.alvoY-m.y)*Math.Min(1,455*DT/dist);
                    if(dist<6 || m.tempo>1.1f)m.acao=3;
                } else {
                    m.x=Ir(m.x,(m.a+m.b)/2,235*DT);
                    m.y=Ir(m.y,m.origem,255*DT);
                    if(m.y==m.origem && m.x>=m.a && m.x<=m.b) {
                        m.acao=0;m.espera=1.1f;
                    }
                }
                if(Dist(m.x-x,m.y-y+15)<38)Ferir(m.x,false);
                return;
            }
            if(m.tipo==Tipo.Monge) {
                if(m.acao==0) {
                    m.lado=Dir(dx);
                    if(d<580 && m.espera<=0) {m.acao=1;m.tempo=0;m.alvoX=x;m.alvoY=y-30;}
                } else if(m.tempo>.84f) {
                    Lancar(m.x,m.y-46,m.alvoX-m.x,m.alvoY-m.y+46,275,1);
                    som.Fx("magia");m.acao=0;m.espera=1.73f;
                }
                return;
            }
            bool cav=m.tipo==Tipo.Vigia;
            if(m.acao==0) {
                if(d<(cav?125:225) && Math.Abs(dy)<77 && m.espera<=0) {
                    m.lado=Dir(dx);m.acao=1;m.tempo=0;
                }
                else if(m.espera<=.38f) {
                    if(cav && d<360) m.lado=Dir(dx);
                    m.x=Lim(m.x+m.lado*m.vel*DT,m.a,m.b);
                    if(m.x==m.a || m.x==m.b) m.lado*=-1;
                }
            } else if(m.acao==1) {
                if(m.tempo>(cav?.71f:.49f)) {m.acao=2;m.tempo=0;}
            } else if(m.acao==2) {
                m.x=Lim(m.x+(cav?169:442)*m.lado*DT,m.a,m.b);
                if(cav && dx*m.lado>-22 && dx*m.lado<112 && dy>-56 && dy<52) Ferir(m.x,false);
                if(m.tempo>(cav?.29f:.45f)) {m.acao=3;m.tempo=0;}
            } else if(m.tempo>.66f) {m.acao=0;m.espera=.38f;}
            if(!cav && d<36 && Math.Abs(dy)<33 && m.acao!=3) Ferir(m.x,false);
        }
        enum Acao { Espera, Preparar, Investida, Magia, Onda, Recuperar, Subir, Pairar,
                    Mirar, Mergulho, Atordoado, Invocar, Raios }
        static readonly Acao[] Sequencia={Acao.Subir,Acao.Investida,Acao.Magia,Acao.Onda,
                                         Acao.Subir,Acao.Onda,Acao.Investida,Acao.Magia};
        const float AlturaVoo=350, RaioQueda=100, RaioColuna=49, IntervaloColunas=285;
        const float Subida=.92f, Mira=1.08f, QuedaChefe=.33f, Invocacao=1.12f;
        float chefeX,chefeY,relogio,avisoX,chefeHit,origemVoo;
        int vidaChefe,direcaoChefe,marcaChefe,padrao,raiosLeque;
        Acao acao;
        bool NoAr {get{return chefeY<580;}}
        float AnguloMagia(int i){return avisoX+i*(NoAr?.39f:.255f);}
        int VidaDaArena {get{return Mini?15:VidaTotal;}}
        bool Furia {get{return vidaChefe<=VidaDaArena/2;}}
        // O mangual percorre o mesmo caminho na ida e na volta.
        float BolaX {
            get {
                float u=acao==Acao.Investida?Lim(1-relogio/1.65f,0,1):0;
                float punho=chefeX+direcaoChefe*61;
                return punho+(avisoX-punho)*S(u*3.141593f);
            }
        }
        void CarcereiroPasso() {
            chefeHit-=DT;relogio-=DT;
            if(marcaChefe!=golpe && Alcance(chefeX,chefeY-65,44)){
                marcaChefe=golpe;BaterChefe(DanoEspada(true));parada=.05f;
                if(transicao>0)return;
            }
            if(acao==Acao.Espera){
                direcaoChefe=Dir(x-chefeX);
                if(Math.Abs(x-chefeX)>120)chefeX=Ir(chefeX,x,DT*(Furia?198:136));
                if(relogio>0)return;
                int ataque=padrao++%3;
                if(ataque==0){
                    avisoX=Lim(chefeX+direcaoChefe*920,42,W-42);
                    MudarAcao(Acao.Preparar,1.12f);
                } else if(ataque==1){
                    avisoX=(float)Math.Atan2(y-31-chefeY+88,x-chefeX);
                    raiosLeque=1;MudarAcao(Acao.Magia,1.08f);
                } else MudarAcao(Acao.Onda,.95f);
                som.Fx("aviso");return;
            }
            if(acao==Acao.Investida && Math.Abs(x-BolaX)<49 && y>505)Ferir(BolaX,false);
            if(relogio>0)return;
            switch(acao) {
                case Acao.Preparar:
                    MudarAcao(Acao.Investida,1.65f);som.Fx("espada");return;
                case Acao.Magia:
                    for(int j=-1;j<=1;j++){
                        float a=AnguloMagia(j);
                        Lancar(chefeX,chefeY-88,Co(a),S(a),330,j==0?3:1);
                    }
                    som.Fx("magia");break;
                case Acao.Onda:
                    for(int i=-1;i<=1;i+=2)Lancar(chefeX,565,i,0,Furia?457:395,2);
                    som.Fx("trom");treme=6;Explosao(chefeX,580,24,Ouro,190);break;
                case Acao.Recuperar:
                    MudarAcao(Acao.Espera,Furia?.66f:1.05f);return;
            }
            MudarAcao(Acao.Recuperar,Furia?.8f:1.1f);
        }
        void BaterChefe(int n)
        {
            if(vidaChefe<=0)return;
            bool antes=Furia;
            vidaChefe=Math.Max(0,vidaChefe-n);chefeHit=.15f;treme=4;som.Fx("golpe");
            if(!Mini && !antes && Furia && vidaChefe>0) {
                som.Area=4;
                if(acao!=Acao.Subir)padrao=0;
            }
            Explosao(chefeX,chefeY-74,15,Ouro,185);
            if(vidaChefe==0) {
                Explosao(chefeX,chefeY-77,110,Gelo,272);
                if(Mini) {
                    tiros.Clear();Cancelar();transicao=2.15f;ilumina=.42f;
                    Mostrar("As correntes se partiram.",2.1f);
                    som.Fx("sino");return;
                }
                tela=Tela.Final;desfecho=0;Cancelar();tiros.Clear();som.Area=Som.Final;som.Fx("fim");
                Cursor=Cursors.Default;invencivel=0;arco=0;treme=dano=0;
            }
        }
        void MudarAcao(Acao proxima,float duracao) {
            acao=proxima;relogio=duracao;
        }
        void PrepararMagia() {
            // Trava a mira e a quantidade de disparos até o fim do aviso.
            direcaoChefe=Dir(x-chefeX);
            avisoX=(float)Math.Atan2(y-31-chefeY+88,x-chefeX);
            raiosLeque=Furia?2:1;
            MudarAcao(Acao.Magia,NoAr?1.12f:Furia?.85f:1.03f);
            som.Fx("aviso");
        }
        void ChefePasso()
        {
            chefeHit-=DT;relogio-=DT;
            if(marcaChefe!=golpe && Alcance(chefeX,chefeY-62,44)) {
                marcaChefe=golpe;BaterChefe(DanoEspada(true));parada=.05f;
                if(tela==Tela.Final || transicao>0)return;
            }
            switch(acao) {
                case Acao.Espera:
                    direcaoChefe=Dir(x-chefeX);
                    if(relogio>0)return;
                    Acao ataque=Sequencia[padrao++%Sequencia.Length];
                    if(ataque==Acao.Magia){PrepararMagia();return;}
                    if(ataque==Acao.Subir) {
                        origemVoo=chefeX;MudarAcao(Acao.Subir,Subida);
                        Explosao(chefeX,580,24,Ouro,170);som.Fx("trom");return;
                    }
                    if(ataque==Acao.Investida) {
                        if(chefeX<180)direcaoChefe=1;
                        if(chefeX>1100)direcaoChefe=-1;
                        avisoX=Lim(chefeX+direcaoChefe*650,110,1170);
                        ataque=Acao.Preparar;
                    }
                    MudarAcao(ataque,Furia?.8f:1.03f);som.Fx("aviso");return;
                case Acao.Preparar:
                    if(relogio<=0){MudarAcao(Acao.Investida,0);som.Fx("espada");}
                    return;
                case Acao.Investida:
                    chefeX=Ir(chefeX,avisoX,DT*(Furia?932:775));
                    if(Math.Abs(x-chefeX)<77 && y>chefeY-92)Ferir(chefeX,false);
                    if(chefeX==avisoX)MudarAcao(Acao.Recuperar,.87f);
                    return;
                case Acao.Subir:
                    float u=Suave(1-relogio/Subida);
                    chefeX=origemVoo+(W/2-origemVoo)*u;
                    chefeY=584-(584-AlturaVoo)*u-106*u*(1-u);
                    if(relogio>0)return;
                    if(Furia) {
                        avisoX=Lim(x,60,W-60);
                        MudarAcao(Acao.Invocar,Invocacao);som.Fx("aviso");
                    } else PrepararMagia();
                    return;
                case Acao.Invocar:
                    if(relogio>0)return;
                    MudarAcao(Acao.Raios,.32f);treme=6;som.Fx("trom");
                    for(int i=-1;i<=1;i++) {
                        float centro=avisoX+i*IntervaloColunas;
                        if(centro<0 || centro>W)continue;
                        Explosao(centro,580,18,Rubi,220);
                        if(Math.Abs(x-centro)<=RaioColuna)Ferir(centro,false);
                    }
                    return;
                case Acao.Raios:
                    if(relogio<=0)PrepararMagia();
                    return;
                case Acao.Magia:
                    if(relogio>0)return;
                    for(int j=-raiosLeque;j<=raiosLeque;j++) {
                        float a=AnguloMagia(j);
                        Lancar(chefeX,chefeY-88,Co(a),S(a),Furia?407:355,j==0?3:1);
                    }
                    som.Fx("magia");
                    if(NoAr)MudarAcao(Acao.Pairar,Furia?1.54f:1.8f);
                    else MudarAcao(Acao.Recuperar,Furia?.85f:1.13f);
                    return;
                case Acao.Pairar:
                    if(relogio>0)return;
                    origemVoo=chefeX;avisoX=Lim(x,100,W-100);
                    direcaoChefe=Dir(x-chefeX);
                    MudarAcao(Acao.Mirar,Mira);som.Fx("aviso");return;
                case Acao.Mirar:
                    chefeX=origemVoo+(avisoX-origemVoo)*Suave((1-relogio/Mira)*1.45f);
                    if(relogio<=0){MudarAcao(Acao.Mergulho,QuedaChefe);som.Fx("espada");}
                    return;
                case Acao.Mergulho:
                    float v=Lim(1-relogio/QuedaChefe,0,1);
                    chefeY=AlturaVoo+(584-AlturaVoo)*v*v;
                    if(relogio>0)return;
                    chefeY=584;treme=9;som.Fx("trom");Explosao(chefeX,580,46,Ouro,290);
                    MudarAcao(Acao.Atordoado,Furia?1.28f:1.58f);
                    if(Math.Abs(x-chefeX)<=RaioQueda && y>484)Ferir(chefeX,false);
                    return;
                case Acao.Onda:
                    if(relogio>0)return;
                    Lancar(chefeX,chefeY-19,1,0,472,2);Lancar(chefeX,chefeY-19,-1,0,472,2);
                    Explosao(chefeX,chefeY,32,Rubi,235);treme=8;som.Fx("trom");
                    MudarAcao(Acao.Recuperar,Furia?.72f:1.13f);return;
                default:
                    if(relogio<=0)MudarAcao(Acao.Espera,Furia?.24f:.43f);
                    return;
            }
        }
    }
    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
        internal static void PrepararDpi() {
            try {
                // DPI por monitor no Windows 10 e posteriores.
                if(SetProcessDpiAwarenessContext(new IntPtr(-4)))return;
            } catch(EntryPointNotFoundException) { }
            SetProcessDPIAware();
        }
        [STAThread]
        static void Main() {
            PrepararDpi();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(Jogo jogo=new Jogo()) Application.Run(jogo);
        }
    }
}
