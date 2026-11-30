using UnityEngine;

namespace MautKaKuva.Persistence
{
    public readonly struct CarLook
    {
        public int ColorIndex { get; }
        public int StickerIndex { get; }

        public CarLook(int colorIndex, int stickerIndex)
        {
            ColorIndex = CarPalette.ClampColor(colorIndex);
            StickerIndex = CarPalette.ClampSticker(stickerIndex);
        }

        public Color Color => CarPalette.Colors[ColorIndex];

        public CarLook WithColor(int index)
        {
            return new CarLook(index, StickerIndex);
        }

        public CarLook WithSticker(int index)
        {
            return new CarLook(ColorIndex, index);
        }

    }

    public static class CarPalette
    {
        public const int StickerCount = 5;

        public static readonly Color[] Colors =
        {
            new Color(0.2f, 0.5f, 1f),
            new Color(0.25f, 0.8f, 0.35f),
            new Color(1f, 0.85f, 0.2f),
            new Color(0.6f, 0.35f, 0.95f),
            new Color(1f, 0.4f, 0.7f),
            new Color(0.95f, 0.95f, 0.95f),
            new Color(0.15f, 0.15f, 0.17f),
            new Color(1f, 0.55f, 0.1f)
        };

        public static int ClampColor(int index)
        {
            return Mathf.Clamp(index, 0, Colors.Length - 1);
        }

        public static int ClampSticker(int index)
        {
            return Mathf.Clamp(index, 0, StickerCount - 1);
        }
    }

    public interface ICarLookStore
    {
        CarLook Load();

        void Save(CarLook look);
    }

    public sealed class PlayerPrefsCarLookStore : ICarLookStore
    {
        private const string ColorKey = "mkk.look.color";
        private const string StickerKey = "mkk.look.sticker";

        public CarLook Load()
        {
            return new CarLook(PlayerPrefs.GetInt(ColorKey, 0), PlayerPrefs.GetInt(StickerKey, 0));
        }

        public void Save(CarLook look)
        {
            PlayerPrefs.SetInt(ColorKey, look.ColorIndex);
            PlayerPrefs.SetInt(StickerKey, look.StickerIndex);
            PlayerPrefs.Save();
        }
    }
}
