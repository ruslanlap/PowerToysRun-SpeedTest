using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.SpeedTest.UnitTests
{
    [TestClass]
    public class MainTests
    {
        private string _dir;
        private HistoryStore _history;
        private Main _main;

        [TestInitialize]
        public void TestInitialize()
        {
            _dir = Path.Combine(Path.GetTempPath(), "speedtest-tests-" + Guid.NewGuid().ToString("N"));
            _history = new HistoryStore(Path.Combine(_dir, "history.json"));
            _main = new Main(_history);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            _main.Dispose();
            if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
        }

        [TestMethod]
        public void EmptyQueryOffersOnlyTheTestWithoutHistory()
        {
            var results = _main.Query(new(""));
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Run speed test", results[0].Title);
            Assert.IsFalse(results.Any(r => r.Title.Contains("Quick", StringComparison.OrdinalIgnoreCase)));
        }

        [TestMethod]
        public void SavedResultsShowLastStatsAndHistory()
        {
            AddResult(100, 20, new DateTime(2026, 12, 1, 9, 0, 0));
            AddResult(300, 40, new DateTime(2026, 12, 2, 9, 0, 0));

            var all = _main.Query(new(""));
            Assert.IsTrue(all.Any(r => r.Title.StartsWith("Last: ↓ 300.0 Mbps")));
            Assert.IsTrue(all.Any(r => r.Title.StartsWith("Average ↓ 200.0")));
            Assert.IsTrue(all.Any(r => r.Title == "History (2 tests)"));

            var history = _main.Query(new("hist"));
            Assert.AreEqual(2, history.Count);
            StringAssert.StartsWith(history[0].Title, "↓ 300.0 Mbps", "newest first");

            var last = _main.Query(new("last"));
            Assert.AreEqual(1, last.Count);
        }

        [TestMethod]
        public void HistoryIsCappedAndPersisted()
        {
            for (var i = 0; i < HistoryStore.MaxEntries + 5; i++)
            {
                AddResult(i, 1, DateTime.Now);
            }

            var reloaded = new HistoryStore(Path.Combine(_dir, "history.json")).Entries;
            Assert.AreEqual(HistoryStore.MaxEntries, reloaded.Count);
            Assert.AreEqual(HistoryStore.MaxEntries + 4, reloaded[^1].Download.Value, 0.001);
        }

        [TestMethod]
        public void LegacyHistoryIsMigrated()
        {
            Directory.CreateDirectory(_dir);
            var legacy = Path.Combine(_dir, "test_history.json");
            File.WriteAllText(legacy, "[{\"Timestamp\":\"2025-09-01T10:00:00\",\"Download\":250,\"Upload\":50,\"Latency\":9.5,\"Server\":\"Old\",\"Location\":\"Lviv\"}]");

            var store = new HistoryStore(Path.Combine(_dir, "new", "history.json"), legacy);
            Assert.AreEqual(1, store.Entries.Count);
            Assert.AreEqual("Old", store.Entries[0].Server);
            Assert.IsTrue(File.Exists(Path.Combine(_dir, "new", "history.json")));
        }

        private void AddResult(double downMbps, double upMbps, DateTime when)
        {
            _history.Add(new SpeedTestResult
            {
                Download = new SpeedTestResult.DownloadInfo { Bandwidth = (long)(downMbps * 125_000) },
                Upload = new SpeedTestResult.UploadInfo { Bandwidth = (long)(upMbps * 125_000) },
                Ping = new SpeedTestResult.PingInfo { Latency = 8 },
                Server = new SpeedTestResult.ServerInfo { Name = "Example" },
            }, when);
        }
    }
}
