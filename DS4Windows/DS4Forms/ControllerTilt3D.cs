/*
DS4Windows
SPDX-License-Identifier: GPL-3.0-or-later
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DS4Windows;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>
    /// Controller shown in 3D (three.js in a WebView2, Controller3D\viewer.html)
    /// that follows the physical controller's motion sensors and lights up the
    /// pressed buttons. Orientation is a quaternion updated from the gyro and
    /// pulled toward the accelerometer's gravity (Mahony filter); only the tilt is
    /// shown, so it always faces the player. Double-click opens it full screen.
    /// Falls back to the flat artwork when 3D isn't available.
    /// </summary>
    public class ControllerTilt3D : UserControl
    {
        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(ControllerTilt3D),
                new PropertyMetadata(null, (d, e) => ((ControllerTilt3D)d).fallbackImage.Source = (ImageSource)e.NewValue));

        public static readonly DependencyProperty DeviceIndexProperty =
            DependencyProperty.Register(nameof(DeviceIndex), typeof(int), typeof(ControllerTilt3D),
                new PropertyMetadata(-1, (d, e) => ((ControllerTilt3D)d).ResetOrientation()));

        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }

        public int DeviceIndex
        {
            get => (int)GetValue(DeviceIndexProperty);
            set => SetValue(DeviceIndexProperty, value);
        }

        private const double RadToDeg = 180.0 / Math.PI;
        private const double AccelGain = 2.0;          // how hard gravity pulls tilt back (1/s)
        private const string VirtualHost = "ds4w-3d.local";

        private static readonly Vector3D WorldUp = new(0, 1, 0);
        private static readonly string AssetFolder = Path.Combine(AppContext.BaseDirectory, "Controller3D");
        private static Task<CoreWebView2Environment> sharedEnvironment;

        // The DS4 motion sensor sits ~10° tilted in the shell: lying flat on a table it
        // reads "up" as (0, 0.98, 0.17). This turns the model so that reads as flat.
        private static readonly Quaternion ModelOffset = new(new Vector3D(1, 0, 0), 9.8);

        // Button name -> parts of mesh names in the model that belong to it (tuned per model).
        private static readonly Dictionary<string, string[]> ButtonMeshNames = new()
        {
            ["cross"] = new[] { "Object_26" },
            ["circle"] = new[] { "Object_28" },
            ["triangle"] = new[] { "Object_30" },
            ["square"] = new[] { "Object_32" },
            ["ps"] = new[] { "Object_18" },
            ["share"] = new[] { "Object_22" },
            ["options"] = new[] { "Object_24" },
            ["l3"] = new[] { "Object_16" },
            ["r3"] = new[] { "Object_14" },
        };

        private static readonly string[] StickMeshNames = { "Object_14", "Object_16" };

        // Gyro bias per controller (MAC), learned whenever it is held still and kept
        // on disk so the view starts already calibrated next time.
        private static readonly string BiasFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DS4WindowsBR", "gyro-bias.txt");
        private static Dictionary<string, Vector3D> savedBiases;
        private string biasKey;
        private double biasSaveTimer;

        private Vector3D gyroBias;
        private Vector3D gyroAverage;
        private Vector3D lastAccel;
        private double stillSeconds;

        private readonly Image fallbackImage = new()
        {
            Stretch = Stretch.Uniform,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        private readonly Grid root = new();
        private readonly Stopwatch clock = new();
        private WebView2CompositionControl webView;
        private bool viewerReady;

        // Device -> world. Device frame (DS4 sensor axes): X right, Y out of the
        // face, Z toward the player. World (three.js): Y up, -Z away from the player.
        private Quaternion orientation = Quaternion.Identity;
        private bool initialized;
        private bool rendering;

        public ControllerTilt3D()
        {
            RenderOptions.SetBitmapScalingMode(fallbackImage, BitmapScalingMode.HighQuality);
            ToolTip = DS4WinWPF.Translations.Tr.S("UI.TiltFullscreenHint_4e1a",
                "Move the controller to see it here. Double-click for full screen.");
            root.Children.Add(fallbackImage);
            root.Children.Add(BuildMotorsButton());
            Content = root;

            // The 3D page never sees double-clicks (the composition WebView only
            // forwards single clicks), so catch them here before they reach it.
            PreviewMouseLeftButtonDown += (s, e) =>
            {
                if (e.ClickCount == 2 && motorsButton?.IsMouseOver != true)
                {
                    e.Handled = true;
                    Dispatcher.BeginInvoke(new Action(ToggleFullscreen));
                }
            };

            Loaded += (s, e) => { _ = EnsureViewerAsync(); UpdateRendering(); };
            Unloaded += (s, e) => StopRendering();
            IsVisibleChanged += (s, e) => UpdateRendering();
        }

        // --- "Show the motors" toggle: a WPF button over the 3D (the page itself
        // doesn't get mouse clicks). Shared by every 3D view and remembered. ---
        private static readonly string MotorsSettingFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DS4WindowsBR", "3d-motors.txt");
        private static bool? showMotors;
        private static event EventHandler ShowMotorsChanged;
        private static bool ShowMotors
        {
            get
            {
                if (showMotors == null)
                {
                    try { showMotors = File.Exists(MotorsSettingFile) && File.ReadAllText(MotorsSettingFile).Trim() == "1"; }
                    catch (Exception) { showMotors = false; }
                }
                return showMotors.Value;
            }
            set
            {
                showMotors = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(MotorsSettingFile));
                    File.WriteAllText(MotorsSettingFile, value ? "1" : "0");
                }
                catch (Exception)
                {
                }
                ShowMotorsChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        private System.Windows.Controls.Primitives.ToggleButton motorsButton;

        private UIElement BuildMotorsButton()
        {
            // Icon: a motor can with a half-moon weight on its shaft.
            var icon = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M4,7 h9 a2,2 0 0 1 2,2 v6 a2,2 0 0 1 -2,2 h-9 a2,2 0 0 1 -2,-2 v-6 a2,2 0 0 1 2,-2 z M15,12 h3 M18,7.5 a4.5,4.5 0 0 1 0,9 z"),
                Stroke = Brushes.White,
                StrokeThickness = 1.6,
                Width = 18,
                Height = 18,
                Stretch = Stretch.Uniform,
            };
            motorsButton = new System.Windows.Controls.Primitives.ToggleButton
            {
                Content = icon,
                Width = 32,
                Height = 32,
                Padding = new Thickness(0),
                Margin = new Thickness(8),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                Cursor = System.Windows.Input.Cursors.Hand,
                Background = new SolidColorBrush(Color.FromArgb(90, 0, 0, 0)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                Foreground = Brushes.White,
                Opacity = 0.75,
                Visibility = Visibility.Collapsed,   // shown once the 3D view is up
                ToolTip = DS4WinWPF.Translations.Tr.S("UI.Tilt3DMotorsToggle_c130", "Show the vibration motors"),
                IsChecked = ShowMotors,
            };
            Panel.SetZIndex(motorsButton, 10);
            motorsButton.Click += (s, e) => ShowMotors = motorsButton.IsChecked == true;
            motorsButton.Checked += (s, e) => UpdateMotorsButtonLook();
            motorsButton.Unchecked += (s, e) => UpdateMotorsButtonLook();
            EventHandler sync = (s, e) =>
            {
                motorsButton.IsChecked = ShowMotors;
                Post(new { xray = ShowMotors });
            };
            Loaded += (s, e) => ShowMotorsChanged += sync;
            Unloaded += (s, e) => ShowMotorsChanged -= sync;
            UpdateMotorsButtonLook();
            return motorsButton;
        }

        private void UpdateMotorsButtonLook()
        {
            bool on = motorsButton.IsChecked == true;
            motorsButton.Opacity = on ? 1.0 : 0.75;
            ((System.Windows.Shapes.Path)motorsButton.Content).Stroke = on
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString(LightColorHex()))
                : Brushes.White;
        }

        private static bool Has3DAssets =>
            File.Exists(Path.Combine(AssetFolder, "viewer.html")) &&
            File.Exists(Path.Combine(AssetFolder, "controller.glb"));

        private async Task EnsureViewerAsync()
        {
            if (webView != null || !Has3DAssets)
            {
                return;
            }

            try
            {
                sharedEnvironment ??= CoreWebView2Environment.CreateAsync(null,
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "DS4WindowsBR", "WebView2"));
                CoreWebView2Environment environment = await sharedEnvironment;

                webView = new WebView2CompositionControl
                {
                    DefaultBackgroundColor = System.Drawing.Color.Transparent,
                    Visibility = Visibility.Hidden,
                };
                root.Children.Add(webView);
                await webView.EnsureCoreWebView2Async(environment);

                CoreWebView2 core = webView.CoreWebView2;
                core.Settings.AreDefaultContextMenusEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsZoomControlEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                core.SetVirtualHostNameToFolderMapping(VirtualHost, AssetFolder,
                    CoreWebView2HostResourceAccessKind.Allow);
                core.WebMessageReceived += OnViewerMessage;
                core.Navigate($"https://{VirtualHost}/viewer.html");
            }
            catch (Exception ex)
            {
                // No WebView2 runtime or similar: keep the flat artwork.
                Debug.WriteLine("Controller 3D view unavailable: " + ex.Message);
                if (webView != null)
                {
                    root.Children.Remove(webView);
                    webView = null;
                }
            }
        }

        private void OnViewerMessage(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(e.WebMessageAsJson);
                string type = doc.RootElement.GetProperty("type").GetString();
                switch (type)
                {
                    case "ready":
                        viewerReady = true;
                        webView.Visibility = Visibility.Visible;
                        fallbackImage.Visibility = Visibility.Collapsed;
                        // Too small in the controller list thumbnail.
                        motorsButton.Visibility = ActualWidth >= 200 ? Visibility.Visible : Visibility.Collapsed;
                        Post(new
                        {
                            offset = ToArray(ModelOffset),
                            buttonMap = ButtonMeshNames,
                            stickMeshes = StickMeshNames,
                            dpadMesh = "Object_20",   // the whole D-pad is one piece: glow per arm
                            lightBarMesh = "Object_9",
                            touchpadNear = new[] { "Object_22", "Object_24" },   // Share, Options: the pad sits between them
                            bodyMeshes = new[] { "Object_4", "Object_5", "Object_6" },
                            shoulderMesh = "Object_8",   // L1/L2/R1/R2 are one piece: split in the shader
                            xrayMeshes = new[] { "Object_4", "Object_5", "Object_6", "Object_12" },
                            xray = ShowMotors,
                            labels = new
                            {
                                xray = DS4WinWPF.Translations.Tr.S("UI.Tilt3DMotorsToggle_c130", "Show the vibration motors"),
                            },
                        });
                        break;
                    case "fullscreen":
                        ToggleFullscreen();
                        break;
                    case "error":
                        Debug.WriteLine("Controller 3D view: " + doc.RootElement.GetProperty("message").GetString());
                        break;
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>True for the copy shown in the full-screen window (double-click closes it).</summary>
        public bool IsFullscreenView { get; set; }

        private Window fullscreenWindow;

        // Double-click on the 3D: open it big in its own window; in that window, close it.
        private void ToggleFullscreen()
        {
            if (IsFullscreenView)
            {
                Window.GetWindow(this)?.Close();
                return;
            }
            if (fullscreenWindow != null)
            {
                fullscreenWindow.Activate();
                return;
            }

            var view = new ControllerTilt3D { IsFullscreenView = true, ImageSource = ImageSource, DeviceIndex = DeviceIndex, ToolTip = null };
            var hint = new TextBlock
            {
                Text = DS4WinWPF.Translations.Tr.S("UI.Tilt3DCloseHint_2b91", "Double-click or press Esc to close"),
                Foreground = new SolidColorBrush(Color.FromArgb(150, 255, 255, 255)),
                FontSize = 13,
                Margin = new Thickness(0, 0, 0, 18),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                IsHitTestVisible = false,
            };
            var layout = new Grid { Background = new SolidColorBrush(Color.FromRgb(0x10, 0x14, 0x16)) };
            layout.Children.Add(view);
            layout.Children.Add(hint);

            fullscreenWindow = new Window
            {
                Title = "DS4Windows BR",
                Content = layout,
                WindowStyle = WindowStyle.None,
                ResizeMode = ResizeMode.NoResize,
                WindowState = WindowState.Maximized,
                ShowInTaskbar = false,
                Owner = Window.GetWindow(this),
                Background = layout.Background,
            };
            fullscreenWindow.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Escape)
                {
                    fullscreenWindow?.Close();
                }
            };
            fullscreenWindow.Closed += (s, e) => fullscreenWindow = null;
            fullscreenWindow.Show();
            // Make it the active window so Esc works right away.
            fullscreenWindow.Activate();
            fullscreenWindow.Focus();
        }

        private void Post(object message)
        {
            if (viewerReady && webView?.CoreWebView2 != null)
            {
                webView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(message));
            }
        }

        private static double[] ToArray(Quaternion q) => new[] { q.X, q.Y, q.Z, q.W };

        public void ResetOrientation()
        {
            orientation = Quaternion.Identity;
            initialized = false;
        }

        private void UpdateRendering()
        {
            if (IsLoaded && IsVisible)
            {
                if (!rendering)
                {
                    rendering = true;
                    clock.Restart();
                    CompositionTarget.Rendering += OnRendering;
                }
            }
            else
            {
                StopRendering();
            }
        }

        private void StopRendering()
        {
            if (rendering)
            {
                rendering = false;
                CompositionTarget.Rendering -= OnRendering;
            }
        }

        private void OnRendering(object sender, EventArgs e)
        {
            double dt = clock.Elapsed.TotalSeconds;
            clock.Restart();
            if (dt <= 0 || dt > 0.25 || !viewerReady)
            {
                return;
            }

            DS4State state = ReadState();
            if (state?.Motion == null)
            {
                // No live sensor data: ease back to rest.
                orientation = Quaternion.Slerp(orientation, Quaternion.Identity, Math.Min(1.0, dt * 4));
                initialized = false;
                Post(new { q = ToArray(orientation), buttons = new Dictionary<string, bool>() });
                return;
            }

            UpdateOrientation(state.Motion, dt);

            var buttons = new Dictionary<string, object>
            {
                ["cross"] = state.Cross, ["circle"] = state.Circle,
                ["square"] = state.Square, ["triangle"] = state.Triangle,
                ["up"] = state.DpadUp, ["down"] = state.DpadDown,
                ["left"] = state.DpadLeft, ["right"] = state.DpadRight,
                ["l1"] = state.L1, ["r1"] = state.R1,
                ["l2"] = state.L2 / 255.0, ["r2"] = state.R2 / 255.0,
                ["l3"] = state.L3, ["r3"] = state.R3,
                ["share"] = state.Share, ["options"] = state.Options,
                ["ps"] = state.PS, ["touchpad"] = state.TouchButton,
            };
            double[] sticks =
            {
                (state.LX - 128) / 127.0, (state.LY - 128) / 127.0,
                (state.RX - 128) / 127.0, (state.RY - 128) / 127.0,
            };
            // Fingers on the touchpad, 0..1 across (X 0-1919, Y 0-942 on a DS4).
            var touch = new List<double[]>();
            foreach (DS4State.TrackPadTouch t in new[] { state.TrackPadTouch0, state.TrackPadTouch1 })
            {
                if (t.IsActive)
                {
                    touch.Add(new[] { Math.Clamp(t.X / 1919.0, 0, 1), Math.Clamp(t.Y / 942.0, 0, 1) });
                }
            }
            Post(new { q = ToArray(DisplayOrientation()), buttons, sticks, touch, color = LightColorHex(), rumble = ReadRumble() });
        }

        /// <summary>
        /// The color the controller's light bar is showing right now (battery
        /// color, rainbow, flashes...), at full brightness; the profile color
        /// if the device isn't available. Highlights and the 3D light bar use it.
        /// </summary>
        /// <summary>Heavy (left) and light (right) motor strength, 0..1.</summary>
        private double[] ReadRumble()
        {
            try
            {
                var devices = Program.rootHub?.DS4Controllers;
                if (devices != null && DeviceIndex >= 0 && DeviceIndex < devices.Length && devices[DeviceIndex] != null)
                {
                    devices[DeviceIndex].GetDisplayRumble(out byte heavy, out byte light);
                    return new[] { heavy / 255.0, light / 255.0 };
                }
            }
            catch (Exception)
            {
            }
            return new[] { 0.0, 0.0 };
        }

        private string LightColorHex()
        {
            try
            {
                var devices = Program.rootHub?.DS4Controllers;
                DS4Color c = devices != null && DeviceIndex < devices.Length && devices[DeviceIndex] != null
                    ? devices[DeviceIndex].LightBarColor
                    : Global.getMainColor(DeviceIndex);
                if (c.red + c.green + c.blue <= 30)
                {
                    c = Global.getMainColor(DeviceIndex);
                }
                int max = Math.Max(c.red, Math.Max(c.green, c.blue));
                if (max > 10)
                {
                    // Dimmed light (brightness setting, low battery) -> same hue, full brightness.
                    double k = 255.0 / max;
                    return $"#{(int)(c.red * k):x2}{(int)(c.green * k):x2}{(int)(c.blue * k):x2}";
                }
            }
            catch (Exception)
            {
            }
            return "#39c5bb";
        }

        private static Dictionary<string, Vector3D> LoadBiases()
        {
            var result = new Dictionary<string, Vector3D>();
            try
            {
                if (File.Exists(BiasFile))
                {
                    foreach (string line in File.ReadAllLines(BiasFile))
                    {
                        string[] p = line.Split(';');
                        if (p.Length == 4)
                        {
                            var inv = System.Globalization.CultureInfo.InvariantCulture;
                            result[p[0]] = new Vector3D(double.Parse(p[1], inv), double.Parse(p[2], inv), double.Parse(p[3], inv));
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }

        private void RememberBias(double dt)
        {
            if (biasKey == null)
            {
                return;
            }
            savedBiases[biasKey] = gyroBias;
            biasSaveTimer += dt;
            if (biasSaveTimer < 5)
            {
                return;
            }
            biasSaveTimer = 0;
            try
            {
                var inv = System.Globalization.CultureInfo.InvariantCulture;
                Directory.CreateDirectory(Path.GetDirectoryName(BiasFile));
                File.WriteAllLines(BiasFile, savedBiases.Select(kv =>
                    string.Join(";", kv.Key, kv.Value.X.ToString(inv), kv.Value.Y.ToString(inv), kv.Value.Z.ToString(inv))));
            }
            catch (Exception)
            {
            }
        }

        private void LoadBiasForDevice()
        {
            savedBiases ??= LoadBiases();
            string key = null;
            try
            {
                key = Program.rootHub?.DS4Controllers[DeviceIndex]?.MacAddress;
            }
            catch (Exception)
            {
            }
            if (key != biasKey)
            {
                biasKey = key;
                gyroBias = key != null && savedBiases.TryGetValue(key, out Vector3D saved) ? saved : new Vector3D();
            }
        }

        private void UpdateOrientation(SixAxis motion, double dt)
        {
            LoadBiasForDevice();

            // Sensor frame: X right, Y out of the face, Z toward the player. Signs
            // fitted from recorded data (gyro integration matching gravity changes).
            var rawGyro = new Vector3D(motion.angVelPitch, motion.angVelYaw, -motion.angVelRoll); // deg/s
            var accel = new Vector3D(-motion.accelXG, -motion.accelYG, motion.accelZG);              // g, points up at rest
            double accelLength = accel.Length;

            // Gyro bias: when readings are steady and only gravity is felt, the
            // average gyro reading is pure drift. Learn it and subtract it.
            gyroAverage += (rawGyro - gyroAverage) * Math.Min(1.0, dt / 0.25);
            bool steady = (rawGyro - gyroAverage).Length < 3.0 &&
                          Math.Abs(accelLength - 1.0) < 0.06 &&
                          (accel - lastAccel).Length < 0.03;
            lastAccel = accel;
            stillSeconds = steady ? stillSeconds + dt : 0;
            if (stillSeconds > 0.4)
            {
                gyroBias += (gyroAverage - gyroBias) * Math.Min(1.0, dt / 0.5);
                RememberBias(dt);
            }
            Vector3D gyro = rawGyro - gyroBias;

            if (!initialized)
            {
                if (accelLength < 0.5)
                {
                    return;
                }
                // Start from the real tilt, facing straight ahead.
                orientation = FromTwoVectors(accel / accelLength, WorldUp);
                initialized = true;
            }

            // Mahony: rotate the estimate toward the measured gravity.
            Vector3D correction = new();
            if (accelLength > 0.75 && accelLength < 1.25)
            {
                Vector3D estimatedUp = Rotate(Inverse(orientation), WorldUp);
                correction = Vector3D.CrossProduct(accel / accelLength, estimatedUp) * (AccelGain * RadToDeg);
            }

            Vector3D omega = gyro + correction; // deg/s in the device frame
            double angle = omega.Length * dt;
            if (angle > 1e-6)
            {
                orientation = orientation * new Quaternion(omega, angle);
            }

            orientation.Normalize();
        }

        /// <summary>
        /// What the view shows: only the tilt, never the heading. The controller
        /// always faces the player, like the real one in your hands; tilting,
        /// standing it up or flipping it still shows the matching side. (Heading
        /// has no absolute reference on a DS4 and drifted the model around.)
        /// </summary>
        private Quaternion DisplayOrientation()
        {
            Vector3D upInDevice = Rotate(Inverse(orientation), WorldUp);
            return FromTwoVectors(upInDevice, WorldUp);
        }

        private DS4State ReadState()
        {
            int index = DeviceIndex;
            ControlService service = Program.rootHub;
            if (index < 0 || service == null || !service.running)
            {
                return null;
            }

            try
            {
                if (index >= service.DS4Controllers.Length || service.DS4Controllers[index] == null)
                {
                    return null;
                }
                return service.getDS4State(index);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static Quaternion Inverse(Quaternion q)
        {
            q.Conjugate();
            return q;
        }

        private static Vector3D Rotate(Quaternion q, Vector3D v)
        {
            Matrix3D m = Matrix3D.Identity;
            m.Rotate(q);
            return m.Transform(v);
        }

        /// <summary>Rotation that turns direction <paramref name="from"/> into <paramref name="to"/>.</summary>
        private static Quaternion FromTwoVectors(Vector3D from, Vector3D to)
        {
            from.Normalize();
            to.Normalize();
            double dot = Math.Clamp(Vector3D.DotProduct(from, to), -1, 1);
            Vector3D axis = Vector3D.CrossProduct(from, to);
            if (axis.Length < 1e-6)
            {
                return dot > 0 ? Quaternion.Identity : new Quaternion(new Vector3D(1, 0, 0), 180);
            }
            return new Quaternion(axis, Math.Acos(dot) * RadToDeg);
        }
    }
}
