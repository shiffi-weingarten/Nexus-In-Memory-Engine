using DataEngineProject.Core;
using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Operations
{
    // פקודת הסרת טבלה
    class RemoveTableAction : IDataOperation
    {
        private string _tableName;
        public RemoveTableAction(string tableName)
        {
            _tableName = tableName;
        }
        public bool Validate()
        {
            var db = DatabaseManager.Instance.GetDatabase();
            if (!db.Tables.ContainsKey(_tableName))
            {
                Console.WriteLine($"[Validation] Table '{_tableName}' not found. Cannot remove.");
                return false;
            }
            return true;
        }

        public List<Models.Row> Execute()
        {
            var db = DatabaseManager.Instance.GetDatabase();

            db.Tables.Remove(_tableName);
            DatabaseManager.Instance.NotifyObservers("RemoveTable", _tableName, 0);
            Console.WriteLine($"Table '{_tableName}' removed successfully.");
            return new List<Models.Row>();
        }
    }
}
