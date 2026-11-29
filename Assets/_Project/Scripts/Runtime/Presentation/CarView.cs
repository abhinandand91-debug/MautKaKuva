using MautKaKuva.Simulation;
using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.Presentation
{
    public sealed class CarView : MonoBehaviour
    {
        [SerializeField] private Renderer[] tintRenderers;
        [SerializeField] private int[] tintMaterialIndices;
        [SerializeField] private WheelAnimator wheels;
        [SerializeField] private GameObject bladeVisual;
        [SerializeField] private GameObject gunVisual;
        [SerializeField] private GameObject boostVisual;
        [SerializeField] private GameObject flameVisual;
        [SerializeField] private GameObject shieldVisual;
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private GameObject freezeRoot;
        [SerializeField] private Image freezeFill;
        [SerializeField] private LockMarker lockMarker;
        [SerializeField] private Transform captureRing;
        [SerializeField] private Transform trailAnchor;
        [SerializeField] private SpriteRenderer stickerRenderer;
        [SerializeField] private Sprite[] stickerSprites;
        [SerializeField] private GameObject healthRoot;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text freezeLabel;
        [SerializeField] private Color freezeCalmColor = new Color(0.35f, 0.9f, 1f);
        [SerializeField] private Color freezeUrgentColor = new Color(1f, 0.25f, 0.18f);
        [SerializeField] private TrailRenderer[] skidTrails;
        [SerializeField] private float skidSlip = 2.2f;
        [SerializeField] private float maxDustRate = 55f;
        [SerializeField] private float dustMinSpeed = 2f;
        [SerializeField] private int sparkCount = 14;
        [SerializeField] private float rollPerLateralSpeed = 2.2f;
        [SerializeField] private float maxRoll = 9f;
        [SerializeField] private float pitchFromThrottle = 2.5f;
        [SerializeField] private float tiltSharpness = 12f;
        [SerializeField] private Color frozenColor = new Color(0.4f, 0.9f, 1f);
        [SerializeField] private Color doomedColor = new Color(1f, 0.25f, 0.2f);

        private ParticleSystem.EmissionModule dustEmission;
        private Camera viewCamera;
        private int shownSeconds = -1;
        private int shownHealthKey = -1;
        private MaterialPropertyBlock block;
        private CarState state;
        private Color teamColor;
        private Color shownColor;
        private float roll;
        private float pitch;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            dustEmission = dust.emission;
        }

        public void PlayHit()
        {
            sparks.Emit(sparkCount);
        }

        public CarState State => state;

        private const float StickerWorldSize = 1.05f;
        private const float TrailMinSpeed = 2.5f;
        private GameObject trailPrefab;
        private GameObject trailInstance;
        private TrailRenderer[] trails;
        private const float RingSpriteWorldSize = 2.56f;
        private float captureRadius;

        public bool ShowHealthBar { get; set; } = true;

        public void SetTrail(GameObject prefab)
        {
            if (trailAnchor == null || prefab == trailPrefab)
            {
                return;
            }

            if (trailInstance != null)
            {
                Destroy(trailInstance);
                trailInstance = null;
                trails = new TrailRenderer[0];
            }

            trailPrefab = prefab;

            if (prefab == null)
            {
                return;
            }

            trailInstance = Instantiate(prefab, trailAnchor);
            trailInstance.transform.localPosition = Vector3.zero;
            trailInstance.transform.localRotation = Quaternion.identity;
            trails = trailInstance.GetComponentsInChildren<TrailRenderer>();
        }

        private void UpdateTrail()
        {
            if (trails == null || trails.Length == 0)
            {
                return;
            }

            bool moving = state.CanMove && state.Velocity.sqrMagnitude > TrailMinSpeed * TrailMinSpeed;

            for (int i = 0; i < trails.Length; i++)
            {
                trails[i].emitting = moving;
            }
        }

        private void ClearTrails()
        {
            if (trails == null)
            {
                return;
            }

            for (int i = 0; i < trails.Length; i++)
            {
                trails[i].Clear();
            }
        }

        public void SetCaptureRadius(float radius)
        {
            captureRadius = radius;

            if (captureRing != null)
            {
                float size = radius * 2f / RingSpriteWorldSize;
                captureRing.localScale = new Vector3(size, size, 1f);
            }
        }

        private void UpdateCaptureRing()
        {
            if (captureRing == null)
            {
                return;
            }

            bool show = captureRadius > 0f && state.IsAlive && state.Phase == CarPhase.Frozen && !state.IsTowed;

            if (captureRing.gameObject.activeSelf != show)
            {
                captureRing.gameObject.SetActive(show);
            }
        }

        public void SetSticker(int index)
        {
            if (stickerRenderer == null)
            {
                return;
            }

            bool show = index > 0 && index <= stickerSprites.Length;
            stickerRenderer.gameObject.SetActive(show);

            if (show)
            {
                Sprite sprite = stickerSprites[index - 1];
                stickerRenderer.sprite = sprite;
                stickerRenderer.transform.localScale = Vector3.one * (StickerWorldSize / sprite.bounds.size.x);
            }
        }

        public void SetLocked(bool locked)
        {
            if (lockMarker != null)
            {
                lockMarker.SetVisible(locked);
            }
        }

        public void Bind(CarState car, Color color)
        {
            state = car;
            teamColor = color;
            shownColor = Color.clear;
            ClearSkids();
            shownHealthKey = -1;
            SetLocked(false);
            SetSticker(0);
            SetTrail(null);
            UpdateCaptureRing();
            bladeVisual.SetActive(HasWeapon(car, WeaponKind.Melee));
            gunVisual.SetActive(HasWeapon(car, WeaponKind.Projectile));
            Render(1f);
        }

        public void Render(float alpha)
        {
            Vector2 position = Vector2.Lerp(state.PreviousPosition, state.Position, alpha);
            float heading = Mathf.LerpAngle(state.PreviousHeading, state.Heading, alpha);
            UpdateTilt();
            UpdateWheels();
            UpdateDust();
            UpdateFreezeTimer();
            UpdateHealthBar();
            UpdateCaptureRing();
            UpdateTrail();
            UpdateSkids();
            transform.SetPositionAndRotation(MathUtil.ToWorld(position), Quaternion.Euler(pitch, heading, roll));
            boostVisual.SetActive(state.IsBoosting());
            flameVisual.SetActive(state.IsFiring());
            shieldVisual.SetActive(state.IsShielded());
            ApplyColor(CurrentColor());
        }

        private void UpdateWheels()
        {
            if (wheels == null)
            {
                return;
            }

            float steer = state.CanMove ? state.Input.Steer : 0f;
            wheels.Animate(state.Speed, steer, Time.deltaTime);
        }

        private void ClearSkids()
        {
            for (int i = 0; i < skidTrails.Length; i++)
            {
                skidTrails[i].Clear();
            }
        }

        private void UpdateSkids()
        {
            bool sliding = Mathf.Abs(CarDynamics.LateralSpeed(state)) > skidSlip;
            bool braking = state.Speed > 4f && state.Input.Throttle < -0.5f;
            bool emit = state.CanMove && (sliding || braking);

            for (int i = 0; i < skidTrails.Length; i++)
            {
                skidTrails[i].emitting = emit;
            }
        }

        private void UpdateFreezeTimer()
        {
            bool frozen = state.IsAlive && state.Phase == CarPhase.Frozen;

            if (freezeRoot.activeSelf != frozen)
            {
                freezeRoot.SetActive(frozen);
                shownSeconds = -1;
            }

            if (!frozen)
            {
                return;
            }

            FaceCamera(freezeRoot.transform);
            ShowFreezeProgress();
        }

        private void FaceCamera(Transform target)
        {
            if (viewCamera == null)
            {
                viewCamera = Camera.main;
            }

            target.rotation = viewCamera.transform.rotation;
        }

        private void UpdateHealthBar()
        {
            bool damaged = state.Health < state.MaxHealth - 0.5f;
            bool show = ShowHealthBar && damaged && state.Team == CarTeam.Enemy && state.IsAlive && state.Phase == CarPhase.Normal;

            if (healthRoot.activeSelf != show)
            {
                healthRoot.SetActive(show);
                shownHealthKey = -1;
            }

            if (!show)
            {
                return;
            }

            FaceCamera(healthRoot.transform);
            ShowHealthFill();
        }

        private void ShowHealthFill()
        {
            float fraction = MathUtil.Fraction(state.Health, state.MaxHealth);
            int key = Mathf.RoundToInt(fraction * 64f);

            if (key == shownHealthKey)
            {
                return;
            }

            shownHealthKey = key;
            healthFill.fillAmount = fraction;
            healthFill.color = Color.Lerp(new Color(0.95f, 0.2f, 0.15f), new Color(0.95f, 0.75f, 0.2f), fraction);
        }

        private void ShowFreezeProgress()
        {
            float fraction = MathUtil.Fraction(state.FreezeTimer.Remaining, state.FreezeLength);
            freezeFill.fillAmount = fraction;
            freezeFill.color = Color.Lerp(freezeUrgentColor, freezeCalmColor, fraction);
            int seconds = Mathf.CeilToInt(state.FreezeTimer.Remaining);

            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                freezeLabel.text = seconds.ToString();
            }
        }

        private void UpdateDust()
        {
            float speed = state.CanMove ? state.Velocity.magnitude : 0f;
            float amount = Mathf.Clamp01((speed - dustMinSpeed) / 10f);
            dustEmission.rateOverTime = amount * maxDustRate;
        }

        private void UpdateTilt()
        {
            float targetRoll = Mathf.Clamp(CarDynamics.LateralSpeed(state) * rollPerLateralSpeed, -maxRoll, maxRoll);
            float targetPitch = state.CanMove ? -state.Input.Throttle * pitchFromThrottle : 0f;
            roll = MathUtil.ExpApproach(roll, targetRoll, tiltSharpness, Time.deltaTime);
            pitch = MathUtil.ExpApproach(pitch, targetPitch, tiltSharpness, Time.deltaTime);
        }

        private bool HasWeapon(CarState car, WeaponKind kind)
        {
            for (int i = 0; i < car.Weapons.Count; i++)
            {
                if (car.Weapons[i].Data.Kind == kind)
                {
                    return true;
                }
            }

            return false;
        }

        private Color CurrentColor()
        {
            if (state.Phase == CarPhase.Frozen)
            {
                return frozenColor;
            }

            if (state.Phase == CarPhase.Doomed)
            {
                return doomedColor;
            }

            if (state.Invulnerable.IsRunning && Mathf.Repeat(Time.time * 8f, 1f) < 0.5f)
            {
                return Color.white;
            }

            return teamColor;
        }

        private void ApplyColor(Color color)
        {
            if (color == shownColor)
            {
                return;
            }

            shownColor = color;

            for (int i = 0; i < tintRenderers.Length; i++)
            {
                int index = i < tintMaterialIndices.Length ? tintMaterialIndices[i] : -1;
                TintUtil.Apply(tintRenderers[i], block, color, index);
            }
        }
    }
}
