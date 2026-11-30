using MautKaKuva.Flow.Lab;
using MautKaKuva.Simulation;
using MautKaKuva.Vehicles;
using NUnit.Framework;
using UnityEngine;

namespace MautKaKuva.Tests
{
    public sealed class VehicleLabTests
    {
        [Test]
        public void UpgradeLevelsStayInsideTheAllowedRange()
        {
            LabSelection selection = new LabSelection();

            for (int i = 0; i < 20; i++)
            {
                selection.AddUpgrade(UpgradeKind.Engine, 1);
            }

            selection.AddUpgrade(UpgradeKind.Armor, -3);

            Assert.AreEqual(VehicleUpgrades.MaxLevel, selection.Upgrades[(int)UpgradeKind.Engine]);
            Assert.AreEqual(0, selection.Upgrades[(int)UpgradeKind.Armor]);
        }

        [Test]
        public void DisassembleStripsEverythingAndFullAssemblyMaxesIt()
        {
            LabSelection selection = new LabSelection();
            selection.AssembleFull(5);

            Assert.AreEqual(VehicleUpgrades.MaxLevel, selection.Upgrades[(int)UpgradeKind.Handling]);
            Assert.AreEqual(0, selection.WeaponIndex[0]);
            Assert.AreEqual(1, selection.WeaponIndex[1]);

            selection.Disassemble();

            Assert.AreEqual(0, selection.Upgrades[(int)UpgradeKind.Handling]);
            Assert.AreEqual(-1, selection.WeaponIndex[0]);
        }

        [Test]
        public void WeaponSlotCyclesThroughTheCatalogThenEmpty()
        {
            LabSelection selection = new LabSelection();
            selection.CycleWeapon(0, 2);
            selection.CycleWeapon(0, 2);
            Assert.AreEqual(1, selection.WeaponIndex[0]);
            selection.CycleWeapon(0, 2);
            Assert.AreEqual(-1, selection.WeaponIndex[0]);
        }

        [Test]
        public void TelemetryMeasuresTimeToNinetyPercentAndTopSpeed()
        {
            MatchContext context = TestData.Context();
            CarState car = TestData.Car(context, CarTeam.Player, Vector2.zero, 100f);
            LabTelemetry telemetry = new LabTelemetry();
            car.Input.Throttle = 1f;

            for (int i = 0; i < 700; i++)
            {
                CarDynamics.Step(car, 0.02f);
                telemetry.Update(car, 0.02f);
            }

            Assert.Greater(telemetry.TimeToNinetyPercent, 0.2f);
            Assert.Less(telemetry.TimeToNinetyPercent, 10f);
            Assert.Greater(telemetry.TopSpeed, car.Tuning.MaxSpeed * 0.9f);
        }
    }
}
