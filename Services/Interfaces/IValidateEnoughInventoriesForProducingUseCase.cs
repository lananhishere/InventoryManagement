using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IValidateEnoughInventoriesForProducingUseCase
    {
        Task<bool> ExecuteAsync(Product product, int quantity);
    }
}

