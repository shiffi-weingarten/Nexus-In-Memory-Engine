using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Conditions
{
    //תנאי בדיקת שוויון
    class EqualsCondition : ICondition
    {
        private string _columnName;
        private string _value;

        public EqualsCondition(string columnName, string value)
        {
            _columnName = columnName;
            _value = value;
        }

        public bool IsSatisfied(Models.Row row)
        {
            if (row.KeyValues.ContainsKey(_columnName))
            {
                return row.KeyValues[_columnName].ToString() == _value;
            }
            return false;
        }

    }

}
