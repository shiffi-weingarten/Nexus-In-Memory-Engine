using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEngineProject.Models;
using DataEngineProject.Core;

namespace DataEngineProject.Operations
{
    //פקודת מחיקת שורה
    class DeleteRowAction : IDataOperation
    {
        private string _tableName;
        private string _columnName;
        private object _valueToDelete;

        public DeleteRowAction(string tableName, string columnName, object valueToDelete)
        {
            _tableName = tableName;
            _columnName = columnName;
            _valueToDelete = valueToDelete;
        }
        public bool Validate()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);

            if (table == null)
            {
                Console.WriteLine($"[Validation] Table {_tableName} not found.");
                return false;
            }

            bool columnExists = table.Schema.Columns.Any(c => c.Name == _columnName);
            if (!columnExists)
            {
                Console.WriteLine($"[Validation] Column {_columnName} not found in table {_tableName}.");
                return false;
            }

            return true;
        }

        public List<Row> Execute()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);

            var affectedRows = table.Rows.Where(row =>
                row.KeyValues.ContainsKey(_columnName) &&
                row.KeyValues[_columnName].Equals(_valueToDelete)
            ).ToList();

            //מחיקה בפועל
            foreach (var row in affectedRows)
            {
                table.Rows.Remove(row);
            }

            // עדכון היומן
            DatabaseManager.Instance.NotifyObservers("Delete", _tableName, affectedRows.Count);

            return affectedRows;

        }
    }
}