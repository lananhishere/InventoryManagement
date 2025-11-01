using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IViewProductCostReportUseCase
    {
        Task<IEnumerable<ProductCostCalculation>> ExecuteAsync(DateTime? fromDate, DateTime? toDate);
    }
}

