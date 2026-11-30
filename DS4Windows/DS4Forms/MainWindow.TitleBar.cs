/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System;
using System.Windows;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>Custom dark title bar (WindowChrome) buttons and maximize fix.</summary>
    public partial class MainWindow
    {
        private void InitTitleBar()
        {
            StateChanged += (sender, e) => UpdateTitleBarForState();
            Loaded += (sender, e) => UpdateTitleBarForState();
        }

        private void UpdateTitleBarForState()
        {
            bool maximized = WindowState == WindowState.Maximized;
            // With WindowChrome a maximized window overhangs the screen by the
            // resize border; pad the content so nothing is cut off.
            Thickness border = SystemParameters.WindowResizeBorderThickness;
            rootDockPanel.Margin = maximized
                ? new Thickness(border.Left + 2, border.Top + 2, border.Right + 2, border.Bottom + 2)
                : new Thickness(0);
            titleMaximizeBtn.Content = maximized ? "" : "";
        }

        private void TitleMinimizeBtn_Click(object sender, RoutedEventArgs e)
        {
            SystemCommands.MinimizeWindow(this);
        }

        private void TitleMaximizeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                SystemCommands.RestoreWindow(this);
            }
            else
            {
                SystemCommands.MaximizeWindow(this);
            }
        }

        private void TitleCloseBtn_Click(object sender, RoutedEventArgs e)
        {
            // Goes through the normal Closing handler (close-minimizes etc.).
            Close();
        }
    }
}
