using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IAddProductUseCase
    {
        Task ExecuteAsync(Product product);
    }
}

