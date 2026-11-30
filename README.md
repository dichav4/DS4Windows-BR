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

<!-- Print da Visão geral: salvar em docs/images/visao-geral.png e tirar este comentário.
<p align="center">
  <img src="docs/images/visao-geral.png" alt="DS4Windows BR com um controle conectado na Visão geral" width="860">
</p>
-->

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
| [**DS4Windows-BR-x64.zip**](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/DS4Windows-BR-x64.zip) | O programa completo. Extraia a pasta **inteira** num lugar fixo (por exemplo `Documentos\DS4Windows`) e abra o `DS4Windows.exe`. |
| [SHA256SUMS.txt](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/SHA256SUMS.txt) | Para conferir se o zip baixou certinho (veja abaixo). |
| Source code (zip) | Código-fonte da versão, na página da [release](https://github.com/dichav4/DS4Windows-BR/releases/latest). |

**Primeira vez:**

1. Abra o `DS4Windows.exe`. Ele pede para configurar o **VIIPER** (o controle virtual): clique em **Instalar / Reparar** e aceite a permissão de administrador.
2. Se o Windows pedir para reiniciar, reinicie e abra o app de novo.
3. Conecte o controle por cabo USB ou Bluetooth e clique em **Iniciar**.

> Durante a instalação do USB-IP o Windows reinicia as portas USB por alguns segundos
> (LEDs RGB da placa-mãe podem apagar até reiniciar o PC). O Firewall também pode pedir
> permissão: o VIIPER só conversa com o próprio computador.

**Conferir o download (opcional):** no PowerShell, dentro da pasta do download:

```powershell
Get-FileHash .\DS4Windows-BR-x64.zip -Algorithm SHA256
```

O código que aparecer tem que ser igual ao do `SHA256SUMS.txt`.

**Atualizando?** O próprio app avisa quando sai versão nova. Feche o DS4Windows, faça backup dos seus perfis e extraia a versão nova por cima da mesma pasta. Os perfis e os drivers que já estão funcionando continuam valendo. Os pacotes ainda não são assinados digitalmente, então o Windows pode mostrar um aviso na primeira vez.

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

**Install:** download [DS4Windows-BR-x64.zip](https://github.com/dichav4/DS4Windows-BR/releases/latest/download/DS4Windows-BR-x64.zip), extract the whole folder, run `DS4Windows.exe` and accept the **VIIPER** setup (virtual controller). Windows 10/11 x64; .NET, VIIPER and USB-IP are included.

Based on **[hbashton/DS4Windows](https://github.com/hbashton/DS4Windows)**. Licensed under [GPL-3.0](LICENSE.txt).
