using System.Collections.Generic;
using MautKaKuva.Data;

namespace MautKaKuva.Simulation
{
    public sealed class Loadout
    {
        private readonly List<WeaponData> items = new List<WeaponData>();
        private readonly int slotCount;

        public IReadOnlyList<WeaponData> Items => items;

        public Loadout(int slotCount)
        {
            this.slotCount = slotCount;
        }

        public float TotalCost()
        {
            if (HasHealthLock())
            {
                return 0f;
            }

            float total = 0f;

            for (int i = 0; i < items.Count; i++)
            {
                total += items[i].HealthCost;
            }

            return total;
        }

        private bool HasHealthLock()
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Kind == WeaponKind.HealthLock)
                {
                    return true;
                }
            }

            return false;
        }

        public bool Contains(WeaponData weapon)
        {
            return items.Contains(weapon);
        }

        public bool Toggle(WeaponData weapon, float maxHealth)
        {
            if (items.Remove(weapon))
            {
                return true;
            }

            if (!CanAdd(weapon, maxHealth))
            {
                return false;
            }

            items.Add(weapon);
            return true;
        }

        public void Clear()
        {
            items.Clear();
        }

        private bool CanAdd(WeaponData weapon, float maxHealth)
        {
            if (items.Count >= slotCount)
            {
                return false;
            }

            return TotalCost() + weapon.HealthCost < maxHealth;
        }
    }
}
