using ManagedCommon;
using Microsoft.PowerToys.Settings.UI.Library;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.SpeedTest
{
    public class Main : IPlugin, IPluginI18n, ISettingProvider, IDisposable
    {
        public static string PluginID => "5A0F7ED1D3F24B0A900732839D0E43DB";
        public string Name => "SpeedTest";
        public string Description => "Test your internet speed with live speedometers.";

        private const string CopyToClipboardKey = "CopyToClipboard";
        private const string SaveHistoryKey = "SaveHistory";
        private const string PreferredServerKey = "PreferredServer";
        private const int HistoryResults = 10;

        private readonly string _pluginDirectory;
        private readonly HistoryStore _history;
        private PluginInitContext _context;
        private string _iconPath = "Images\\speedtest.dark.png";
        private SpeedTestPanel _panel;
        private CancellationTokenSource _run;
        private SpeedTestProgress _progress;

        private bool _copyToClipboard;
        private bool _saveHistory = true;
        private string _preferredServer = string.Empty;

        public Main()
            : this(null)
        {
        }

        public Main(HistoryStore history)
        {
            _pluginDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory;
            _history = history ?? new HistoryStore(HistoryStore.DefaultPath, Path.Combine(_pluginDirectory, "test_history.json"));
        }

        private bool IsRunning => _run != null;

        public void Init(PluginInitContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _context.API.ThemeChanged += OnThemeChanged;
            UpdateIconPath(_context.API.GetCurrentTheme());
        }

        public List<Result> Query(Query query)
        {
            var search = query?.Search?.Trim() ?? string.Empty;
            var results = new List<Result>();

            if (IsRunning)
            {
                results.Add(new Result
                {
                    Title = "Speed test in progress",
                    SubTitle = DescribeProgress(_progress) + " · Enter to show",
                    IcoPath = _iconPath,
                    Score = 100,
                    Action = _ =>
                    {
                        Application.Current.Dispatcher.InvokeAsync(() => _panel?.Activate());
                        return true;
                    },
                });
                results.Add(new Result
                {
                    Title = "Cancel speed test",
                    SubTitle = "Stop the running test",
                    IcoPath = _iconPath,
                    Score = Matches("cancel", search) || Matches("stop", search) ? 110 : 90,
                    Action = _ =>
                    {
                        Application.Current.Dispatcher.InvokeAsync(() => _run?.Cancel());
                        return true;
                    },
                });
                return results;
            }

            var history = _saveHistory ? _history.Entries : Array.Empty<HistoryEntry>();

            if (Matches("history", search) && search.Length > 0)
            {
                results.AddRange(history.Reverse().Take(HistoryResults).Select((entry, i) => HistoryResult(entry, 100 - i)));
                if (results.Count == 0)
                {
                    results.Add(new Result { Title = "No saved speed tests yet", SubTitle = "Run a test and it appears here", IcoPath = _iconPath, Action = _ => false });
                }
                return results;
            }

            if (Matches("run", search) || Matches("test", search) || Matches("speed", search) || !KnownKeyword(search))
            {
                results.Add(new Result
                {
                    Title = "Run speed test",
                    SubTitle = "Measure download, upload and latency with Ookla Speedtest",
                    IcoPath = _iconPath,
                    Score = 100,
                    Action = _ =>
                    {
                        Application.Current.Dispatcher.InvokeAsync(StartFromLauncher);
                        return true;
                    },
                });
            }

            if (history.Count > 0)
            {
                if (Matches("last", search))
                {
                    var last = HistoryResult(history[^1], 90);
                    last.Title = "Last: " + last.Title;
                    results.Add(last);
                }

                if (Matches("stats", search))
                {
                    var downloads = history.Where(h => h.Download.HasValue).Select(h => h.Download.Value).DefaultIfEmpty(0).ToArray();
                    var uploads = history.Where(h => h.Upload.HasValue).Select(h => h.Upload.Value).DefaultIfEmpty(0).ToArray();
                    results.Add(new Result
                    {
                        Title = $"Average ↓ {downloads.Average():F1}  ↑ {uploads.Average():F1} Mbps · best ↓ {downloads.Max():F1} Mbps",
                        SubTitle = $"Across {history.Count} saved tests",
                        IcoPath = _iconPath,
                        Score = 80,
                        Action = _ => false,
                    });
                }

                if (search.Length == 0)
                {
                    results.Add(new Result
                    {
                        Title = $"History ({history.Count} tests)",
                        SubTitle = "Enter to list recent results",
                        IcoPath = _iconPath,
                        Score = 70,
                        Action = _ =>
                        {
                            _context?.API.ChangeQuery($"{query?.ActionKeyword} history".TrimStart(), true);
                            return false;
                        },
                    });
                }
            }

            return results;
        }

        private static bool Matches(string keyword, string search) =>
            search.Length == 0 || keyword.StartsWith(search, StringComparison.OrdinalIgnoreCase);

        private static bool KnownKeyword(string search) =>
            search.Length > 0 && new[] { "history", "last", "stats", "cancel", "stop" }.Any(k => Matches(k, search));

        private Result HistoryResult(HistoryEntry entry, int score)
        {
            var summary = FormattableString.Invariant($"↓ {entry.Download ?? 0:F1} Mbps  ↑ {entry.Upload ?? 0:F1} Mbps  {entry.Latency ?? 0:F0} ms");
            var server = string.IsNullOrWhiteSpace(entry.Server) ? string.Empty : " · " + entry.Server;
            return new Result
            {
                Title = summary,
                SubTitle = entry.Timestamp.ToString("g", CultureInfo.CurrentCulture) + server + " · Enter to copy",
                IcoPath = _iconPath,
                Score = score,
                Action = _ =>
                {
                    var text = string.IsNullOrEmpty(entry.Url) ? summary : $"{summary}  {entry.Url}";
                    Application.Current.Dispatcher.InvokeAsync(() => Clipboard.SetText(text));
                    return true;
                },
            };
        }

        private static string DescribeProgress(SpeedTestProgress progress)
        {
            if (progress == null) return "Starting…";
            var parts = new List<string>();
            if (progress.DownloadMbps is double down) parts.Add($"↓ {down:F1} Mbps");
            if (progress.UploadMbps is double up) parts.Add($"↑ {up:F1} Mbps");
            if (progress.PingMs is double ping) parts.Add($"{ping:F0} ms");
            if (parts.Count == 0) parts.Add(progress.Phase == SpeedTestPhase.Connecting ? "Connecting…" : "Measuring…");
            return string.Join("  ", parts);
        }

        private void StartFromLauncher()
        {
            if (_panel == null)
            {
                _panel = new SpeedTestPanel(() => _ = RunAsync(), OnPanelClosed);
                _panel.Show();
            }
            else
            {
                _panel.Activate();
            }
            _ = RunAsync();
        }

        private void OnPanelClosed()
        {
            _panel = null;
            _run?.Cancel();
        }

        /// <summary>Runs on the UI thread; the CLI is read asynchronously and progress is marshalled back by <see cref="Progress{T}"/>.</summary>
        private async Task RunAsync()
        {
            var panel = _panel;
            if (IsRunning || panel == null) return;

            using var run = new CancellationTokenSource();
            _run = run;
            _progress = null;
            panel.BeginRun();

            try
            {
                var cli = SpeedTestCli.Locate(_pluginDirectory)
                    ?? throw new FileNotFoundException("Ookla Speedtest CLI (speedtest.exe) was not found next to the plugin or on PATH.");
                var progress = new Progress<SpeedTestProgress>(p =>
                {
                    _progress = p;
                    if (!run.IsCancellationRequested) panel.UpdateProgress(p);
                });

                var result = await SpeedTestCli.RunAsync(cli, _preferredServer, progress, run.Token);
                if (_saveHistory)
                {
                    await Task.Run(() => _history.Add(result, DateTime.Now));
                }
                panel.Finish(result);
                if (_copyToClipboard)
                {
                    Clipboard.SetText(result.ToString());
                }
            }
            catch (OperationCanceledException) when (run.IsCancellationRequested)
            {
                panel.Finish(null, "Test canceled");
            }
            catch (Exception ex)
            {
                panel.Finish(null, ex.Message);
            }
            finally
            {
                _run = null;
                _progress = null;
            }
        }

        private void UpdateIconPath(Theme theme)
        {
            _iconPath = theme == Theme.Light || theme == Theme.HighContrastWhite
                ? "Images\\speedtest.light.png"
                : "Images\\speedtest.dark.png";
        }

        private void OnThemeChanged(Theme oldTheme, Theme newTheme) => UpdateIconPath(newTheme);

        public string GetTranslatedPluginTitle() => Name;

        public string GetTranslatedPluginDescription() => Description;

        public Control CreateSettingPanel() => throw new NotImplementedException();

        public IEnumerable<PluginAdditionalOption> AdditionalOptions =>
            new List<PluginAdditionalOption>
            {
                new()
                {
                    Key = CopyToClipboardKey,
                    DisplayLabel = "Copy results to clipboard automatically",
                    Value = _copyToClipboard,
                    PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
                },
                new()
                {
                    Key = SaveHistoryKey,
                    DisplayLabel = "Save test history",
                    Value = _saveHistory,
                    PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
                },
                new()
                {
                    Key = PreferredServerKey,
                    DisplayLabel = "Preferred server ID",
                    DisplayDescription = "Optional. A numeric Speedtest server ID; leave empty to pick the best server automatically.",
                    PlaceholderText = "Automatic",
                    TextValue = _preferredServer,
                    PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Textbox,
                },
            };

        public void UpdateSettings(PowerLauncherPluginSettings settings)
        {
            var options = settings?.AdditionalOptions;
            if (options == null) return;
            _copyToClipboard = options.FirstOrDefault(o => o.Key == CopyToClipboardKey)?.Value ?? _copyToClipboard;
            _saveHistory = options.FirstOrDefault(o => o.Key == SaveHistoryKey)?.Value ?? _saveHistory;
            _preferredServer = options.FirstOrDefault(o => o.Key == PreferredServerKey)?.TextValue?.Trim() ?? string.Empty;
        }

        public void Dispose()
        {
            try
            {
                _run?.Cancel();
                var panel = _panel;
                panel?.Dispatcher.Invoke(panel.Close);
            }
            catch (Exception)
            {
                // PowerToys is shutting down; nothing useful to report.
            }

            if (_context?.API != null)
            {
                _context.API.ThemeChanged -= OnThemeChanged;
            }
            _context = null;
            GC.SuppressFinalize(this);
        }
    }
}
