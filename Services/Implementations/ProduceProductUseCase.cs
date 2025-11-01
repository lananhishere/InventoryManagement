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

namespace IMS.WebApp.Services.Implementations.Activities
{
    public class ProduceProductUseCase : IProduceProductUseCase
    {
        private readonly IProductTransactionRepository productTransactionRepository;
        private readonly IProductRepository productRepository;
        private readonly ICalculateProductCostUseCase calculateProductCostUseCase;

        public ProduceProductUseCase(
            IProductTransactionRepository productTransactionRepository,
            IProductRepository productRepository,
            ICalculateProductCostUseCase calculateProductCostUseCase)
        {
            this.productTransactionRepository = productTransactionRepository;
            this.productRepository = productRepository;
            this.calculateProductCostUseCase = calculateProductCostUseCase;
        }

        public async Task<(bool success, double totalCost, string message)> ExecuteAsync(string productionNumber, Product product, int quantity, double unitPrice, string doneBy)
        {
            try
            {
                // Tính giá thực tế trước khi sản xuất
                var (calculatedCost, _) = await calculateProductCostUseCase.ExecuteWithDetailsAsync(product, CostCalculationMethod.FIFO, doneBy);
                var totalCost = calculatedCost * quantity;
                
                // Thực hiện sản xuất với giá thực tế
                await productTransactionRepository.ProduceAsync(productionNumber, product, quantity, unitPrice, doneBy, calculatedCost);
                
                return (true, totalCost, $"Sản xuất thành công! Tổng chi phí: {totalCost:C0}");
            }
            catch (Exception ex)
            {
                return (false, 0, $"Lỗi sản xuất: {ex.Message}");
            }
        }
    }
}

