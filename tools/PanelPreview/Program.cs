using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Community.PowerToys.Run.Plugin.SpeedTest;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };

        var live = Open();
        live.BeginRun();
        live.UpdateProgress(487.3, 94.6, "Measuring upload…", "Example ISP · Kyiv");
        Snap(live, Path.Combine(outDir, "overlay-live.png"));

        var done = Open();
        done.BeginRun();
        done.Finish(new SpeedTestResult
        {
            Download = new SpeedTestResult.DownloadInfo { Bandwidth = 60_912_500 },
            Upload = new SpeedTestResult.UploadInfo { Bandwidth = 13_037_500 },
            Ping = new SpeedTestResult.PingInfo { Latency = 7.4 },
            Server = new SpeedTestResult.ServerInfo { Name = "Example ISP · Kyiv" },
        });
        Snap(done, Path.Combine(outDir, "overlay-result.png"));
        app.Shutdown();
    }

    private static SpeedTestPanel Open()
    {
        var panel = new SpeedTestPanel(() => { }, () => { });
        panel.Show();
        panel.WindowState = WindowState.Normal;
        panel.Left = 0; panel.Top = 0; panel.Width = 1200; panel.Height = 760;
        return panel;
    }

    private static void Snap(Window window, string path)
    {
        Pump(TimeSpan.FromSeconds(3));
        var root = (FrameworkElement)window.Content;
        int w = (int)root.ActualWidth, h = (int)root.ActualHeight;
        var bmp = new RenderTargetBitmap(w * 2, h * 2, 192, 192, PixelFormats.Pbgra32);
        bmp.Render(root);
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(bmp));
        using var fs = File.Create(path);
        enc.Save(fs);
        Console.WriteLine($"{path}: {w}x{h}");
        window.Close();
        Pump(TimeSpan.FromMilliseconds(400));
    }

    private static void Pump(TimeSpan time)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = time };
        timer.Tick += (_, _) => { timer.Stop(); frame.Continue = false; };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }
}
