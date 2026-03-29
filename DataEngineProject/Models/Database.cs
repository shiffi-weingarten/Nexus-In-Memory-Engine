using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEngineProject.Models
{
    public class Database
    {
        public string Name { get; set; }
        public Dictionary<string, Table> Tables { get; set; } = new Dictionary<string, Table>();
        public Database(string name)
        {
            Name = name;
        } 
    }
}
