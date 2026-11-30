using DS4WinWPF.Translations;
using System.Windows;
using System.Windows.Input;

namespace DS4WinWPF.DS4Forms
{
    public enum ViiperSetupPromptDecision
    {
        NotNow,
        InstallStandard,
        InstallPortable,
    }

    public partial class ViiperSetupPrompt : Window
    {
        private readonly bool mandatoryRepairRequired;

        public ViiperSetupPromptDecision Decision { get; private set; } =
            ViiperSetupPromptDecision.NotNow;

        public bool SuppressFuturePrompts =>
            suppressPromptCheck.IsChecked == true;

        public bool ExitApplicationRequested => false;

        public ViiperSetupPrompt(string currentStatus,
            string existingViiperPath, bool citrixUsbMonitorConflict = false,
            bool verifiedUpdateRequired = false,
            bool usbipReplacementRequired = false,
            bool mandatoryRepairRequired = false)
        {
            this.mandatoryRepairRequired = mandatoryRepairRequired ||
                verifiedUpdateRequired;
            InitializeComponent();
            statusText.Text = currentStatus;

            if (citrixUsbMonitorConflict)
            {
                headingText.Text = Tr.S("Viiper.PausedForSafety", "VIIPER paused for system safety");
                summaryText.Text =
                    Tr.S("Viiper.CitrixActive", "A conflicting Citrix USB monitor is active.");
                requirementsText.Text =
                    Tr.S("Viiper.CitrixSteps", "• Disable Citrix generic USB redirection only\n• Restart Windows before VIIPER starts again");
                installButton.Content = Tr.S("Viiper.DisableUsbMonitor", "Disable conflicting USB monitor");
                installPortableButton.Visibility = Visibility.Collapsed;
                portableWarningPanel.Visibility = Visibility.Collapsed;
                suppressPromptCheck.Visibility = Visibility.Collapsed;
                notNowButton.Content = Tr.S("Viiper.ContinueWithout", "Continue without virtual output");
                closeButton.ToolTip = Tr.S("Viiper.ContinueWithout", "Continue without virtual output");
                return;
            }

            if (!string.IsNullOrWhiteSpace(existingViiperPath))
            {
                existingViiperPathText.Text = existingViiperPath;
                existingViiperPanel.Visibility = Visibility.Visible;
            }

            if (verifiedUpdateRequired)
            {
                headingText.Text = usbipReplacementRequired
                    ? Tr.S("Viiper.UsbipMustReplace", "USB-IP version must be replaced")
                    : Tr.S("Viiper.VerificationFailed", "VIIPER verification failed");
                summaryText.Text = usbipReplacementRequired
                    ? currentStatus
                    : Tr.S("Viiper.Mismatch", "The installed VIIPER does not match this DS4Windows package.");
                requirementsHeadingText.Text = Tr.S("Viiper.VerifiedUpdateRequired", "Verified update required");
                requirementsText.Text = usbipReplacementRequired
                    ? Tr.S("Viiper.UsbipReplaceSteps", "• Install and verify bundled VIIPER 0.1.9-rc4.6.6\n• Safely remove the unsupported USB-IP package\n• Restart, then finish installing USB-IP 0.9.7.7")
                    : Tr.S("Viiper.UpdateSteps", "• Install the exact bundled VIIPER build\n• Keep your existing installation location\n• The unverified backend will not be started");
                installButton.Content = usbipReplacementRequired
                    ? Tr.S("Viiper.RepairBoth", "Repair VIIPER + USB-IP")
                    : Tr.S("Viiper.InstallRepair", "Install / Repair");
                installPortableButton.Content =
                    Tr.S("Viiper.KeepPortable", "Keep DS4Windows portable");
                existingViiperPanel.Visibility = Visibility.Collapsed;
                suppressPromptCheck.Visibility = Visibility.Collapsed;
                notNowButton.Content = Tr.S("Viiper.ContinueWithout", "Continue without virtual output");
                closeButton.ToolTip = Tr.S("Viiper.ContinueWithout", "Continue without virtual output");
            }
            else if (this.mandatoryRepairRequired)
            {
                headingText.Text = Tr.S("Viiper.SetupRequired", "VIIPER setup required");
                summaryText.Text = currentStatus;
                requirementsHeadingText.Text = Tr.S("Viiper.RequiredBeforeRun", "Required before DS4Windows can run");
                requirementsText.Text =
                    Tr.S("Viiper.RequiredSteps", "• Install the bundled VIIPER 0.1.9-rc4.6.6 build\n• Install and verify USB-IP 0.9.7.7\n• Start DS4Windows only after the runtime probe passes");
                installButton.Content = Tr.S("Viiper.InstallRepair", "Install / Repair");
                installPortableButton.Content = Tr.S("Viiper.KeepPortable", "Keep DS4Windows portable");
                suppressPromptCheck.Visibility = Visibility.Collapsed;
                notNowButton.Content = Tr.S("Viiper.ContinueWithout", "Continue without virtual output");
                closeButton.ToolTip = Tr.S("Viiper.ContinueWithout", "Continue without virtual output");
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender,
            MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            Decision = ViiperSetupPromptDecision.InstallStandard;
            DialogResult = true;
        }

        private void InstallPortableButton_Click(object sender,
            RoutedEventArgs e)
        {
            Decision = ViiperSetupPromptDecision.InstallPortable;
            DialogResult = true;
        }

        private void NotNowButton_Click(object sender, RoutedEventArgs e)
        {
            Decision = ViiperSetupPromptDecision.NotNow;
            DialogResult = false;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Decision = ViiperSetupPromptDecision.NotNow;
            DialogResult = false;
        }
    }
}
