using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;

namespace MautKaKuva.Flow
{
    public sealed class TeamBattleSession
    {
        public GameDatabase Database { get; }
        public MatchPresenter Presenter { get; }
        public CameraRig CameraRig { get; }
        public IPlayerControls Controls { get; }
        public ControlPreferences ControlPreferences { get; }
        public IHaptics Haptics { get; }
        public TeamBattleHudView Hud { get; }
        public TeamBattleResultPanelView ResultPanel { get; }
        public LockButtonView LockButton { get; set; }
        public MinimapView Minimap { get; set; }
        public MautKaKuva.Vehicles.IVehicleInventory Inventory { get; set; }
        public MatchSimulation Match { get; set; }

        public TeamBattleSession(GameDatabase database, MatchPresenter presenter, CameraRig cameraRig, IPlayerControls controls,
            ControlPreferences controlPreferences, IHaptics haptics, TeamBattleHudView hud, TeamBattleResultPanelView resultPanel)
        {
            Database = database;
            Presenter = presenter;
            CameraRig = cameraRig;
            Controls = controls;
            ControlPreferences = controlPreferences;
            Haptics = haptics;
            Hud = hud;
            ResultPanel = resultPanel;
        }
    }
}
