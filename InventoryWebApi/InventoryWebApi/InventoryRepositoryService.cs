namespace InventoryWebApi
{
    public class InventoryRepositoryService
    {
        private InventoryDbContext _context=new InventoryDbContext();

        public IEnumerable<Inventory> GetInventories()
        {
            return _context.InventoryItems.ToList();
        }
        public void AddInventory(Inventory inventory)
        {
            _context.Add(inventory);
            _context.SaveChanges();
        }
    }
}
