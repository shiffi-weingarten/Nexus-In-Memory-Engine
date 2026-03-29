using Microsoft.AspNetCore.Mvc;
using DataEngineProject.Core;
using System.Collections.Generic;
using System;
using System.Linq;

namespace DataEngine.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        [HttpGet("{tableName}")]
        public IActionResult Get(string tableName)
        {
            try
            {
                var table = DatabaseManager.Instance.GetTable(tableName);
                if (table == null) return NotFound($"Table '{tableName}' not found");

                var rows = table.Rows.Select(r => r.KeyValues).ToList();
                return Ok(rows);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("{tableName}/insert")]
        public IActionResult Post(string tableName, [FromBody] System.Text.Json.JsonElement data)
        {
            try
            {
                var dictionary = new Dictionary<string, object>();
                
                foreach (var property in data.EnumerateObject())
                {
                    var value = property.Value;
                    object convertedValue;

                    if (value.ValueKind == System.Text.Json.JsonValueKind.Number)
                    {
                        convertedValue = value.GetInt32();
                    }
                    else if (value.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        convertedValue = value.GetString();
                    }
                    else if (value.ValueKind == System.Text.Json.JsonValueKind.True || value.ValueKind == System.Text.Json.JsonValueKind.False)
                    {
                        convertedValue = value.GetBoolean();
                    }
                    else
                    {
                        convertedValue = value.ToString();
                    }

                    dictionary[property.Name] = convertedValue;
                }

                DatabaseManager.Instance.Insert(tableName, dictionary);

                return Ok(new { message = "Success" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{tableName}/delete/{id}")]
        public IActionResult Delete(string tableName, int id)
        {
            try
            {
                DatabaseManager.Instance.Delete(tableName, "ID", id);
                return Ok(new { message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{tableName}/clone")]
        public IActionResult CloneTable(string tableName, [FromBody] CloneRequest request)
        {
            try
            {
                var originalTable = DatabaseManager.Instance.GetTable(tableName);
                if (originalTable == null) return NotFound($"Table '{tableName}' not found");

                var clonedTable = originalTable.Clone();
                clonedTable.Name = request.NewTableName;
                DatabaseManager.Instance.AddTableToDatabase(clonedTable);

                return Ok(new { message = "Table cloned successfully", newTableName = request.NewTableName });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{tableName}/update/{id}")]
        public IActionResult Update(string tableName, int id, [FromBody] System.Text.Json.JsonElement data)
        {
            try
            {
                var dictionary = new Dictionary<string, object>();
                
                foreach (var property in data.EnumerateObject())
                {
                    var value = property.Value;
                    object convertedValue;

                    if (value.ValueKind == System.Text.Json.JsonValueKind.Number)
                    {
                        convertedValue = value.GetInt32();
                    }
                    else if (value.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        convertedValue = value.GetString();
                    }
                    else if (value.ValueKind == System.Text.Json.JsonValueKind.True || value.ValueKind == System.Text.Json.JsonValueKind.False)
                    {
                        convertedValue = value.GetBoolean();
                    }
                    else
                    {
                        convertedValue = value.ToString();
                    }

                    dictionary[property.Name] = convertedValue;
                }

                foreach (var kvp in dictionary)
                {
                    DatabaseManager.Instance.Update(tableName, "ID", id, kvp.Key, kvp.Value);
                }

                return Ok(new { message = "Updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("tables")]
        public IActionResult GetAllTables()
        {
            try
            {
                var db = DatabaseManager.Instance.GetDatabase();
                var tables = db.Tables.Keys.ToList();
                return Ok(tables);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class CloneRequest
    {
        public string NewTableName { get; set; }
    }
}
