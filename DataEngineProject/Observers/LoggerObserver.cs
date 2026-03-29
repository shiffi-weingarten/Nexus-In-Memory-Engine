using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Observers
{
    // מימוש יומן
    public class LoggerObserver : IDatabaseObserver 
    {
        public void OnDataChanged(string actionName, string tableName, int affectedRows)
        {
            Console.WriteLine($"[LOG] Action: {actionName}, Table: {tableName}, Affected Rows: {affectedRows}");
        }
    }
}
