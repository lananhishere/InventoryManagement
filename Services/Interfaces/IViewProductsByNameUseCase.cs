using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IViewProductsByNameUseCase
    {
        Task<IEnumerable<Product>> ExecuteAsync(string name = "");
    }
}

