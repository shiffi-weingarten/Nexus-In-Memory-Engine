using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Operations
{
    public interface IDataOperation
    {
        bool Validate();
        List<Row> Execute();
    }
}
       