using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IAddInventoryUseCase
    {
        Task ExecuteAsync(Inventory inventory);
    }
}

