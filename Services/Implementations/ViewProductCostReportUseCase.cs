using IMS.WebApp.Models;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Services.Implementations.Reports
{
    public class ViewProductCostReportUseCase : IViewProductCostReportUseCase
    {
        private readonly IProductCostCalculationRepository productCostCalculationRepository;

        public ViewProductCostReportUseCase(IProductCostCalculationRepository productCostCalculationRepository)
        {
            this.productCostCalculationRepository = productCostCalculationRepository;
        }

        public async Task<IEnumerable<ProductCostCalculation>> ExecuteAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await productCostCalculationRepository.GetProductCostCalculationsAsync(fromDate, toDate);
        }
    }
}

