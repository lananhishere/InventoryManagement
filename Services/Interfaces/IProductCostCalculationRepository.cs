using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IProductCostCalculationRepository
    {
        Task<IEnumerable<ProductCostCalculation>> GetProductCostCalculationsAsync(DateTime? fromDate, DateTime? toDate);
        Task AddProductCostCalculationAsync(ProductCostCalculation productCostCalculation);
    }
}

