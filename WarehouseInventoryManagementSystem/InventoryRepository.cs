
using WarehouseInventoryManagementSystem.Interfaces;

namespace WarehouseInventoryManagementSystem
{
    internal class InventoryRepository<T> where T : IInventoryItem
    {
        Dictionary<int, T> _items = new Dictionary<int, T> ();
        public void AddItem(T item)
        {
            try
            {
                if (_items.ContainsKey(item.Id))
                {
                    throw new DuplicateItemException($"Item with ID {item.Id} already exists");
                }
                _items[item.Id] = item;
            }
            catch (DuplicateItemException e)
            {
                Console.WriteLine($"Failed to add item: {e.Message}");
            }
        }
        public T GetItemById(int id)
        {
            if (!_items.ContainsKey(id))
            {
                throw new ItemNotFoundException($"Item with ID {id} not found");
            }
            return _items[id];
        }

        public void RemoveItem(int id) {
            if (!_items.ContainsKey(id))
            {
                throw new ItemNotFoundException($"Item with ID {id} not found");
            }
            _items.Remove(id);
        }
        public List<T> GetAllItems() {
            return _items.Values.ToList();
        }
        public void UpdateQuantity(int id, int newQuantity)
        {
            try
            {
                if (newQuantity < 0)
                {
                    throw new InvalidQuantityException("Quantity cannot be negative");
                }
                if (!_items.ContainsKey(id))
                {
                    throw new ItemNotFoundException($"Item with ID {id} not found");
                }
                _items[id].Quantity = newQuantity;
            }
            catch (InvalidQuantityException e)
            {
                Console.WriteLine($"Failed to update quantity: {e.Message}");
                throw;
            }
            catch (ItemNotFoundException e)
            {
                Console.WriteLine($"Failed to update quantity: {e.Message}");
                throw;
            }
        }
    }
}
