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

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
        }

        public void Setup(LevelData level, Simulation.Loadout loadout)
        {
            levelLabel.text = LevelTitle(level);

            for (int i = 0; i < slotLabels.Length; i++)
            {
                slotLabels[i].text = SlotName(loadout, i);
            }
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
