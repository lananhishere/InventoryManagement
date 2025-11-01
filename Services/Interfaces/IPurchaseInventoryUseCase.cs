using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IPurchaseInventoryUseCase
    {
        Task ExecuteAsync(string poNumber, Inventory inventory, int quantity, double unitPrice, string doneBy);
    }
}

