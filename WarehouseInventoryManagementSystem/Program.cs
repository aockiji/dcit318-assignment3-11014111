namespace WarehouseInventoryManagementSystem;
using WarehouseInventoryManagementSystem.Models;

class Program
{
    static void Main()
    {
        WarehouseManager wm = new WarehouseManager();
        wm.SeedData();
        foreach(GroceryItem gItem in wm.GetGroceriesRepo().GetAllItems()){
            Console.WriteLine($"Grocery Item - ID: {gItem.Id}, Name: {gItem.Name}, Quantity: {gItem.Quantity}, Expiry Date: {gItem.ExpiryDate}");
        }
        foreach (ElectronicItem eItem in wm.GetElectronicsRepo().GetAllItems())
        {
            Console.WriteLine($"Electronic Item - ID: {eItem.Id}, Name: {eItem.Name}, Quantity: {eItem.Quantity}, Brand: {eItem.Brand}, Warranty: {eItem.WarrantyMonths}");
        }
        // an attempt to add an already existing item to the warehouse
        ElectronicItem myElectronic = new ElectronicItem(1, "Laptop", 10, "Dell", 24);
        wm.GetElectronicsRepo().AddItem(myElectronic);
        // an attempt to remove an item that isn't in the warehouse
        wm.RemoveItemById(wm.GetElectronicsRepo(), 77);
        // an atttempt to update the quantity of an item with an invalid quantity
        wm.IncreaseStock(wm.GetElectronicsRepo(), 1, -99);
    }
}