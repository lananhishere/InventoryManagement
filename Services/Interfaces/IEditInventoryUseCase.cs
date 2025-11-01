using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IEditInventoryUseCase
    {
        Task ExecuteAsync(Inventory inventory);
    }
}

