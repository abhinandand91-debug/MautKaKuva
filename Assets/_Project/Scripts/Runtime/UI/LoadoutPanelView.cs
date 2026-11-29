using System;
using System.Collections.Generic;
using MautKaKuva.Data;
using MautKaKuva.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class LoadoutPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text levelText;
        [SerializeField] private Text budgetText;
        [SerializeField] private Button startButton;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button garageButton;
        [SerializeField] private Transform listRoot;
        [SerializeField] private WeaponItemView itemPrefab;

        private readonly List<WeaponItemView> items = new List<WeaponItemView>();

        public event Action StartClicked;
        public event Action PreviousClicked;
        public event Action NextClicked;
        public event Action SettingsClicked;
        public event Action MenuClicked;
        public event Action GarageClicked;
        public event Action<WeaponData> WeaponClicked;

        private void Awake()
        {
            startButton.onClick.AddListener(OnStart);
            previousButton.onClick.AddListener(OnPrevious);
            nextButton.onClick.AddListener(OnNext);
            settingsButton.onClick.AddListener(OnSettings);
            menuButton.onClick.AddListener(OnMenu);
            garageButton.onClick.AddListener(OnGarage);
        }

        private void OnGarage()
        {
            GarageClicked?.Invoke();
        }

        private void OnMenu()
        {
            MenuClicked?.Invoke();
        }

        private void OnSettings()
        {
            SettingsClicked?.Invoke();
        }

        public void SetVisible(bool visible)
        {
            root.SetActive(visible);
        }

        public void SetLevel(LevelData level)
        {
            levelText.text = "LEVEL " + level.LevelNumber + (level.IsBoss ? "  BOSS " + level.BossName : string.Empty);
        }

        public void SetWeapons(IReadOnlyList<WeaponData> weapons)
        {
            ClearItems();

            for (int i = 0; i < weapons.Count; i++)
            {
                CreateItem(weapons[i]);
            }
        }

        public void Refresh(Loadout loadout, float maxHealth)
        {
            for (int i = 0; i < items.Count; i++)
            {
                items[i].SetSelected(loadout.Contains(items[i].Weapon));
            }

            float left = maxHealth - loadout.TotalCost();
            budgetText.text = "HEALTH AFTER LOADOUT: " + left + "%   (pick up to 2)";
            startButton.interactable = loadout.Items.Count > 0;
        }

        private void CreateItem(WeaponData weapon)
        {
            WeaponItemView item = Instantiate(itemPrefab, listRoot);
            item.Bind(weapon);
            item.Clicked += OnItemClicked;
            items.Add(item);
        }

        private void ClearItems()
        {
            for (int i = 0; i < items.Count; i++)
            {
                items[i].Clicked -= OnItemClicked;
                Destroy(items[i].gameObject);
            }

            items.Clear();
        }

        private void OnItemClicked(WeaponItemView item)
        {
            WeaponClicked?.Invoke(item.Weapon);
        }

        private void OnStart()
        {
            StartClicked?.Invoke();
        }

        private void OnPrevious()
        {
            PreviousClicked?.Invoke();
        }

        private void OnNext()
        {
            NextClicked?.Invoke();
        }
    }
}
