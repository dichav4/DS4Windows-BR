/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System.Windows;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>
    /// Attached group heading for main navigation tabs. When set on a TabItem,
    /// the navigation template draws the label above that item, so the tab
    /// order (and every index-based lookup) stays unchanged.
    /// </summary>
    public static class NavGroup
    {
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached("Label", typeof(string),
                typeof(NavGroup), new FrameworkPropertyMetadata(null));

        public static string GetLabel(DependencyObject element) =>
            (string)element.GetValue(LabelProperty);

        public static void SetLabel(DependencyObject element, string value) =>
            element.SetValue(LabelProperty, value);
    }
}
