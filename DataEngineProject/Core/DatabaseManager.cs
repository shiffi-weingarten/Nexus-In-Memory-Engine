using DataEngineProject.Construction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEngineProject.Models;
using DataEngineProject.Observers;
using DataEngineProject.Operations;
using DataEngineProject.Conditions;

namespace DataEngineProject.Core
{
    //
    public class DatabaseManager
    {
        private static DatabaseManager _instance;
        private Database _database;

        private DatabaseManager()
        {
            _database = new Database("MyProjectDB");
        }
        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DatabaseManager();
                }
                return _instance;
            }
        }
        public TableEditor CreateTable(string tableName)
        {
            return new TableEditor(tableName);
        }
        public void AddTableToDatabase(Table table)
        {
            _database.Tables[table.Name] = table;
        }
        public Database GetDatabase()
        {
            return _database;
        }

        public Table GetTable(string tableName)
        {
            if (_database.Tables.ContainsKey(tableName))
                return _database.Tables[tableName];
            return null;
        }

        //פונקציות API

        public List<Row> Insert(string tableName, Dictionary<string, object> data)
        {

            var action = new InsertRowAction(tableName, data);
            if (action.Validate())
            {
                return action.Execute();
            }
            return new List<Row>();

        }

        public List<Row> Query(string tableName, ICondition condition)
        {
            var action = new QueryAction(tableName, condition);
            if (action.Validate())
            {
                return action.Execute();
            }
            return new List<Row>();
        }


        public List<Row> Update(string tableName, string column, object value, string updateColumn, object newValue)
        {
            var action = new UpdateRowAction(tableName, column, value, updateColumn, newValue);
            if (action.Validate())
            {
                return action.Execute();
            }
            return new List<Row>();
        }

        public List<Row> Delete(string tableName, string columnName, object valueToDelete)
        {
            var action = new DeleteRowAction(tableName, columnName, valueToDelete);
            if (action.Validate())
            {
                return action.Execute();
            }
            return new List<Row>();
        }

        public List<Row> RemoveTable(string tableName)
        {
            var action = new RemoveTableAction(tableName);
            if (action.Validate())
            {
                return action.Execute();
            }
            return new List<Row>();
        }

        //בשביל היומן
        private List<IDatabaseObserver> _observers = new List<IDatabaseObserver>();

        public void Subscribe(IDatabaseObserver observer)
        {
            _observers.Add(observer);
        } 
        
        public void NotifyObservers(string actionName, string tableName, int affectedRows)
        {
            foreach (var observer in _observers)
            {
                observer.OnDataChanged(actionName, tableName, affectedRows);
            }
        } 
        
    }
}
