using System.Collections.Generic;
using MautKaKuva.Data;

namespace MautKaKuva.Flow
{
    public static class WeaponUnlocks
    {
        public static List<WeaponData> GetUnlocked(WeaponCatalog catalog, int highestLevel, bool unlockEverything)
        {
            List<WeaponData> result = new List<WeaponData>();

            for (int i = 0; i < catalog.Weapons.Count; i++)
            {
                WeaponData weapon = catalog.Weapons[i];

                if (unlockEverything || weapon.UnlockAtLevel <= highestLevel)
                {
                    result.Add(weapon);
                }
            }

            return result;
        }
    }
}
