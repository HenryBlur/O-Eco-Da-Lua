using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace EcoDaLua {
    partial class Jogo {
        bool configAberta,arrastandoVolume;
        int focoConfig,ultimoVolume=100;
        const int BotaoConfig=10, BotaoInicio=11;
        const int InicioBarra=233,FimBarra=1047,AlturaBarra=264;
        const int YQualidade=382, PassoQualidade=214, LarguraQualidade=200, AlturaQualidade=64;
        static int CentroQualidade(int i){return 640+(2*i-3)*PassoQualidade/2;}
        string ArquivoOpcoes {
            get {return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"EcoDaLua","opcoes.ini");}
        }
        void LerOpcoes() {
            try {
                if(!File.Exists(ArquivoOpcoes))return;
                foreach(string linha in File.ReadAllLines(ArquivoOpcoes)) {
                    string[] par=linha.Split('=');
                    int valor;
                    if(par.Length!=2 || !int.TryParse(par[1],out valor))continue;
                    switch(par[0]) {
                        case "volume": som.Volume=Math.Max(0,Math.Min(100,valor)); break;
                        case "ultimoVolume": ultimoVolume=Math.Max(1,Math.Min(100,valor));break;
                        case "grafico":
                            if(valor>=0 && valor<RotulosVideo.Length){modoVideo=valor;alturaVideo=AlturasVideo[valor];}
                            break;
                    }
                }
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
        void SalvarOpcoes() {
            try {
                string arquivo=ArquivoOpcoes;
                Directory.CreateDirectory(Path.GetDirectoryName(arquivo));
                File.WriteAllLines(arquivo,new string[]{
                    "volume="+som.Volume,"ultimoVolume="+ultimoVolume,"grafico="+modoVideo});
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
        void AjustarVolume(int valor) {
            som.Volume=Math.Max(0,Math.Min(100,valor));
            if(som.Volume>0)ultimoVolume=som.Volume;
            Invalidate();
        }
        void AlternarSom() {
            AjustarVolume(som.Mudo?ultimoVolume:0);
            if(!configAberta)SalvarOpcoes();
        }
        void VolumePeloMouse() {
            AjustarVolume((int)Math.Round((miraX-InicioBarra)*100/(FimBarra-InicioBarra)));
        }
        void AbrirOpcoes() {
            configAberta=true;focoConfig=0;avisoVideo=0;
            som.Pausa=false;arcoPreso=false;fila=salto=0;
            Cursor=Cursors.Default;Invalidate();
        }
        void FecharOpcoes() {
            if(arrastandoVolume){arrastandoVolume=false;Capture=false;}
            configAberta=false;som.Pausa=tela==Tela.Pausa;
            SalvarOpcoes();Cursor=Cursors.Default;
            ReiniciarRelogio();Invalidate();
        }
        bool Sobre(float px,float py,float w,float h) {
            return Math.Abs(miraX-px)<=w*.5f && Math.Abs(miraY-py)<=h*.5f;
        }
        int ItemSobMouse() {
            if(!configAberta) {
                if(tela==Tela.Inicio)return ItemTitulo();
                if(tela==Tela.Pausa) {
                    if(Sobre(XOpcoes,YPausa,LarguraAcao,50))return BotaoConfig;
                    if(Sobre(XInicio,YPausa,LarguraAcao,50))return BotaoInicio;
                }
                return -1;
            }
            if(Sobre(640,AlturaBarra,FimBarra-InicioBarra+40,48))return 0;
            for(int i=0;i<4;i++)if(Sobre(CentroQualidade(i),YQualidade,LarguraQualidade,AlturaQualidade))return 1+i;
            if(Sobre(640,528,262,56))return 5;
            return -1;
        }
        void CliqueConfig() {
            int id=ItemSobMouse();
            if(id<0)return;
            if(id==0) {
                focoConfig=0;arrastandoVolume=true;Capture=true;VolumePeloMouse();
            } else if(id<=4) {
                focoConfig=1;SelecionarVideo(id-1);
            } else FecharOpcoes();
            Invalidate();
        }
        void TeclaConfig(Keys tecla) {
            int passo=tecla==Keys.Left?-1:tecla==Keys.Right?1:0;
            if(tecla==Keys.Escape){FecharOpcoes();return;}
            if(tecla==Keys.M){AlternarSom();return;}
            if(tecla==Keys.F6){AlternarVideo();focoConfig=1;return;}
            const int total=3;
            if(tecla==Keys.Tab || tecla==Keys.Down || tecla==Keys.Up)
                focoConfig=(focoConfig+total+(tecla==Keys.Up?-1:1))%total;
            else if(passo!=0) {
                if(focoConfig==0) AjustarVolume(som.Volume+5*passo);
                else if(focoConfig==1) SelecionarVideo((modoVideo+4+passo)%4);
            } else if(tecla==Keys.Enter || tecla==Keys.Space) {
                if(focoConfig==0)AlternarSom();
                else if(focoConfig==1)AlternarVideo();
                else {FecharOpcoes();keys.Add(tecla);return;}
            }
            Invalidate();
        }
        void MenuOpcoes(Graphics g) {
            if(tela==Tela.Inicio)g.DrawImageUnscaled(capa,-folgaArte,0);
            else PaisagemVisivel(g);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Caixa(g,A(Noite,154),-margem,0,Vista,H);
            Faixa(g,148,67,984,586,A(Noite,251),A(Ouro,212));
            Faixa(g,156,75,968,570,A(C(0x122039),90),A(Ouro,72));
            int hot=ItemSobMouse();
            Texto(g,"Configurações",640,128,46,Marfim,2);
            Filete(g,640,177,354);
            Texto(g,"Volume geral",216,222,23,Marfim,1,false);
            Texto(g,som.Volume+"%",1018,222,22,Ouro,1);
            bool ativo=focoConfig==0 || hot==0 || arrastandoVolume;
            float p=InicioBarra+(FimBarra-InicioBarra)*som.Volume/100f;
            L(g,C(0x354561),9,InicioBarra,AlturaBarra,FimBarra,AlturaBarra);
            if(p>InicioBarra)L(g,Ouro,8,InicioBarra,AlturaBarra,p,AlturaBarra);
            for(int i=0;i<=10;i++) {
                float marca=InicioBarra+(FimBarra-InicioBarra)*i/10f;
                L(g,A(Prata,144),2,marca,278,marca,282);
            }
            Oval(g,Noite,p,AlturaBarra,13,13);Aro(g,ativo?Marfim:Ouro,2,p,AlturaBarra,12);
            Oval(g,Ouro,p,AlturaBarra,8,8);Estrela(g,p,AlturaBarra,6,Noite);
            Texto(g,"Qualidade gráfica",216,319,23,Marfim,1,false);
            for(int i=0;i<4;i++) {
                bool marcada=modoVideo==i;
                int cx=CentroQualidade(i),px=cx-LarguraQualidade/2,py=YQualidade-AlturaQualidade/2;
                Color borda=marcada?Marfim:hot==i+1?Ouro:C(0x728fa9);
                Color fundo=marcada?Ouro:hot==i+1?C(0x2d4965):C(0x182e48);
                Caixa(g,borda,px,py,LarguraQualidade,AlturaQualidade);
                Caixa(g,fundo,px+3,py+3,LarguraQualidade-6,AlturaQualidade-6);
                Texto(g,RotulosVideo[i],cx,YQualidade,22,marcada?Noite:Marfim,1,true,LarguraQualidade-20,false);
                if(marcada && focoConfig==1) L(g,Ouro,3,px+5,py-7,px+LarguraQualidade-5,py-7);
            }
            string detalhe=modoVideo==0?"A qualidade acompanha o desempenho do jogo.":modoVideo==1?"Prioriza o desempenho.":modoVideo==2?"Equilibra nitidez e desempenho.":"Imagem mais nítida.";
            Texto(g,detalhe,640,455,20,Prata,0,true,830);
            Faixa(g,509,500,262,56,hot==5 || focoConfig==2?C(0x39465a):C(0x1d2f45),Ouro);
            Texto(g,"Voltar",640,528,24,Marfim,2);
            Texto(g,"←  →   Ajustar       Enter   Selecionar       Esc   Voltar",640,602,19,Prata,0,true,874);
        }
    }
}
