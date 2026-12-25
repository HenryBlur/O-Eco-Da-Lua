@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo Instale o .NET Framework 4.8 para compilar.
    exit /b 1
)
if not exist "build" mkdir "build"
pushd "build" || exit /b 1
echo Gerando a trilha sonora...
"%CSC%" /nologo /codepage:65001 /optimize+ /out:Partitura.exe "..\src\Audio\Partitura.cs" || goto erro
".\Partitura.exe" || goto erro
echo Compilando O Eco da Lua...
"%CSC%" /nologo /codepage:65001 /optimize+ /target:winexe /out:"O Eco da Lua.exe" ^
 /win32icon:"..\assets\Lua.ico" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.dll /reference:System.Core.dll ^
 "..\src\Jogo\Jogo.cs" "..\src\Jogo\Mundo.cs" "..\src\Audio\Som.cs" "..\src\Graficos\Personagens.cs" ^
 "..\src\Graficos\Paisagem.cs" "..\src\Graficos\Cena.cs" "..\src\Graficos\Interface.cs" "..\src\Graficos\Video.cs" ^
 "..\src\Jogo\Configuracoes.cs" "..\src\Graficos\Titulo.cs" ^
 "/resource:Trilhas\01 - A estrada de Lyra.wav,Musica0" ^
 "/resource:Trilhas\02 - Vozes sob as aguas.wav,Musica1" ^
 "/resource:Trilhas\03 - A valsa do ultimo sino.wav,Musica2" ^
 "/resource:Trilhas\04 - Coroa do Eclipse.wav,Musica3" ^
 "/resource:Trilhas\05 - A furia do sineiro.wav,Musica4" ^
 "/resource:Trilhas\06 - Preludio de Vespera.wav,Musica5" ^
 "/resource:Trilhas\07 - Correntes de bronze.wav,Musica6" ^
 "/resource:Trilhas\08 - Mare de vidro.wav,Musica7" ^
 "/resource:Trilhas\09 - Rosas de carvao.wav,Musica8" ^
 "/resource:Trilhas\10 - Orbita de Vespera.wav,Musica9" || goto erro
popd
echo Pronto. Abra "build\O Eco da Lua.exe" para jogar.
exit /b 0
:erro
popd
echo Falha na compilacao.
exit /b 1
