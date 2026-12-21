<p align="center">
  <img src="docs/banner.png" width="100%" alt="O Eco da Lua — Os Sinos de Véspera. O herói ergue a espada diante do castelo sob a lua." />
</p>

<p align="center">
  <strong>Plataforma 2D · Windows · Português do Brasil · Um jogador · Offline</strong>
</p>
<p align="center">
  <a href="https://github.com/HenryBlur/o-eco-da-lua/releases/latest"><strong>↓ Baixar para Windows</strong></a>
  &nbsp; · &nbsp; <a href="#controles">Controles</a>
  &nbsp; · &nbsp; <a href="docs/LEIA-ME.txt">Guia da jornada</a>
  &nbsp; · &nbsp; <a href="#compilar">Compilar</a>
</p>

## O silêncio de Véspera

Quando os oito sinos se calaram, as águas do aqueduto ficaram perigosas e o jardim sagrado virou cinza. Lyra viu as trevas chegarem. Agora, no Bosque das Vigílias, ela espera por alguém que leve o som dos sinos de volta a Véspera.

Atravesse **seis regiões** em busca dos **três cristais** que quebram a maldição. Entre a Torre do Último Sino e a Cripta do Orvalho, o Carcereiro guarda a única passagem. Do outro lado, a estrada termina na Coroa do Eclipse.

> Ouviu um sino fora do seu alcance? Tente acertá-lo com uma flecha antes de cruzar o portal. A passagem só abre em uma direção.

## Jogar

1. Abra a [última versão](https://github.com/HenryBlur/o-eco-da-lua/releases/latest) e baixe **O-Eco-da-Lua-Windows.exe** em **Assets**.
2. Abra o executável em um PC com Windows e .NET Framework 4.8. A música e os efeitos já estão incluídos.
3. Escolha **Iniciar jogo** para começar com cinco corações ou **Modo Hardcore** para tentar chegar ao fim com um único coração.

No modo normal, cada chama recupera até dois corações e marca seu ponto de retorno. No Hardcore, sofrer dano ou cair em um abismo encerra a tentativa.

**A partida dura uma sessão.** Fechar o jogo ou voltar à tela de início encerra a jornada. O volume e a qualidade gráfica ficam salvos.

## Controles

| Ação | Comando |
| :--- | :--- |
| Andar | <kbd>A</kbd> <kbd>D</kbd> ou <kbd>←</kbd> <kbd>→</kbd> |
| Pular | <kbd>Espaço</kbd>, <kbd>W</kbd> ou <kbd>↑</kbd> |
| Atacar na direção da mira | Clique esquerdo |
| Disparar uma flecha | Segure o botão direito para mirar e solte para atirar |
| Conversar, ler ou atravessar um portal | <kbd>E</kbd> |
| Avançar no diálogo | <kbd>E</kbd>, <kbd>Enter</kbd> ou clique esquerdo |
| Pausar, voltar ou fechar um diálogo | <kbd>Esc</kbd> |
| Confirmar ou tentar novamente | <kbd>Enter</kbd> |

<details>
<summary><strong>Imagem e som</strong></summary>

Use <kbd>F11</kbd> para alternar a tela cheia, <kbd>F3</kbd> para ver os FPS e <kbd>M</kbd> para silenciar. Com <kbd>F6</kbd>, alterne entre Automático, Leve, Médio e Alta. A barra de volume também fica em **Configurações** no menu e na pausa.

</details>

<details>
<summary><strong>O segredo dos oito sinos</strong> · contém spoilers</summary>

Ao tocar o oitavo sino, a espada se transforma em ouro, dobra o dano e abre um final especial. Os cristais são obrigatórios para avançar. Os sinos são opcionais.

O [guia completo](docs/LEIA-ME.txt) traz pistas por região, estratégias para os dois chefes e a lista das músicas.

</details>

## Compilar

No Windows, com o .NET Framework 4.8 instalado, execute na raiz do projeto em um terminal PowerShell ou Prompt de Comando.

```bat
.\scripts\compilar.cmd
```

O script usa o compilador C# do .NET Framework para sintetizar dez faixas e incorporá-las ao jogo. Abra `build\O Eco da Lua.exe` quando terminar. A compilação funciona offline.

| Pasta | Conteúdo |
| :--- | :--- |
| [src/Jogo](src/Jogo) | Campanha, controles, combate e configurações |
| [src/Graficos](src/Graficos) | Cenários, personagens, animações, menus e vídeo |
| [src/Audio](src/Audio) | Partitura, sintetizador, efeitos e reprodução |
| [assets](assets) | Ícone do aplicativo |
| [docs](docs) | Banner e guia do jogador |
| [scripts](scripts) | Compilação para Windows |
