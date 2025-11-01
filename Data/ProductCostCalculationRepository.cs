using IMS.WebApp.Models;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Data
{
    public class ProductCostCalculationRepository : IProductCostCalculationRepository
    {
        private readonly IMSContext context;

        public ProductCostCalculationRepository(IMSContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<ProductCostCalculation>> GetProductCostCalculationsAsync(DateTime? fromDate, DateTime? toDate)
        {
            var query = context.ProductCostCalculations
                .Include(x => x.Product)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.CalculationDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.CalculationDate <= toDate.Value);
            }

            return await query.ToListAsync();
        }

        public async Task AddProductCostCalculationAsync(ProductCostCalculation productCostCalculation)
        {
            context.ProductCostCalculations.Add(productCostCalculation);
            await context.SaveChangesAsync();
        }
    }
}
