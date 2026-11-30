using System;
using MautKaKuva.Data;
using MautKaKuva.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class VehiclePanelView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private VehiclePreview preview;
        [SerializeField] private Button[] vehicleButtons;
        [SerializeField] private Text[] vehicleLabels;
        [SerializeField] private Image[] vehicleChips;
        [SerializeField] private GameObject[] vehicleMarks;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Image[] statFills;
        [SerializeField] private Button[] upgradeButtons;
        [SerializeField] private Text[] upgradeLabels;
        [SerializeField] private Text[] upgradeCosts;
        [SerializeField] private Button actionButton;
        [SerializeField] private Text actionLabel;
        [SerializeField] private Button closeButton;

        private VehicleCatalog catalog;
        private IVehicleInventory inventory;
        private int index;

        public event Action Changed;

        private void Awake()
        {
            closeButton.onClick.AddListener(Hide);
            actionButton.onClick.AddListener(OnAction);

            for (int i = 0; i < vehicleButtons.Length; i++)
            {
                int captured = i;
                vehicleButtons[i].onClick.AddListener(() => Pick(captured));
            }

            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                int captured = i;
                upgradeButtons[i].onClick.AddListener(() => Upgrade(captured));
            }
        }

        public void Bind(VehicleCatalog vehicleCatalog, IVehicleInventory vehicleInventory)
        {
            catalog = vehicleCatalog;
            inventory = vehicleInventory;
            root.SetActive(false);
        }

        public bool IsOpen => root.activeSelf;

        public void Show()
        {
            index = IndexOf(inventory.SelectedId);
            root.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            root.SetActive(false);
            Changed?.Invoke();
        }

        private int IndexOf(string vehicleId)
        {
            VehicleData[] vehicles = catalog.Vehicles;

            for (int i = 0; i < vehicles.Length; i++)
            {
                if (vehicles[i].VehicleId == vehicleId)
                {
                    return i;
                }
            }

            return 0;
        }

        private VehicleData Current => catalog.Vehicles[index];

        private void Pick(int newIndex)
        {
            index = newIndex;
            Refresh();
        }

        private void OnAction()
        {
            VehicleData vehicle = Current;

            if (!inventory.Owns(vehicle.VehicleId))
            {
                inventory.TryBuy(vehicle);
            }
            else
            {
                inventory.Select(vehicle.VehicleId);
            }

            Refresh();
        }

        private void Upgrade(int kindIndex)
        {
            inventory.TryUpgrade(Current, (UpgradeKind)kindIndex);
            Refresh();
        }

        private void Refresh()
        {
            VehicleData vehicle = Current;
            preview.Show(vehicle);
            nameText.text = vehicle.DisplayName;
            descriptionText.text = vehicle.Description;
            coinsText.text = "COINS  " + inventory.Coins;
            ShowList();
            ShowStats(vehicle);
            ShowUpgrades(vehicle);
            ShowAction(vehicle);
        }

        private void ShowList()
        {
            VehicleData[] vehicles = catalog.Vehicles;

            for (int i = 0; i < vehicleButtons.Length && i < vehicles.Length; i++)
            {
                bool owned = inventory.Owns(vehicles[i].VehicleId);
                bool selected = inventory.SelectedId == vehicles[i].VehicleId;
                vehicleLabels[i].text = vehicles[i].DisplayName + "\n" + (selected ? "SELECTED" : (owned ? "OWNED" : vehicles[i].Price + " COINS"));
                vehicleChips[i].color = vehicles[i].Accent;
                vehicleMarks[i].SetActive(i == index);
            }
        }

        private void ShowStats(VehicleData vehicle)
        {
            ResolvedVehicle resolved = VehicleUpgrades.Resolve(vehicle, inventory.Levels(vehicle.VehicleId));
            VehicleStats stats = new VehicleStats(resolved.Tuning, resolved.MaxHealth);
            statFills[0].fillAmount = stats.Speed;
            statFills[1].fillAmount = stats.Acceleration;
            statFills[2].fillAmount = stats.Handling;
            statFills[3].fillAmount = stats.Armor;
            statFills[4].fillAmount = stats.Weight;
        }

        private void ShowUpgrades(VehicleData vehicle)
        {
            bool owned = inventory.Owns(vehicle.VehicleId);

            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                UpgradeKind kind = (UpgradeKind)i;
                int level = inventory.LevelOf(vehicle.VehicleId, kind);
                bool maxed = level >= VehicleUpgrades.MaxLevel;
                int cost = VehicleUpgrades.Cost(vehicle, level);
                upgradeLabels[i].text = VehicleUpgrades.Label(kind) + "   " + level + " / " + VehicleUpgrades.MaxLevel;
                upgradeCosts[i].text = maxed ? "MAX" : cost.ToString();
                upgradeButtons[i].interactable = owned && !maxed && inventory.Coins >= cost;
            }
        }

        private void ShowAction(VehicleData vehicle)
        {
            bool owned = inventory.Owns(vehicle.VehicleId);
            bool selected = inventory.SelectedId == vehicle.VehicleId;

            if (!owned)
            {
                actionLabel.text = "BUY  " + vehicle.Price;
                actionButton.interactable = inventory.Coins >= vehicle.Price;
                return;
            }

            actionLabel.text = selected ? "SELECTED" : "SELECT";
            actionButton.interactable = !selected;
        }
    }
}
