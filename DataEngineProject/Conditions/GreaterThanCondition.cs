using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEngineProject.Models;

namespace DataEngineProject.Conditions
{
    // תנאי בדיקת גדול-מ
    public class GreaterThanCondition : ICondition
    {
        private string _columnName;
        private double _value;

        public GreaterThanCondition(string columnName, double value)
        {
            _columnName = columnName;
            _value = value;
        }

        public bool IsSatisfied(Row row)
        {
            if (row.KeyValues.ContainsKey(_columnName))
            {
                var cellValue = row.KeyValues[_columnName];
                if (double.TryParse(cellValue.ToString(), out double numericValue))
                {
                    return numericValue > _value;
                }
            }
            return false;
        }
    }
}
