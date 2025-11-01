using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IViewProductByIdUseCase
    {
        Task<Product?> ExecuteAsync(int productId);
    }
}

