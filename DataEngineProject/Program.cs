using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEngineProject.Operations;
using DataEngineProject.Models;
using DataEngineProject.Core;
using DataEngineProject.Observers;
using DataEngineProject.Conditions;

namespace DataEngineProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Database Engine Test Start ===\n");

            /*Observer*/

            // רישום צופה ליומן 
            var logger = new LoggerObserver();
            DatabaseManager.Instance.Subscribe(logger);

            //Builder

            // בניית מבנה הטבלה
            var editor = DatabaseManager.Instance.CreateTable("Students");
            var studentsTable = editor
                .AddColumn("ID", "int")
                .AddColumn("Name", "string")
                .AddColumn("Age", "int")
                .AddColumn("City", "string")
                .AddColumn("IsActive", "bool")
                .Build();

            
            // הוספת טבלה למערכת
            DatabaseManager.Instance.AddTableToDatabase(studentsTable);

            //Command
            // הוספת נתונים לטבלה
            var row1 = new Dictionary<string, object> { { "ID", 101 }, { "Name", "avi" }, { "Age", 22 }, { "City", "Tel Aviv" }, { "IsActive", true } };
            var row2 = new Dictionary<string, object> { { "ID", 102 }, { "Name", "david" }, { "Age", 17 }, { "City", "Haifa" }, { "IsActive", false } };
            var row3 = new Dictionary<string, object> { { "ID", 103 }, { "Name", "yosi" }, { "Age", 25 }, { "City", "Jerusalem" }, { "IsActive", true } };

            DatabaseManager.Instance.Insert("Students", row1);
            DatabaseManager.Instance.Insert("Students", row2);
            DatabaseManager.Instance.Insert("Students", row3);

            
            Console.WriteLine("\nTable after insertion:");
            new SelectRowsAction("Students").Execute();

           // Strategy & Composite
           // שאילתה פשוטה
            Console.WriteLine("\n--- Query: Age > 18 ---");
            var condition1 = new GreaterThanCondition("Age", 18);
            var results = DatabaseManager.Instance.Query("Students", condition1);
            foreach (var row in results)
            {
                Console.WriteLine($"ID: {row.KeyValues["ID"]}, Name: {row.KeyValues["Name"]}, Age: {row.KeyValues["Age"]}");
            }

            //Composite
            //שאילתה מורכבת
            Console.WriteLine("\n--- Query: City = 'Haifa' AND Age > 18 (using NOT) ---");
            var condition2 = new EqualsCondition("City", "Haifa");
            var condition3 = new NotCondition(new GreaterThanCondition("Age", 18));
            var andCondition = new AndCondition(condition2, condition3);
            var results2 = DatabaseManager.Instance.Query("Students", andCondition);
            foreach (var row in results2)
            {
                Console.WriteLine($"ID: {row.KeyValues["ID"]}, Name: {row.KeyValues["Name"]}, Age: {row.KeyValues["Age"]}, City: {row.KeyValues["City"]}");
            }

            // עדכון ערך בשורה
            Console.WriteLine("\n--- Updating Ido's city ---");
            DatabaseManager.Instance.Update("Students", "ID", 102, "City", "");

            //הדפסה אחרי העדכון
            new SelectRowsAction("Students").Execute();

            //Prototype
            //שכפול טבלה
            Console.WriteLine("\n--- Cloning Table ---");
            var clonedTable = studentsTable.Clone();
            clonedTable.Name = "Students_Backup";
            DatabaseManager.Instance.AddTableToDatabase(clonedTable);
            Console.WriteLine("Cloned table created: Students_Backup");

            // הוכחת ניתוק הגיבוי
            Console.WriteLine("\n--- Deleting student with ID 101 from original ---");
            DatabaseManager.Instance.Delete("Students", "ID", 101);

            //הצגת הטבלה הרגילה
            Console.WriteLine("\nOriginal Table:");
            new SelectRowsAction("Students").Execute();

            // הצגת הטבלה המשוכפלת
            Console.WriteLine("Cloned Table (unchanged):");
            new SelectRowsAction("Students_Backup").Execute();

            //מחיקת הטבלה של השכפול
            Console.WriteLine("\n--- Removing Backup Table ---");
            DatabaseManager.Instance.RemoveTable("Students_Backup");

            Console.WriteLine("\n=== Test Finished. Press any key to exit ===");
            Console.ReadKey();
        }
    }
}

