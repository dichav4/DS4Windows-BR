/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using DS4Windows;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>
    /// Battery history per controller (by MAC): a sample every minute, kept for
    /// three days in %LOCALAPPDATA%\DS4WindowsBR\battery. Also warns once when the
    /// battery runs low, and estimates how long the charge will last.
    /// </summary>
    public static class BatteryHistory
    {
        public readonly record struct Sample(DateTime Time, int Level, bool Charging);

        public const int LowLevel = 20;
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan Keep = TimeSpan.FromDays(3);
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DS4WindowsBR", "battery");

        private static readonly Dictionary<string, List<Sample>> history = new();
        private static readonly HashSet<string> warned = new();
        private static DispatcherTimer timer;

        /// <summary>Raised on the UI thread after new samples are taken.</summary>
        public static event EventHandler Updated;

        public static void Start()
        {
            if (timer != null)
            {
                return;
            }
            timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = Interval };
            timer.Tick += (s, e) => Record();
            timer.Start();
            // First sample shortly after start, once controllers report a level.
            var first = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromSeconds(15) };
            first.Tick += (s, e) => { first.Stop(); Record(); };
            first.Start();
        }

        public static string KeyFor(int deviceIndex)
        {
            try
            {
                var devices = Program.rootHub?.DS4Controllers;
                if (devices != null && deviceIndex >= 0 && deviceIndex < devices.Length)
                {
                    return devices[deviceIndex]?.MacAddress;
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        public static IReadOnlyList<Sample> Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return Array.Empty<Sample>();
            }
            return Load(key);
        }

        /// <summary>Hours of play left, from how fast the level fell recently; null if unknown.</summary>
        public static double? HoursLeft(string key)
        {
            IReadOnlyList<Sample> samples = Get(key);
            if (samples.Count < 2 || samples[^1].Charging)
            {
                return null;
            }
            // The current discharge run: newest samples back to the last charge or gap.
            var run = new List<Sample> { samples[^1] };
            for (int i = samples.Count - 2; i >= 0; i--)
            {
                Sample s = samples[i];
                if (s.Charging || run[^1].Time - s.Time > TimeSpan.FromMinutes(10) ||
                    samples[^1].Time - s.Time > TimeSpan.FromHours(6))
                {
                    break;
                }
                run.Add(s);
            }
            double spanHours = (run[0].Time - run[^1].Time).TotalHours;
            double drop = run[^1].Level - run[0].Level;
            if (spanHours < 0.5 || drop < 3)
            {
                return null;   // not enough data yet
            }
            return run[0].Level / (drop / spanHours);
        }

        private static void Record()
        {
            ControlService service = Program.rootHub;
            if (service?.DS4Controllers == null || !service.running)
            {
                return;
            }
            DateTime now = DateTime.Now;
            for (int i = 0; i < service.DS4Controllers.Length; i++)
            {
                DS4Device device;
                try
                {
                    device = service.DS4Controllers[i];
                }
                catch (Exception)
                {
                    continue;
                }
                string key = device?.MacAddress;
                if (string.IsNullOrEmpty(key) || device.Battery <= 0)
                {
                    continue;
                }
                var sample = new Sample(now, Math.Clamp(device.Battery, 0, 100), device.Charging);
                List<Sample> list = Load(key);
                list.Add(sample);
                list.RemoveAll(s => now - s.Time > Keep);
                Append(key, sample, list);
                CheckLow(key, device, sample);
                CheckFull(key, device, sample);
            }
            Updated?.Invoke(null, EventArgs.Empty);
        }

        private static void CheckLow(string key, DS4Device device, Sample sample)
        {
            if (sample.Charging || sample.Level > LowLevel + 5)
            {
                warned.Remove(key);   // charged again: warn again next time
                return;
            }
            if (sample.Level <= LowLevel && warned.Add(key))
            {
                string name = device.DisplayName ?? key;
                string text = string.Format(
                    DS4WinWPF.Translations.Tr.S("UI.BatteryLowWarning_5a10", "{0}: battery at {1}%. Charge it soon."),
                    name, sample.Level);
                AppLogger.LogToGui(text, true);
                AppLogger.LogToTray(text, true);
            }
        }

        // Plugged in and reaching 100%: say so once, so the cable can come out.
        private static readonly HashSet<string> fullNotified = new();
        private static readonly HashSet<string> sawCharging = new();
        private static void CheckFull(string key, DS4Device device, Sample sample)
        {
            if (!sample.Charging)
            {
                fullNotified.Remove(key);
                sawCharging.Remove(key);
                return;
            }
            if (sample.Level < 100)
            {
                sawCharging.Add(key);   // only after it actually charged here
                return;
            }
            if (sawCharging.Contains(key) && fullNotified.Add(key))
            {
                string name = device.DisplayName ?? key;
                string text = string.Format(
                    DS4WinWPF.Translations.Tr.S("UI.BatteryFullNotice_5a16", "{0}: fully charged (100%). You can unplug it."),
                    name);
                AppLogger.LogToGui(text, false);
                AppLogger.LogToTray(text, false);
            }
        }

        private static string FileFor(string key) =>
            Path.Combine(Folder, string.Concat(key.Where(char.IsLetterOrDigit)) + ".csv");

        private static List<Sample> Load(string key)
        {
            if (history.TryGetValue(key, out List<Sample> list))
            {
                return list;
            }
            list = new List<Sample>();
            try
            {
                string file = FileFor(key);
                if (File.Exists(file))
                {
                    DateTime oldest = DateTime.Now - Keep;
                    foreach (string line in File.ReadLines(file))
                    {
                        string[] p = line.Split(';');
                        if (p.Length == 3 &&
                            DateTime.TryParse(p[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime t) &&
                            int.TryParse(p[1], out int level) && t >= oldest)
                        {
                            list.Add(new Sample(t, level, p[2] == "1"));
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            history[key] = list;
            return list;
        }

        private static int appendsSinceRewrite;

        private static void Append(string key, Sample sample, List<Sample> all)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string file = FileFor(key);
                // Rewrite now and then to drop samples older than three days.
                if (++appendsSinceRewrite >= 60)
                {
                    appendsSinceRewrite = 0;
                    File.WriteAllLines(file, all.Select(Format));
                }
                else
                {
                    File.AppendAllText(file, Format(sample) + Environment.NewLine);
                }
            }
            catch (Exception)
            {
            }
        }

        private static string Format(Sample s) =>
            $"{s.Time.ToString("o", CultureInfo.InvariantCulture)};{s.Level};{(s.Charging ? 1 : 0)}";
    }
}
