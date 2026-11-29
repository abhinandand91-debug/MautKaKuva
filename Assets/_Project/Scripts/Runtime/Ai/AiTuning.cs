using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Ai
{
    public sealed class AiTuning
    {
        public float ReactionSeconds;
        public float AimErrorDegrees;
        public float Aggression;
        public float Courage;
        public float AttackSeconds;
        public float RestSeconds;
        public float PreferredRange;
        public float SteerRate;
        public float Wobble;
        public float TowWillingness;
        public float Teamwork;

        public static AiTuning Easy()
        {
            return new AiTuning
            {
                ReactionSeconds = 0.45f,
                AimErrorDegrees = 14f,
                Aggression = 0.5f,
                Courage = 0.25f,
                AttackSeconds = 1.6f,
                RestSeconds = 2.4f,
                PreferredRange = 11f,
                SteerRate = 3.5f,
                Wobble = 0.5f,
                TowWillingness = 0.5f,
                Teamwork = 0.5f
            };
        }

        public static AiTuning Hard()
        {
            return new AiTuning
            {
                ReactionSeconds = 0.15f,
                AimErrorDegrees = 3f,
                Aggression = 0.9f,
                Courage = 0.12f,
                AttackSeconds = 3f,
                RestSeconds = 1.2f,
                PreferredRange = 8f,
                SteerRate = 7f,
                Wobble = 0.15f,
                TowWillingness = 0.9f,
                Teamwork = 0.95f
            };
        }

        public static AiTuning FromProfile(AiProfileData profile)
        {
            return new AiTuning
            {
                ReactionSeconds = profile.ReactionSeconds,
                AimErrorDegrees = profile.AimErrorDegrees,
                Aggression = profile.Aggression,
                Courage = profile.Courage,
                AttackSeconds = profile.AttackSeconds,
                RestSeconds = profile.RestSeconds,
                PreferredRange = profile.PreferredRange,
                SteerRate = profile.SteerRate,
                Wobble = profile.Wobble,
                TowWillingness = profile.TowWillingness,
                Teamwork = 0.7f
            };
        }

        public static AiTuning Lerp(AiTuning from, AiTuning to, float t)
        {
            return new AiTuning
            {
                ReactionSeconds = Mathf.Lerp(from.ReactionSeconds, to.ReactionSeconds, t),
                AimErrorDegrees = Mathf.Lerp(from.AimErrorDegrees, to.AimErrorDegrees, t),
                Aggression = Mathf.Lerp(from.Aggression, to.Aggression, t),
                Courage = Mathf.Lerp(from.Courage, to.Courage, t),
                AttackSeconds = Mathf.Lerp(from.AttackSeconds, to.AttackSeconds, t),
                RestSeconds = Mathf.Lerp(from.RestSeconds, to.RestSeconds, t),
                PreferredRange = Mathf.Lerp(from.PreferredRange, to.PreferredRange, t),
                SteerRate = Mathf.Lerp(from.SteerRate, to.SteerRate, t),
                Wobble = Mathf.Lerp(from.Wobble, to.Wobble, t),
                TowWillingness = Mathf.Lerp(from.TowWillingness, to.TowWillingness, t),
                Teamwork = Mathf.Lerp(from.Teamwork, to.Teamwork, t)
            };
        }

        public static AiTuning FromDifficulty(float difficulty)
        {
            return Lerp(Easy(), Hard(), Mathf.Clamp01(difficulty));
        }
    }
}
