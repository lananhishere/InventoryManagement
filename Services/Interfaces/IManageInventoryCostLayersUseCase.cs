using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IManageInventoryCostLayersUseCase
    {
        Task<IEnumerable<InventoryCostLayer>> ExecuteAsync(int inventoryId);
        Task ExecuteAsync(InventoryCostLayer inventoryCostLayer);
    }
}

