using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;

namespace MautKaKuva.Flow
{
    public sealed class FootballSession
    {
        public GameDatabase Database { get; }
        public MatchPresenter Presenter { get; }
        public FootballPresenter BallPresenter { get; }
        public CameraRig CameraRig { get; }
        public IPlayerControls Controls { get; }
        public ControlPreferences ControlPreferences { get; }
        public FootballPreferences Preferences { get; }
        public IHaptics Haptics { get; }
        public FootballHudView Hud { get; }
        public FootballSetupPanelView SetupPanel { get; }
        public FootballResultPanelView ResultPanel { get; }
        public SettingsPanelView SettingsPanel { get; }
        public MinimapView Minimap { get; set; }
        public MatchSimulation Match { get; set; }

        public FootballSession(GameDatabase database, MatchPresenter presenter, FootballPresenter ballPresenter, CameraRig cameraRig,
            IPlayerControls controls, ControlPreferences controlPreferences, FootballPreferences preferences, IHaptics haptics,
            FootballHudView hud, FootballSetupPanelView setupPanel, FootballResultPanelView resultPanel, SettingsPanelView settingsPanel)
        {
            Database = database;
            Presenter = presenter;
            BallPresenter = ballPresenter;
            CameraRig = cameraRig;
            Controls = controls;
            ControlPreferences = controlPreferences;
            Preferences = preferences;
            Haptics = haptics;
            Hud = hud;
            SetupPanel = setupPanel;
            ResultPanel = resultPanel;
            SettingsPanel = settingsPanel;
        }
    }
}
