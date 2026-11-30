using MautKaKuva.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class HudStaticView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text levelLabel;
        [SerializeField] private Text[] slotLabels;
        [SerializeField] private Image[] slotIcons;
        [SerializeField] private Sprite[] kindSprites;

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
        }

        public void Setup(LevelData level, Simulation.Loadout loadout)
        {
            levelLabel.text = LevelTitle(level);

            for (int i = 0; i < slotLabels.Length; i++)
            {
                Sprite sprite = IconFor(loadout, i);
                bool hasIcon = sprite != null && slotIcons != null && i < slotIcons.Length;

                if (slotIcons != null && i < slotIcons.Length)
                {
                    slotIcons[i].enabled = hasIcon;
                    slotIcons[i].sprite = sprite;
                }

                slotLabels[i].text = hasIcon ? string.Empty : SlotName(loadout, i);
            }
        }

        private Sprite IconFor(Simulation.Loadout loadout, int index)
        {
            if (index >= loadout.Items.Count || kindSprites == null)
            {
                return null;
            }

            int kind = (int)loadout.Items[index].Kind;
            return kind < kindSprites.Length ? kindSprites[kind] : null;
        }

        private string LevelTitle(LevelData level)
        {
            if (level.IsBoss)
            {
                return "LEVEL " + level.LevelNumber + "  BOSS: " + level.BossName;
            }

            return "LEVEL " + level.LevelNumber;
        }

        private string SlotName(Simulation.Loadout loadout, int index)
        {
            if (index >= loadout.Items.Count)
            {
                return "-";
            }

            return loadout.Items[index].DisplayName;
        }
    }
}
