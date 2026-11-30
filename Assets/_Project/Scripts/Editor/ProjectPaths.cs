namespace MautKaKuva.EditorTools
{
    public static class ProjectPaths
    {
        public const string Root = "Assets/_Project";
        public const string Data = Root + "/Data";
        public const string Weapons = Data + "/Weapons";
        public const string Hazards = Data + "/Hazards";
        public const string Levels = Data + "/Levels";
        public const string Cameras = Data + "/Cameras";
        public const string Csv = Data + "/Csv";
        public const string Prefabs = Root + "/Prefabs";
        public const string Materials = Root + "/Art/Materials";
        public const string Scenes = Root + "/Scenes";
        public const string UiToolkit = Root + "/UiToolkit";
        public const string MenuToolkitScene = Scenes + "/MenuToolkit.unity";
        public const string VehicleLabScene = Scenes + "/VehicleLab.unity";
        public const string GarageScene = Scenes + "/Garage.unity";
        public const string GameplayScene = Scenes + "/Gameplay.unity";
        public const string BootScene = Scenes + "/Boot.unity";
        public const string MenuScene = Scenes + "/Menu.unity";
        public const string FootballScene = Scenes + "/Football.unity";
        public const string TeamBattleScene = Scenes + "/TeamBattle.unity";
        public const string Database = Data + "/GameDatabase.asset";
        public const string Config = Data + "/GameConfig.asset";
        public const string ControlSettings = Data + "/ControlSettings.asset";
        public const string ControlBindings = Data + "/ControlBindings.asset";
        public const string CameraFeel = Data + "/CameraFeel.asset";
        public const string UiArt = Root + "/Art/Ui";
        public const string CircleSprite = UiArt + "/Circle.png";
        public const string RingSprite = UiArt + "/Ring.png";
        public const string PanelSprite = UiArt + "/Panel.png";
        public const string ButtonSprite = UiArt + "/Button.png";
        public const string CardSprite = UiArt + "/Card.png";
        public const string BarFrameSprite = UiArt + "/BarFrame.png";
        public const string SolidSprite = UiArt + "/Solid.png";
        public const string HazardStripeSprite = UiArt + "/HazardStripe.png";
        public const string DeathEmblemSprite = UiArt + "/DeathEmblem.png";
        public const string BallEmblemSprite = UiArt + "/BallEmblem.png";
        public const string HeartSprite = UiArt + "/Heart.png";
        public const string CrosshairSprite = UiArt + "/Crosshair.png";
        public const string TurnArrowSprite = UiArt + "/TurnArrow.png";

        public static string IconPath(string name)
        {
            return UiArt + "/Icon" + name + ".png";
        }
        public const string StarSprite = UiArt + "/Star.png";
        public const string TextureArt = Root + "/Art/Textures";
        public const string FloorTexture = TextureArt + "/Floor.png";
        public const string GroundTexture = TextureArt + "/Ground.png";
        public const string WallTexture = TextureArt + "/Wall.png";
        public const string PadPlateTexture = TextureArt + "/PadPlate.png";
        public const string PadGrateTexture = TextureArt + "/PadGrate.png";
        public const string ShadowTexture = TextureArt + "/Shadow.png";
        public const string PuffTexture = TextureArt + "/Puff.png";
        public const string AiEasy = Data + "/AiEasy.asset";
        public const string AiHard = Data + "/AiHard.asset";
        public const string Football = Data + "/Football.asset";
        public const string TeamBattle = Data + "/TeamBattle.asset";
        public const string Vehicles = Data + "/Vehicles";
        public const string VehicleCatalog = Data + "/VehicleCatalog.asset";
        public const string TeamBattleWeapon = Data + "/Weapons/machine_gun_medium.asset";
        public const string FootballCarTuning = Data + "/FootballCarTuning.asset";
        public const string FootballFloorTexture = TextureArt + "/FootballFloor.png";
        public const string BallTexture = TextureArt + "/Ball.png";
        public const string PlayerTuning = Data + "/PlayerCarTuning.asset";
        public const string EnemyTuning = Data + "/EnemyCarTuning.asset";
        public const string LevelCatalog = Data + "/LevelCatalog.asset";
        public const string WeaponCatalog = Data + "/WeaponCatalog.asset";
    }
}
