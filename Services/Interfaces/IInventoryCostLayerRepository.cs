using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IInventoryCostLayerRepository
    {
        Task<IEnumerable<InventoryCostLayer>> GetInventoryCostLayersAsync(int inventoryId);
        Task AddInventoryCostLayerAsync(InventoryCostLayer inventoryCostLayer);
        Task UpdateInventoryCostLayerAsync(InventoryCostLayer inventoryCostLayer);
    }
}

