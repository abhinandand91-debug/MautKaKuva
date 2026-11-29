using MautKaKuva.Flow;
using NUnit.Framework;

namespace MautKaKuva.Tests
{
    public sealed class LoadProgressTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void TargetIsLimitedByRealLoading()
        {
            Assert.AreEqual(0.5f, LoadProgress.Target(0.45f, 10f, 2f), Tolerance);
        }

        [Test]
        public void TargetIsLimitedByMinimumDisplayTime()
        {
            Assert.AreEqual(0.25f, LoadProgress.Target(0.9f, 0.5f, 2f), Tolerance);
        }

        [Test]
        public void TargetReachesOneWhenBothAreDone()
        {
            Assert.AreEqual(1f, LoadProgress.Target(0.9f, 3f, 2f), Tolerance);
        }

        [Test]
        public void ZeroMinimumTimeFollowsRealProgress()
        {
            Assert.AreEqual(1f, LoadProgress.Target(0.9f, 0f, 0f), Tolerance);
        }

        [Test]
        public void FinishNeedsFullBarAndReadyScene()
        {
            Assert.IsFalse(LoadProgress.IsFinished(1f, 0.5f));
            Assert.IsFalse(LoadProgress.IsFinished(0.9f, 0.9f));
            Assert.IsTrue(LoadProgress.IsFinished(1f, 0.9f));
        }
    }
}
