using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private InventoryRepositoryService _inventoryRepository;

        public InventoryController()
        {
            _inventoryRepository = new InventoryRepositoryService();
        }

        [HttpGet]
        public IEnumerable<Inventory> GetInventories()
        {
            return _inventoryRepository.GetInventories();
        }
        [HttpPost]
        public IActionResult AddInventory(Inventory inventory)
        {
            _inventoryRepository.AddInventory(inventory);
            return Ok();
        }

    }
}
