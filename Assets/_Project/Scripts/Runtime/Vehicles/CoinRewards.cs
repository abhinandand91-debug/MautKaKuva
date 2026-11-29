using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Vehicles
{
    public static class CoinRewards
    {
        private const int WinBonus = 300;
        private const int DrawBonus = 150;
        private const int LossBonus = 100;
        private const int ScoreDivisor = 10;
        private const int CampaignWin = 100;
        private const int CampaignStar = 40;
        private const int CampaignLoss = 20;

        public static int TeamBattle(MatchResult result, int squadScore)
        {
            int bonus = result == MatchResult.Won ? WinBonus : (result == MatchResult.Draw ? DrawBonus : LossBonus);
            return bonus + Mathf.Max(0, squadScore) / ScoreDivisor;
        }

        public static int Campaign(ResultStats stats)
        {
            return stats.Won ? CampaignWin + CampaignStar * stats.Stars : CampaignLoss;
        }
    }
}
