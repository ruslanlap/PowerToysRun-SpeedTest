using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Community.PowerToys.Run.Plugin.SpeedTest
{
    public sealed class HistoryEntry
    {
        public DateTime Timestamp { get; set; }

        public double? Download { get; set; }

        public double? Upload { get; set; }

        public double? Latency { get; set; }

        public string Server { get; set; }

        public string Location { get; set; }

        public string Url { get; set; }
    }

    /// <summary>
    /// Saved test results, kept in memory so launcher queries never touch the disk.
    /// Loaded once on first use; the file lives in PowerToys Run's per-plugin settings folder.
    /// </summary>
    public sealed class HistoryStore
    {
        public const int MaxEntries = 50;
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

        private readonly string _path;
        private readonly string _legacyPath;
        private readonly object _gate = new();
        private List<HistoryEntry> _entries;

        public HistoryStore(string path, string legacyPath = null)
        {
            _path = path;
            _legacyPath = legacyPath;
        }

        public static string DefaultPath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Microsoft", "PowerToys", "PowerToys Run", "Settings", "Plugins",
                "Community.PowerToys.Run.Plugin.SpeedTest", "history.json");

        /// <summary>Oldest first.</summary>
        public IReadOnlyList<HistoryEntry> Entries
        {
            get
            {
                lock (_gate)
                {
                    return Load().ToArray();
                }
            }
        }

        public HistoryEntry Add(SpeedTestResult result, DateTime timestamp)
        {
            var entry = new HistoryEntry
            {
                Timestamp = timestamp,
                Download = result.DisplayDownloadSpeed,
                Upload = result.DisplayUploadSpeed,
                Latency = result.Ping?.Latency,
                Server = result.Server?.Name,
                Location = result.Server?.Location,
                Url = result.Result?.Url,
            };

            lock (_gate)
            {
                var entries = Load();
                entries.Add(entry);
                if (entries.Count > MaxEntries)
                {
                    entries.RemoveRange(0, entries.Count - MaxEntries);
                }
                Save(entries);
            }
            return entry;
        }

        private List<HistoryEntry> Load()
        {
            if (_entries != null) return _entries;

            // Earlier versions kept history next to the plugin DLL, where reinstalling the plugin deletes it.
            var source = File.Exists(_path) ? _path : _legacyPath != null && File.Exists(_legacyPath) ? _legacyPath : null;
            try
            {
                _entries = source == null
                    ? new List<HistoryEntry>()
                    : JsonSerializer.Deserialize<List<HistoryEntry>>(File.ReadAllText(source), Options) ?? new List<HistoryEntry>();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                Debug.WriteLine($"SpeedTest: could not read history: {ex.Message}");
                _entries = new List<HistoryEntry>();
            }

            if (source == _legacyPath && _entries.Count > 0)
            {
                Save(_entries);
            }
            return _entries;
        }

        private void Save(List<HistoryEntry> entries)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path));
                var temp = _path + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(entries, Options));
                File.Move(temp, _path, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Debug.WriteLine($"SpeedTest: could not save history: {ex.Message}");
            }
        }
    }
}
