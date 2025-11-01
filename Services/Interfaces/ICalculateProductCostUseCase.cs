using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface ICalculateProductCostUseCase
    {
        Task<double> ExecuteAsync(Product product, CostCalculationMethod method, string calculatedBy = "System");
        Task<(double totalCost, List<ProductCostDetail> details)> ExecuteWithDetailsAsync(Product product, CostCalculationMethod method, string calculatedBy = "System");
    }
}

