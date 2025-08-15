using InventoryRecordSystem.Models;

namespace InventoryRecordSystem
{
    internal class InventoryApp
    {
        InventoryLogger<InventoryItem> _logger;
        string fP;
        public InventoryApp(string filePath) 
        {
            _logger = new InventoryLogger<InventoryItem>(filePath);
            fP = filePath;
        }
        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Laptop", 25, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Mouse", 100, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Book", 75, DateTime.Now));
            _logger.Add(new InventoryItem(4, "Monitor", 30, DateTime.Now));
            _logger.Add(new InventoryItem(5, "Headphones", 50, DateTime.Now));
        }
        public void SaveData()
        {
            _logger.SaveToFile();
        }
        public void LoadData()
        {
            _logger.LoadFromFile();
        }
        public void PrintAllItems()
        {
            foreach(InventoryItem iI in _logger.GetAll())
            {
                Console.WriteLine(iI);
            }
        }

        public void ClearMemory()
        {
            _logger = new InventoryLogger<InventoryItem>(fP);
        }
    }
}
