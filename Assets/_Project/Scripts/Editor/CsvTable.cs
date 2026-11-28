using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MautKaKuva.EditorTools
{
    public sealed class CsvTable
    {
        private readonly List<string> headers = new List<string>();
        private readonly List<string[]> rows = new List<string[]>();

        public IReadOnlyList<string[]> Rows => rows;

        public CsvTable(params string[] columnNames)
        {
            headers.AddRange(columnNames);
        }

        public static CsvTable Load(string path)
        {
            string[] lines = File.ReadAllLines(path);
            CsvTable table = new CsvTable(lines[0].Split(','));

            for (int i = 1; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    table.rows.Add(lines[i].Split(','));
                }
            }

            return table;
        }

        public void AddRow(params string[] values)
        {
            rows.Add(values);
        }

        public string Get(string[] row, string column)
        {
            int index = headers.IndexOf(column);

            if (index < 0 || index >= row.Length)
            {
                return string.Empty;
            }

            return row[index].Trim();
        }

        public float GetFloat(string[] row, string column)
        {
            float.TryParse(Get(row, column), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value);
            return value;
        }

        public int GetInt(string[] row, string column)
        {
            int.TryParse(Get(row, column), out int value);
            return value;
        }

        public bool GetBool(string[] row, string column)
        {
            return Get(row, column) == "1";
        }

        public void Save(string path)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(string.Join(",", headers));

            for (int i = 0; i < rows.Count; i++)
            {
                builder.AppendLine(string.Join(",", rows[i]));
            }

            File.WriteAllText(path, builder.ToString());
        }
    }
}
