using WarehouseInventoryManagementSystem.Interfaces;
using WarehouseInventoryManagementSystem.Models;

namespace WarehouseInventoryManagementSystem
{
    internal class WarehouseManager
    {
        private InventoryRepository<ElectronicItem> _electronics = new InventoryRepository<ElectronicItem>();
        private InventoryRepository<GroceryItem> _groceries = new InventoryRepository<GroceryItem>();

        public void SeedData()
        {
            ElectronicItem e1 = new ElectronicItem(1, "Laptop", 10, "Dell", 24);
            ElectronicItem e2 = new ElectronicItem(200, "Smartphone", 20, "Samsung", 12);
            ElectronicItem e3 = new ElectronicItem(388, "Tablet", 15, "Apple", 12);

            _electronics.AddItem(e1);
            _electronics.AddItem(e2);
            _electronics.AddItem(e3);

            GroceryItem g1 = new GroceryItem(4, "Milk", 50, DateTime.Now.AddDays(7));
            GroceryItem g2 = new GroceryItem(5, "Gluten-free bread", 30, DateTime.Now.AddDays(3));
            GroceryItem g3 = new GroceryItem(6, "Apples", 100, DateTime.Now.AddDays(10));

            _groceries.AddItem(g1);
            _groceries.AddItem(g2);
            _groceries.AddItem(g3);
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}");
            }
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
                Console.WriteLine($"Increased stock for item ID {id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error increasing stock: {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Removed item ID {id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing item: {ex.Message}");
            }
        }

        public InventoryRepository<ElectronicItem> GetElectronicsRepo()
        {
            return _electronics;
        }

        public InventoryRepository<GroceryItem> GetGroceriesRepo()
        {
            return _groceries;
        }
    }
}
