using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Models
{
    public class Table
    {
        public string Name { get; set; }
        public Schema Schema { get; set; }
        public List<Row> Rows { get; set; } = new List<Row>();
        public Table(string name)
        {
            Name = name;
            Schema = new Schema();
            Rows = new List<Row>();
        }

        public Table Clone()
        {
            //העתקה עמוקה
            Table newTable = new Table(this.Name);
            newTable.Schema = this.Schema;
            foreach (Row row in Rows)
            {
                Row newRow = new Row();
                foreach (var kvp in row.KeyValues)
                {
                    newRow.KeyValues[kvp.Key] = kvp.Value;
                }
                newTable.Rows.Add(newRow);
            }
            return newTable;

        }
    }
}
