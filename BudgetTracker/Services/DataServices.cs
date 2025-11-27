using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BudgetTracker
{
    public class DataService
    {
        string path;

        public DataService(string p)
        {
            path = p;
        }

        public List<Transaction> Load()
        {
            if (!File.Exists(path)) return new List<Transaction>();
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Transaction>>(json);
        }

        public void Save(List<Transaction> list)
        {
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
