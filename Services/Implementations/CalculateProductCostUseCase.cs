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

namespace IMS.WebApp.Services.Implementations.CostCalculation
{
    public class CalculateProductCostUseCase : ICalculateProductCostUseCase
    {
        private readonly IInventoryCostLayerRepository inventoryCostLayerRepository;
        private readonly IProductCostCalculationRepository productCostCalculationRepository;

        public CalculateProductCostUseCase(
            IInventoryCostLayerRepository inventoryCostLayerRepository,
            IProductCostCalculationRepository productCostCalculationRepository)
        {
            this.inventoryCostLayerRepository = inventoryCostLayerRepository;
            this.productCostCalculationRepository = productCostCalculationRepository;
        }

        public async Task<(double totalCost, List<ProductCostDetail> details)> ExecuteWithDetailsAsync(Product product, CostCalculationMethod method, string calculatedBy = "System")
        {
            if (product.ProductInventories == null || product.ProductInventories.Count <= 0)
                return (0, new List<ProductCostDetail>());

            double totalCost = 0;
            var details = new List<ProductCostDetail>();

            foreach (var productInventory in product.ProductInventories)
            {
                var costLayers = await inventoryCostLayerRepository.GetInventoryCostLayersAsync(productInventory.InventoryId);
                var requiredQuantity = productInventory.InventoryQuantity;

                // Kiểm tra có đủ cost layers không
                var availableQuantity = costLayers.Where(layer => layer.RemainingQuantity > 0).Sum(layer => layer.RemainingQuantity);
                if (availableQuantity < requiredQuantity)
                {
                    // Không đủ vật liệu trong cost layers, sử dụng giá từ bảng Inventory
                    var inventory = productInventory.Inventory;
                    if (inventory != null)
                    {
                        var itemCost = requiredQuantity * inventory.Price;
                        totalCost += itemCost;
                        
                        details.Add(new ProductCostDetail
                        {
                            InventoryName = inventory.InventoryName ?? "N/A",
                            RequiredQuantity = requiredQuantity,
                            UnitCost = inventory.Price,
                            TotalCost = itemCost,
                            CostSource = "Inventory"
                        });
                    }
                    else
                    {
                        // Nếu không có thông tin inventory, báo lỗi
                        throw new InvalidOperationException($"Không tìm thấy thông tin vật liệu cho sản phẩm {product.ProductName}");
                    }
                }
                else
                {
                    // Có đủ cost layers, tính theo phương pháp đã chọn
                    double itemCost = 0;
                    if (method == CostCalculationMethod.FIFO)
                    {
                        itemCost = CalculateFIFOCost(costLayers, requiredQuantity);
                    }
                    else if (method == CostCalculationMethod.WeightedAverage)
                    {
                        itemCost = CalculateWeightedAverageCost(costLayers, requiredQuantity);
                    }
                    
                    totalCost += itemCost;
                    
                    // Tính giá đơn vị trung bình từ cost layers
                    var averageUnitCost = itemCost / requiredQuantity;
                    
                    details.Add(new ProductCostDetail
                    {
                        InventoryName = productInventory.Inventory?.InventoryName ?? "N/A",
                        RequiredQuantity = requiredQuantity,
                        UnitCost = averageUnitCost,
                        TotalCost = itemCost,
                        CostSource = "CostLayers"
                    });
                }
            }

            // Lưu kết quả tính toán vào database (chỉ lưu khi có kết quả > 0)
            if (totalCost > 0)
            {
                var productCostCalculation = new ProductCostCalculation
                {
                    ProductId = product.ProductId,
                    Method = method,
                    CalculationDate = DateTime.UtcNow,
                    UnitCost = totalCost,
                    Quantity = 1, // Tính cho 1 đơn vị sản phẩm
                    TotalCost = totalCost,
                    Notes = $"Tính giá theo phương pháp {method}",
                    CalculatedBy = calculatedBy
                };

                await productCostCalculationRepository.AddProductCostCalculationAsync(productCostCalculation);
            }

            return (totalCost, details);
        }

        public async Task<double> ExecuteAsync(Product product, CostCalculationMethod method, string calculatedBy = "System")
        {
            var (totalCost, _) = await ExecuteWithDetailsAsync(product, method, calculatedBy);
            return totalCost;
        }

        private double CalculateFIFOCost(IEnumerable<InventoryCostLayer> costLayers, int requiredQuantity)
        {
            var sortedLayers = costLayers
                .Where(layer => layer.RemainingQuantity > 0)
                .OrderBy(layer => layer.PurchaseDate)
                .ToList();

            double totalCost = 0;
            int remainingQuantity = requiredQuantity;

            foreach (var layer in sortedLayers)
            {
                if (remainingQuantity <= 0) break;

                int quantityToUse = Math.Min(remainingQuantity, layer.RemainingQuantity);
                totalCost += quantityToUse * layer.UnitCost;
                remainingQuantity -= quantityToUse;
            }

            return totalCost;
        }

        private double CalculateWeightedAverageCost(IEnumerable<InventoryCostLayer> costLayers, int requiredQuantity)
        {
            var activeLayers = costLayers.Where(layer => layer.RemainingQuantity > 0).ToList();
            
            if (!activeLayers.Any()) return 0;

            double totalValue = activeLayers.Sum(layer => layer.RemainingQuantity * layer.UnitCost);
            int totalQuantity = activeLayers.Sum(layer => layer.RemainingQuantity);

            if (totalQuantity == 0) return 0;

            double weightedAverageCost = totalValue / totalQuantity;
            return requiredQuantity * weightedAverageCost;
        }
    }
}

