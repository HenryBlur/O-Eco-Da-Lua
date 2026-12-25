using System;
using System.Collections.Generic;
using System.Drawing;
namespace EcoDaLua
{
    enum Tela { Inicio, Jogo, Pausa, Derrota, Final, Dialogo }
    enum Piso { Terra, Pedra, Barca, Vidro }
    enum Tipo { Fera, Asa, Monge, Vigia }
    sealed class Ilha
    {
        public float x,y,w,ox,oy,dx,dy,fase,quebra;
        public Piso tipo;
        public bool Sumiu {get{return quebra>.78f;}}
        public void Posicao(float tempo) {
            float s=(float)Math.Sin(tempo*1.7+fase);
            x=ox+dx*s; y=oy+dy*s;
        }
    }
    sealed class Criatura
    {
        public Tipo tipo;
        public float x,y,a,b,origem,tempo,alvoX,alvoY,ferido,vel,espera;
        public int lado=-1,vida,acao,ultimo;
        public float Altura {get{return tipo==Tipo.Vigia?74:tipo==Tipo.Monge?62:40;}}
    }
    sealed class Tiro
    {
        public float x,y,vx,vy,t;
        public int tipo; // 0 flecha, 1 fogo, 2 onda de choque, 3 orbe violeta, 4 orbe rebatido
        public bool forte;
    }
    sealed class Alvo { public float x,y; public bool tocou; }
    sealed class Trecho { public float x,y,w; }
    sealed class Pendulo { public float x,y,r,fase,px,py; }
    sealed class Poeira { public float x,y,u,v,vida,dur,tam; public Color cor; }
    partial class Jogo
    {
        static readonly string[] Nome={"Bosque das Vigílias","Aqueduto dos Afogados","Torre do Último Sino",
            "Portão de Bronze","Cripta do Orvalho","Jardim de Cinzas","Passarela dos Astros","Coroa do Eclipse"};
        static readonly string[] Historia={
            "Desde que os sinos se calaram, ninguém viu o sol nascer em Véspera.",
            "Até os peixes fugiram do canal.",
            "A última forja da torre ainda está quente.",
            "O Carcereiro trancou o portão por ordem da Sombra.",
            "Há pegadas de garras entre as sepulturas.",
            "Aqui nascia o rio que abastecia Véspera.",
            "Das doze sentinelas da passagem, uma ainda resiste.",
            "A Sombra do Eclipse veste a armadura do sineiro."};
        static readonly string[] Locutores={
            "Lyra", "Silas", "Aldren", "", "Oswald", "Jardim Sagrado", "Elara"
        };
        static readonly string[] Titulos={
            "A ÚLTIMA SÁBIA", "O BARQUEIRO", "O FERREIRO", "", "O COVEIRO",
            "INSCRIÇÃO EM MÁRMORE", "A ÚLTIMA GUARDIÃ"
        };
        static readonly string[][] Falas={
            new[]{
                "Eu estava aqui quando o primeiro sino se calou. Vi a noite engolir o horizonte e, desde então, nunca mais vi o amanhecer.",
                "Durante séculos, os sinos protegeram estas terras. Agora, até mesmo sua luz está desaparecendo.",
                "Encontre os três cristais da lua e faça os oito sinos cantarem novamente. Talvez ainda possamos quebrar esta maldição.",
                "Vá, criança. Já esperei tempo demais por alguém como você."
            },
            new[]{
                "Ora, veja só... Mais um maluco querendo atravessar estas águas.",
                "Passei quarenta anos navegando por aqui. Conhecia cada pedra desse maldito canal. Agora tem coisa lá embaixo que nem consigo descrever.",
                "Ontem mesmo, alguma coisa tentou puxar meu barco pro fundo.",
                "Se veio mesmo acabar com essas trevas, faça um favor a este velho e comece pelas minhas águas."
            },
            new[]{
                "Fui eu quem fundiu esses sinos... Cada um deles, com estas mãos.",
                "Ainda me lembro da primeira vez que os toquei. As flores se abriram, os rios voltaram a correr... Minha pequena ria tanto naquele dia.",
                "É a luz dos sinos que mantém este mundo vivo.",
                "E agora... escute...",
                "Nem mesmo um eco.",
                "Por favor, garoto... Não deixe que as trevas levem a última coisa que me resta."
            },
            null,
            new[]{
                "Ei, você! Cuidado por onde anda...",
                "Desde que essas trevas chegaram, os monstros tomaram conta do cemitério.",
                "Outro dia, um deles quase arrancou meu braço! Se não fosse por esta velha pá, eu já estaria debaixo da terra.",
                "Passei a vida inteira cavando covas para os outros... Já estou começando a achar que devia preparar a minha."
            },
            new[]{
                "Aqui repousa o Jardim Sagrado de Véspera.",
                "Outrora, suas fontes jamais secavam e suas flores desconheciam o inverno.",
                "Nestas terras, os enfermos encontravam alívio, os viajantes encontravam descanso e os desesperados encontravam esperança.",
                "Hoje, das fontes restam apenas pedras.\nDas flores, cinzas.",
                "E da esperança... esta lembrança."
            },
            new[]{
                "Finalmente... alguém conseguiu chegar até aqui.",
                "Éramos doze quando partimos para proteger o cristal. Sou a única que restou.",
                "Prometi aos meus companheiros que esta pedra jamais cairia nas mãos da escuridão.",
                "Tome. É o último cristal da lua.",
                "Além desta passagem está aquele que condenou nosso mundo às trevas.",
                "Ainda consigo empunhar uma espada. Vou proteger a passagem enquanto você estiver lá dentro.",
                "Vá. É hora de devolver Véspera aos vivos."
            }
        };
        const int Jardim=5, Passarela=6, PaginaEntrega=3;
        float EncontroX {get{return fase==Passarela?gemaX:232;}}
        int EncontroY {get{return fase==Passarela?266:584;}}
        bool PertoDoEncontro {
            get {return !Arena && Math.Abs(x-EncontroX)<110 && Math.Abs(y-EncontroY)<92;}
        }
        readonly List<Ilha> ilhas=new List<Ilha>();
        readonly List<Criatura> monstros=new List<Criatura>();
        readonly List<Trecho> espinhos=new List<Trecho>();
        readonly List<Pendulo> macas=new List<Pendulo>();
        readonly List<Alvo> sinos=new List<Alvo>();
        readonly List<PointF> fogos=new List<PointF>();
        readonly List<Tiro> tiros=new List<Tiro>();
        readonly List<Poeira> faíscas=new List<Poeira>();
        float largura, portal, chaoPorta, gemaX, gemaY;
        int fase, posto, tesouros, coracoes, maxVida, mortes;
        PointF Retorno {
            get {
                if(posto<0)return new PointF(118,584);
                PointF fogo=fogos[posto];
                return new PointF(fogo.X+49,fogo.Y);
            }
        }
        const int PortaoBronze=3, Eclipse=7;
        static readonly int[] MusicaEtapa={0,1,2,6,7,8,9,3};
        int cristais;
        bool gema;
        bool Mini {get{return fase==PortaoBronze;}}
        bool Arena {get{return Mini || fase==Eclipse;}}
        bool TemCristal {get{return gemaX>0;}}
        bool PortalLivre {get{return !TemCristal || gema;}}
        int NumeroFase {get{return fase<PortaoBronze?fase+1:fase;}}
        readonly List<PointF> grelhas=new List<PointF>();
        void Grelha(int x,int y){grelhas.Add(new PointF(x,y));}
        float CicloFogo(int i){return (tempo+i*1.38f)%3.6f;}
        float Jato(int i){return 158*Lim(Math.Min(CicloFogo(i)-2.35f,3.6f-CicloFogo(i))*7,0,1);}
        void PisoNovo(float x,float y,float w,Piso tipo=Piso.Terra,float dx=0,float dy=0) {
            ilhas.Add(new Ilha {x=x,y=y,ox=x,oy=y,w=w,tipo=tipo,dx=dx,dy=dy,fase=ilhas.Count*1.13f});
        }
        void Laje(int x,int y,int w) {PisoNovo(x,y,w,Piso.Pedra);}
        void Barca(int x,int y,int w,int dx,int dy) {PisoNovo(x,y,w,Piso.Barca,dx,dy);}
        void Vidro(int x,int y,int w) {PisoNovo(x,y,w,Piso.Vidro);}
        void Espinho(int x,int y,int w) {espinhos.Add(new Trecho{x=x,y=y,w=w});}
        void Maca(int x,int y,int r) {macas.Add(new Pendulo{x=x,y=y,r=r,fase=macas.Count*2.7f});}
        void Sino(int x,int y) {sinos.Add(new Alvo{x=x,y=y});}
        void Fogo(int x,int y) {fogos.Add(new PointF(x,y));}
        void Inimigo(Tipo tipo,int x,int y,int a=0,int b=0) {
            monstros.Add(new Criatura{tipo=tipo,x=x,y=y,origem=y,a=a,b=b,
               vida=tipo==Tipo.Vigia?4:tipo==Tipo.Asa?1:tipo==Tipo.Monge?3:2,espera=.6f,vel=70});
        }
        void Porta(int x,int y,int gx=0,int gy=0) {
            largura=x+220; portal=x; chaoPorta=y; gemaX=gx; gemaY=gy;
        }
        void Construir(int nivel,bool titulo=false)
        {
            fase=nivel; som.Area=titulo?Som.Titulo:MusicaEtapa[nivel];
            ilhas.Clear(); monstros.Clear(); macas.Clear(); espinhos.Clear(); sinos.Clear(); fogos.Clear();
            tiros.Clear(); faíscas.Clear(); posto=-1; gema=false;gemaX=gemaY=0;grelhas.Clear();
            if(fase==0) {
                // Estrada dos peregrinos. O primeiro vão tem duas rotas.
                PisoNovo(0,584,780); Laje(385,476,165); Laje(635,380,147);
                Inimigo(Tipo.Fera,642,584,470,729);
                PisoNovo(908,555,488); Espinho(1148,555,72);
                Laje(1405,459,165); Laje(1670,387,160);
                Inimigo(Tipo.Asa,1648,242,1550,1770);
                PisoNovo(1870,526,665);
                Inimigo(Tipo.Fera,2360,526,2165,2480);
                Laje(2280,414,130); Laje(2490,332,154); Sino(2625,204);
                Barca(2640,484,178,64,0); PisoNovo(2930,532,412); Fogo(3010,532);
                Espinho(3160,532,70); Inimigo(Tipo.Asa,3300,315,3230,3400);
                Laje(3420,428,150); Laje(3652,340,192);
                PisoNovo(3925,482,445);
                Laje(4465,434,165); Barca(4750,421,165,0,57);
                PisoNovo(5025,520,715);
                Inimigo(Tipo.Monge,5310,520); Porta(5520,520);
            }
            else if(fase==1) {
                // O canal subiu até as galerias. As barcas ligam os arcos partidos.
                PisoNovo(0,584,515); Laje(605,497,138);
                Barca(865,435,166,70,0); Laje(1150,432,208);
                Inimigo(Tipo.Asa,1070,271,975,1190);
                PisoNovo(1450,521,670);
                Maca(1900,194,294); Inimigo(Tipo.Monge,2060,521);
                Barca(2230,457,165,0,65); Laje(2462,365,162);
                Laje(2698,314,142); Sino(2770,178);
                PisoNovo(2920,448,520); Fogo(3030,448);
                Inimigo(Tipo.Vigia,3300,448,3180,3380);
                Barca(3570,392,152,63,0); Laje(3840,324,177);
                Laje(4078,414,166); Inimigo(Tipo.Asa,4132,258,4025,4205);
                PisoNovo(4330,539,616);
                Espinho(4630,539,99); Maca(4850,206,292);
                Barca(5070,498,155,72,0); Barca(5350,438,148,0,58);
                PisoNovo(5610,525,740);
                Inimigo(Tipo.Fera,5760,525,5650,5890);
                Inimigo(Tipo.Monge,6015,525); Porta(6130,525,3925,267);
            }
            else if(fase==2) {
                // Subida pelo mecanismo do relógio. O vidro se refaz a tempo de voltar.
                PisoNovo(0,584,569); Inimigo(Tipo.Vigia,455,584,335,525);
                Laje(653,478,153); Vidro(883,387,150); Vidro(1125,318,149); Sino(1195,187);
                PisoNovo(1365,427,735);
                Maca(1720,103,282); Espinho(1938,427,77);
                Barca(2210,403,150,0,75); Laje(2430,350,145);
                Inimigo(Tipo.Monge,2520,350); Laje(2670,306,148);
                Laje(2878,385,149); Inimigo(Tipo.Asa,2838,190,2740,2940);
                PisoNovo(3102,514,615); Fogo(3220,514);
                Inimigo(Tipo.Vigia,3520,514,3400,3655);
                Vidro(3798,432,158); Vidro(4040,378,145); Laje(4275,317,184); Sino(4350,180);
                Barca(4560,345,150,52,0); PisoNovo(4830,476,710);
                Maca(5152,132,310); Maca(5400,132,310);
                Laje(5620,391,145); Barca(5880,381,156,53,0);
                Vidro(6140,332,155); Inimigo(Tipo.Asa,6160,185,6070,6280);
                PisoNovo(6380,468,743); Inimigo(Tipo.Vigia,6650,468,6500,6800);
                Porta(6903,468);
            }
            else if(fase==4) {
                // Cripta. Duas rotas sobre a primeira nave, elevadores na segunda.
                PisoNovo(0,584,535);Laje(620,488,168);Barca(890,419,174,45,0);
                Laje(1170,390,190);Inimigo(Tipo.Asa,1260,236,1110,1390);
                PisoNovo(1460,527,715);Inimigo(Tipo.Fera,1620,527,1490,1735);
                Espinho(1840,527,95);Laje(1620,399,151);Vidro(1860,332,167);Sino(1940,198);
                Barca(2280,455,170,0,68);Laje(2540,350,168);Inimigo(Tipo.Monge,2650,350);
                Barca(2820,375,180,48,0);PisoNovo(3120,505,712);Fogo(3250,505);
                Inimigo(Tipo.Vigia,3600,505,3490,3770);
                Laje(3910,414,160);Barca(4170,359,164,0,62);Laje(4430,275,201);
                Laje(4720,380,151);Inimigo(Tipo.Asa,4720,206,4620,4910);
                PisoNovo(4970,509,610);Maca(5280,157,305);
                Barca(5700,440,163,51,0);Vidro(5960,362,156);Barca(6210,412,167,0,64);
                Laje(6485,385,175);PisoNovo(6750,514,810);Inimigo(Tipo.Monge,7120,514);
                Porta(7340,514,4535,218);
            }
            else if(fase==5) {
                // Jardim. As grelhas têm um aviso âmbar e um ciclo fixo.
                PisoNovo(0,584,990);Grelha(640,584);Laje(1080,495,164);Vidro(1330,402,154);
                Laje(1580,333,185);Inimigo(Tipo.Asa,1560,200,1420,1710);
                PisoNovo(1860,469,910);Grelha(2080,469);Grelha(2450,469);
                Laje(2180,352,146);Sino(2250,222);Inimigo(Tipo.Fera,2640,469,2550,2735);
                Barca(2870,398,166,40,0);Laje(3140,336,169);Vidro(3400,395,158);
                PisoNovo(3650,512,860);Fogo(3780,512);Grelha(4090,512);
                Inimigo(Tipo.Vigia,4330,512,4245,4460);
                Laje(4600,415,163);Barca(4860,365,158,0,60);Laje(5110,282,172);
                Sino(5270,151);Vidro(5390,374,153);PisoNovo(5640,494,730);
                Grelha(5850,494);Grelha(6190,494);Laje(5945,372,145);
                Barca(6470,438,172,50,0);Vidro(6750,350,162);Laje(7005,402,160);
                Inimigo(Tipo.Asa,7010,233,6840,7170);
                PisoNovo(7260,513,725);Inimigo(Tipo.Monge,7540,513);Porta(7765,513);
            }
            else if(fase==6) {
                // Passarela. Alternância de vidro, pêndulos e ilhas suspensas.
                PisoNovo(0,584,562);Laje(645,487,155);Vidro(898,395,157);
                Barca(1150,346,167,0,59);Laje(1410,267,181);
                Inimigo(Tipo.Asa,1490,155,1390,1630);
                Vidro(1680,367,170);PisoNovo(1945,486,797);Maca(2220,130,314);
                Espinho(2502,486,91);Laje(2830,391,170);Barca(3110,337,165,52,0);
                Laje(3390,277,175);Sino(3490,145);Vidro(3670,381,154);
                PisoNovo(3920,502,748);Fogo(4040,502);Inimigo(Tipo.Vigia,4460,502,4320,4615);
                Vidro(4750,412,155);Vidro(5000,338,153);Barca(5245,354,168,0,70);
                Laje(5510,280,195);Inimigo(Tipo.Monge,5620,280);
                Laje(5805,383,164);PisoNovo(6070,498,712);Grelha(6330,498);
                Laje(6860,404,156);Barca(7110,346,165,0,60);Laje(7375,EncontroY,188);
                Vidro(7650,374,159);PisoNovo(7905,490,758);
                Inimigo(Tipo.Vigia,8170,490,8030,8310);Porta(8443,490,7490,211);
            }
            else {
                largura=1280; PisoNovo(0,584,1280); portal=1090; chaoPorta=584;
                if(Mini){Laje(242,465,165);Laje(875,465,165);}
                else {Laje(204,450,195); Laje(881,450,195);}
            }
            tempo=0; relIntro=3.7f; mensagem=""; aviso=0;
            Recuperar(nivel==0); RecriarPaisagem();
        }
    }
}
