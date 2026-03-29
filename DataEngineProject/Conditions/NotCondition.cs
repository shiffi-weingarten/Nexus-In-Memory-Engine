using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Conditions
{
    // תנאי לוגי NOT
    class NotCondition : ICondition
    {
        private ICondition _condition;
        public NotCondition(ICondition condition)
        {
            _condition = condition;
        }
        public bool IsSatisfied(Row row)
        {
            return !_condition.IsSatisfied(row);
        }
    }
}
