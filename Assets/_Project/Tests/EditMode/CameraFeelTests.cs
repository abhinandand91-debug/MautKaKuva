using MautKaKuva.Presentation;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class CameraFeelTests
    {
        [Test]
        public void TraumaClampsToOne()
        {
            CameraShake shake = new CameraShake();

            shake.Add(0.8f);
            shake.Add(0.8f);

            Assert.AreEqual(1f, shake.Trauma, 0.0001f);
        }

        [Test]
        public void TraumaDecaysToZero()
        {
            CameraShake shake = new CameraShake();
            shake.Add(0.5f);

            shake.Step(1f, 1f);

            Assert.AreEqual(0f, shake.Trauma, 0.0001f);
        }

        [Test]
        public void NoTraumaMeansNoOffset()
        {
            CameraShake shake = new CameraShake();

            Vector2 offset = shake.Offset(3f, 20f, 1f);

            Assert.AreEqual(Vector2.zero, offset);
        }

        [Test]
        public void OffsetStaysWithinMaximum()
        {
            CameraShake shake = new CameraShake();
            shake.Add(1f);

            Vector2 offset = shake.Offset(1.7f, 20f, 0.5f);

            Assert.LessOrEqual(Mathf.Abs(offset.x), 0.5f);
            Assert.LessOrEqual(Mathf.Abs(offset.y), 0.5f);
        }

        [Test]
        public void HitStopSlowsThenRecovers()
        {
            HitStop stop = new HitStop();

            stop.Trigger(0.1f, 0.05f);
            Assert.AreEqual(0.05f, stop.TimeScale, 0.0001f);

            stop.Step(0.2f);
            Assert.AreEqual(1f, stop.TimeScale, 0.0001f);
        }

        [Test]
        public void ShorterHitStopDoesNotCutLongerOne()
        {
            HitStop stop = new HitStop();
            stop.Trigger(0.2f, 0.05f);

            stop.Trigger(0.05f, 0.5f);

            Assert.AreEqual(0.05f, stop.TimeScale, 0.0001f);
        }

        [Test]
        public void CancelRestoresNormalTime()
        {
            HitStop stop = new HitStop();
            stop.Trigger(1f, 0.05f);

            stop.Cancel();

            Assert.AreEqual(1f, stop.TimeScale, 0.0001f);
        }
    }
}
