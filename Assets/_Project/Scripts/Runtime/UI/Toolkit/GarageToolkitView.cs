using MautKaKuva.Data;
using MautKaKuva.Flow;
using MautKaKuva.Persistence;
using MautKaKuva.Vehicles;
using UnityEngine;
using UnityEngine.UIElements;

namespace MautKaKuva.UI.Toolkit
{
    public sealed class GarageToolkitView : MonoBehaviour
    {
        private const string Selected = "g-swatch-selected";

        [SerializeField] private UIDocument document;
        [SerializeField] private GameDatabase database;
        [SerializeField] private VehiclePreview preview;
        [SerializeField] private Sprite[] stickerSprites;

        private VisualElement root;
        private IVehicleInventory inventory;
        private ICarLookStore lookStore;
        private CarLook look;
        private int index;
        private readonly System.Collections.Generic.List<Button> vehicleButtons = new System.Collections.Generic.List<Button>();
        private readonly System.Collections.Generic.List<VisualElement> statFills = new System.Collections.Generic.List<VisualElement>();
        private readonly System.Collections.Generic.List<Label> upgradeNames = new System.Collections.Generic.List<Label>();
        private readonly System.Collections.Generic.List<Button> upgradeButtons = new System.Collections.Generic.List<Button>();
        private readonly System.Collections.Generic.List<VisualElement> paintSwatches = new System.Collections.Generic.List<VisualElement>();
        private readonly System.Collections.Generic.List<VisualElement> stickerSwatches = new System.Collections.Generic.List<VisualElement>();

        public int SelectedIndex => index;

        private VehicleData Current => database.Vehicles.Vehicles[index];

        private void OnEnable()
        {
            Time.timeScale = 1f;
            MautKaKuva.Quality.GraphicsQuality.Apply();
            root = document.rootVisualElement;
            inventory = new PlayerPrefsVehicleInventory();
            lookStore = new PlayerPrefsCarLookStore();
            look = lookStore.Load();
            index = IndexOf(inventory.SelectedId);
            root.Q<Button>("g-back").clicked += () => SceneLoader.Load(SceneNames.Menu);
            root.Q<Button>("g-action").clicked += OnAction;
            BuildList();
            BuildStats();
            BuildUpgrades();
            BuildLook();
            Refresh();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SceneLoader.Load(SceneNames.Menu);
            }
        }

        private int IndexOf(string id)
        {
            VehicleData[] vehicles = database.Vehicles.Vehicles;

            for (int i = 0; i < vehicles.Length; i++)
            {
                if (vehicles[i].VehicleId == id)
                {
                    return i;
                }
            }

            return 0;
        }

        private void BuildList()
        {
            VisualElement list = root.Q<VisualElement>("g-list");
            VehicleData[] vehicles = database.Vehicles.Vehicles;

            for (int i = 0; i < vehicles.Length; i++)
            {
                int captured = i;
                Button button = new Button(() => Pick(captured));
                button.AddToClassList("g-vehicle");
                button.style.borderLeftColor = vehicles[i].Accent;
                list.Add(button);
                vehicleButtons.Add(button);
            }
        }

        private void BuildStats()
        {
            VisualElement stats = root.Q<VisualElement>("g-stats");

            foreach (string name in new[] { "SPEED", "ACCEL", "HANDLING", "ARMOR", "WEIGHT" })
            {
                VisualElement row = new VisualElement();
                row.AddToClassList("g-stat-row");
                Label label = new Label(name);
                label.AddToClassList("g-stat-name");
                VisualElement track = new VisualElement();
                track.AddToClassList("g-stat-track");
                VisualElement fill = new VisualElement();
                fill.AddToClassList("g-stat-fill");
                track.Add(fill);
                row.Add(label);
                row.Add(track);
                stats.Add(row);
                statFills.Add(fill);
            }
        }

        private void BuildUpgrades()
        {
            VisualElement upgrades = root.Q<VisualElement>("g-upgrades");

            for (int i = 0; i < VehicleUpgrades.KindCount; i++)
            {
                int captured = i;
                VisualElement row = new VisualElement();
                row.AddToClassList("g-upgrade-row");
                Label label = new Label();
                label.AddToClassList("g-upgrade-name");
                Button button = new Button(() => Upgrade(captured));
                button.AddToClassList("g-upgrade-button");
                row.Add(label);
                row.Add(button);
                upgrades.Add(row);
                upgradeNames.Add(label);
                upgradeButtons.Add(button);
            }
        }

        private void BuildLook()
        {
            VisualElement paint = root.Q<VisualElement>("g-paint");
            VisualElement stickers = root.Q<VisualElement>("g-stickers");

            for (int i = 0; i < CarPalette.Colors.Length; i++)
            {
                int captured = i;
                Button swatch = new Button(() => PickColor(captured));
                swatch.AddToClassList("g-swatch");
                swatch.style.backgroundColor = CarPalette.Colors[i];
                paint.Add(swatch);
                paintSwatches.Add(swatch);
            }

            for (int i = 0; i < CarPalette.StickerCount; i++)
            {
                int captured = i;
                Button swatch = new Button(() => PickSticker(captured));
                swatch.AddToClassList("g-swatch");

                if (i == 0)
                {
                    swatch.text = "NONE";
                }
                else if (i - 1 < stickerSprites.Length)
                {
                    swatch.style.backgroundImage = new StyleBackground(stickerSprites[i - 1]);
                }

                stickers.Add(swatch);
                stickerSwatches.Add(swatch);
            }
        }

        private void Pick(int newIndex)
        {
            index = newIndex;
            Refresh();
        }

        private void PickColor(int colorIndex)
        {
            look = look.WithColor(colorIndex);
            lookStore.Save(look);
            Refresh();
        }

        private void PickSticker(int stickerIndex)
        {
            look = look.WithSticker(stickerIndex);
            lookStore.Save(look);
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
            preview.Tint(look.Color);
            root.Q<Label>("g-name").text = vehicle.DisplayName.ToUpperInvariant();
            root.Q<Label>("g-desc").text = vehicle.Description;
            root.Q<Label>("g-coins-label").text = inventory.Coins.ToString("N0");
            ShowList();
            ShowStats(vehicle);
            ShowUpgrades(vehicle);
            ShowAction(vehicle);
            ShowLook();
        }

        private void ShowList()
        {
            VehicleData[] vehicles = database.Vehicles.Vehicles;

            for (int i = 0; i < vehicleButtons.Count; i++)
            {
                bool owned = inventory.Owns(vehicles[i].VehicleId);
                bool selected = inventory.SelectedId == vehicles[i].VehicleId;
                string status = selected ? "SELECTED" : (owned ? "OWNED" : vehicles[i].Price.ToString("N0") + " COINS");
                vehicleButtons[i].text = vehicles[i].DisplayName.ToUpperInvariant() + "\n" + status;
                vehicleButtons[i].EnableInClassList("g-vehicle-selected", i == index);
            }
        }

        private void ShowStats(VehicleData vehicle)
        {
            ResolvedVehicle resolved = VehicleUpgrades.Resolve(vehicle, inventory.Levels(vehicle.VehicleId));
            VehicleStats stats = new VehicleStats(resolved.Tuning, resolved.MaxHealth);
            float[] values = { stats.Speed, stats.Acceleration, stats.Handling, stats.Armor, stats.Weight };

            for (int i = 0; i < statFills.Count; i++)
            {
                statFills[i].style.width = Length.Percent(Mathf.Clamp01(values[i]) * 100f);
            }
        }

        private void ShowUpgrades(VehicleData vehicle)
        {
            bool owned = inventory.Owns(vehicle.VehicleId);

            for (int i = 0; i < upgradeButtons.Count; i++)
            {
                UpgradeKind kind = (UpgradeKind)i;
                int level = inventory.LevelOf(vehicle.VehicleId, kind);
                bool maxed = level >= VehicleUpgrades.MaxLevel;
                int cost = VehicleUpgrades.Cost(vehicle, level);
                upgradeNames[i].text = VehicleUpgrades.Label(kind) + "   " + level + " / " + VehicleUpgrades.MaxLevel;
                upgradeButtons[i].text = maxed ? "MAX" : "UPGRADE  " + cost.ToString("N0");
                upgradeButtons[i].SetEnabled(owned && !maxed && inventory.Coins >= cost);
            }
        }

        private void ShowAction(VehicleData vehicle)
        {
            Button action = root.Q<Button>("g-action");
            bool owned = inventory.Owns(vehicle.VehicleId);
            bool selected = inventory.SelectedId == vehicle.VehicleId;

            if (!owned)
            {
                action.text = "BUY  " + vehicle.Price.ToString("N0");
                action.SetEnabled(inventory.Coins >= vehicle.Price);
                return;
            }

            action.text = selected ? "SELECTED" : "SELECT";
            action.SetEnabled(!selected);
        }

        private void ShowLook()
        {
            for (int i = 0; i < paintSwatches.Count; i++)
            {
                paintSwatches[i].EnableInClassList(Selected, i == look.ColorIndex);
            }

            for (int i = 0; i < stickerSwatches.Count; i++)
            {
                stickerSwatches[i].EnableInClassList(Selected, i == look.StickerIndex);
            }
        }
    }
}
