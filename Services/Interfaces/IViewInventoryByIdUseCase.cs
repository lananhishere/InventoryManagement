using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IViewInventoryByIdUseCase
    {
        Task<Inventory?> ExecuteAsync(int inventoryId);
    }
}

