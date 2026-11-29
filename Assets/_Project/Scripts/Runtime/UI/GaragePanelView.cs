using MautKaKuva.Persistence;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class GaragePanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button[] colorButtons;
        [SerializeField] private Button[] stickerButtons;
        [SerializeField] private Image previewBody;
        [SerializeField] private Image previewSticker;
        [SerializeField] private Sprite[] stickerSprites;
        [SerializeField] private Button closeButton;
        [SerializeField] private GameObject[] colorMarks;
        [SerializeField] private GameObject[] stickerMarks;
        [SerializeField] private Button[] trailButtons;
        [SerializeField] private GameObject[] trailMarks;

        private ICarLookStore store;
        private CarLook look;

        private void Awake()
        {
            closeButton.onClick.AddListener(Hide);

            for (int i = 0; i < colorButtons.Length; i++)
            {
                int index = i;
                colorButtons[i].onClick.AddListener(() => PickColor(index));
            }

            for (int i = 0; i < stickerButtons.Length; i++)
            {
                int index = i;
                stickerButtons[i].onClick.AddListener(() => PickSticker(index));
            }

            for (int i = 0; i < trailButtons.Length; i++)
            {
                int index = i;
                trailButtons[i].onClick.AddListener(() => PickTrail(index));
            }
        }

        public void Bind(ICarLookStore lookStore)
        {
            store = lookStore;
            root.SetActive(false);
        }

        public void Show()
        {
            look = store.Load();
            Refresh();
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        private void PickColor(int index)
        {
            look = look.WithColor(index);
            Save();
        }

        private void PickTrail(int index)
        {
            look = look.WithTrail(index);
            Save();
        }

        private void PickSticker(int index)
        {
            look = look.WithSticker(index);
            Save();
        }

        private void Save()
        {
            store.Save(look);
            Refresh();
        }

        private void Refresh()
        {
            previewBody.color = look.Color;
            bool hasSticker = look.StickerIndex > 0 && look.StickerIndex <= stickerSprites.Length;
            previewSticker.gameObject.SetActive(hasSticker);

            if (hasSticker)
            {
                previewSticker.sprite = stickerSprites[look.StickerIndex - 1];
            }

            for (int i = 0; i < colorMarks.Length; i++)
            {
                colorMarks[i].SetActive(i == look.ColorIndex);
            }

            for (int i = 0; i < stickerMarks.Length; i++)
            {
                stickerMarks[i].SetActive(i == look.StickerIndex);
            }

            for (int i = 0; i < trailMarks.Length; i++)
            {
                trailMarks[i].SetActive(i == look.TrailIndex);
            }
        }
    }
}
