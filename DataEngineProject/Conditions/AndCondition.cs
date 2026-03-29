using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Conditions
{
    // תנאי לוגי AND 
    class AndCondition : ICondition
    {
        private List<ICondition> _conditions = new List<ICondition>();
        public AndCondition(params ICondition[] conditions)
        {
           _conditions.AddRange(conditions);
        }

        public bool IsSatisfied(Models.Row row)
        {
            return _conditions.All(condition => condition.IsSatisfied(row));
        }
    }
}
