using UnityEngine;

namespace MautKaKuva.UI
{
    public sealed class PlayerPrefsHintMemory : IHintMemory
    {
        private const string Prefix = "mkk.hint.";

        public bool HasSeen(string hintId)
        {
            return PlayerPrefs.GetInt(Prefix + hintId, 0) == 1;
        }

        public void MarkSeen(string hintId)
        {
            PlayerPrefs.SetInt(Prefix + hintId, 1);
            PlayerPrefs.Save();
        }
    }
}
