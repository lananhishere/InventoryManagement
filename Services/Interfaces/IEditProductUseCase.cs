using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IEditProductUseCase
    {
        Task ExecuteAsync(Product product);
    }
}

