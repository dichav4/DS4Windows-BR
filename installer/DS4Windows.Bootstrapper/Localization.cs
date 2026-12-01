using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace DS4Windows.Bootstrapper
{
    // DS4Windows BR: the installer follows the Windows display language like
    // the app does. Texts are written in English; on a Portuguese Windows they
    // are swapped for the pt-BR text below (unknown texts stay in English).
    internal static class L
    {
        internal static readonly bool Portuguese =
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt";

        private static readonly Regex StatusSuffix =
            new Regex(@"^(?<text>.*?)(?<code> \(0x[0-9A-Fa-f]{8}\))$", RegexOptions.Singleline);

        private static readonly Dictionary<string, string> Pt = new Dictionary<string, string>
        {
            // Window
            ["DS4Windows BR Setup"] = "Instalação do DS4Windows BR",
            ["Standard x64 setup"] = "Instalação padrão x64",
            ["DS4Windows BR Uninstall"] = "Desinstalação do DS4Windows BR",
            ["Standard x64 uninstall"] = "Desinstalação padrão x64",
            ["Checking this PC…"] = "Verificando este PC…",
            ["DS4Windows, VIIPER, and USB-IP are being inspected."] = "Conferindo o DS4Windows, o VIIPER e o USB-IP.",
            ["Ready to install"] = "Pronto para instalar",
            ["Installation status"] = "Situação da instalação",
            ["Options"] = "Opções",
            ["Create a desktop shortcut"] = "Criar atalho na área de trabalho",
            ["Install HidHide (recommended — prevents double input)"] = "Instalar o HidHide (recomendado — evita entrada dupla)",
            ["Optional system driver. Existing healthy installations are left unchanged."] = "Driver opcional. Se já estiver instalado e funcionando, nada é alterado.",
            ["Install FakerInput (virtual keyboard and mouse)"] = "Instalar o FakerInput (teclado e mouse virtuais)",
            ["Useful for profiles that send keyboard or mouse input to elevated games."] = "Útil para perfis que mandam teclado ou mouse para jogos abertos como administrador.",
            ["Installs to C:\\Program Files\\DS4Windows (VIIPER goes in its VIIPER subfolder). Profiles, settings, logs, and user-created files are preserved during updates and repairs."] =
                "Instala em C:\\Program Files\\DS4Windows (o VIIPER fica na subpasta VIIPER). Perfis, configurações, logs e arquivos criados por você são mantidos em atualizações e reparos.",
            ["Setup repairs the reserved RunVIIPER and RunDS4Windows startup tasks after backing up any existing definitions."] =
                "A instalação recria as tarefas de inicialização RunVIIPER e RunDS4Windows, guardando um backup das que já existirem.",
            ["The app itself: reads your controller and applies your profiles."] = "O programa em si: lê o seu controle e aplica os seus perfis.",
            ["Creates the virtual controller (Xbox 360, DualSense…) that games see. It only talks to this PC (127.0.0.1), so Windows Firewall may ask once."] =
                "Cria o controle virtual (Xbox 360, DualSense…) que os jogos enxergam. Só conversa com este PC (127.0.0.1), por isso o Firewall do Windows pode perguntar uma vez.",
            ["Windows driver that VIIPER uses to plug that virtual controller in as if it were a USB device. Nothing is sent to the internet."] =
                "Driver do Windows que o VIIPER usa para \"plugar\" esse controle virtual como se fosse USB. Nada é enviado para a internet.",
            ["Cancel"] = "Cancelar",
            ["Install"] = "Instalar",
            ["Preparing installation…"] = "Preparando a instalação…",
            ["Building a safe installation plan"] = "Montando um plano de instalação seguro",
            ["DS4Windows Setup requests administrator permission once, closes only recognized DS4Windows and VIIPER processes, and will not replace a live USB driver across an unsafe reboot boundary."] =
                "A instalação pede permissão de administrador uma vez só, fecha apenas o DS4Windows e o VIIPER e nunca troca um driver USB em uso sem reiniciar com segurança.",
            ["Preparing removal…"] = "Preparando a desinstalação…",
            ["Building a safe removal plan"] = "Montando um plano de desinstalação seguro",
            ["Uninstall requests administrator permission once and closes only recognized DS4Windows and VIIPER processes. The shared USB-IP and HidHide drivers stay installed."] =
                "A desinstalação pede permissão de administrador uma vez só e fecha apenas o DS4Windows e o VIIPER. Os drivers compartilhados USB-IP e HidHide continuam instalados.",
            ["Removing DS4Windows BR"] = "Removendo o DS4Windows BR",
            ["Removing VIIPER"] = "Removendo o VIIPER",
            ["Cleaning up leftover files"] = "Limpando os arquivos que sobraram",
            ["Finishing removal"] = "Finalizando a desinstalação",
            ["DS4Windows is ready"] = "O DS4Windows BR está pronto",
            ["Installation and verification completed successfully."] = "Instalação concluída e verificada com sucesso.",
            ["Launch DS4Windows"] = "Abrir o DS4Windows BR",
            ["Finish"] = "Concluir",
            ["Restart required"] = "É preciso reiniciar",
            ["USB-IP was installed or repaired safely. Restart Windows to activate the verified driver, then DS4Windows and VIIPER will start automatically."] =
                "O USB-IP foi instalado ou reparado. Reinicie o Windows para ativar o driver; depois o DS4Windows e o VIIPER abrem sozinhos.",
            ["Restart later"] = "Reiniciar depois",
            ["Restart now"] = "Reiniciar agora",
            ["Setup needs attention"] = "A instalação precisa de atenção",
            ["Open log"] = "Abrir log",
            ["Copy diagnostics"] = "Copiar diagnóstico",
            ["Retry"] = "Tentar de novo",
            ["Close"] = "Fechar",

            // Confirmation modes
            ["Update DS4Windows"] = "Atualizar o DS4Windows BR",
            ["A managed DS4Windows installation was found. Only package-owned files will be replaced."] =
                "Já existe um DS4Windows instalado. Só os arquivos do programa serão substituídos.",
            ["Update"] = "Atualizar",
            ["Repair DS4Windows"] = "Reparar o DS4Windows BR",
            ["This version is already installed. Setup will verify and repair its managed components."] =
                "Esta versão já está instalada. A instalação vai conferir e reparar os componentes.",
            ["Repair"] = "Reparar",
            ["Uninstall DS4Windows"] = "Desinstalar o DS4Windows BR",
            ["DS4Windows and the VIIPER it installed will be removed. The shared USB-IP and HidHide drivers stay, because other programs may use them; each one has its own entry in Installed apps."] =
                "O DS4Windows e o VIIPER instalado por ele serão removidos. Os drivers compartilhados USB-IP e HidHide ficam, porque outros programas podem usar; cada um tem a própria entrada em Aplicativos instalados.",
            ["Your data"] = "Seus dados",
            ["Will be removed"] = "Será removido",
            ["Stays installed"] = "Continua instalado",
            ["based on DS4Windows by hbashton"] = "baseado no DS4Windows do hbashton",
            ["Also delete my profiles and settings"] = "Apagar também meus perfis e configurações",
            ["Deletes the DS4Windows folder in your AppData and anything left in C:\\Program Files\\DS4Windows. You will lose all your profiles, mappings, and settings, and this cannot be undone. Leave it unchecked if you plan to install DS4Windows again."] =
                "Apaga a pasta DS4Windows do seu AppData e o que sobrar em C:\\Program Files\\DS4Windows. Você perde todos os seus perfis, mapeamentos e configurações, e não dá para desfazer. Deixe desmarcado se pretende instalar o DS4Windows de novo.",
            ["Prefer not to install, or want it on another drive?"] = "Prefere não instalar, ou quer em outro disco?",
            ["Download the portable version (zip)"] = "Baixe a versão portátil (zip)",
            ["Uninstall"] = "Desinstalar",
            ["Install DS4Windows"] = "Instalar o DS4Windows BR",
            ["Everything needed for a standard x64 installation is included and works offline."] =
                "Tudo o que é preciso já vem incluído e funciona sem internet.",
            ["Ready"] = "Pronto",
            ["Will install or repair"] = "Será instalado ou reparado",
            ["Will verify before changing"] = "Será conferido antes de mudar",
            ["Installed"] = "Instalado",
            ["Will install"] = "Será instalado",

            // Progress
            ["Removing DS4Windows…"] = "Removendo o DS4Windows BR…",
            ["Installing DS4Windows…"] = "Instalando o DS4Windows BR…",
            ["Administrator permission is requested once"] = "A permissão de administrador é pedida uma vez só",
            ["Closing running DS4Windows and VIIPER processes"] = "Fechando o DS4Windows e o VIIPER abertos",
            ["Installing DS4Windows"] = "Instalando o DS4Windows BR",
            ["Verifying VIIPER and USB-IP"] = "Conferindo o VIIPER e o USB-IP",
            ["Installing optional HidHide"] = "Instalando o HidHide (opcional)",
            ["Installing optional FakerInput"] = "Instalando o FakerInput (opcional)",
            ["Verifying installation"] = "Conferindo a instalação",

            // Complete / restart
            ["Installation completed. Automatic startup could not be configured. You can launch DS4Windows now; run Repair to retry startup setup."] =
                "Instalação concluída, mas não deu para configurar a inicialização automática. Você já pode abrir o DS4Windows; rode o Reparar para tentar de novo.",
            ["DS4Windows was removed"] = "O DS4Windows BR foi removido",
            ["Profiles, settings, and shared system drivers were preserved."] = "Perfis, configurações e drivers compartilhados do sistema foram mantidos.",
            ["If you want, you can uninstall USB-IP and HidHide in Settings > Apps > Installed apps, just like DS4Windows BR."] =
                "Se quiser, dá para desinstalar o USB-IP e o HidHide em Configurações > Aplicativos > Aplicativos instalados, igual ao DS4Windows BR.",
            ["Your profiles and settings were deleted. The shared system drivers (USB-IP and HidHide) were kept."] =
                "Seus perfis e configurações foram apagados. Os drivers compartilhados do sistema (USB-IP e HidHide) foram mantidos.",
            ["Windows must restart before setup can safely continue. Setup will resume after you sign in."] =
                "O Windows precisa reiniciar para a instalação continuar com segurança. Ela continua sozinha depois que você entrar.",
            [" Automatic startup could not be configured. Run Repair after restarting to retry it."] =
                " Não deu para configurar a inicialização automática. Rode o Reparar depois de reiniciar.",
            ["Windows could not start the restart automatically. Restart manually; setup will resume after you sign in."] =
                "O Windows não conseguiu reiniciar sozinho. Reinicie manualmente; a instalação continua depois que você entrar.",
            ["\r\n\r\nWindows could not access the clipboard. Use Open log instead."] =
                "\r\n\r\nO Windows não liberou a área de transferência. Use Abrir log.",

            // Failures
            ["Another DS4Windows installation or repair is already running. Close it, then choose Retry."] =
                "Já tem outra instalação ou reparo do DS4Windows rodando. Feche ela e clique em Tentar de novo.",
            ["Another setup or repair still owns the installation resources. Let it finish or close its setup window, then choose Retry. See the setup logs if no other setup is visible."] =
                "Outra instalação ainda está usando os arquivos. Espere ela terminar ou feche a janela dela e clique em Tentar de novo. Se nenhuma outra aparecer, veja os logs.",
            ["Setup could not inspect the current installation."] = "Não deu para verificar a instalação atual.",
            ["Setup could not create a safe installation plan."] = "Não deu para montar um plano de instalação seguro.",
            ["Setup did not complete."] = "A instalação não foi concluída.",
            ["Want to know what each part is and where it comes from?"] = "Quer saber o que é cada parte e de onde ela vem?",
            ["See the details on GitHub"] = "Veja os detalhes no GitHub",
            ["DS4Windows installed, but VIIPER/USB-IP did not pass the final post-upgrade health check."] =
                "O DS4Windows foi instalado, mas o VIIPER/USB-IP não passou na verificação final.",
        };

        internal static string T(string text)
        {
            if (!Portuguese || string.IsNullOrEmpty(text)) return text;
            if (Pt.TryGetValue(text, out var translated)) return translated;
            var match = StatusSuffix.Match(text);
            if (match.Success && Pt.TryGetValue(match.Groups["text"].Value, out translated))
                return translated + match.Groups["code"].Value;
            return text;
        }

        // Translates every fixed text that comes from the XAML.
        internal static void Localize(DependencyObject root)
        {
            if (!Portuguese) return;
            if (root is Window window) window.Title = T(window.Title);
            // A TextBlock made of several runs (e.g. with a link) keeps its
            // inlines; each run is translated on its own instead.
            if (root is TextBlock block && !(block.Inlines.Count > 1)) block.Text = T(block.Text);
            if (root is System.Windows.Documents.Run run) run.Text = T(run.Text);
            if (root is ContentControl control && control.Content is string content) control.Content = T(content);
            // Copy first: changing a Run's text edits the parent's inline list.
            var children = new List<object>();
            foreach (var child in LogicalTreeHelper.GetChildren(root)) children.Add(child);
            foreach (var child in children)
            {
                if (child is DependencyObject element) Localize(element);
            }
        }
    }
}
