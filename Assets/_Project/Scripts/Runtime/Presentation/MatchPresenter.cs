using System.Collections.Generic;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class MatchPresenter : MonoBehaviour
    {
        [SerializeField] private CarView carPrefab;
        [SerializeField] private ProjectileView projectilePrefab;
        [SerializeField] private BombView bombPrefab;
        [SerializeField] private PadView padPrefab;
        [SerializeField] private TowLineView towLinePrefab;
        [SerializeField] private DamageNumberView damageNumberPrefab;
        [SerializeField] private Transform viewRoot;
        [SerializeField] private Color playerColor = new Color(0.2f, 0.5f, 1f);
        [SerializeField] private Color enemyColor = new Color(0.8f, 0.25f, 0.2f);
        [SerializeField] private Color bossColor = new Color(0.6f, 0.2f, 0.8f);

        private static readonly Color DamageTakenColor = new Color(1f, 0.3f, 0.25f);
        private static readonly Color DamageDealtColor = new Color(1f, 0.92f, 0.3f);
        private static readonly Color DamageOtherColor = new Color(0.85f, 0.85f, 0.85f);

        private readonly Dictionary<int, CarView> carViews = new Dictionary<int, CarView>();
        private readonly Dictionary<int, ProjectileView> projectileViews = new Dictionary<int, ProjectileView>();
        private readonly Dictionary<int, BombView> bombViews = new Dictionary<int, BombView>();
        private readonly Dictionary<int, PadView> padViews = new Dictionary<int, PadView>();
        private readonly Dictionary<int, TowLineView> towViews = new Dictionary<int, TowLineView>();
        private TowGuide towGuide;
        private readonly Dictionary<CarView, ViewPool<CarView>> prefabPools = new Dictionary<CarView, ViewPool<CarView>>();
        private readonly Dictionary<int, ViewPool<CarView>> viewOwners = new Dictionary<int, ViewPool<CarView>>();
        private ViewPool<CarView> carPool;
        private ViewPool<ProjectileView> projectilePool;
        private ViewPool<BombView> bombPool;
        private ViewPool<DamageNumberView> numberPool;
        private MatchContext context;

        public CarView PlayerView { get; private set; }

        public CarView ViewOf(int carId)
        {
            return carViews.TryGetValue(carId, out CarView view) ? view : null;
        }

        public MautKaKuva.Controls.TargetLock TargetLock { get; set; }

        public MautKaKuva.Persistence.ICarLookStore LookStore { get; set; }

        public MautKaKuva.Data.VehicleCatalog VehicleCatalog { get; set; }


        private void Awake()
        {
            carPool = new ViewPool<CarView>(carPrefab, viewRoot, 8);
            prefabPools[carPrefab] = carPool;
            projectilePool = new ViewPool<ProjectileView>(projectilePrefab, viewRoot, 32);
            bombPool = new ViewPool<BombView>(bombPrefab, viewRoot, 4);
            numberPool = new ViewPool<DamageNumberView>(damageNumberPrefab, viewRoot, 12);
        }

        public void Begin(MatchContext matchContext)
        {
            context = matchContext;
            towGuide = new TowGuide(Instantiate(towLinePrefab, viewRoot));
            CreateExistingViews();
            Subscribe();
        }

        public void End()
        {
            Unsubscribe();
            ReleaseAll();
            Destroy(towGuide.View.gameObject);
            context = null;
            PlayerView = null;
        }

        private float HookRadius()
        {
            if (context.TeamBattle != null)
            {
                return context.TeamBattle.Data.CaptureRadius;
            }

            return context.Football != null ? 0f : context.Config.CarRadius * 2f + context.Config.TowAttachRange;
        }

        private void LateUpdate()
        {
            if (context == null)
            {
                return;
            }

            float alpha = RenderAlpha();

            foreach (CarView view in carViews.Values)
            {
                view.SetLocked(TargetLock != null && TargetLock.TargetId == view.State.Id);
                view.Render(alpha);
                view.ShowTurnArrow = context.Football == null || view.State.Id == context.PlayerCarId;
            }

            foreach (ProjectileView view in projectileViews.Values)
            {
                view.Render(alpha);
            }

            foreach (TowLineView view in towViews.Values)
            {
                view.Render(alpha);
            }

            towGuide.Render(context);
        }

        private float RenderAlpha()
        {
            return Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        }

        private void CreateExistingViews()
        {
            for (int i = 0; i < context.Pads.Count; i++)
            {
                CreatePadView(context.Pads[i]);
            }

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CreateCarView(context.Cars[i]);
            }
        }

        private void Subscribe()
        {
            context.Events.CarSpawned += CreateCarView;
            context.Events.CarDestroyed += OnCarDestroyed;
            context.Events.ProjectileSpawned += CreateProjectileView;
            context.Events.ProjectileRemoved += RemoveProjectileView;
            context.Events.BombSpawned += CreateBombView;
            context.Events.BombRemoved += RemoveBombView;
            context.Events.PadKillStarted += OnPadKillStarted;
            context.Events.TowStarted += OnTowStarted;
            context.Events.DamageDealt += OnDamageDealt;
            context.Events.TowEnded += OnTowEnded;
        }

        private void Unsubscribe()
        {
            context.Events.CarSpawned -= CreateCarView;
            context.Events.CarDestroyed -= OnCarDestroyed;
            context.Events.ProjectileSpawned -= CreateProjectileView;
            context.Events.ProjectileRemoved -= RemoveProjectileView;
            context.Events.BombSpawned -= CreateBombView;
            context.Events.BombRemoved -= RemoveBombView;
            context.Events.PadKillStarted -= OnPadKillStarted;
            context.Events.TowStarted -= OnTowStarted;
            context.Events.DamageDealt -= OnDamageDealt;
            context.Events.TowEnded -= OnTowEnded;
        }

        private void CreatePadView(PadState pad)
        {
            PadView view = Instantiate(padPrefab, viewRoot);
            view.Bind(pad);
            padViews[pad.Id] = view;
        }

        private ViewPool<CarView> PoolFor(CarState car)
        {
            MautKaKuva.Data.VehicleData data = VehicleCatalog != null && !string.IsNullOrEmpty(car.VehicleId) ? VehicleCatalog.Find(car.VehicleId) : null;
            CarView prefab = data != null && data.ViewPrefab != null ? data.ViewPrefab : carPrefab;

            if (!prefabPools.TryGetValue(prefab, out ViewPool<CarView> pool))
            {
                pool = new ViewPool<CarView>(prefab, viewRoot, 2);
                prefabPools[prefab] = pool;
            }

            return pool;
        }

        private void CreateCarView(CarState car)
        {
            if (carViews.ContainsKey(car.Id))
            {
                return;
            }

            ViewPool<CarView> pool = PoolFor(car);
            CarView view = pool.Get();
            viewOwners[car.Id] = pool;
            view.ShowHealthBar = context.Football == null;
            bool isPlayer = car.Id == context.PlayerCarId;
            MautKaKuva.Persistence.CarLook look = LookStore != null ? LookStore.Load() : new MautKaKuva.Persistence.CarLook(0, 0);
            bool useLook = context.Football == null && context.TeamBattle == null;
            Color color = isPlayer && useLook ? look.Color : ColorFor(car);
            view.SetCaptureRadius(HookRadius());
            view.Bind(car, color);
            carViews[car.Id] = view;

            if (isPlayer)
            {
                PlayerView = view;
                view.SetSticker(look.StickerIndex);
            }
        }

        private Color ColorFor(CarState car)
        {
            if (car.Team == CarTeam.Player)
            {
                return playerColor;
            }

            if (context.Level.IsBoss)
            {
                return bossColor;
            }

            return enemyColor;
        }

        private void OnCarDestroyed(CarState car, int killerId)
        {
            if (!carViews.TryGetValue(car.Id, out CarView view))
            {
                return;
            }

            carViews.Remove(car.Id);
            ReleaseCarView(car.Id, view);
        }

        private void ReleaseCarView(int carId, CarView view)
        {
            ViewPool<CarView> pool = viewOwners.TryGetValue(carId, out ViewPool<CarView> owner) ? owner : carPool;
            viewOwners.Remove(carId);
            pool.Release(view);
        }

        private void CreateProjectileView(ProjectileState projectile)
        {
            ProjectileView view = projectilePool.Get();
            view.Bind(projectile);
            projectileViews[projectile.Id] = view;
        }

        private void RemoveProjectileView(ProjectileState projectile)
        {
            if (!projectileViews.TryGetValue(projectile.Id, out ProjectileView view))
            {
                return;
            }

            projectileViews.Remove(projectile.Id);
            projectilePool.Release(view);
        }

        private void CreateBombView(BombState bomb)
        {
            BombView view = bombPool.Get();
            view.Bind(bomb);
            bombViews[bomb.Id] = view;
        }

        private void RemoveBombView(BombState bomb)
        {
            if (!bombViews.TryGetValue(bomb.Id, out BombView view))
            {
                return;
            }

            bombViews.Remove(bomb.Id);
            bombPool.Release(view);
        }

        private void OnPadKillStarted(PadState pad, CarState victim)
        {
            if (padViews.TryGetValue(pad.Id, out PadView view))
            {
                view.StartKill(pad.KillTimer.Remaining);
            }
        }

        private void OnDamageDealt(CarState car, float amount, int attackerId)
        {
            if (carViews.TryGetValue(car.Id, out CarView view))
            {
                view.PlayHit();
                ShowDamageNumber(view, car, amount, attackerId);
            }
        }

        private void ShowDamageNumber(CarView view, CarState car, float amount, int attackerId)
        {
            if (amount < 0.5f)
            {
                return;
            }

            bool onPlayer = car.Id == context.PlayerCarId;
            bool byPlayer = attackerId == context.PlayerCarId;
            Color color = onPlayer ? DamageTakenColor : (byPlayer ? DamageDealtColor : DamageOtherColor);
            float size = Mathf.Lerp(0.5f, 1f, Mathf.Clamp01(amount / 40f));
            Vector3 start = view.transform.position + Vector3.up * 2.2f + Vector3.right * (Random.value < 0.5f ? -1f : 1f) * Random.Range(1.1f, 1.7f);
            DamageNumberView number = numberPool.Get();
            number.Play(start, Mathf.RoundToInt(amount).ToString(), color, size, ReleaseNumber);
        }

        private void ReleaseNumber(DamageNumberView number)
        {
            numberPool.Release(number);
        }

        private void OnTowStarted(CarState tower, CarState towed)
        {
            TowLineView view = Instantiate(towLinePrefab, viewRoot);
            view.Bind(tower, towed);

            if (context.TeamBattle != null)
            {
                view.SetStressMax(context.TeamBattle.Data.TetherMaxStress);
            }

            towViews[towed.Id] = view;
        }

        private void OnTowEnded(CarState tower, CarState towed)
        {
            if (!towViews.TryGetValue(towed.Id, out TowLineView view))
            {
                return;
            }

            towViews.Remove(towed.Id);
            Destroy(view.gameObject);
        }

        private void ReleaseAll()
        {
            foreach (TowLineView view in towViews.Values)
            {
                Destroy(view.gameObject);
            }

            towViews.Clear();

            foreach (KeyValuePair<int, CarView> pair in carViews)
            {
                ReleaseCarView(pair.Key, pair.Value);
            }

            foreach (ProjectileView view in projectileViews.Values)
            {
                projectilePool.Release(view);
            }

            foreach (BombView view in bombViews.Values)
            {
                bombPool.Release(view);
            }

            foreach (PadView view in padViews.Values)
            {
                Destroy(view.gameObject);
            }

            carViews.Clear();
            projectileViews.Clear();
            bombViews.Clear();
            padViews.Clear();
        }
    }
}
