using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CombatFeedbackHub : MonoBehaviour
    {
        private const string MaterialResource = "CombatFxParticle";

        private CombatFeedbackRouter router;
        private CombatEffectsSink effects;
        private CombatAudio audio;
        private HitMarkerView marker;
        private bool lockActive;
        private MatchContext matchContext;
        private ICameraBoost cameraBoost;
        private SpeedLinesView speedLines;
        private float boostLevel;
        private bool wasBoosting;

        public float BoostLevel => boostLevel;

        public SpeedLinesView SpeedLines => speedLines;

        public CombatEffectsSink Effects => effects;

        public CombatAudio Audio => audio;

        public HitMarkerView Marker => marker;

        public static CombatFeedbackHub Create(MatchContext context, MatchPresenter presenter, ICameraBoost cameraBoost = null)
        {
            GameObject host = new GameObject("CombatFeedback");
            CombatFeedbackHub hub = host.AddComponent<CombatFeedbackHub>();
            hub.Build(context, presenter, cameraBoost);
            return hub;
        }

        private void Build(MatchContext context, MatchPresenter presenter, ICameraBoost boost)
        {
            matchContext = context;
            cameraBoost = boost;
            Material material = Resources.Load<Material>(MaterialResource);

            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default"));
            }

            effects = new CombatEffectsSink(transform, material);
            audio = gameObject.AddComponent<CombatAudio>();
            marker = HitMarkerView.Create(transform);
            router = new CombatFeedbackRouter(() => Time.unscaledTime);
            router.AddSink(effects);
            router.AddSink(new CombatAudioSink(audio));
            router.AddSink(new CombatHudSink(marker));
            router.AddSink(new CombatVehicleSink(presenter.ViewOf));
            router.Begin(context);
            Camera view = Camera.main;

            if (view != null)
            {
                speedLines = SpeedLinesView.Create(view.transform, material);
            }
        }

        private void Update()
        {
            if (matchContext == null)
            {
                return;
            }

            CarState player = matchContext.Player;
            bool boosting = player != null && player.IsAlive && player.IsBoosting();
            boostLevel = Mathf.MoveTowards(boostLevel, boosting ? 1f : 0f, Time.unscaledDeltaTime * 6f);

            if (cameraBoost != null)
            {
                cameraBoost.SetBoost(boostLevel);
            }

            if (speedLines != null)
            {
                speedLines.SetAmount(boostLevel);
            }

            if (boosting && !wasBoosting)
            {
                audio.Play(CombatCue.BoostOn, 0.9f);
            }

            wasBoosting = boosting;
        }

        public void NotifyLock(bool active)
        {
            if (active == lockActive)
            {
                return;
            }

            lockActive = active;
            audio.Play(active ? CombatCue.LockOn : CombatCue.LockLost, 0.5f);
        }

        public void End()
        {
            if (cameraBoost != null)
            {
                cameraBoost.SetBoost(0f);
            }

            router.End();
            effects.StopAll();
            Destroy(gameObject);
        }
    }
}
