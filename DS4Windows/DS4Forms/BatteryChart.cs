/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>
    /// Small chart of the selected controller's battery over the last 24 hours
    /// (from <see cref="BatteryHistory"/>), with the estimated time left.
    /// </summary>
    public class BatteryChart : FrameworkElement
    {
        public static readonly DependencyProperty DeviceIndexProperty =
            DependencyProperty.Register(nameof(DeviceIndex), typeof(int), typeof(BatteryChart),
                new FrameworkPropertyMetadata(-1, FrameworkPropertyMetadataOptions.AffectsRender));

        public int DeviceIndex
        {
            get => (int)GetValue(DeviceIndexProperty);
            set => SetValue(DeviceIndexProperty, value);
        }

        private static readonly TimeSpan Window = TimeSpan.FromHours(24);
        private const double TextHeight = 16;

        public BatteryChart()
        {
            Height = 58;
            MinWidth = 150;
            SnapsToDevicePixels = true;
            BatteryHistory.Start();
            Loaded += (s, e) => BatteryHistory.Updated += OnUpdated;
            Unloaded += (s, e) => BatteryHistory.Updated -= OnUpdated;
            ToolTip = DS4WinWPF.Translations.Tr.S("UI.BatteryChartTip_5a11",
                "Battery over the last 24 hours. Recorded every minute while DS4Windows is running.");
        }

        private void OnUpdated(object sender, EventArgs e) => InvalidateVisual();

        private Brush Resource(string key, Color fallback) =>
            TryFindResource(key) as Brush ?? new SolidColorBrush(fallback);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight - TextHeight;
            if (w < 20 || h < 10)
            {
                return;
            }
            Brush muted = Resource("MutedForegroundColor", Color.FromRgb(0x8a, 0x95, 0x99));
            Brush accent = Resource("AccentColor", Color.FromRgb(0x39, 0xc5, 0xbb));
            Brush lowBrush = new SolidColorBrush(Color.FromRgb(0xe5, 0x53, 0x4b));
            Brush chargeBrush = new SolidColorBrush(Color.FromRgb(0xf2, 0xc2, 0x4b));
            var gridPen = new Pen(new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)), 1) { DashStyle = DashStyles.Dash };
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, ActualWidth, ActualHeight));

            // Frame: baseline and the "low" line at 20%.
            double LevelY(double level) => h - level / 100.0 * (h - 2) - 1;
            dc.DrawLine(gridPen, new Point(0, LevelY(BatteryHistory.LowLevel)), new Point(w, LevelY(BatteryHistory.LowLevel)));
            dc.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), 1), new Point(0, h), new Point(w, h));

            string key = BatteryHistory.KeyFor(DeviceIndex);
            IReadOnlyList<BatteryHistory.Sample> all = BatteryHistory.Get(key);
            DateTime end = DateTime.Now, start = end - Window;
            List<BatteryHistory.Sample> samples = all.Where(s => s.Time >= start).ToList();

            string caption;
            if (samples.Count < 2)
            {
                caption = DS4WinWPF.Translations.Tr.S("UI.BatteryCollecting_5a12", "Collecting battery history...");
            }
            else
            {
                double X(DateTime t) => (t - start).TotalSeconds / Window.TotalSeconds * w;
                // Filled area under the line, then the line itself; charging parts in yellow, low parts in red.
                var area = new StreamGeometry();
                using (StreamGeometryContext g = area.Open())
                {
                    g.BeginFigure(new Point(X(samples[0].Time), h), true, true);
                    foreach (BatteryHistory.Sample s in samples)
                    {
                        g.LineTo(new Point(X(s.Time), LevelY(s.Level)), false, false);
                    }
                    g.LineTo(new Point(X(samples[^1].Time), h), false, false);
                }
                area.Freeze();
                var fill = new LinearGradientBrush(Color.FromArgb(90, 0x39, 0xc5, 0xbb), Color.FromArgb(0, 0x39, 0xc5, 0xbb), 90);
                if (accent is SolidColorBrush a)
                {
                    fill = new LinearGradientBrush(Color.FromArgb(90, a.Color.R, a.Color.G, a.Color.B),
                        Color.FromArgb(0, a.Color.R, a.Color.G, a.Color.B), 90);
                }
                dc.DrawGeometry(fill, null, area);

                for (int i = 1; i < samples.Count; i++)
                {
                    BatteryHistory.Sample p = samples[i - 1], q = samples[i];
                    if (q.Time - p.Time > TimeSpan.FromMinutes(10))
                    {
                        continue;   // app or controller was off: leave a gap
                    }
                    Brush stroke = q.Charging ? chargeBrush : q.Level <= BatteryHistory.LowLevel ? lowBrush : accent;
                    dc.DrawLine(new Pen(stroke, 2) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round },
                        new Point(X(p.Time), LevelY(p.Level)), new Point(X(q.Time), LevelY(q.Level)));
                }

                BatteryHistory.Sample last = samples[^1];
                double? hours = BatteryHistory.HoursLeft(key);
                if (last.Charging)
                {
                    caption = DS4WinWPF.Translations.Tr.S("UI.BatteryCharging_5a13", "Charging");
                }
                else if (hours.HasValue)
                {
                    TimeSpan left = TimeSpan.FromHours(Math.Min(hours.Value, 99));
                    caption = string.Format(DS4WinWPF.Translations.Tr.S("UI.BatteryTimeLeft_5a14", "About {0} left"),
                        left.TotalHours >= 1 ? $"{(int)left.TotalHours}h{left.Minutes:00}" : $"{left.Minutes} min");
                }
                else
                {
                    caption = DS4WinWPF.Translations.Tr.S("UI.BatteryLast24h_5a15", "Last 24 hours");
                }
            }

            var text = new FormattedText(caption, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                new Typeface("Segoe UI"), 11.5, muted, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(text, new Point(Math.Max(0, w - text.Width), h + 2));
        }
    }
}
