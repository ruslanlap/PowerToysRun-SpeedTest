using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Community.PowerToys.Run.Plugin.SpeedTest.UnitTests
{
    [TestClass]
    public class SpeedTestPanelTests
    {
        [STATestMethod]
        public void PanelTransitionsBetweenLiveResultAndRetry()
        {
            int reruns = 0;
            int closes = 0;
            var panel = new SpeedTestPanel(() => reruns++, () => closes++);
            var status = (TextBlock)panel.FindName("Status");
            var retry = (Button)panel.FindName("RunAgain");
            var details = (Button)panel.FindName("Details");

            panel.BeginRun();
            Assert.IsFalse(retry.IsEnabled);
            panel.UpdateProgress(new SpeedTestProgress(SpeedTestPhase.Download, "Test server", 7.2, 125.5));
            Assert.AreEqual("Measuring download…", status.Text);

            panel.Finish(new SpeedTestResult());
            Assert.AreEqual("Test complete", status.Text);
            Assert.IsTrue(details.IsEnabled);
            retry.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));
            Assert.AreEqual(1, reruns);

            panel.BeginRun();
            panel.Finish(null, "Test canceled");
            Assert.AreEqual("Test canceled", status.Text);
            Assert.IsFalse(details.IsEnabled);
            Assert.IsTrue(retry.IsEnabled);
            panel.Close();
            Assert.AreEqual(1, closes);
        }

        [STATestMethod]
        public void PanelScalesCardToFitSmallViewport()
        {
            var panel = new SpeedTestPanel(() => { }, () => { });
            try
            {
                panel.BeginRun();
                panel.Finish(new SpeedTestResult());

                var root = (Grid)panel.FindName("Root");
                var card = (Border)panel.FindName("Card");
                var cardScale = (ScaleTransform)panel.FindName("CardScale");
                var runAgain = (Button)panel.FindName("RunAgain");
                var details = (Button)panel.FindName("Details");
                var dismiss = (Button)panel.FindName("Dismiss");

                Assert.IsNotNull(root);
                Assert.IsNotNull(card);
                Assert.IsNotNull(cardScale);

                // Ignore the entrance animation so bounds reflect the steady-state layout.
                cardScale.ScaleX = 1;
                cardScale.ScaleY = 1;

                var viewport = new Size(640, 360);
                root.Measure(viewport);
                root.Arrange(new Rect(viewport));
                root.UpdateLayout();

                Assert.IsTrue(card.ActualWidth > 0 && card.ActualHeight > 0);
                var cardBounds = card.TransformToAncestor(root).TransformBounds(new Rect(0, 0, card.ActualWidth, card.ActualHeight));
                Assert.IsTrue(cardBounds.Left >= 0, $"Card left ({cardBounds.Left}) clipped.");
                Assert.IsTrue(cardBounds.Top >= 0, $"Card top ({cardBounds.Top}) clipped.");
                Assert.IsTrue(cardBounds.Right <= viewport.Width, $"Card right ({cardBounds.Right}) exceeded {viewport.Width}.");
                Assert.IsTrue(cardBounds.Bottom <= viewport.Height, $"Card bottom ({cardBounds.Bottom}) exceeded {viewport.Height}.");

                var scaleX = cardBounds.Width / card.ActualWidth;
                var scaleY = cardBounds.Height / card.ActualHeight;
                Assert.IsTrue(scaleX > 0 && scaleX < 1, $"Expected horizontal scale < 1, got {scaleX}.");
                Assert.IsTrue(scaleY > 0 && scaleY < 1, $"Expected vertical scale < 1, got {scaleY}.");

                foreach (var button in new[] { runAgain, details, dismiss })
                {
                    Assert.IsNotNull(button);
                    Assert.IsTrue(button.ActualWidth > 0 && button.ActualHeight > 0);
                    var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(0, 0, button.ActualWidth, button.ActualHeight));
                    Assert.IsTrue(bounds.Left >= 0 && bounds.Top >= 0 && bounds.Right <= viewport.Width && bounds.Bottom <= viewport.Height,
                        $"Button '{button.Name}' bounds {bounds} clipped outside {viewport}.");
                }
            }
            finally
            {
                panel.Close();
            }
        }
    }
}
