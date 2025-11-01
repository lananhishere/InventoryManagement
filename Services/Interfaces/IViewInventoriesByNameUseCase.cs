using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IViewInventoriesByNameUseCase
    {
        Task<IEnumerable<Inventory>> ExecuteAsync(string name = "");
    }
}

