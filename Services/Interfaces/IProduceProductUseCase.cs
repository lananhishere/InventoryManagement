using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IProduceProductUseCase
    {
        Task<(bool success, double totalCost, string message)> ExecuteAsync(string productionNumber, Product product, int quantity, double unitPrice, string doneBy);
    }
}

