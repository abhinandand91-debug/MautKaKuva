using System.Globalization;

namespace MautKaKuva.EditorTools
{
    public static class DefaultDataTables
    {
        private static readonly string[] BlockBosses = { "Robin", "Marshal", "Alex", "Lester", "Scott", "Albert" };
        private static readonly float[] BossHealth = { 150f, 160f, 160f, 160f, 170f, 180f };
        private static readonly float[] Difficulty = { 0.5f, 0.55f, 0.6f, 0.65f, 0.7f, 0.8f };
        private static readonly float[] EnemyHealth = { 100f, 100f, 100f, 100f, 120f, 130f };
        private static readonly string[] BossWeapons =
        {
            "boost|medium_knife_guard",
            "boost|cutter_guard|side_cutter",
            "fire_long|cutter_guard|boost|side_cutter",
            "machine_gun_long|cutter_guard|boost|side_cutter",
            "machine_gun_long|cutter_guard|boost",
            "rocket_long|machine_gun_long|cutter_guard|boost"
        };
        private static readonly string[] BlockWeapons =
        {
            "simple_guard|side_cutter",
            "boost|medium_knife_guard|simple_guard|side_cutter",
            "cutter_guard|medium_knife_guard|simple_guard|side_cutter",
            "cutter_guard|medium_knife_guard|simple_guard|side_cutter",
            "cutter_guard|machine_gun_medium|simple_guard",
            "cutter_guard|machine_gun_medium|simple_guard"
        };
        private static readonly string[][] BlockHazards =
        {
            new[] { "big_knife", "fire", "big_cutter", "bomb" },
            new[] { "open_hole", "electric_shock", "big_arrow", "rat_net" },
            new[] { "roller_knife", "roller_crusher", "roller_cutter", "roller_laser" },
            new[] { "throw_out", "laser", "two_big_cutters", "jelly_hole" },
            new[] { "big_gun", "big_grill", "big_knife_large", "big_tree_cutter" },
            new[] { "big_gun", "big_grill", "big_knife_large", "big_tree_cutter" }
        };
        private static readonly int[][] EnemyCounts =
        {
            new[] { 1, 2, 3, 4 }, new[] { 2, 3, 4, 5 }, new[] { 2, 3, 4, 5 },
            new[] { 3, 4, 5, 6 }, new[] { 3, 4, 5, 6 }, new[] { 4, 5, 6, 7 }
        };
        private static readonly int[][] KillCounts =
        {
            new[] { 1, 1, 2, 2 }, new[] { 1, 2, 2, 3 }, new[] { 1, 2, 2, 3 },
            new[] { 1, 2, 3, 4 }, new[] { 2, 2, 3, 4 }, new[] { 2, 3, 4, 5 }
        };

        public static CsvTable Weapons()
        {
            CsvTable table = new CsvTable("id", "displayName", "kind", "damage", "cost", "ammo", "fireInterval", "projectileSpeed", "range", "cooldown", "duration", "speedMultiplier", "unlockLevel");
            table.AddRow("simple_guard", "Simple Guard", "Melee", "10", "10", "0", "0", "0", "0", "0", "0", "1", "1");
            table.AddRow("side_cutter", "Side Cutter", "Melee", "20", "20", "0", "0", "0", "0", "0", "0", "1", "1");
            table.AddRow("medium_knife_guard", "Medium Knife Guard", "Melee", "15", "15", "0", "0", "0", "0", "0", "0", "1", "6");
            table.AddRow("wheel_knife_1", "Wheel Knife 1", "Melee", "5", "5", "0", "0", "0", "0", "0", "0", "1", "6");
            table.AddRow("cutter_guard", "Cutter Guard", "Melee", "30", "30", "0", "0", "0", "0", "0", "0", "1", "11");
            table.AddRow("large_knife_guard", "Large Knife Guard", "Melee", "20", "20", "0", "0", "0", "0", "0", "0", "1", "11");
            table.AddRow("wheel_knife_2", "Wheel Knife 2", "Melee", "10", "10", "0", "0", "0", "0", "0", "0", "1", "11");
            table.AddRow("wheel_knife_3", "Wheel Knife 3", "Melee", "15", "15", "0", "0", "0", "0", "0", "0", "1", "16");
            table.AddRow("boost", "Boost", "Boost", "0", "20", "0", "0", "0", "0", "5", "1.5", "1.6", "6");
            table.AddRow("machine_gun_medium", "Machine Gun (Medium)", "Projectile", "5", "50", "150", "0.15", "30", "18", "0", "0", "1", "21");
            table.AddRow("machine_gun_long", "Machine Gun (Long)", "Projectile", "5", "55", "200", "0.15", "34", "26", "0", "0", "1", "21");
            table.AddRow("rocket_medium", "Rocket (Medium)", "Projectile", "30", "70", "50", "0.8", "22", "20", "0", "0", "1", "26");
            table.AddRow("rocket_long", "Rocket (Long)", "Projectile", "30", "75", "70", "0.8", "26", "28", "0", "0", "1", "26");
            table.AddRow("fire_medium", "Fire (Medium)", "Fire", "10", "30", "0", "0", "0", "7", "0", "120", "1", "16");
            table.AddRow("fire_long", "Fire (Long)", "Fire", "10", "35", "0", "0", "0", "9", "0", "150", "1", "16");
            table.AddRow("shield", "Shield", "Shield", "0", "20", "0", "0", "0", "0", "300", "20", "1", "16");
            table.AddRow("freeze", "Freeze", "Freeze", "0", "25", "5", "4", "30", "26", "0", "10", "1", "21");
            table.AddRow("ground_bomb", "Ground Bomb", "Bomb", "50", "15", "2", "1.5", "0", "3", "0", "0", "1", "26");
            table.AddRow("health_200", "Health 200", "HealthLock", "0", "0", "0", "0", "0", "0", "0", "0", "1", "31");
            return table;
        }

        public static CsvTable Hazards()
        {
            CsvTable table = new CsvTable("id", "displayName", "color", "killDelay");
            string[][] rows =
            {
                new[] { "big_knife", "Big Knife", "C0C0C0" }, new[] { "fire", "Fire", "FF6A00" },
                new[] { "big_cutter", "Big Cutter", "B0B0FF" }, new[] { "bomb", "Bomb", "FFD000" },
                new[] { "open_hole", "Open Hole", "202020" }, new[] { "electric_shock", "Electric Shock", "40D0FF" },
                new[] { "big_arrow", "Big Arrow", "C08040" }, new[] { "rat_net", "Rat Net", "80C080" },
                new[] { "roller_knife", "Roller Knife", "D0D0D0" }, new[] { "roller_crusher", "Roller Crusher", "909090" },
                new[] { "roller_cutter", "Roller Cutter", "A0A0FF" }, new[] { "roller_laser", "Roller Laser", "FF2060" },
                new[] { "throw_out", "Throw Out", "FF80FF" }, new[] { "laser", "Laser", "FF0030" },
                new[] { "two_big_cutters", "Two Big Cutters", "8080FF" }, new[] { "jelly_hole", "Jelly Hole", "50E0A0" },
                new[] { "big_gun", "Big Gun", "707070" }, new[] { "big_grill", "Big Grill", "FF9040" },
                new[] { "big_knife_large", "Big Knife", "E0E0E0" }, new[] { "big_tree_cutter", "Big Tree Cutter", "60A030" }
            };

            for (int i = 0; i < rows.Length; i++)
            {
                table.AddRow(rows[i][0], rows[i][1], rows[i][2], "1");
            }

            return table;
        }

        public static CsvTable Levels()
        {
            CsvTable table = new CsvTable("level", "enemies", "kills", "enemyHealth", "difficulty", "boss", "bossName", "enemiesFight", "hazards", "enemyWeapons");

            for (int block = 0; block < 6; block++)
            {
                AddBlock(table, block);
            }

            return table;
        }

        private static void AddBlock(CsvTable table, int block)
        {
            int first = block * 5 + 1;
            string hazards = string.Join("|", BlockHazards[block]);
            string fight = block < 5 ? "1" : "0";

            for (int i = 0; i < 4; i++)
            {
                table.AddRow(Text(first + i), Text(EnemyCounts[block][i]), Text(KillCounts[block][i]), Text(EnemyHealth[block]), Text(Difficulty[block]), "0", string.Empty, fight, BlockHazards[block][i], BlockWeapons[block]);
            }

            table.AddRow(Text(first + 4), "1", "1", Text(BossHealth[block]), Text(Difficulty[block]), "1", BlockBosses[block], fight, hazards, BossWeapons[block]);
        }

        private static string Text(float value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static string Text(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
