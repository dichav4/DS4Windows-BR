/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System.Windows.Input;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>Routed commands raised from shell templates (ResourceDictionary) and handled by MainWindow.</summary>
    public static class ShellCommands
    {
        public static readonly RoutedUICommand OpenSettingsSearch =
            new RoutedUICommand("Search settings", nameof(OpenSettingsSearch), typeof(ShellCommands));
    }
}
