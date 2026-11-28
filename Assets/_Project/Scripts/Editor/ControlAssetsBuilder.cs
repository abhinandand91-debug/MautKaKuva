using MautKaKuva.Data;

namespace MautKaKuva.EditorTools
{
    public static class ControlAssetsBuilder
    {
        public static void Build()
        {
            AssetUtil.Save(AssetUtil.LoadOrCreate<ControlSettingsData>(ProjectPaths.ControlSettings));
            AssetUtil.Save(AssetUtil.LoadOrCreate<ControlBindingsData>(ProjectPaths.ControlBindings));
            UiSpriteFactory.EnsureSprites();
            InputAxesSetup.Apply();
        }
    }
}
