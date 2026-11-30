using System.Collections.Generic;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CombatAudio : MonoBehaviour, ICuePlayer
    {
        private const int VoiceCount = 8;
        private const float PitchVariation = 0.06f;
        private const float MasterVolume = 0.7f;
        private const string ResourceFolder = "CombatAudio/";

        private readonly AudioSource[] voices = new AudioSource[VoiceCount];
        private readonly Dictionary<CombatCue, AudioClip> clips = new Dictionary<CombatCue, AudioClip>();
        private readonly CueThrottle throttle = new CueThrottle();
        private System.Random random;
        private int nextVoice;

        public int VoiceTotal => voices.Length;

        public int PlayedCount { get; private set; }

        private void Awake()
        {
            random = new System.Random(7);

            for (int i = 0; i < voices.Length; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                voices[i] = source;
            }

            foreach (CombatCue cue in System.Enum.GetValues(typeof(CombatCue)))
            {
                AudioClip designerClip = Resources.Load<AudioClip>(ResourceFolder + cue);
                clips[cue] = designerClip != null ? designerClip : PlaceholderSounds.Create(cue);
            }
        }

        public void Play(CombatCue cue, float volume)
        {
            if (!throttle.Allow(cue, Time.unscaledTime) || !clips.TryGetValue(cue, out AudioClip clip) || clip == null)
            {
                return;
            }

            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            voice.pitch = 1f + ((float)random.NextDouble() * 2f - 1f) * PitchVariation;
            voice.volume = Mathf.Clamp01(volume) * MasterVolume;
            voice.clip = clip;
            voice.Play();
            PlayedCount++;
        }
    }
}
