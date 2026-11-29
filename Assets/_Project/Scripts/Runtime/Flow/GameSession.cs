using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Persistence;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;

namespace MautKaKuva.Flow
{
    public sealed class GameSession
    {
        public GameDatabase Database { get; }
        public IProgressStore Progress { get; }
        public MatchBuilder MatchBuilder { get; }
        public MatchPresenter Presenter { get; }
        public CameraRig CameraRig { get; }
        public IPlayerControls Controls { get; }
        public ControlPreferences Preferences { get; }
        public IHaptics Haptics { get; }
        public HudView Hud { get; }
        public HintView HintView { get; }
        public IHintMemory HintMemory { get; }
        public HudStaticView HudStatic { get; }
        public LoadoutPanelView LoadoutPanel { get; }
        public ResultPanelView ResultPanel { get; }
        public Loadout Loadout { get; }

        public float MatchSeconds { get; set; }
        public MautKaKuva.Vehicles.IVehicleInventory Inventory { get; set; }
        public LockButtonView LockButton { get; set; }
        public MinimapView Minimap { get; set; }

        public int SelectedLevel { get; set; } = 1;
        public MatchSimulation Match { get; set; }

        public GameSession(GameDatabase database, IProgressStore progress, MatchPresenter presenter, CameraRig cameraRig,
            IPlayerControls controls, ControlPreferences preferences, IHaptics haptics, HudView hud, HintView hintView, HudStaticView hudStatic, LoadoutPanelView loadoutPanel, ResultPanelView resultPanel)
        {
            Database = database;
            Progress = progress;
            MatchBuilder = new MatchBuilder(database);
            Presenter = presenter;
            CameraRig = cameraRig;
            Controls = controls;
            Preferences = preferences;
            Haptics = haptics;
            Hud = hud;
            HintView = hintView;
            HintMemory = new PlayerPrefsHintMemory();
            HudStatic = hudStatic;
            LoadoutPanel = loadoutPanel;
            ResultPanel = resultPanel;
            Loadout = new Loadout(database.Config.LoadoutSlots);
        }

        public int MaxSelectableLevel()
        {
            if (Database.Config.UnlockEverything)
            {
                return Database.Levels.Count;
            }

            return Progress.HighestUnlockedLevel;
        }
    }
}
