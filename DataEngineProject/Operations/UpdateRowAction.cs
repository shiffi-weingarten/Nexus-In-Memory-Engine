using DataEngineProject.Core;
using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Operations
{
    //פקודת עדכון נתונים
    class UpdateRowAction: IDataOperation
    {
        private string _tableName;
        private string _column;
        private object _value;
        private string _updateColumn;
        private object _newValue;

        public UpdateRowAction(string tableName, string column, object value, string updateColumn, object newValue)
        {
            _tableName = tableName;
            _column = column;
            _value = value;
            _updateColumn = updateColumn;
            _newValue = newValue;
        }

        public bool Validate()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);
            if (table == null)
            {
                Console.WriteLine($"[Validation] Table {_tableName} not found.");
                return false;
            }

            bool searchColExists = table.Schema.Columns.Any(c => c.Name == _column);
            bool updateColExists = table.Schema.Columns.Any(c => c.Name == _updateColumn);

            if (!searchColExists || !updateColExists)
            {
                Console.WriteLine($"[Validation] One or more columns not found in table {_tableName}.");
                return false;
            }

            return true;
        }

        public List<Row> Execute()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);

            var affectedRows = table.Rows.Where(row =>
                row.KeyValues.ContainsKey(_column) &&
                row.KeyValues[_column].Equals(_value)
            ).ToList();

            foreach (var row in affectedRows)
            {
                row.KeyValues[_updateColumn] = _newValue;
            }


            DatabaseManager.Instance.NotifyObservers("Update", _tableName, affectedRows.Count);

            return affectedRows;
        }

    }    
}
