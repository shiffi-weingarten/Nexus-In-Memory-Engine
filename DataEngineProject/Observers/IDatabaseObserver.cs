using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Observers
{
    //ממשק צופה נתונים
    public interface IDatabaseObserver
    {
        void OnDataChanged(string actionName, string tableName, int affectedRows);
    }
}
