using DataEngineProject.Conditions;
using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Operations
{
    // פקודת שאילתה גמישה
    public class QueryAction : IDataOperation
    {
        private string _tableName;
        private ICondition _condition;

        public QueryAction(string tableName, ICondition condition)
        {
            _tableName = tableName;
            _condition = condition;
        }

        public bool Validate()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);

            if (table == null)
            {
                Console.WriteLine($"[Validation] Table {_tableName} not found.");
                return false;
            }

            if (_condition == null)
            {
                Console.WriteLine("[Validation] Query condition is missing.");
                return false;
            }

            return true;
        }

        public List<Row> Execute()
        {
            var table = Core.DatabaseManager.Instance.GetTable(_tableName);

            var results = table.Rows.Where(row =>
                _condition.IsSatisfied(row)).ToList();

            Console.WriteLine($"\n--- Query Results from Table: {table.Name} ---");
            return results;
        }
    }
}
