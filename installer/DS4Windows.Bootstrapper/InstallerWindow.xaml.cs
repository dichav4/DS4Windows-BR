using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using WixToolset.BootstrapperApplicationApi;

namespace DS4Windows.Bootstrapper
{
    public partial class InstallerWindow : Window
    {
        private readonly InstallerApplication? application;
        private bool Preview => application == null;
        private InstallerMode mode;
        private bool applying;

        internal InstallerWindow(InstallerApplication? application)
        {
            this.application = application;
            InitializeComponent();
            ApplyWindowsTheme();
            L.Localize(this);
            Closing += (_, e) =>
            {
                if (applying) e.Cancel = true;
            };
            if (application != null) Closed += (_, __) => application.OnWindowClosed();
        }

        internal void ShowConfirmation(InstallerMode detectedMode, IReadOnlyDictionary<string, PackageState> packages, bool infrastructureHealthy)
        {
            mode = detectedMode;
            HidePages();
            ConfirmationPage.Visibility = Visibility.Visible;
            OptionsCard.Visibility = Visibility.Visible;
            RemoveDataCard.Visibility = Visibility.Collapsed;
            PortableNote.Visibility = Visibility.Visible;
            InstallLocationNote.Visibility = Visibility.Visible;
            StartupTasksNote.Visibility = Visibility.Visible;
            Title = L.T("DS4Windows BR Setup");
            HeaderSubtitle.Text = L.T("Standard x64 setup");
            applying = false;

            switch (mode)
            {
                case InstallerMode.Update:
                    ModeTitle.Text = L.T("Update DS4Windows");
                    ModeDescription.Text = L.T("A managed DS4Windows installation was found. Only package-owned files will be replaced.");
                    ActionButton.Content = L.T("Update");
                    break;
                case InstallerMode.Repair:
                    ModeTitle.Text = L.T("Repair DS4Windows");
                    ModeDescription.Text = L.T("This version is already installed. Setup will verify and repair its managed components.");
                    ActionButton.Content = L.T("Repair");
                    break;
                case InstallerMode.Uninstall:
                    ModeTitle.Text = L.T("Uninstall DS4Windows");
                    ModeDescription.Text = L.T("DS4Windows and the VIIPER it installed will be removed. The shared USB-IP and HidHide drivers stay, because other programs may use them; each one has its own entry in Installed apps.");
                    ActionButton.Content = L.T("Uninstall");
                    OptionsCard.Visibility = Visibility.Collapsed;
                    RemoveDataCard.Visibility = Visibility.Visible;
                    PortableNote.Visibility = Visibility.Collapsed;
                    // Install-only notes would read wrong on the uninstall screen.
                    InstallLocationNote.Visibility = Visibility.Collapsed;
                    StartupTasksNote.Visibility = Visibility.Collapsed;
                    Title = L.T("DS4Windows BR Uninstall");
                    HeaderSubtitle.Text = L.T("Standard x64 uninstall");
                    break;
                default:
                    ModeTitle.Text = L.T("Install DS4Windows");
                    ModeDescription.Text = L.T("Everything needed for a standard x64 installation is included and works offline.");
                    ActionButton.Content = L.T("Install");
                    break;
            }

            Ds4Status.Text = PackageStatus(packages, "DS4WindowsMsi");
            ViiperStatus.Text = infrastructureHealthy ? L.T("Ready") : L.T("Will install or repair");
            UsbipStatus.Text = infrastructureHealthy ? L.T("Ready") : L.T("Will verify before changing");
            if (mode == InstallerMode.Uninstall)
            {
                Ds4Status.Text = L.T("Will be removed");
                ViiperStatus.Text = L.T("Will be removed");
                UsbipStatus.Text = L.T("Stays installed");
            }
        }

        internal void ShowPlanning()
        {
            HidePages();
            ProgressPage.Visibility = Visibility.Visible;
            bool removing = mode == InstallerMode.Uninstall;
            ProgressTitle.Text = removing ? L.T("Preparing removal…") : L.T("Preparing installation…");
            ProgressDetail.Text = removing ? L.T("Building a safe removal plan") : L.T("Building a safe installation plan");
            ProgressNote.Text = removing
                ? L.T("Uninstall requests administrator permission once and closes only recognized DS4Windows and VIIPER processes. The shared USB-IP and HidHide drivers stay installed.")
                : L.T("DS4Windows Setup requests administrator permission once, closes only recognized DS4Windows and VIIPER processes, and will not replace a live USB driver across an unsafe reboot boundary.");
            OverallProgress.IsIndeterminate = true;
            applying = true;
        }

        internal void ShowApplying()
        {
            OverallProgress.IsIndeterminate = false;
            ProgressTitle.Text = mode == InstallerMode.Uninstall ? L.T("Removing DS4Windows…") : L.T("Installing DS4Windows…");
            ProgressDetail.Text = L.T("Administrator permission is requested once");
        }

        internal void SetCurrentPackage(string packageId)
        {
            if (mode == InstallerMode.Uninstall)
            {
                switch (packageId)
                {
                    case "CloseRunningApplications":
                    case "CloseRunningApplicationsForUninstall": ProgressDetail.Text = L.T("Closing running DS4Windows and VIIPER processes"); break;
                    case "DS4WindowsMsi": ProgressDetail.Text = L.T("Removing DS4Windows BR"); break;
                    case "ViiperUsbipSetup":
                    case "ViiperUsbipUninstall": ProgressDetail.Text = L.T("Removing VIIPER"); break;
                    case "PostUninstallCleanup": ProgressDetail.Text = L.T("Cleaning up leftover files"); break;
                    default: ProgressDetail.Text = L.T("Finishing removal"); break;
                }
                return;
            }

            switch (packageId)
            {
                case "CloseRunningApplications": ProgressDetail.Text = L.T("Closing running DS4Windows and VIIPER processes"); break;
                case "DS4WindowsMsi": ProgressDetail.Text = L.T("Installing DS4Windows"); break;
                case "ViiperUsbipSetup": ProgressDetail.Text = L.T("Verifying VIIPER and USB-IP"); break;
                case "HidHide": ProgressDetail.Text = L.T("Installing optional HidHide"); break;
                case "FakerInput": ProgressDetail.Text = L.T("Installing optional FakerInput"); break;
                default: ProgressDetail.Text = L.T("Verifying installation"); break;
            }
        }

        internal void ShowInstallerBusyRetry(int attempt, int maximumRetries)
        {
            ProgressDetail.Text = L.Portuguese
                ? L.T("Outra instalação está ocupada; tentando de novo (") + attempt + L.T(" de ") + maximumRetries + L.T(")")
                : "Another setup or repair is busy; retrying safely (" + attempt + " of " + maximumRetries + ")";
        }

        internal void SetProgress(int percent)
        {
            OverallProgress.Value = Math.Max(0, Math.Min(100, percent));
            ProgressPercent.Text = percent + "%";
        }

        internal void ShowComplete(LaunchAction action, bool startupWarning = false)
        {
            HidePages();
            CompletePage.Visibility = Visibility.Visible;
            LaunchCheckBox.Visibility = Visibility.Visible;
            applying = false;
            CompleteTitle.Text = L.T("DS4Windows is ready");
            CompleteDescription.Text = startupWarning
                ? L.T("Installation completed. Automatic startup could not be configured. You can launch DS4Windows now; run Repair to retry startup setup.")
                : L.T("Installation and verification completed successfully.");
            if (action == LaunchAction.Uninstall)
            {
                CompleteTitle.Text = L.T("DS4Windows was removed");
                CompleteDescription.Text = RemoveUserDataCheckBox.IsChecked == true
                    ? L.T("Your profiles and settings were deleted. The shared system drivers (USB-IP and HidHide) were kept.") + " " + L.T("If you want, you can uninstall USB-IP and HidHide in Settings > Apps > Installed apps, just like DS4Windows BR.")
                    : L.T("Profiles, settings, and shared system drivers were preserved.") + " " + L.T("If you want, you can uninstall USB-IP and HidHide in Settings > Apps > Installed apps, just like DS4Windows BR.");
                LaunchCheckBox.Visibility = Visibility.Collapsed;
            }
        }

        internal void ShowRestart(bool startupWarning = false)
        {
            HidePages();
            RestartPage.Visibility = Visibility.Visible;
            RestartDescription.Text = L.T("Windows must restart before setup can safely continue. Setup will resume after you sign in.");
            if (startupWarning)
                RestartDescription.Text += L.T(" Automatic startup could not be configured. Run Repair after restarting to retry it.");
            RestartNowButton.IsEnabled = true;
            applying = false;
        }

        internal void ShowFailure(string message)
        {
            HidePages();
            FailurePage.Visibility = Visibility.Visible;
            FailureMessage.Text = L.T(message);
            applying = false;
        }

        private void Action_Click(object sender, RoutedEventArgs e)
        {
            var action = mode == InstallerMode.Uninstall ? LaunchAction.Uninstall :
                         mode == InstallerMode.Repair ? LaunchAction.Repair : LaunchAction.Install;
            if (Preview) { PreviewRun(); return; }
            application!.Begin(action, DesktopShortcutCheckBox.IsChecked == true,
                HidHideCheckBox.IsChecked == true, FakerInputCheckBox.IsChecked == true,
                RemoveUserDataCheckBox.IsChecked == true);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) { if (Preview) Close(); else application!.Close(1223); }
        private void CloseFailure_Click(object sender, RoutedEventArgs e) { if (Preview) Close(); else application!.CloseWithCurrentResult(); }
        private void Retry_Click(object sender, RoutedEventArgs e) { HidePages(); DetectingPage.Visibility = Visibility.Visible; if (Preview) PreviewDetect(); else application!.Retry(); }
        private void OpenLog_Click(object sender, RoutedEventArgs e) { if (!Preview) application!.OpenLog(); }
        private void CopyDiagnostics_Click(object sender, RoutedEventArgs e)
        {
            try { if (!Preview) Clipboard.SetText(application!.Diagnostics()); }
            catch
            {
                FailureMessage.Text += L.T("\r\n\r\nWindows could not access the clipboard. Use Open log instead.");
            }
        }
        private void RestartLater_Click(object sender, RoutedEventArgs e) { if (Preview) Close(); else application!.Close(3010); }
        private void RestartNow_Click(object sender, RoutedEventArgs e)
        {
            if (Preview) { Close(); return; }
            if (application!.RestartWindows())
            {
                application.Close(3010);
            }
            else
            {
                RestartDescription.Text = L.T("Windows could not start the restart automatically. Restart manually; setup will resume after you sign in.");
                RestartNowButton.IsEnabled = false;
            }
        }
        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            if (LaunchCheckBox.Visibility == Visibility.Visible && LaunchCheckBox.IsChecked == true && !Preview) application!.LaunchDs4Windows();
            if (Preview) Close(); else application!.Close();
        }

        private void Link_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            }
            catch { }
            e.Handled = true;
        }

        private void HidePages()
        {
            DetectingPage.Visibility = Visibility.Collapsed;
            ConfirmationPage.Visibility = Visibility.Collapsed;
            ProgressPage.Visibility = Visibility.Collapsed;
            CompletePage.Visibility = Visibility.Collapsed;
            RestartPage.Visibility = Visibility.Collapsed;
            FailurePage.Visibility = Visibility.Collapsed;
        }

        private static string PackageStatus(IReadOnlyDictionary<string, PackageState> packages, string id)
        {
            return packages.TryGetValue(id, out var state) && state == PackageState.Present ? L.T("Installed") : L.T("Will install");
        }

        // ---- Preview mode (DS4Windows.Bootstrapper.exe --preview) ----------
        // Shows every page with sample data so the layout and texts can be
        // checked without Burn and without touching the PC.
        // F1 checking, F2 confirm, F3 progress, F4 done, F5 restart, F6 error,
        // F7 uninstall.
        internal static InstallerWindow CreatePreview()
        {
            var window = new InstallerWindow(null);
            window.Title += L.Portuguese ? " (prévia)" : " (preview)";
            window.KeyDown += (_, e) =>
            {
                switch (e.Key)
                {
                    case System.Windows.Input.Key.F1: window.HidePages(); window.DetectingPage.Visibility = Visibility.Visible; break;
                    case System.Windows.Input.Key.F2: window.ShowPreviewConfirmation(); break;
                    case System.Windows.Input.Key.F3: window.ShowPlanning(); window.ShowApplying(); window.SetCurrentPackage("ViiperUsbipSetup"); window.SetProgress(62); window.applying = false; break;
                    case System.Windows.Input.Key.F4: window.ShowComplete(LaunchAction.Install); break;
                    case System.Windows.Input.Key.F5: window.ShowRestart(); break;
                    case System.Windows.Input.Key.F7: window.ShowConfirmation(InstallerMode.Uninstall, new Dictionary<string, PackageState> { ["DS4WindowsMsi"] = PackageState.Present }, true); break;
                    case System.Windows.Input.Key.F6: window.ShowFailure("Exemplo de erro: o VIIPER não respondeu na porta 3242."); break;
                }
            };
            window.PreviewDetect();
            return window;
        }

        private void ShowPreviewConfirmation()
        {
            ShowConfirmation(InstallerMode.Install,
                new Dictionary<string, PackageState> { ["DS4WindowsMsi"] = PackageState.Absent }, false);
        }

        private void PreviewDetect()
        {
            HidePages();
            DetectingPage.Visibility = Visibility.Visible;
            var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
            timer.Tick += (_, __) => { timer.Stop(); ShowPreviewConfirmation(); };
            timer.Start();
        }

        private void PreviewRun()
        {
            ShowPlanning();
            var steps = new[] { "CloseRunningApplications", "DS4WindowsMsi", "ViiperUsbipSetup", "HidHide", "" };
            var percent = 0;
            var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
            timer.Tick += (_, __) =>
            {
                if (percent == 0) ShowApplying();
                percent++;
                SetCurrentPackage(steps[Math.Min(steps.Length - 1, percent / 22)]);
                SetProgress(percent);
                if (percent >= 100) { timer.Stop(); ShowComplete(LaunchAction.Install); }
            };
            timer.Start();
        }

        private void ApplyWindowsTheme()
        {
            var light = true;
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    light = Convert.ToInt32(key?.GetValue("AppsUseLightTheme", 1)) != 0;
                }
            }
            catch { }

            // DS4Windows BR palette (same as the app's dark theme: teal + pink).
            Resources["WindowBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#F2F8F7" : "#0F1618"));
            Resources["CardBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#FFFFFF" : "#172124"));
            Resources["HoverBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#E3F3F1" : "#1D2A2E"));
            Resources["BorderBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#D0E2DF" : "#2A3B40"));
            Resources["TextBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#0F1C1E" : "#E6F4F2"));
            Resources["MutedBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#4E6B67" : "#8FB0AC"));
            Resources["LinkBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? "#13776F" : "#5FD6CD"));
        }
    }
}
