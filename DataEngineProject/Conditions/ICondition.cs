using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Conditions
{
    // ממשק תנאי חיפוש
    public interface ICondition
    {
        bool IsSatisfied(Row row);
    }
}
