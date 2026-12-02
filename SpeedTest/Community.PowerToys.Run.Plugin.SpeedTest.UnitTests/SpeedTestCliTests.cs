using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Community.PowerToys.Run.Plugin.SpeedTest.UnitTests
{
    [TestClass]
    public class SpeedTestCliTests
    {
        // Shape of `speedtest --format=jsonl --progress=yes` output (Ookla CLI 1.2), trimmed.
        private const string TestStart = "{\"type\":\"testStart\",\"timestamp\":\"2026-12-02T10:00:00Z\",\"isp\":\"Example ISP\",\"server\":{\"id\":1234,\"name\":\"Example Host\",\"location\":\"Kyiv\",\"country\":\"Ukraine\"}}";
        private const string Ping = "{\"type\":\"ping\",\"timestamp\":\"2026-12-02T10:00:01Z\",\"ping\":{\"jitter\":0.4,\"latency\":7.25,\"progress\":0.5}}";
        private const string Download = "{\"type\":\"download\",\"timestamp\":\"2026-12-02T10:00:03Z\",\"download\":{\"bandwidth\":60912500,\"bytes\":1000,\"elapsed\":500,\"progress\":0.3}}";
        private const string Upload = "{\"type\":\"upload\",\"timestamp\":\"2026-12-02T10:00:09Z\",\"upload\":{\"bandwidth\":12500000,\"bytes\":1000,\"elapsed\":500,\"progress\":0.6}}";
        private const string Result = "{\"type\":\"result\",\"timestamp\":\"2026-12-02T10:00:15Z\",\"ping\":{\"jitter\":0.4,\"latency\":7.25},\"download\":{\"bandwidth\":61000000,\"bytes\":1,\"elapsed\":1},\"upload\":{\"bandwidth\":12600000,\"bytes\":1,\"elapsed\":1},\"packetLoss\":0,\"isp\":\"Example ISP\",\"server\":{\"id\":1234,\"name\":\"Example Host\",\"location\":\"Kyiv\",\"country\":\"Ukraine\"},\"result\":{\"id\":\"abc\",\"url\":\"https://www.speedtest.net/result/c/abc\"}}";

        [TestMethod]
        public void StreamedLinesBecomeProgressAndResult()
        {
            var parser = new SpeedTestJsonl();
            Assert.AreEqual(SpeedTestPhase.Connecting, parser.Progress.Phase);

            Assert.IsTrue(parser.Feed(TestStart));
            Assert.AreEqual("Example Host · Kyiv", parser.Progress.Server);

            Assert.IsTrue(parser.Feed(Ping));
            Assert.AreEqual(SpeedTestPhase.Ping, parser.Progress.Phase);
            Assert.AreEqual(7.25, parser.Progress.PingMs);

            Assert.IsTrue(parser.Feed(Download));
            Assert.AreEqual(SpeedTestPhase.Download, parser.Progress.Phase);
            Assert.AreEqual(487.3, parser.Progress.DownloadMbps.Value, 0.001);

            Assert.IsTrue(parser.Feed(Upload));
            Assert.AreEqual(SpeedTestPhase.Upload, parser.Progress.Phase);
            Assert.AreEqual(100.0, parser.Progress.UploadMbps.Value, 0.001);
            Assert.AreEqual(487.3, parser.Progress.DownloadMbps.Value, 0.001, "download reading is kept during upload");

            Assert.IsFalse(parser.Feed(Result));
            Assert.IsNotNull(parser.Result);
            Assert.AreEqual(488.0, parser.Result.DisplayDownloadSpeed, 0.001);
            Assert.AreEqual(100.8, parser.Result.DisplayUploadSpeed, 0.001);
            Assert.AreEqual("Example ISP", parser.Result.Isp);
            Assert.AreEqual("https://www.speedtest.net/result/c/abc", parser.Result.Result.Url);
        }

        [TestMethod]
        public void ErrorLogIsKeptAndNoiseIsIgnored()
        {
            var parser = new SpeedTestJsonl();
            Assert.IsFalse(parser.Feed(""));
            Assert.IsFalse(parser.Feed("Speedtest by Ookla"));
            Assert.IsFalse(parser.Feed("{not json"));
            Assert.IsFalse(parser.Feed("{\"type\":\"log\",\"level\":\"warning\",\"message\":\"slow\"}"));
            Assert.IsFalse(parser.Feed("{\"type\":\"log\",\"level\":\"error\",\"message\":\"Cannot open socket\"}"));
            Assert.AreEqual("Cannot open socket", parser.Error);
            Assert.IsNull(parser.Result);
        }

        [TestMethod]
        public void OnlyNumericServerIdsArePassedToTheCli()
        {
            Assert.IsTrue(SpeedTestCli.IsValidServerId("12345"));
            Assert.IsTrue(SpeedTestCli.IsValidServerId(" 42 "));
            Assert.IsFalse(SpeedTestCli.IsValidServerId(""));
            Assert.IsFalse(SpeedTestCli.IsValidServerId(null));
            Assert.IsFalse(SpeedTestCli.IsValidServerId("1 --help"));
        }
    }
}
