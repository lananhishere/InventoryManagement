using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IDeleteProductUseCase
    {
        Task ExecuteAsync(int productId);
    }
}

