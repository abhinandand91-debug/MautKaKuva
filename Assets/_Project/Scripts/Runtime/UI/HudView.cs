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
        [SerializeField] private Image[] slotCooldowns;
        [SerializeField] private Image[] slotIcons;
        [SerializeField] private Color readyIconColor = Color.white;
        [SerializeField] private Color activeIconColor = new Color(0.45f, 0.95f, 1f);
        [SerializeField] private Color coolingIconColor = new Color(1f, 1f, 1f, 0.4f);
        [SerializeField] private Color emptyIconColor = new Color(1f, 0.35f, 0.3f, 0.5f);
        private const float PulseSeconds = 0.25f;
        private readonly SlotState[] shownIconStates = { (SlotState)(-1), (SlotState)(-1) };
        private readonly float[] pulseLeft = new float[2];
        [SerializeField] private Color cooldownColor = new Color(0f, 0f, 0f, 0.62f);
        [SerializeField] private Color activeColor = new Color(0.35f, 0.9f, 1f, 0.5f);
        [SerializeField] private Color healthyColor = new Color(0.25f, 0.85f, 0.35f);
        [SerializeField] private Color warningColor = new Color(1f, 0.75f, 0.15f);
        [SerializeField] private Color dangerColor = new Color(0.95f, 0.22f, 0.18f);

        private int shownHealth = -1;
        private int shownKills = -1;
        private int shownLives = -1;
        private int[] shownSlots;
        private int[] shownCooldowns;

        private void Awake()
        {
            shownSlots = new int[slotTexts.Length];
            shownCooldowns = new int[slotCooldowns.Length];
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
            ShowCooldowns(player);
            ShowIcons(player);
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

            for (int i = 0; i < shownCooldowns.Length; i++)
            {
                shownCooldowns[i] = -1;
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

        private void ShowIcons(CarState player)
        {
            if (slotIcons == null)
            {
                return;
            }

            for (int i = 0; i < slotIcons.Length && i < shownIconStates.Length; i++)
            {
                ShowIcon(player, i);
            }
        }

        private void ShowIcon(CarState player, int index)
        {
            Image icon = slotIcons[index];

            if (icon == null || index >= player.Weapons.Count)
            {
                return;
            }

            SlotState state = SlotCooldown.StateOf(player.Weapons[index]);

            if (state != shownIconStates[index])
            {
                if (shownIconStates[index] == SlotState.Cooling && state == SlotState.Ready)
                {
                    pulseLeft[index] = PulseSeconds;
                }

                shownIconStates[index] = state;
                icon.color = state == SlotState.Active ? activeIconColor : (state == SlotState.Cooling ? coolingIconColor : (state == SlotState.Empty ? emptyIconColor : readyIconColor));
            }

            if (pulseLeft[index] > 0f)
            {
                pulseLeft[index] = Mathf.Max(0f, pulseLeft[index] - Time.unscaledDeltaTime);
                icon.rectTransform.localScale = Vector3.one * (1f + 0.3f * (pulseLeft[index] / PulseSeconds));
            }
            else if (icon.rectTransform.localScale.x != 1f)
            {
                icon.rectTransform.localScale = Vector3.one;
            }
        }

        private void ShowCooldowns(CarState player)
        {
            for (int i = 0; i < slotCooldowns.Length; i++)
            {
                ShowCooldown(player, i);
            }
        }

        private void ShowCooldown(CarState player, int index)
        {
            if (index >= player.Weapons.Count)
            {
                SetCooldown(index, 0f, false);
                return;
            }

            EquippedWeapon weapon = player.Weapons[index];

            if (SlotCooldown.IsActive(weapon))
            {
                SetCooldown(index, SlotCooldown.ActiveFraction(weapon), true);
                return;
            }

            SetCooldown(index, SlotCooldown.Unavailable(weapon), false);
        }

        private void SetCooldown(int index, float fraction, bool active)
        {
            int key = Mathf.RoundToInt(fraction * 64f) + (active ? 1000 : 0);

            if (key == shownCooldowns[index])
            {
                return;
            }

            shownCooldowns[index] = key;
            slotCooldowns[index].fillAmount = fraction;
            slotCooldowns[index].color = active ? activeColor : cooldownColor;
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
