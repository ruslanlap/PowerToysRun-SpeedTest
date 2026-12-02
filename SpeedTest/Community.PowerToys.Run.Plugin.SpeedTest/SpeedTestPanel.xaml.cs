using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace Community.PowerToys.Run.Plugin.SpeedTest
{
    /// <summary>
    /// Full-screen overlay: dims the monitor under the cursor and shows the test in a centered card
    /// with two animated speedometers.
    /// </summary>
    public partial class SpeedTestPanel : Window
    {
        private static readonly Duration FadeIn = TimeSpan.FromMilliseconds(220);
        private static readonly Duration FadeOut = TimeSpan.FromMilliseconds(150);

        private readonly Gauge _download;
        private readonly Gauge _upload;
        private readonly Action _run;
        private readonly Action _cancel;
        private readonly bool _highContrast = SystemParameters.HighContrast;
        private readonly bool _animate = SystemParameters.ClientAreaAnimation && !SystemParameters.HighContrast;
        private SpeedTestResult _result;
        private bool _running;
        private bool _closingAnimated;

        public SpeedTestPanel(Action run, Action cancel)
        {
            InitializeComponent();
            _run = run;
            _cancel = cancel;
            if (_highContrast)
            {
                Resources["PanelBrush"] = SystemColors.WindowBrush;
                Resources["CardBorderBrush"] = SystemColors.WindowTextBrush;
                Resources["TextBrush"] = SystemColors.WindowTextBrush;
                Resources["DimBrush"] = SystemColors.WindowTextBrush;
                Resources["TrackBrush"] = SystemColors.GrayTextBrush;
                Resources["AccentBrush"] = SystemColors.HighlightBrush;
                Resources["ButtonBrush"] = SystemColors.ControlBrush;
                Resources["ButtonHoverBrush"] = SystemColors.HighlightBrush;
                Resources["BackdropBrush"] = new SolidColorBrush(Color.FromArgb(0xE6, 0, 0, 0));
                Card.Effect = null;
            }

            _download = new Gauge(this, DownloadDial, "Download", "↓", Color.FromRgb(0x22, 0xD3, 0xEE), Color.FromRgb(0x63, 0x66, 0xF1), _highContrast, _animate);
            _upload = new Gauge(this, UploadDial, "Upload", "↑", Color.FromRgb(0xC0, 0x84, 0xFC), Color.FromRgb(0xF4, 0x72, 0xB6), _highContrast, _animate);
            if (!_animate)
            {
                Root.Opacity = 1;
                CardScale.ScaleX = CardScale.ScaleY = 1;
            }
        }

        public void BeginRun()
        {
            _result = null;
            _running = true;
            RunAgain.IsEnabled = false;
            Details.IsEnabled = false;
            Dismiss.Content = "Cancel";
            Hint.Text = "Esc to cancel";
            Status.Text = "Connecting…";
            Summary.Text = "";
            Summary.ToolTip = null;
            SetStatusDot((Brush)FindResource("AccentBrush"), pulse: true);
            _download.Set(null);
            _upload.Set(null);
            _download.SetActive(true);
            _upload.SetActive(false);
        }

        public void UpdateProgress(SpeedTestProgress progress)
        {
            if (progress == null) return;
            Status.Text = progress.Phase switch
            {
                SpeedTestPhase.Ping => "Measuring latency…",
                SpeedTestPhase.Download => "Measuring download…",
                SpeedTestPhase.Upload => "Measuring upload…",
                _ => "Connecting…",
            };
            var ping = progress.PingMs is double ms ? $"{ms:F1} ms ping" : null;
            Summary.Text = Join(progress.Server, ping);
            _download.Set(progress.DownloadMbps);
            _upload.Set(progress.UploadMbps);
            var uploading = progress.Phase == SpeedTestPhase.Upload;
            _download.SetActive(!uploading);
            _upload.SetActive(uploading);
        }

        private static string Join(params string[] parts) =>
            string.Join(" · ", Array.FindAll(parts, p => !string.IsNullOrWhiteSpace(p)));

        public void Finish(SpeedTestResult result, string error = null)
        {
            _result = result;
            _running = false;
            if (result != null)
            {
                _download.Set(result.DisplayDownloadSpeed);
                _upload.Set(result.DisplayUploadSpeed);
                var ping = result.Ping == null ? null : $"{result.Ping.Latency:F1} ms ping";
                var jitter = result.Ping == null || result.Ping.Jitter <= 0 ? null : $"{result.Ping.Jitter:F1} ms jitter";
                Summary.Text = Join(result.Isp, result.Server?.Name, ping, jitter);
                Summary.ToolTip = Summary.Text;
            }
            _download.SetActive(true);
            _upload.SetActive(true);
            Status.Text = error ?? "Test complete";
            SetStatusDot(_highContrast
                ? (Brush)FindResource("AccentBrush")
                : new SolidColorBrush(error == null ? Color.FromRgb(0x4A, 0xDE, 0x80) : Color.FromRgb(0xF8, 0x71, 0x71)), pulse: false);
            Dismiss.Content = "Close";
            Hint.Text = "Esc or click outside to close";
            RunAgain.IsEnabled = true;
            Details.IsEnabled = result != null;
        }

        private void SetStatusDot(Brush fill, bool pulse)
        {
            StatusDot.Fill = fill;
            StatusDot.BeginAnimation(OpacityProperty, null);
            StatusDot.Opacity = 1;
            if (pulse && _animate)
            {
                StatusDot.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0.25, TimeSpan.FromMilliseconds(700))
                {
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever,
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut },
                });
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Activate();
            Dismiss.Focus();
            if (!_animate) return;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            Root.BeginAnimation(OpacityProperty, new DoubleAnimation(1, FadeIn) { EasingFunction = ease });
            CardScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, FadeIn) { EasingFunction = ease });
            CardScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, FadeIn) { EasingFunction = ease });
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            if (_closingAnimated || !_animate || !IsVisible) return;
            e.Cancel = true;
            _closingAnimated = true;
            var fade = new DoubleAnimation(0, FadeOut);
            fade.Completed += (_, _) => Dispatcher.BeginInvoke(new Action(Close));
            Root.BeginAnimation(OpacityProperty, fade);
            CardScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.96, FadeOut));
            CardScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.96, FadeOut));
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            // Cover the monitor the user is working on (the one under the cursor), not just the primary one.
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                if (GetCursorPos(out var cursor))
                {
                    var monitor = MonitorFromPoint(cursor, MonitorDefaultToNearest);
                    var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
                    if (monitor != IntPtr.Zero && GetMonitorInfo(monitor, ref info))
                    {
                        var r = info.Monitor;
                        SetWindowPos(hwnd, IntPtr.Zero, r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top, SwpNoZOrder | SwpNoActivate);
                    }
                }
            }
            catch (Exception)
            {
                // Fall back to maximizing on whatever monitor Windows picked.
            }
            WindowState = WindowState.Maximized;
        }

        private void Backdrop_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Clicking the dimmed area closes the overlay once the test is over; a stray click never cancels a test.
            if (!_running) Close();
        }

        private void RunAgain_Click(object sender, RoutedEventArgs e) => _run();
        private void Details_Click(object sender, RoutedEventArgs e) => new ResultsWindow(_result) { Owner = this, Topmost = true }.ShowDialog();
        private void Dismiss_Click(object sender, RoutedEventArgs e) => Close();

        private void OnClosed(object sender, EventArgs e)
        {
            _download.Dispose();
            _upload.Dispose();
            _cancel();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private const uint MonitorDefaultToNearest = 2;
        private const uint SwpNoZOrder = 0x0004;
        private const uint SwpNoActivate = 0x0010;

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorInfo
        {
            public int Size;
            public NativeRect Monitor;
            public NativeRect Work;
            public uint Flags;
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out NativePoint point);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);

        /// <summary>A 270° speedometer with a logarithmic 0–1000 Mbps scale, a glowing value arc and a floating needle.</summary>
        private sealed class Gauge : IDisposable
        {
            private const double Size = 264;
            private const double C = Size / 2;
            private const double R = 100;
            private const double Start = 135;
            private const double Sweep = 270;
            private const double ArcThickness = 14;
            private static readonly double[] Marks = { 0, 1, 5, 10, 50, 100, 250, 500, 1000 };

            private readonly string _label;
            private readonly bool _animate;
            private readonly Grid _host;
            private readonly TextBlock _reading;
            private readonly Path _valueArc;
            private readonly ArcSegment _arcSegment;
            private readonly RotateTransform _needleRotation = new RotateTransform(Start, C, C);
            private readonly Polygon _needle;
            private double? _target;
            private double _shown;
            private TimeSpan _lastFrame;
            private bool _rendering;

            public Gauge(Window window, Grid host, string label, string glyph, Color from, Color to, bool highContrast, bool animate)
            {
                _label = label;
                _animate = animate;
                _host = host;
                var text = (Brush)window.FindResource("TextBrush");
                var dim = (Brush)window.FindResource("DimBrush");
                var track = (Brush)window.FindResource("TrackBrush");
                Brush fill = highContrast
                    ? (Brush)window.FindResource("AccentBrush")
                    : new LinearGradientBrush(from, to, new Point(0, Size), new Point(Size, 0)) { MappingMode = BrushMappingMode.Absolute };

                var face = new Canvas { Width = Size, Height = Size, IsHitTestVisible = false };
                face.Children.Add(new Path
                {
                    Data = Arc(Sweep),
                    Stroke = track,
                    StrokeThickness = ArcThickness,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                });

                // Minor ticks every 6.75°, major ticks and labels at the scale marks.
                for (var i = 0; i <= 40; i++)
                {
                    face.Children.Add(Tick(Start + Sweep * i / 40, R - 20, R - 15, track, 1.5));
                }
                foreach (var mark in Marks)
                {
                    var angle = Start + Sweep * Fraction(mark);
                    face.Children.Add(Tick(angle, R - 24, R - 13, dim, 2));
                    var tickLabel = new TextBlock { Text = mark.ToString(CultureInfo.InvariantCulture), FontSize = 10, Foreground = dim };
                    tickLabel.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
                    var p = At(angle, R + 20);
                    Canvas.SetLeft(tickLabel, p.X - tickLabel.DesiredSize.Width / 2);
                    Canvas.SetTop(tickLabel, p.Y - tickLabel.DesiredSize.Height / 2);
                    face.Children.Add(tickLabel);
                }

                _arcSegment = new ArcSegment { Size = new System.Windows.Size(R, R), SweepDirection = SweepDirection.Clockwise };
                var figure = new PathFigure { StartPoint = At(Start, R), IsClosed = false };
                figure.Segments.Add(_arcSegment);
                _valueArc = new Path
                {
                    Data = new PathGeometry(new[] { figure }),
                    Stroke = fill,
                    StrokeThickness = ArcThickness,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                    Visibility = Visibility.Hidden,
                    Effect = highContrast ? null : new DropShadowEffect { Color = to, BlurRadius = 24, ShadowDepth = 0, Opacity = 0.85 },
                };
                face.Children.Add(_valueArc);

                // The needle floats between the number and the scale, so it never covers the reading.
                _needle = new Polygon
                {
                    Points = new PointCollection { new Point(C + 60, C - 4), new Point(C + R - 12, C - 1), new Point(C + R - 12, C + 1), new Point(C + 60, C + 4) },
                    Fill = highContrast ? text : new SolidColorBrush(Colors.White),
                    RenderTransform = _needleRotation,
                    Effect = highContrast ? null : new DropShadowEffect { Color = to, BlurRadius = 12, ShadowDepth = 0, Opacity = 0.9 },
                };
                face.Children.Add(_needle);

                _reading = new TextBlock { FontSize = 40, FontWeight = FontWeights.SemiBold, Foreground = text, TextAlignment = TextAlignment.Center };
                var center = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
                center.Children.Add(new TextBlock { Text = $"{glyph} {label.ToUpperInvariant()}", FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = dim, TextAlignment = TextAlignment.Center });
                center.Children.Add(_reading);
                center.Children.Add(new TextBlock { Text = "Mbps", FontSize = 12, Foreground = dim, TextAlignment = TextAlignment.Center });

                host.Width = Size;
                host.Height = Size;
                host.HorizontalAlignment = HorizontalAlignment.Center;
                host.Children.Add(face);
                host.Children.Add(center);
                Set(null);
                Render(0);
            }

            public void Set(double? mbps)
            {
                _target = mbps;
                AutomationProperties.SetName(_reading, mbps.HasValue ? $"{_label}: {mbps:F1} Mbps" : $"{_label}: not measured");
                if (!_animate)
                {
                    Render(mbps ?? 0);
                    return;
                }
                if (!_rendering)
                {
                    _rendering = true;
                    _lastFrame = TimeSpan.Zero;
                    CompositionTarget.Rendering += OnFrame;
                }
            }

            public void SetActive(bool active)
            {
                var opacity = active ? 1.0 : 0.45;
                if (_animate)
                {
                    _host.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(opacity, TimeSpan.FromMilliseconds(300)));
                }
                else
                {
                    _host.Opacity = opacity;
                }
            }

            public void Dispose()
            {
                if (_rendering)
                {
                    CompositionTarget.Rendering -= OnFrame;
                    _rendering = false;
                }
            }

            private void OnFrame(object sender, EventArgs e)
            {
                var now = ((RenderingEventArgs)e).RenderingTime;
                var dt = _lastFrame == TimeSpan.Zero ? 1 / 60.0 : Math.Clamp((now - _lastFrame).TotalSeconds, 0, 0.1);
                if (dt == 0) return;
                _lastFrame = now;

                // Ease toward the target on the dial's own (logarithmic) scale so the needle moves evenly.
                var target = _target ?? 0;
                var from = Fraction(_shown);
                var to = Fraction(target);
                var next = from + (to - from) * (1 - Math.Exp(-dt * 7));
                if (Math.Abs(to - next) < 0.0005)
                {
                    Render(target);
                    Dispose();
                    return;
                }
                Render(FromFraction(next));
            }

            private void Render(double mbps)
            {
                _shown = mbps;
                var sweep = Sweep * Fraction(mbps);
                _needleRotation.Angle = Start + sweep;
                _needle.Opacity = _target.HasValue || mbps > 0.05 ? 1 : 0.35;
                _valueArc.Visibility = sweep < 0.5 ? Visibility.Hidden : Visibility.Visible;
                _arcSegment.Point = At(Start + Math.Max(sweep, 0.5), R);
                _arcSegment.IsLargeArc = sweep > 180;
                _reading.Text = !_target.HasValue && mbps < 0.05
                    ? "—"
                    : mbps >= 1000 ? mbps.ToString("F0", CultureInfo.CurrentCulture) : mbps.ToString("F1", CultureInfo.CurrentCulture);
            }

            // ponytail: fixed logarithmic dial up to 1 Gbps; the numeric reading stays exact above it.
            private static double Fraction(double mbps) => Math.Clamp(Math.Log10(1 + Math.Max(mbps, 0)) / Math.Log10(1001), 0, 1);

            private static double FromFraction(double fraction) => Math.Pow(1001, fraction) - 1;

            private static Point At(double angle, double radius)
            {
                var rad = angle * Math.PI / 180;
                return new Point(C + radius * Math.Cos(rad), C + radius * Math.Sin(rad));
            }

            private static Geometry Arc(double sweep)
            {
                var end = At(Start + sweep, R);
                var figure = new PathFigure { StartPoint = At(Start, R) };
                figure.Segments.Add(new ArcSegment(end, new System.Windows.Size(R, R), 0, sweep > 180, SweepDirection.Clockwise, true));
                var geometry = new PathGeometry(new[] { figure });
                geometry.Freeze();
                return geometry;
            }

            private static Line Tick(double angle, double inner, double outer, Brush stroke, double thickness)
            {
                var a = At(angle, inner);
                var b = At(angle, outer);
                return new Line { X1 = a.X, Y1 = a.Y, X2 = b.X, Y2 = b.Y, Stroke = stroke, StrokeThickness = thickness, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            }
        }
    }
}
