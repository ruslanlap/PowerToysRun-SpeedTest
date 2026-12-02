using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Community.PowerToys.Run.Plugin.SpeedTest
{
    public enum SpeedTestPhase
    {
        Connecting,
        Ping,
        Download,
        Upload,
    }

    /// <summary>A snapshot of a running test, reported to the UI as the CLI streams progress.</summary>
    public sealed record SpeedTestProgress(
        SpeedTestPhase Phase,
        string Server = null,
        double? PingMs = null,
        double? DownloadMbps = null,
        double? UploadMbps = null);

    /// <summary>Runs Ookla's Speedtest CLI and reads its machine-readable JSON Lines output.</summary>
    public static class SpeedTestCli
    {
        public const string ExecutableName = "speedtest.exe";

        /// <summary>The bundled CLI next to the plugin, else one on PATH, else null. Never starts a process.</summary>
        public static string Locate(string pluginDirectory)
        {
            var bundled = Path.Combine(pluginDirectory ?? AppContext.BaseDirectory, ExecutableName);
            if (File.Exists(bundled)) return bundled;

            var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            return path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(dir =>
                {
                    try { return Path.Combine(dir.Trim().Trim('"'), ExecutableName); }
                    catch (ArgumentException) { return null; }
                })
                .FirstOrDefault(File.Exists);
        }

        public static async Task<SpeedTestResult> RunAsync(string executable, string serverId, IProgress<SpeedTestProgress> progress, CancellationToken token)
        {
            var psi = new ProcessStartInfo
            {
                FileName = executable,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
            };
            psi.ArgumentList.Add("--accept-license");
            psi.ArgumentList.Add("--accept-gdpr");
            psi.ArgumentList.Add("--format=jsonl");
            psi.ArgumentList.Add("--progress=yes");
            if (IsValidServerId(serverId))
            {
                psi.ArgumentList.Add($"--server-id={serverId.Trim()}");
            }

            token.ThrowIfCancellationRequested();
            using var process = new Process { StartInfo = psi };
            process.Start();
            using var kill = token.Register(() =>
            {
                try
                {
                    if (!process.HasExited) process.Kill(entireProcessTree: true);
                }
                catch (InvalidOperationException)
                {
                }
            });

            var stderr = process.StandardError.ReadToEndAsync(token);
            var parser = new SpeedTestJsonl();
            progress?.Report(parser.Progress);

            string line;
            while ((line = await process.StandardOutput.ReadLineAsync(token)) != null)
            {
                if (parser.Feed(line)) progress?.Report(parser.Progress);
            }

            await process.WaitForExitAsync(token);
            token.ThrowIfCancellationRequested();

            if (parser.Result != null && process.ExitCode == 0)
            {
                return parser.Result;
            }

            var detail = parser.Error ?? FirstLine(await stderr);
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(detail)
                ? $"Speedtest CLI exited with code {process.ExitCode}."
                : detail);
        }

        public static bool IsValidServerId(string serverId) =>
            !string.IsNullOrWhiteSpace(serverId) && serverId.Trim().All(char.IsAsciiDigit);

        private static string FirstLine(string text) =>
            text?.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
    }

    /// <summary>
    /// Stateful parser for <c>speedtest --format=jsonl --progress=yes</c>: each line is a JSON object whose
    /// <c>type</c> is testStart, ping, download, upload, result or log.
    /// </summary>
    public sealed class SpeedTestJsonl
    {
        private static readonly JsonSerializerOptions ResultOptions = new() { PropertyNameCaseInsensitive = true };

        public SpeedTestProgress Progress { get; private set; } = new(SpeedTestPhase.Connecting);

        public SpeedTestResult Result { get; private set; }

        public string Error { get; private set; }

        /// <summary>Consumes one output line. Returns true when <see cref="Progress"/> changed.</summary>
        public bool Feed(string line)
        {
            if (string.IsNullOrWhiteSpace(line) || line[0] != '{') return false;

            try
            {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                if (!root.TryGetProperty("type", out var typeElement)) return false;

                switch (typeElement.GetString())
                {
                    case "testStart":
                        Progress = Progress with { Server = ServerLabel(root) };
                        return true;
                    case "ping":
                        Progress = Progress with { Phase = SpeedTestPhase.Ping, PingMs = Number(root, "ping", "latency") ?? Progress.PingMs };
                        return true;
                    case "download":
                        Progress = Progress with { Phase = SpeedTestPhase.Download, DownloadMbps = Mbps(root, "download") ?? Progress.DownloadMbps };
                        return true;
                    case "upload":
                        Progress = Progress with { Phase = SpeedTestPhase.Upload, UploadMbps = Mbps(root, "upload") ?? Progress.UploadMbps };
                        return true;
                    case "result":
                        Result = root.Deserialize<SpeedTestResult>(ResultOptions);
                        return false;
                    case "log":
                        if (root.TryGetProperty("level", out var level) && level.GetString() == "error"
                            && root.TryGetProperty("message", out var message))
                        {
                            Error ??= message.GetString();
                        }
                        return false;
                    default:
                        return false;
                }
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private static string ServerLabel(JsonElement root)
        {
            if (!root.TryGetProperty("server", out var server)) return null;
            var name = Text(server, "name");
            var location = Text(server, "location");
            return string.IsNullOrEmpty(location) ? name : string.IsNullOrEmpty(name) ? location : $"{name} · {location}";
        }

        private static double? Mbps(JsonElement root, string section) =>
            Number(root, section, "bandwidth") is double bytesPerSecond ? bytesPerSecond * 8 / 1_000_000 : null;

        private static double? Number(JsonElement root, string section, string property) =>
            root.TryGetProperty(section, out var s) && s.ValueKind == JsonValueKind.Object
                && s.TryGetProperty(property, out var p) && p.ValueKind == JsonValueKind.Number
                ? p.GetDouble()
                : null;

        private static string Text(JsonElement obj, string property) =>
            obj.TryGetProperty(property, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;
    }
}
