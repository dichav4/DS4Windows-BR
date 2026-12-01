<p align="center">
  <img src="docs/images/logo.png" alt="Logo do DS4Windows BR" width="160">
</p>

<h1 align="center">DS4Windows BR</h1>

<p align="center">
  <strong>Seu controle. Do seu jeito. Em português.</strong><br>
  Use controles de PlayStation e Nintendo no PC, troque perfis por jogo e ajuste o DualSense no Windows.
</p>

<p align="center">
  <a href="https://github.com/dichav4/DS4Windows-BR/releases/latest"><strong>Baixar</strong></a>
  · <a href="#como-instalar">Como instalar</a>
  · <a href="https://github.com/dichav4/DS4Windows-BR/releases">Novidades</a>
  · <a href="https://github.com/dichav4/DS4Windows-BR/issues">Reportar um problema</a>
  · <a href="#english">English</a>
</p>

<p align="center">
  <a href="https://github.com/dichav4/DS4Windows-BR/releases/latest"><img alt="Última versão" src="https://img.shields.io/github/v/release/dichav4/DS4Windows-BR?label=vers%C3%A3o&amp;color=39C5BB"></a>
  <a href="https://github.com/dichav4/DS4Windows-BR/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/dichav4/DS4Windows-BR/total?label=downloads&amp;color=39C5BB"></a>
  <img alt="Windows 10 e 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-2563EB">
  <a href="LICENSE.txt"><img alt="Licença GPL-3.0" src="https://img.shields.io/badge/licen%C3%A7a-GPL--3.0-E12885"></a>
</p>

<p align="center">
  <img src="docs/images/visao-geral.png" alt="DS4Windows BR com um controle conectado na Visão geral" width="860">
</p>

## O que o DS4Windows BR oferece

| Recurso | O que você pode fazer |
| --- | --- |
| **Tudo em português** | Interface em pt-BR que segue o idioma do Windows. Num Windows em inglês ele abre em inglês, e dá para trocar nas Configurações. |
| **Visão geral com controle 3D** | Veja o perfil ativo, bateria, conexão e latência, com um controle 3D em tempo real que acompanha o giroscópio e responde ao toque. |
| **Bateria inteligente** | Histórico dos últimos dias, estimativa de quanto tempo de jogo ainda resta, aviso de bateria fraca e aviso de carga completa. |
| **Interface redesenhada** | Menu agrupado, busca de configurações com **Ctrl+K**, barra de status e dicas de conexão USB e Bluetooth. |
| **Mapeamento de botões** | Remapeie botões e analógicos para outros botões, teclas, cliques do mouse, macros e ações especiais. Ajuste zonas mortas e curvas de resposta. |
| **Perfis por jogo** | Salve mapeamentos, controle emulado, luz e vibração em perfis, e use os **Perfis automáticos** para trocar sozinho conforme o jogo ou programa aberto. |
| **Mire do seu jeito** | Giroscópio como mouse, flick stick e gestos no touchpad. |
| **Trigger Lab e hápticos** | Crie efeitos para os gatilhos adaptáveis do DualSense e transforme o som do jogo ou do PC em vibração. |
| **Configuração guiada** | Instala o VIIPER e o USB-IP (controle virtual) com poucos cliques, e o HidHide opcional para evitar entrada dupla. |

## Como instalar

Windows 10 (build 19041 ou mais novo) ou Windows 11, **64 bits**. Não precisa instalar .NET nem mais nada: o pacote já leva tudo.

| Arquivo | Para que serve |
| --- | --- |
| [**DS4Windows-BR-Setup-x64.exe**](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/DS4Windows-BR-Setup-x64.exe) | **Recomendado.** O instalador: instala o programa, o VIIPER e o USB-IP de uma vez, cria o atalho e aparece em "Aplicativos instalados" para desinstalar. |
| [DS4Windows-BR-x64.zip](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/DS4Windows-BR-x64.zip) | Versão portátil. Extraia a pasta **inteira** num lugar fixo, em qualquer disco (por exemplo `D:\Jogos\DS4Windows`), e abra o `DS4Windows.exe`. |
| [SHA256SUMS.txt](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/SHA256SUMS.txt) | Para conferir se o download veio certinho (veja abaixo). |
| Source code (zip) | Código-fonte da versão, na página da [release](https://github.com/dichav4/DS4Windows-BR/releases/latest). |

**Pelo instalador:**

1. Abra o `DS4Windows-BR-Setup-x64.exe`, confira o que vai ser instalado e clique em **Instalar**.
2. Se ele pedir para reiniciar, reinicie: o DS4Windows BR abre sozinho depois.
3. Conecte o controle por cabo USB ou Bluetooth.

**Pelo zip portátil:**

1. Abra o `DS4Windows.exe`. Ele pede para configurar o **VIIPER** (o controle virtual): clique em **Instalar / Reparar** e aceite a permissão de administrador.
2. Se o Windows pedir para reiniciar, reinicie e abra o app de novo.
3. Conecte o controle por cabo USB ou Bluetooth e clique em **Iniciar**.

> Durante a instalação do USB-IP o Windows reinicia as portas USB por alguns segundos
> (LEDs RGB da placa-mãe podem apagar até reiniciar o PC). O Firewall também pode pedir
> permissão: o VIIPER só conversa com o próprio computador.

**Conferir o download (opcional):** abra o PowerShell e cole (vale para os arquivos baixados na pasta **Downloads**):

```powershell
Get-FileHash "$env:USERPROFILE\Downloads\DS4Windows-BR-Setup-x64.exe", "$env:USERPROFILE\Downloads\DS4Windows-BR-x64.zip" -Algorithm SHA256
```

O código que aparecer tem que ser igual ao do `SHA256SUMS.txt`. Se baixou só um dos dois, o outro aparece como "não encontrado": é normal.

**Atualizando?** O próprio app avisa quando sai versão nova. Pelo instalador, é só rodar o Setup novo por cima: perfis e configurações ficam. Pelo zip, feche o DS4Windows, faça backup dos seus perfis e extraia a versão nova por cima da mesma pasta. Os perfis e os drivers que já estão funcionando continuam valendo. Os pacotes ainda não são assinados digitalmente, então o Windows pode mostrar um aviso na primeira vez.

## O que vem junto (e por quê)

O DS4Windows BR lê o controle de verdade e "cria" um controle virtual que os jogos enxergam. Para isso ele usa alguns componentes de código aberto, todos incluídos no download. Nada é baixado da internet durante a instalação, e nenhum deles envia dados para fora do seu PC.

| Componente | Para que serve | Projeto |
| --- | --- | --- |
| **VIIPER** | Cria o controle virtual (Xbox 360, DualSense, DualShock 4…) que aparece para os jogos. Roda em segundo plano e **só conversa com o próprio PC** (endereço `127.0.0.1`, portas 3241 e 3242). Por isso o Firewall do Windows pode perguntar uma vez: pode permitir em redes privadas. | [hbashton/VIIPER](https://github.com/hbashton/VIIPER), baseado no [Alia5/VIIPER](https://github.com/Alia5/VIIPER) |
| **USB-IP** (usbip-win2) | Driver do Windows que o VIIPER usa para "plugar" o controle virtual como se fosse um dispositivo USB. Na instalação, o Windows reinicia as portas USB por alguns segundos e pode pedir para reiniciar o PC. | [vadimgrn/usbip-win2](https://github.com/vadimgrn/usbip-win2) |
| **HidHide** *(opcional, recomendado)* | Esconde o controle físico dos jogos, para eles verem só o controle virtual. Evita a "entrada dupla" (o jogo receber o mesmo botão duas vezes). | [nefarius/HidHide](https://github.com/nefarius/HidHide) |
| **FakerInput** *(opcional)* | Teclado e mouse virtuais, para perfis que mandam teclas ou cliques para jogos abertos como administrador. | [Ryochan7/FakerInput](https://github.com/Ryochan7/FakerInput) |

**Onde fica cada coisa:**

| O quê | Onde |
| --- | --- |
| Programa (pelo instalador) | `C:\Program Files\DS4Windows` |
| VIIPER (pelo instalador) | `C:\Program Files\DS4Windows\VIIPER` |
| Programa (pelo zip portátil) | Na pasta onde você extraiu, em qualquer disco |
| Perfis e configurações | Na pasta do programa ou em `%AppData%\DS4Windows` (você escolhe na primeira vez) |

> **Por que o instalador não deixa escolher a pasta?** O VIIPER e o DS4Windows são registrados para abrir junto com o Windows com permissão de administrador. Em `Program Files`, só o administrador consegue alterar esses arquivos, então nenhum outro programa consegue trocá-los por algo malicioso. Quer usar outro disco? Use o **zip portátil**.

**Desinstalar:** em *Configurações → Aplicativos → Aplicativos instalados → DS4Windows BR → Desinstalar*. Remove o programa e o VIIPER. Seus perfis e configurações ficam, a não ser que você marque **Apagar também meus perfis e configurações**. Os drivers compartilhados (USB-IP e HidHide, que outros programas podem usar) continuam instalados; se quiser tirar, cada um tem a própria entrada em *Aplicativos instalados*.

## Começando a jogar

- **Na maioria dos jogos**, use **Xbox 360** como controle emulado no perfil. É o que tem mais compatibilidade.
- **Para a resposta nativa do DualSense** (hápticos e gatilhos adaptáveis em jogos compatíveis), escolha **DualSense** como saída.
- **Jogando pela Steam?** Desative o Steam Input naquele jogo para não ter entrada dupla. O HidHide também ajuda nisso.

## Compatibilidade de controles

**Controles físicos:** DualShock 4, DualSense, DualSense Edge, DualShock 3, Switch Pro, Joy-Con, Switch 2 Pro e Joy-Con 2, além de controles compatíveis (clones de DS4, por exemplo).

**Controles emulados:** Xbox 360, Xbox One / Series, DualShock 4, DualSense, DualSense Edge e Switch 2 Pro.

Os recursos dependem do controle e da conexão. Hápticos avançados e gatilhos adaptáveis também dependem de o jogo dar suporte.

## Suporte, código e licença

- [Abra uma issue](https://github.com/dichav4/DS4Windows-BR/issues) para bugs e sugestões. Diga a versão do DS4Windows BR, a versão do Windows, o modelo do controle, se é USB ou Bluetooth, e o passo a passo do problema.
- [Notas de cada versão](https://github.com/dichav4/DS4Windows-BR/releases)

O DS4Windows BR é mantido por [dichav4](https://github.com/dichav4) e é baseado no
**[DS4Windows do hbashton](https://github.com/hbashton/DS4Windows)**, que continua o trabalho de
Jays2Kings, Ryochan7, schmaldeo e da comunidade do DS4Windows, com agradecimentos ao VIIPER, HidHide e usbip-win2.
Veja [contributors.txt](contributors.txt) e [NOTICE.txt](NOTICE.txt).

Distribuído sob a licença [GPL-3.0](LICENSE.txt). O código-fonte completo está neste repositório.

---

<a id="english"></a>

## English

**DS4Windows BR** is a Brazilian Portuguese edition of DS4Windows. It follows your Windows language, so on an English system it opens in English (you can also switch it in Settings).

**Highlights:** live 3D controller view on the Overview page (gyro and touch responsive), battery history with time-left estimate and low/full charge notices, redesigned interface with settings search (**Ctrl+K**), plus everything DS4Windows already does: remapping, per-game Auto Profiles, gyro aiming, Trigger Lab and audio haptics.

**Install:** run [DS4Windows-BR-Setup-x64.exe](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/DS4Windows-BR-Setup-x64.exe) (recommended: installs the app, VIIPER and USB-IP in one go). Portable option: download [DS4Windows-BR-x64.zip](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/DS4Windows-BR-x64.zip), extract the whole folder, run `DS4Windows.exe` and accept the **VIIPER** setup (virtual controller). Windows 10/11 x64; .NET, VIIPER and USB-IP are included.

**What gets installed:** [VIIPER](https://github.com/hbashton/VIIPER) creates the virtual controller games see and only listens on this PC (`127.0.0.1`); [usbip-win2](https://github.com/vadimgrn/usbip-win2) is the Windows driver VIIPER uses to attach it as a USB device; [HidHide](https://github.com/nefarius/HidHide) (optional) hides the physical controller to avoid double input; [FakerInput](https://github.com/Ryochan7/FakerInput) (optional) adds a virtual keyboard and mouse. The installer puts everything in `C:\Program Files\DS4Windows`, a folder only administrators can change, because VIIPER starts with Windows. Use the portable zip for any other drive.

Based on **[hbashton/DS4Windows](https://github.com/hbashton/DS4Windows)**. Licensed under [GPL-3.0](LICENSE.txt).
