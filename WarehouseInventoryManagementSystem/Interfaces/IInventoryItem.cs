namespace WarehouseInventoryManagementSystem.Interfaces
{
    internal interface IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
    }
}
