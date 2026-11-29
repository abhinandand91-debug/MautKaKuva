using System.Collections.Generic;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class TeamBattleHudView : MonoBehaviour
    {
        private const float GoSeconds = 0.8f;

        [SerializeField] private GameObject root;
        [SerializeField] private GameObject staticRoot;
        [SerializeField] private Text blueScore;
        [SerializeField] private Text redScore;
        [SerializeField] private Text clock;
        [SerializeField] private Text overtime;
        [SerializeField] private Text countdown;
        [SerializeField] private Text banner;
        [SerializeField] private Text status;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text healthText;
        [SerializeField] private GameObject stressRoot;
        [SerializeField] private Image stressFill;
        [SerializeField] private Text[] squadNames;
        [SerializeField] private Image[] squadFills;
        [SerializeField] private Text[] squadStates;
        [SerializeField] private Text[] slotTexts;
        [SerializeField] private Color healthyColor = new Color(0.25f, 0.85f, 0.35f);
        [SerializeField] private Color warningColor = new Color(1f, 0.75f, 0.15f);
        [SerializeField] private Color dangerColor = new Color(0.95f, 0.22f, 0.18f);
        [SerializeField] private Color frozenColor = new Color(0.4f, 0.95f, 1f);
        [SerializeField] private Color outColor = new Color(0.45f, 0.45f, 0.48f);

        private readonly List<int> roster = new List<int>();
        private TeamBattlePhase lastPhase = TeamBattlePhase.Ended;
        private float goTimer;
        private int shownBlue = -1;
        private int shownRed = -1;
        private int shownClock = -1;
        private int shownCountdown = -1;
        private int shownHealth = -1;
        private int shownAmmo = -1;
        private string shownStatus = string.Empty;
        private string shownBanner = string.Empty;

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
            staticRoot.SetActive(visible);
            ResetCache();
        }

        public void Refresh(MatchContext context)
        {
            TeamBattleState state = context.TeamBattle;
            CarState player = context.Player;
            CaptureRoster(context);
            ShowScores(state);
            ShowClock(state);
            ShowPhase(state);
            ShowSquad(context);
            ShowOwnHealth(player);
            ShowAmmo(player);
            ShowStatus(context, player);
            lastPhase = state.Phase;
        }

        private void ResetCache()
        {
            roster.Clear();
            shownBlue = shownRed = shownClock = shownCountdown = shownHealth = shownAmmo = -1;
            shownStatus = string.Empty;
            shownBanner = string.Empty;
            lastPhase = TeamBattlePhase.Ended;
            goTimer = 0f;
            countdown.text = string.Empty;
            banner.text = string.Empty;
            status.text = string.Empty;
            stressRoot.SetActive(false);
        }

        private void CaptureRoster(MatchContext context)
        {
            if (roster.Count > 0)
            {
                return;
            }

            for (int i = 0; i < context.Cars.Count; i++)
            {
                if (context.Cars[i].Team == CarTeam.Player && roster.Count < squadNames.Length)
                {
                    roster.Add(context.Cars[i].Id);
                }
            }
        }

        private void ShowScores(TeamBattleState state)
        {
            if (state.BlueScore != shownBlue)
            {
                shownBlue = state.BlueScore;
                blueScore.text = shownBlue.ToString();
            }

            if (state.RedScore != shownRed)
            {
                shownRed = state.RedScore;
                redScore.text = shownRed.ToString();
            }
        }

        private void ShowClock(TeamBattleState state)
        {
            bool inOvertime = state.Phase == TeamBattlePhase.Overtime;
            overtime.enabled = inOvertime;
            int seconds = inOvertime ? Mathf.CeilToInt(state.PhaseTimer.Remaining) : Mathf.CeilToInt(state.ClockRemaining);

            if (seconds == shownClock)
            {
                return;
            }

            shownClock = seconds;
            clock.text = (seconds / 60) + ":" + (seconds % 60).ToString("00");
        }

        private void ShowPhase(TeamBattleState state)
        {
            if (lastPhase == TeamBattlePhase.Countdown && state.Phase == TeamBattlePhase.Playing)
            {
                goTimer = GoSeconds;
            }

            goTimer = Mathf.Max(0f, goTimer - Time.unscaledDeltaTime);
            SetBanner(state.Phase == TeamBattlePhase.Prep ? "GET READY  " + Mathf.CeilToInt(state.PhaseTimer.Remaining) : string.Empty);
            int value = CountdownValue(state);

            if (value == shownCountdown)
            {
                return;
            }

            shownCountdown = value;
            countdown.text = value > 0 ? value.ToString() : (value == 0 ? "GO!" : string.Empty);
        }

        private int CountdownValue(TeamBattleState state)
        {
            if (state.Phase == TeamBattlePhase.Countdown)
            {
                return Mathf.Max(1, Mathf.CeilToInt(state.PhaseTimer.Remaining));
            }

            return goTimer > 0f ? 0 : -1;
        }

        private void SetBanner(string text)
        {
            if (text == shownBanner)
            {
                return;
            }

            shownBanner = text;
            banner.text = text;
        }

        private void ShowSquad(MatchContext context)
        {
            for (int i = 0; i < squadNames.Length; i++)
            {
                CarState car = i < roster.Count ? context.FindCar(roster[i]) : null;
                bool isYou = i < roster.Count && roster[i] == context.PlayerCarId;
                squadNames[i].text = isYou ? "YOU" : "ALLY " + (i + 1);
                ShowSquadRow(i, car);
            }
        }

        private void ShowSquadRow(int index, CarState car)
        {
            if (car == null || !car.IsAlive)
            {
                squadFills[index].fillAmount = 0f;
                squadStates[index].text = "OUT";
                squadStates[index].color = outColor;
                return;
            }

            float fraction = MathUtil.Fraction(car.Health, car.MaxHealth);
            squadFills[index].fillAmount = fraction;
            bool frozen = car.Phase == CarPhase.Frozen || car.Phase == CarPhase.Doomed;
            squadFills[index].color = frozen ? frozenColor : HealthColor(fraction);
            squadStates[index].text = frozen ? (car.IsTowed ? "HOOKED " : "FROZEN ") + Mathf.CeilToInt(car.FreezeTimer.Remaining) : string.Empty;
            squadStates[index].color = car.IsTowed ? dangerColor : frozenColor;
        }

        private Color HealthColor(float fraction)
        {
            if (fraction > 0.5f)
            {
                return Color.Lerp(warningColor, healthyColor, (fraction - 0.5f) * 2f);
            }

            return Color.Lerp(dangerColor, warningColor, fraction * 2f);
        }

        private void ShowOwnHealth(CarState player)
        {
            int rounded = player != null ? Mathf.CeilToInt(player.Health) : 0;

            if (rounded == shownHealth)
            {
                return;
            }

            shownHealth = rounded;
            float fraction = player != null ? MathUtil.Fraction(player.Health, player.MaxHealth) : 0f;
            healthText.text = Mathf.CeilToInt(fraction * 100f) + "%";
            healthFill.fillAmount = fraction;
            healthFill.color = HealthColor(fraction);
        }

        private void ShowAmmo(CarState player)
        {
            int ammo = player != null && player.Weapons.Count > 0 ? player.Weapons[0].AmmoLeft : -1;

            if (ammo == shownAmmo || slotTexts.Length == 0)
            {
                return;
            }

            shownAmmo = ammo;
            slotTexts[0].text = ammo >= 0 ? ammo.ToString() : string.Empty;
        }

        private void ShowStatus(MatchContext context, CarState player)
        {
            string text = StatusText(player);

            if (text != shownStatus)
            {
                shownStatus = text;
                status.text = text;
            }

            bool towing = player != null && player.IsTowing;
            stressRoot.SetActive(towing);

            if (towing)
            {
                stressFill.fillAmount = Mathf.Clamp01(player.TetherStress / context.TeamBattle.Data.TetherMaxStress);
            }
        }

        private static string StatusText(CarState player)
        {
            if (player == null)
            {
                return "SPECTATING";
            }

            if (player.Phase == CarPhase.Frozen)
            {
                return (player.IsTowed ? "HOOKED!  " : "FROZEN  ") + Mathf.CeilToInt(player.FreezeTimer.Remaining);
            }

            return player.IsTowing ? "TOWING  TAKE IT TO A ZONE" : string.Empty;
        }
    }
}
