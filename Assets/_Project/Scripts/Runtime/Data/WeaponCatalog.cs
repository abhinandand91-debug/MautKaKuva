using System.Collections.Generic;
using UnityEngine;

namespace MautKaKuva.Data
{
    [CreateAssetMenu(menuName = "MautKaKuva/Weapon Catalog", fileName = "WeaponCatalog")]
    public sealed class WeaponCatalog : ScriptableObject
    {
        [SerializeField] private List<WeaponData> weapons = new List<WeaponData>();

        public IReadOnlyList<WeaponData> Weapons => weapons;
    }
}
