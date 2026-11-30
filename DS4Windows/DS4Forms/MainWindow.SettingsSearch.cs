/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>
    /// Ctrl+K settings search: indexes the visible options of the Settings tab
    /// and jumps to the chosen one (expanding its Expander and scrolling to it).
    /// </summary>
    public partial class MainWindow
    {
        private sealed class SettingsSearchEntry
        {
            public string Title { get; init; }
            public string Context { get; init; }
            public FrameworkElement Target { get; init; }
            public string Normalized { get; init; }
        }

        private List<SettingsSearchEntry> settingsSearchIndex;

        // Inline search box in the sidebar (lives in BridgeMainTabControlStyle).
        private TextBox settingsSearchBox;

        private void InitSettingsSearch()
        {
            PreviewKeyDown += SettingsSearch_WindowPreviewKeyDown;
            CommandBindings.Add(new CommandBinding(ShellCommands.OpenSettingsSearch,
                (sender, e) => OpenSettingsSearch()));
            Loaded += (sender, e) => HookSidebarSearchBox();
            Deactivated += (sender, e) => CloseSettingsSearch(clearText: false);
            LocationChanged += (sender, e) => CloseSettingsSearch(clearText: false);
            SizeChanged += (sender, e) => CloseSettingsSearch(clearText: false);
        }

        private void HookSidebarSearchBox()
        {
            if (settingsSearchBox != null)
            {
                return;
            }

            mainTabCon.ApplyTemplate();
            settingsSearchBox = mainTabCon.Template?.FindName("SidebarSearchBox", mainTabCon) as TextBox;
            if (settingsSearchBox == null)
            {
                return;
            }

            settingsSearchPopup.PlacementTarget =
                mainTabCon.Template.FindName("SidebarSearchChrome", mainTabCon) as UIElement ?? settingsSearchBox;
            settingsSearchBox.TextChanged += SettingsSearchBox_TextChanged;
            settingsSearchBox.PreviewKeyDown += SettingsSearchBox_PreviewKeyDown;
            settingsSearchBox.GotKeyboardFocus += (sender, e) => ShowSettingsSearchResults();
            settingsSearchBox.LostKeyboardFocus += (sender, e) => CloseSearchIfFocusLeft();
            settingsSearchResults.LostKeyboardFocus += (sender, e) => CloseSearchIfFocusLeft();
        }

        private void SettingsSearch_WindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.K && Keyboard.Modifiers == ModifierKeys.Control)
            {
                OpenSettingsSearch();
                e.Handled = true;
            }
        }

        private void SettingsSearchBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenSettingsSearch();
        }

        /// <summary>Ctrl+K: put the caret in the sidebar search box.</summary>
        private void OpenSettingsSearch()
        {
            HookSidebarSearchBox();
            if (settingsSearchBox == null || !settingsTab.IsEnabled || mainWinVM.ProfileEditorMode)
            {
                return;
            }

            settingsSearchBox.Focus();
            Keyboard.Focus(settingsSearchBox);
            settingsSearchBox.SelectAll();
        }

        private void ShowSettingsSearchResults()
        {
            if (!settingsTab.IsEnabled || mainWinVM.ProfileEditorMode)
            {
                return;
            }

            // Rebuild on each open: texts follow the current language.
            settingsSearchIndex = BuildSettingsSearchIndex();
            UpdateSettingsSearchResults();
            settingsSearchPopup.IsOpen = true;
        }

        private void CloseSearchIfFocusLeft()
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                bool inBox = settingsSearchBox?.IsKeyboardFocusWithin == true;
                bool inPopup = (settingsSearchPopup.Child as UIElement)?.IsKeyboardFocusWithin == true;
                if (!inBox && !inPopup)
                {
                    CloseSettingsSearch(clearText: false);
                }
            }));
        }

        private void CloseSettingsSearch(bool clearText)
        {
            settingsSearchPopup.IsOpen = false;
            if (clearText && settingsSearchBox != null)
            {
                settingsSearchBox.Text = string.Empty;
            }
        }

        private void SettingsSearchPopup_Closed(object sender, EventArgs e)
        {
            settingsSearchResults.ItemsSource = null;
        }

        private List<SettingsSearchEntry> BuildSettingsSearchIndex()
        {
            var entries = new List<SettingsSearchEntry>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string tabName = settingsTab.Header as string ?? "Settings";
            CollectSettings(settingsTab.Content as DependencyObject, tabName, entries, seen);
            return entries;
        }

        private static void CollectSettings(DependencyObject node, string context,
            List<SettingsSearchEntry> entries, HashSet<string> seen)
        {
            if (node == null)
            {
                return;
            }

            string childContext = context;
            if (node is FrameworkElement element)
            {
                string title = null;
                switch (element)
                {
                    case Expander expander:
                        title = expander.Header as string;
                        break;
                    case GroupBox groupBox:
                        title = groupBox.Header as string;
                        break;
                    case CheckBox checkBox:
                        title = checkBox.Content as string;
                        break;
                    case RadioButton:
                        title = null;
                        break;
                    case Button button when button.Content is TextBlock buttonText:
                        title = buttonText.Text;
                        break;
                    case Button button:
                        title = button.Content as string;
                        break;
                    case Label label:
                        title = label.Content as string;
                        break;
                    case TextBlock textBlock when textBlock.FontSize >= 16:
                        // Card titles (BridgeSectionTitleStyle).
                        title = textBlock.Text;
                        break;
                }

                if (!string.IsNullOrWhiteSpace(title) && element.Visibility != Visibility.Collapsed)
                {
                    title = title.Trim().TrimEnd(':');
                    if (title.Length > 1 && seen.Add(title + "|" + context))
                    {
                        string tip = element.ToolTip as string;
                        entries.Add(new SettingsSearchEntry
                        {
                            Title = title,
                            Context = context,
                            Target = element,
                            Normalized = Normalize(title + " " + (tip ?? string.Empty)),
                        });
                    }

                    if (element is Expander || element is GroupBox ||
                        (element is TextBlock titleBlock && titleBlock.FontSize >= 16))
                    {
                        childContext = context + " › " + title;
                    }
                }
            }

            foreach (object child in LogicalTreeHelper.GetChildren(node))
            {
                if (child is DependencyObject childObject)
                {
                    CollectSettings(childObject, childContext, entries, seen);
                }
            }
        }

        /// <summary>Lower-case and strip accents so "configuracao" finds "Configuração".</summary>
        private static string Normalize(string text)
        {
            string decomposed = (text ?? string.Empty).ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }
            return builder.ToString();
        }

        private void SettingsSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!settingsSearchPopup.IsOpen && settingsSearchBox.IsKeyboardFocusWithin)
            {
                ShowSettingsSearchResults();
                return;
            }
            UpdateSettingsSearchResults();
        }

        private void UpdateSettingsSearchResults()
        {
            string query = settingsSearchBox?.Text ?? string.Empty;

            string[] terms = Normalize(query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            IEnumerable<SettingsSearchEntry> matches = settingsSearchIndex ?? new List<SettingsSearchEntry>();
            if (terms.Length > 0)
            {
                matches = matches.Where(entry => terms.All(term => entry.Normalized.Contains(term)));
            }

            List<SettingsSearchEntry> results = matches.Take(60).ToList();
            settingsSearchResults.ItemsSource = results;
            settingsSearchResults.SelectedIndex = results.Count > 0 ? 0 : -1;
            settingsSearchResults.Visibility = results.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            settingsSearchEmpty.Visibility = results.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        private void SettingsSearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            int count = settingsSearchResults.Items.Count;
            switch (e.Key)
            {
                case Key.Down when count > 0:
                    settingsSearchResults.SelectedIndex = Math.Min(settingsSearchResults.SelectedIndex + 1, count - 1);
                    settingsSearchResults.ScrollIntoView(settingsSearchResults.SelectedItem);
                    e.Handled = true;
                    break;
                case Key.Up when count > 0:
                    settingsSearchResults.SelectedIndex = Math.Max(settingsSearchResults.SelectedIndex - 1, 0);
                    settingsSearchResults.ScrollIntoView(settingsSearchResults.SelectedItem);
                    e.Handled = true;
                    break;
                case Key.Enter:
                    GoToSettingsSearchResult(settingsSearchResults.SelectedItem as SettingsSearchEntry);
                    e.Handled = true;
                    break;
                case Key.Escape:
                    CloseSettingsSearch(clearText: true);
                    Keyboard.ClearFocus();
                    mainTabCon.Focus();
                    e.Handled = true;
                    break;
            }
        }

        private void SettingsSearchResults_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                GoToSettingsSearchResult(settingsSearchResults.SelectedItem as SettingsSearchEntry);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                settingsSearchPopup.IsOpen = false;
                e.Handled = true;
            }
        }

        private void SettingsSearchResults_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left &&
                ItemsControl.ContainerFromElement(settingsSearchResults, e.OriginalSource as DependencyObject) is ListBoxItem item)
            {
                GoToSettingsSearchResult(item.DataContext as SettingsSearchEntry);
            }
        }

        private void GoToSettingsSearchResult(SettingsSearchEntry entry)
        {
            if (entry?.Target == null)
            {
                return;
            }

            CloseSettingsSearch(clearText: true);
            mainTabCon.SelectedItem = settingsTab;

            // Open every Expander that contains the target.
            DependencyObject parent = entry.Target;
            while (parent != null)
            {
                if (parent is Expander expander && !ReferenceEquals(expander, entry.Target))
                {
                    expander.IsExpanded = true;
                }
                parent = LogicalTreeHelper.GetParent(parent);
            }

            FrameworkElement target = entry.Target;
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                target.BringIntoView(new Rect(0, -60, target.ActualWidth, target.ActualHeight + 120));
                if (target.Focusable && target.IsEnabled)
                {
                    target.Focus();
                }

                var blink = new DoubleAnimation(1.0, 0.25, TimeSpan.FromMilliseconds(220))
                {
                    AutoReverse = true,
                    RepeatBehavior = new RepeatBehavior(2),
                    FillBehavior = FillBehavior.Stop,
                };
                target.BeginAnimation(OpacityProperty, blink);
            }));
        }
    }
}
