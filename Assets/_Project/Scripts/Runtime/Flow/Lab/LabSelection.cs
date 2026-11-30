using MautKaKuva.Vehicles;

namespace MautKaKuva.Flow.Lab
{
    public sealed class LabSelection
    {
        public const int WeaponSlots = 2;

        public int VehicleIndex;
        public readonly int[] Upgrades = new int[VehicleUpgrades.KindCount];
        public readonly int[] WeaponIndex = { -1, -1 };
        public int DummyCount;
        public bool DummiesFight;

        public void AddUpgrade(UpgradeKind kind, int delta)
        {
            int index = (int)kind;
            Upgrades[index] = UnityEngine.Mathf.Clamp(Upgrades[index] + delta, 0, VehicleUpgrades.MaxLevel);
        }

        public void CycleWeapon(int slot, int weaponCount)
        {
            int next = WeaponIndex[slot] + 1;
            WeaponIndex[slot] = next >= weaponCount ? -1 : next;
        }

        public void Disassemble()
        {
            for (int i = 0; i < Upgrades.Length; i++)
            {
                Upgrades[i] = 0;
            }

            WeaponIndex[0] = -1;
            WeaponIndex[1] = -1;
        }

        public void AssembleFull(int weaponCount)
        {
            for (int i = 0; i < Upgrades.Length; i++)
            {
                Upgrades[i] = VehicleUpgrades.MaxLevel;
            }

            WeaponIndex[0] = weaponCount > 0 ? 0 : -1;
            WeaponIndex[1] = weaponCount > 1 ? 1 : -1;
        }
    }
}
