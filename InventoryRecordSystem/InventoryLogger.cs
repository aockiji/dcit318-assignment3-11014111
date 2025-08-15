using InventoryRecordSystem.Interfaces;
using System.Text.Json;

namespace InventoryRecordSystem
{
    internal class InventoryLogger<T> where T : IInventoryEntity
    {
        public List<T> _log = new List<T>();
        public string _filePath;
        public InventoryLogger(string filePath) 
        {
            _filePath = filePath;
        }

        public void Add(T item)
        {
            _log.Add(item);
        }
        public List<T> GetAll()
        {
            return _log;
        }
        public void SaveToFile()
        {
            try
            {
                var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
                using (var writer = new StreamWriter(_filePath))
                {
                    writer.Write(json);
                }
                Console.WriteLine($"Data saved to {_filePath}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error saving data: {e.Message}");
            }
        }
        public void LoadFromFile()
        {
            try
            {
                using (var reader = new StreamReader(_filePath))
                {
                    var json = reader.ReadToEnd();
                    _log = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                }
                Console.WriteLine($"Data loaded from {_filePath}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error loading data: {e.Message}");
            }
        }
    }
}
