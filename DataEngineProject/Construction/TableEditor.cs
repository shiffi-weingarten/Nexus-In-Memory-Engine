using DataEngineProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Construction
{
    public class TableEditor
    {
        private Table _table;
        public TableEditor(string tabkeName)
        {
            _table = new Table(tabkeName);
        }  

        public TableEditor AddColumn(string columnName, string dataType)
        {
            _table.Schema.Columns.Add(new Column(columnName, dataType));
            return this;
        }
        public Table Build()
        {
            return _table;
        }
    }
}
