using System;
using MautKaKuva.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class WeaponItemView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Text label;
        [SerializeField] private Color normalColor = new Color(0.3f, 0.33f, 0.38f);
        [SerializeField] private Color selectedColor = new Color(1f, 0.58f, 0.14f);

        public event Action<WeaponItemView> Clicked;

        public WeaponData Weapon { get; private set; }

        private void Awake()
        {
            button.onClick.AddListener(OnClick);
        }

        public void Bind(WeaponData weapon)
        {
            Weapon = weapon;
            label.text = weapon.DisplayName + "\n" + Details(weapon);
        }

        public void SetSelected(bool selected)
        {
            background.color = selected ? selectedColor : normalColor;
        }

        private string Details(WeaponData weapon)
        {
            return "DMG " + weapon.DamagePercent + "   COST " + weapon.HealthCost + "%";
        }

        private void OnClick()
        {
            Clicked?.Invoke(this);
        }
    }
}
