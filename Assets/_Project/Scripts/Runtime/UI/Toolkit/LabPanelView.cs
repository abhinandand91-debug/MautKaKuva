using System;
using MautKaKuva.Flow.Lab;
using MautKaKuva.Vehicles;
using UnityEngine;
using UnityEngine.UIElements;

namespace MautKaKuva.UI.Toolkit
{
    public sealed class LabPanelView : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private StyleSheet styleSheet;

        private VisualElement panel;
        private VisualElement telemetryBox;
        private Label vehicleName;
        private Label vehicleStats;
        private readonly Label[] upgradeValues = new Label[VehicleUpgrades.KindCount];
        private readonly Label[] weaponValues = new Label[LabSelection.WeaponSlots];
        private Label fightValue;
        private Label telemetryText;

        public event Action<int> VehicleStep;
        public event Action<UpgradeKind, int> UpgradeStep;
        public event Action<int> WeaponCycle;
        public event Action Disassemble;
        public event Action AssembleFull;
        public event Action ResetCar;
        public event Action ResetStats;
        public event Action AddDummy;
        public event Action ClearDummies;
        public event Action ToggleFight;
        public event Action FreezeTest;
        public event Action DamageTest;
        public event Action ExitToMenu;

        private void OnEnable()
        {
            VisualElement root = document.rootVisualElement;
            root.Clear();
            root.styleSheets.Add(styleSheet);
            root.pickingMode = PickingMode.Ignore;
            VisualElement lab = new VisualElement();
            lab.AddToClassList("lab-root");
            lab.pickingMode = PickingMode.Ignore;
            root.Add(lab);
            Button toggle = new Button(TogglePanel) { text = "VEHICLE LAB" };
            toggle.AddToClassList("lab-toggle");
            lab.Add(toggle);
            panel = BuildPanel();
            lab.Add(panel);
            telemetryBox = BuildTelemetry();
            lab.Add(telemetryBox);
        }

        private void TogglePanel()
        {
            panel.ToggleInClassList("hidden");
        }

        private VisualElement BuildPanel()
        {
            ScrollView scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("lab-panel");
            AddVehicleSection(scroll);
            AddUpgradeSection(scroll);
            AddWeaponSection(scroll);
            AddAssemblySection(scroll);
            AddTestSection(scroll);
            return scroll;
        }

        private void AddVehicleSection(VisualElement parent)
        {
            parent.Add(Title("VEHICLE"));
            VisualElement row = Row();
            row.Add(Small("<", () => VehicleStep?.Invoke(-1)));
            vehicleName = new Label("-");
            vehicleName.AddToClassList("lab-value");
            vehicleName.style.flexGrow = 1;
            vehicleName.style.unityTextAlign = TextAnchor.MiddleCenter;
            row.Add(vehicleName);
            row.Add(Small(">", () => VehicleStep?.Invoke(1)));
            parent.Add(row);
            vehicleStats = new Label();
            vehicleStats.AddToClassList("lab-stats");
            parent.Add(vehicleStats);
        }

        private void AddUpgradeSection(VisualElement parent)
        {
            parent.Add(Title("ARMOUR AND UPGRADES"));

            for (int i = 0; i < VehicleUpgrades.KindCount; i++)
            {
                UpgradeKind kind = (UpgradeKind)i;
                VisualElement row = Row();
                row.Add(Text(VehicleUpgrades.Label(kind)));
                upgradeValues[i] = Value();
                row.Add(upgradeValues[i]);
                row.Add(Small("-", () => UpgradeStep?.Invoke(kind, -1)));
                row.Add(Small("+", () => UpgradeStep?.Invoke(kind, 1)));
                parent.Add(row);
            }
        }

        private void AddWeaponSection(VisualElement parent)
        {
            parent.Add(Title("WEAPON ATTACHMENTS"));

            for (int slot = 0; slot < LabSelection.WeaponSlots; slot++)
            {
                int captured = slot;
                VisualElement row = Row();
                row.Add(Text("SLOT " + (slot + 1)));
                weaponValues[slot] = Value();
                weaponValues[slot].style.minWidth = 260;
                row.Add(weaponValues[slot]);
                row.Add(Small("NEXT", () => WeaponCycle?.Invoke(captured)));
                parent.Add(row);
            }
        }

        private void AddAssemblySection(VisualElement parent)
        {
            parent.Add(Title("ASSEMBLY"));
            VisualElement row = Row();
            row.Add(Wide("DISASSEMBLE", () => Disassemble?.Invoke(), "lab-danger"));
            row.Add(Wide("FULL ASSEMBLY", () => AssembleFull?.Invoke(), "lab-good"));
            parent.Add(row);
        }

        private void AddTestSection(VisualElement parent)
        {
            parent.Add(Title("TEST TOOLS"));
            VisualElement first = Row();
            first.Add(Wide("RESET CAR", () => ResetCar?.Invoke()));
            first.Add(Wide("RESET STATS", () => ResetStats?.Invoke()));
            parent.Add(first);
            VisualElement second = Row();
            second.Add(Wide("+ DUMMY", () => AddDummy?.Invoke()));
            second.Add(Wide("CLEAR DUMMIES", () => ClearDummies?.Invoke()));
            parent.Add(second);
            VisualElement third = Row();
            third.Add(Text("DUMMIES FIGHT"));
            fightValue = Value();
            third.Add(fightValue);
            third.Add(Small("TOGGLE", () => ToggleFight?.Invoke()));
            parent.Add(third);
            VisualElement fourth = Row();
            fourth.Add(Wide("FREEZE ME", () => FreezeTest?.Invoke()));
            fourth.Add(Wide("DAMAGE -30", () => DamageTest?.Invoke()));
            parent.Add(fourth);
            VisualElement exit = Row();
            exit.Add(Wide("EXIT TO MENU", () => ExitToMenu?.Invoke(), "lab-danger"));
            parent.Add(exit);
        }

        private VisualElement BuildTelemetry()
        {
            VisualElement box = new VisualElement();
            box.AddToClassList("lab-telemetry");
            box.pickingMode = PickingMode.Ignore;
            box.Add(Title("LIVE STATS"));
            telemetryText = new Label();
            telemetryText.AddToClassList("lab-telemetry-text");
            telemetryText.pickingMode = PickingMode.Ignore;
            box.Add(telemetryText);
            return box;
        }

        public void ShowSelection(LabSelection selection, string vehicle, string stats, string[] weaponNames)
        {
            vehicleName.text = vehicle;
            vehicleStats.text = stats;

            for (int i = 0; i < upgradeValues.Length; i++)
            {
                upgradeValues[i].text = selection.Upgrades[i] + " / " + VehicleUpgrades.MaxLevel;
            }

            for (int i = 0; i < weaponValues.Length; i++)
            {
                weaponValues[i].text = weaponNames[i];
            }

            fightValue.text = selection.DummiesFight ? "ON" : "OFF";
        }

        public void ShowTelemetry(string text)
        {
            telemetryText.text = text;
        }

        private static Label Title(string text)
        {
            Label label = new Label(text);
            label.AddToClassList("lab-title");
            return label;
        }

        private static VisualElement Row()
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("lab-row");
            return row;
        }

        private static Label Text(string text)
        {
            Label label = new Label(text);
            label.AddToClassList("lab-label");
            return label;
        }

        private static Label Value()
        {
            Label label = new Label("-");
            label.AddToClassList("lab-value");
            return label;
        }

        private static Button Small(string text, Action action)
        {
            Button button = new Button(action) { text = text };
            button.AddToClassList("lab-btn");
            return button;
        }

        private static Button Wide(string text, Action action, string extra = null)
        {
            Button button = Small(text, action);
            button.AddToClassList("lab-wide");

            if (extra != null)
            {
                button.AddToClassList(extra);
            }

            return button;
        }
    }
}
