using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEngineProject.Models;

namespace DataEngineProject.Operations
{
    // פקודת שליפת שורות
    class SelectRowsAction : IDataOperation
    {
        private string _tableName;
        public SelectRowsAction(string _tableName)
        {
            this._tableName = _tableName;
        }

        public bool Validate()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);
            if (table == null)
            {
                Console.WriteLine($"[Validation] Table {_tableName} not found.");
                return false;
            }
            return true;
        }

        public List<Models.Row> Execute()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);
            List<Models.Row> results = table.Rows;
            Console.WriteLine($"\n--- Table: {table.Name} ---");

            foreach (var row in table.Rows)
            {
                string rowOutput = "| ";
                foreach (var cell in row.KeyValues)
                {
                    rowOutput += $"{cell.Key}: {cell.Value} | ";
                }
                Console.WriteLine(rowOutput);
            }
            Console.WriteLine("---------------------------\n");
            return results;
        }

    }
}
