<div align="center">

# DS4Windows BR

### DS4Windows em português, com melhorias e customizações

Use controles de PlayStation (DualShock 4, DualSense e compatíveis) no PC,
emulando um controle de Xbox 360 ou de PS4 nos jogos.

[**⬇️ Baixar a última versão**](https://github.com/dichav4/DS4Windows-BR/releases/latest)

*[English version below](#english)*

</div>

---

## O que tem de diferente

- **Tudo em português (pt-BR)**: o idioma segue o do Windows; dá para trocar para inglês nas Configurações.
- **Controle 3D em tempo real** na Visão geral: acompanha o giroscópio, os botões afundam,
  L2/R2 descem conforme a pressão, o touchpad afunda no clique e os analógicos no L3/R3.
- **Vibração visível**: o controle 3D treme junto com a vibração do jogo e pode mostrar os
  motores girando (botão no canto do 3D). Tela cheia com dois cliques.
- **Barra de luz** com brilho real na cor do perfil.
- **Bateria**: histórico dos últimos dias, estimativa de duração, aviso de bateria fraca
  e aviso de carga completa.
- **Interface redesenhada**: menu agrupado, busca de configurações (**Ctrl+K**),
  barra de status e dicas de conexão.
- **Trigger Lab** e textos que estavam faltando traduzidos.

## Como instalar

1. Vá em [**Releases**](https://github.com/dichav4/DS4Windows-BR/releases/latest) e baixe o `DS4Windows_..._x64.zip`.
2. Extraia numa pasta fixa (por exemplo `Documentos\DS4Windows`) e abra o `DS4Windows.exe`.
3. Na primeira vez, o app pede para configurar o **VIIPER** (o controle virtual).
   Clique em **Instalar / Reparar** e aceite a permissão de administrador.
   Se pedir para reiniciar o Windows, reinicie e abra o app de novo.
4. Conecte o controle por cabo USB ou Bluetooth e clique em **Iniciar**.

**Requisitos:** Windows 10 ou 11 (64 bits). Não precisa instalar .NET nem mais nada:
o zip já leva tudo, inclusive o VIIPER e o driver USB-IP.

> Durante a instalação do VIIPER o Windows reinicia as portas USB por alguns segundos
> (LEDs RGB da placa-mãe podem apagar até reiniciar). O Firewall também pode pedir
> permissão: o VIIPER só conversa com o próprio PC.

## Créditos

Este projeto é um fork do **[DS4Windows do hbashton](https://github.com/hbashton/DS4Windows)**,
que continua o trabalho de Jays2Kings, Ryochan7 e schmaldeo. Todo o mérito da base é deles;
veja [contributors.txt](contributors.txt).

Licença: **GPL-3.0** (veja [LICENSE.txt](LICENSE.txt)). O código-fonte completo está neste repositório.

---

<a id="english"></a>

## English

**DS4Windows BR** is a Brazilian Portuguese edition of DS4Windows with extra improvements.
The app follows your Windows language, so on an English Windows it opens in English
(you can also change it in Settings).

**What's new:** live 3D controller view (gyro, pressed buttons, analog triggers, touchpad
and stick clicks, rumble with visible motors, fullscreen on double-click), realistic light bar
glow, battery history with low/full charge notices, redesigned interface with settings search
(**Ctrl+K**), and more translations.

**Install:** download the latest file from
[Releases](https://github.com/dichav4/DS4Windows-BR/releases/latest), extract it, run
`DS4Windows.exe`, and accept the **VIIPER** setup (virtual controller) when asked. Requires
Windows 10/11 x64; everything else (.NET, VIIPER, USB-IP) is included in the zip.

Based on **[hbashton/DS4Windows](https://github.com/hbashton/DS4Windows)**. Licensed under GPL-3.0.
