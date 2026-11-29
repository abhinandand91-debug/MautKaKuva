using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class FootballHudView : MonoBehaviour
    {
        private const float GoSeconds = 0.8f;

        [SerializeField] private GameObject root;
        [SerializeField] private GameObject staticRoot;
        [SerializeField] private Text blueScore;
        [SerializeField] private Text orangeScore;
        [SerializeField] private Text clock;
        [SerializeField] private Text overtime;
        [SerializeField] private Text countdown;
        [SerializeField] private Text banner;
        [SerializeField] private Text boostText;
        [SerializeField] private Image boostFill;
        [SerializeField] private Text[] slotTexts;
        [SerializeField] private Image[] slotCooldowns;
        [SerializeField] private Color blueColor = new Color(0.3f, 0.6f, 1f);
        [SerializeField] private Color orangeColor = new Color(1f, 0.6f, 0.15f);
        [SerializeField] private Color cooldownColor = new Color(0f, 0f, 0f, 0.62f);

        private FootballPhase lastPhase = FootballPhase.Ended;
        private float goTimer;
        private int shownBlue = -1;
        private int shownOrange = -1;
        private int shownClock = -1;
        private int shownCountdown = -1;
        private int shownBoost = -1;
        private int shownDash = -1;

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
            staticRoot.SetActive(visible);
            ResetCache();
        }

        public void Refresh(MatchContext context)
        {
            FootballState state = context.Football;
            ShowScore(state);
            ShowClock(state);
            ShowCountdown(state);
            ShowBanner(state);
            ShowBoost(context.Player, state);
            lastPhase = state.Phase;
        }

        private void ResetCache()
        {
            shownBlue = -1;
            shownOrange = -1;
            shownClock = -1;
            shownCountdown = -1;
            shownBoost = -1;
            shownDash = -1;
            goTimer = 0f;
            lastPhase = FootballPhase.Ended;
            countdown.text = string.Empty;
            banner.text = string.Empty;
        }

        private void ShowScore(FootballState state)
        {
            if (state.BlueScore != shownBlue)
            {
                shownBlue = state.BlueScore;
                blueScore.text = shownBlue.ToString();
            }

            if (state.OrangeScore != shownOrange)
            {
                shownOrange = state.OrangeScore;
                orangeScore.text = shownOrange.ToString();
            }
        }

        private void ShowClock(FootballState state)
        {
            overtime.enabled = state.Overtime;
            int seconds = state.Overtime ? 0 : Mathf.CeilToInt(state.ClockRemaining);

            if (seconds == shownClock)
            {
                return;
            }

            shownClock = seconds;
            clock.text = state.Overtime ? "0:00" : (seconds / 60) + ":" + (seconds % 60).ToString("00");
        }

        private void ShowCountdown(FootballState state)
        {
            if (lastPhase == FootballPhase.Countdown && state.Phase == FootballPhase.Playing)
            {
                goTimer = GoSeconds;
            }

            goTimer = Mathf.Max(0f, goTimer - Time.unscaledDeltaTime);
            int value = CountdownValue(state);

            if (value == shownCountdown)
            {
                return;
            }

            shownCountdown = value;
            countdown.text = value > 0 ? value.ToString() : (value == 0 ? "GO!" : string.Empty);
        }

        private int CountdownValue(FootballState state)
        {
            if (state.Phase == FootballPhase.Countdown)
            {
                return Mathf.Max(1, Mathf.CeilToInt(state.PhaseTimer.Remaining));
            }

            return goTimer > 0f ? 0 : -1;
        }

        private void ShowBanner(FootballState state)
        {
            if (state.Phase != FootballPhase.GoalPause)
            {
                banner.text = string.Empty;
                return;
            }

            bool blueScored = state.LastScorerTeam == CarTeam.Player;
            banner.text = blueScored ? "BLUE SCORES!" : "ORANGE SCORES!";
            banner.color = blueScored ? blueColor : orangeColor;
        }

        private void ShowBoost(CarState player, FootballState state)
        {
            if (player == null)
            {
                return;
            }

            int boost = Mathf.CeilToInt(player.Boost);

            if (boost != shownBoost)
            {
                shownBoost = boost;
                boostText.text = boost.ToString();
                slotTexts[0].text = "BOOST " + boost;
                boostFill.fillAmount = MathUtil.Fraction(player.Boost, state.Data.BoostMax);
            }

            ShowDash(player, state);
        }

        private void ShowDash(CarState player, FootballState state)
        {
            float cooldown = MathUtil.Fraction(player.DashCooldown.Remaining, state.Data.DashCooldown);
            bool poor = player.Boost < state.Data.DashCost;
            int key = Mathf.RoundToInt(cooldown * 32f) + (poor ? 100 : 0);

            if (key == shownDash)
            {
                return;
            }

            shownDash = key;
            slotCooldowns[1].fillAmount = poor ? 1f : cooldown;
            slotCooldowns[1].color = cooldownColor;
            slotTexts[1].text = poor ? "NO BOOST" : "READY";
        }
    }
}
