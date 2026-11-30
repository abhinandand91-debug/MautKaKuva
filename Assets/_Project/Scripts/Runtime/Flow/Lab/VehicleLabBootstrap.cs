using System.Text;
using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Persistence;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using MautKaKuva.UI.Toolkit;
using MautKaKuva.Vehicles;
using UnityEngine;

namespace MautKaKuva.Flow.Lab
{
    public sealed class VehicleLabBootstrap : MonoBehaviour
    {
        private const int MaxDummies = 6;
        private const float FreezeSeconds = 10f;
        private const float TestDamage = 30f;

        [SerializeField] private GameDatabase database;
        [SerializeField] private MatchPresenter presenter;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private ControlsHub controls;
        [SerializeField] private HapticsPlayer haptics;
        [SerializeField] private HudView hud;
        [SerializeField] private HudStaticView hudStatic;
        [SerializeField] private MinimapView minimap;
        [SerializeField] private LabPanelView panel;

        private readonly LabSelection selection = new LabSelection();
        private readonly LabTelemetry telemetry = new LabTelemetry();
        private LabSimulationFactory factory;
        private ControlPreferences preferences;
        private MatchSimulation match;
        private TargetLock targetLock;
        private CombatFeedbackHub combatFeedback;
        private bool hasMatch;

        private void Start()
        {
            MautKaKuva.Quality.GraphicsQuality.Apply();
            preferences = ControlPreferences.Load();
            haptics.SetPreferences(preferences);
            factory = new LabSimulationFactory(database);
            presenter.VehicleCatalog = database.Vehicles;
            presenter.LookStore = new PlayerPrefsCarLookStore();
            BindPanel();
            PauseState.MatchActive = true;
            Rebuild();
        }

        private void OnDestroy()
        {
            PauseState.MatchActive = false;
        }

        private void BindPanel()
        {
            panel.VehicleStep += StepVehicle;
            panel.UpgradeStep += (kind, delta) => Change(() => selection.AddUpgrade(kind, delta));
            panel.WeaponCycle += slot => Change(() => selection.CycleWeapon(slot, database.Weapons.Weapons.Count));
            panel.Disassemble += () => Change(selection.Disassemble);
            panel.AssembleFull += () => Change(() => selection.AssembleFull(database.Weapons.Weapons.Count));
            panel.ResetCar += Rebuild;
            panel.ResetStats += telemetry.Reset;
            panel.AddDummy += () => Change(() => selection.DummyCount = Mathf.Min(MaxDummies, selection.DummyCount + 1));
            panel.ClearDummies += () => Change(() => selection.DummyCount = 0);
            panel.ToggleFight += () => Change(() => selection.DummiesFight = !selection.DummiesFight);
            panel.FreezeTest += FreezePlayer;
            panel.DamageTest += DamagePlayer;
            panel.ExitToMenu += () => SceneLoader.Load(SceneNames.Menu);
        }

        private void Change(System.Action edit)
        {
            edit();
            Rebuild();
        }

        private void StepVehicle(int step)
        {
            int count = database.Vehicles.Vehicles.Length;
            selection.VehicleIndex = (selection.VehicleIndex + step + count) % count;
            Rebuild();
        }

        private void Rebuild()
        {
            if (hasMatch)
            {
                combatFeedback.End();
                presenter.End();
            }

            targetLock = new TargetLock();
            presenter.TargetLock = targetLock;
            ICarInputSource input = new PlayerInputSource(controls, preferences, cameraRig, true, targetLock);
            match = factory.Build(selection, input, Random.Range(0, int.MaxValue));
            presenter.Begin(match.Context);
            combatFeedback = CombatFeedbackHub.Create(match.Context, presenter, cameraRig);
            cameraRig.SetTarget(presenter.PlayerView.transform);
            cameraRig.SetArenaLimit(match.Context.Config.ArenaRadius);
            hasMatch = true;
            ShowHud();
            telemetry.Reset();
            RefreshPanel();
        }

        private void ShowHud()
        {
            Loadout loadout = new Loadout(LabSelection.WeaponSlots);

            foreach (WeaponData weapon in factory.Weapons(selection))
            {
                loadout.Toggle(weapon, float.MaxValue);
            }

            hudStatic.Setup(match.Context.Level, loadout);
            hudStatic.SetVisible(true);
            hud.SetVisible(true);
        }

        private void RefreshPanel()
        {
            VehicleData data = database.Vehicles.Vehicles[selection.VehicleIndex];
            ResolvedVehicle vehicle = factory.Resolve(selection);
            panel.ShowSelection(selection, data.DisplayName.ToUpperInvariant(), StatsText(vehicle), WeaponNames());
        }

        private string[] WeaponNames()
        {
            string[] names = new string[LabSelection.WeaponSlots];

            for (int slot = 0; slot < names.Length; slot++)
            {
                int index = selection.WeaponIndex[slot];
                names[slot] = index >= 0 ? database.Weapons.Weapons[index].DisplayName : "EMPTY";
            }

            return names;
        }

        private static string StatsText(ResolvedVehicle vehicle)
        {
            CarTuningData t = vehicle.Tuning;
            return "Top speed " + t.MaxSpeed.ToString("0.0") + "   Accel " + t.Acceleration.ToString("0.0") + "   Grip " + t.Grip.ToString("0.0")
                + "\nSteer " + t.MaxSteerAngle.ToString("0") + " deg   Mass " + t.Mass.ToString("0.0") + "   Health " + vehicle.MaxHealth.ToString("0")
                + "\nDamage taken x" + t.DamageTakenScale.ToString("0.00") + "   Damage dealt x" + vehicle.DamageScale.ToString("0.00");
        }

        private void FreezePlayer()
        {
            CarState player = match.Context.Player;

            if (player != null && player.IsAlive)
            {
                match.Context.Freezer.Freeze(player, FreezeSeconds, false);
            }
        }

        private void DamagePlayer()
        {
            CarState player = match.Context.Player;

            if (player != null && player.IsAlive)
            {
                match.Context.Damage.Apply(player, TestDamage, -1);
            }
        }

        private void Update()
        {
            MatchContext context = match.Context;
            CarState player = context.Player;
            hud.Refresh(context);
            minimap.Render(context, cameraRig.Yaw);
            targetLock.Validate(player, context);
            targetLock.AutoAcquire(player, context);
            targetLock.Refine(player, context, Time.deltaTime);
            combatFeedback.NotifyLock(targetLock.Active);
            telemetry.Update(player, Time.deltaTime);
            panel.ShowTelemetry(TelemetryText(player));
        }

        private void FixedUpdate()
        {
            match.Tick(Time.fixedDeltaTime);
        }

        private string TelemetryText(CarState player)
        {
            StringBuilder text = new StringBuilder();
            text.Append("Speed  ").Append(telemetry.Speed.ToString("0.0")).Append("  (top ").Append(telemetry.TopSpeed.ToString("0.0")).Append(")\n");
            text.Append("0 to 90%  ").Append(telemetry.TimeToNinetyPercent >= 0f ? telemetry.TimeToNinetyPercent.ToString("0.00") + " s" : "-").Append('\n');
            text.Append("Steer angle  ").Append(telemetry.SteerAngle.ToString("0.0")).Append(" deg\n");
            text.Append("Lateral G  ").Append(telemetry.LateralG.ToString("0.00")).Append("  (peak ").Append(telemetry.PeakLateralG.ToString("0.00")).Append(")\n");
            text.Append("Health  ").Append(telemetry.Health.ToString("0")).Append(" / ").Append(telemetry.MaxHealth.ToString("0")).Append('\n');
            text.Append("State  ").Append(StateName(player));
            return text.ToString();
        }

        private string StateName(CarState player)
        {
            if (player == null || !player.IsAlive)
            {
                return "DESTROYED (press RESET CAR)";
            }

            if (player.Phase == CarPhase.Frozen)
            {
                return "FROZEN";
            }

            if (telemetry.Tipped)
            {
                return "TIPPED OVER";
            }

            return telemetry.Drifting ? "DRIFTING" : "DRIVING";
        }
    }
}
