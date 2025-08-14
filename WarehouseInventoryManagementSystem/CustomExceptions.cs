namespace WarehouseInventoryManagementSystem
{
    internal class DuplicateItemException : Exception
    {
        public DuplicateItemException(string message) : base(message) { }
    }
    internal class ItemNotFoundException : Exception
    {
        public ItemNotFoundException(string message) : base(message) { }
    }
    internal class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string message) : base(message) { }
    }
}
