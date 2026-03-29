using DataEngineProject.Core;
using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


namespace DataEngineProject.Operations
{
    //פקודת הוספת שורה 
    class InsertRowAction : IDataOperation
    {
        private string _tableName;
        private Dictionary<string, object> _data;
        public InsertRowAction(string tableName, Dictionary<string, object> data)
        {
            _tableName = tableName;
            _data = data;


        }
        public bool Validate()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);
            if (table == null)
            {
                Console.WriteLine($"Table {_tableName} not found.");
                return false;
            }

            foreach (var item in _data)
            {
                var column = table.Schema.Columns.FirstOrDefault(c => c.Name == item.Key);
                if (column != null && !IsValidType(item.Value, column.DataType))
                {
                    Console.WriteLine($"Invalid data type for column {item.Key}. Expected {column.DataType}.");
                    return false;
                }
            }
            return true;
        }


        public List<Row> Execute()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);
            Row newRow = new Row();

            foreach (var item in _data)
            {
                newRow.KeyValues[item.Key] = item.Value;
            }

            table.Rows.Add(newRow);
            DatabaseManager.Instance.NotifyObservers("Insert", _tableName, 1);
            return new List<Row> { newRow };
        }

        //בדיקת סוג הנתון   
        private bool IsValidType(object value, string dataType)
        {
            switch (dataType.ToLower())
            {
                case "int":
                    return value is int;
                case "string":
                    return value is string;
                case "bool":
                    return value is bool;
                default:
                    return false;
            }
        }
    }
}
