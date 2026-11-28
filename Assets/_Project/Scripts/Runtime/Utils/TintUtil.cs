using UnityEngine;

namespace MautKaKuva.Utils
{
    public static class TintUtil
    {
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public static void Apply(Renderer renderer, MaterialPropertyBlock block, Color color)
        {
            renderer.GetPropertyBlock(block);
            block.SetColor(ColorId, color);
            block.SetColor(BaseColorId, color);
            renderer.SetPropertyBlock(block);
        }
    }
}
