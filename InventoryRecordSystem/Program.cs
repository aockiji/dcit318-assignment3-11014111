namespace InventoryRecordSystem;

public class Program
{
    static void Main()
    {
        InventoryApp invApp = new InventoryApp("C:/Users/ADMIN/source/repos/dcit318-assignment3-11014111/InventoryRecordSystem/items.json");
        invApp.SeedSampleData();
        invApp.SaveData();
        invApp.ClearMemory();
        invApp.LoadData();
        invApp.PrintAllItems();
    }
}