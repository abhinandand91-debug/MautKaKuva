using MautKaKuva.Data;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text healthText;
        [SerializeField] private Text killsText;
        [SerializeField] private Text livesText;
        [SerializeField] private Text[] slotTexts;
        [SerializeField] private Color healthyColor = new Color(0.25f, 0.85f, 0.35f);
        [SerializeField] private Color warningColor = new Color(1f, 0.75f, 0.15f);
        [SerializeField] private Color dangerColor = new Color(0.95f, 0.22f, 0.18f);

        private int shownHealth = -1;
        private int shownKills = -1;
        private int shownLives = -1;
        private int[] shownSlots;

        private void Awake()
        {
            shownSlots = new int[slotTexts.Length];
        }

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
            ResetCache();
        }

        public void Refresh(MatchContext context)
        {
            CarState player = context.Player;

            if (player == null)
            {
                return;
            }

            ShowHealth(player);
            ShowKills(context);
            ShowLives(context.PlayerLives);
            ShowSlots(player);
        }

        private void ResetCache()
        {
            shownHealth = -1;
            shownKills = -1;
            shownLives = -1;

            for (int i = 0; i < shownSlots.Length; i++)
            {
                shownSlots[i] = int.MinValue;
            }
        }

        private void ShowHealth(CarState player)
        {
            int rounded = Mathf.CeilToInt(player.Health);

            if (rounded == shownHealth)
            {
                return;
            }

            shownHealth = rounded;
            healthText.text = rounded + "%";
            float fraction = MathUtil.Fraction(player.Health, player.MaxHealth);
            healthFill.fillAmount = fraction;
            healthFill.color = HealthColor(fraction);
        }

        private Color HealthColor(float fraction)
        {
            if (fraction > 0.5f)
            {
                return Color.Lerp(warningColor, healthyColor, (fraction - 0.5f) * 2f);
            }

            return Color.Lerp(dangerColor, warningColor, fraction * 2f);
        }

        private void ShowKills(MatchContext context)
        {
            int kills = context.Score.Kills;

            if (kills == shownKills)
            {
                return;
            }

            shownKills = kills;
            killsText.text = "KILLS " + kills + " / " + context.Level.KillsRequired;
        }

        private void ShowLives(int lives)
        {
            if (lives == shownLives)
            {
                return;
            }

            shownLives = lives;
            livesText.text = "LIVES " + lives;
        }

        private void ShowSlots(CarState player)
        {
            for (int i = 0; i < slotTexts.Length; i++)
            {
                ShowSlot(player, i);
            }
        }

        private void ShowSlot(CarState player, int index)
        {
            int value = SlotValue(player, index);

            if (value == shownSlots[index])
            {
                return;
            }

            shownSlots[index] = value;
            slotTexts[index].text = SlotText(player, index, value);
        }

        private int SlotValue(CarState player, int index)
        {
            if (index >= player.Weapons.Count)
            {
                return -1;
            }

            return SlotFormatter.Value(player.Weapons[index]);
        }

        private string SlotText(CarState player, int index, int value)
        {
            if (index >= player.Weapons.Count)
            {
                return string.Empty;
            }

            return SlotFormatter.Text(player.Weapons[index], value);
        }
    }
}
