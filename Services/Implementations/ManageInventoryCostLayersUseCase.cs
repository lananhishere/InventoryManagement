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
    public class ManageInventoryCostLayersUseCase : IManageInventoryCostLayersUseCase
    {
        private readonly IInventoryCostLayerRepository inventoryCostLayerRepository;
        private readonly IInventoryRepository inventoryRepository;

        public ManageInventoryCostLayersUseCase(
            IInventoryCostLayerRepository inventoryCostLayerRepository,
            IInventoryRepository inventoryRepository)
        {
            this.inventoryCostLayerRepository = inventoryCostLayerRepository;
            this.inventoryRepository = inventoryRepository;
        }

        public async Task<IEnumerable<InventoryCostLayer>> ExecuteAsync(int inventoryId)
        {
            return await inventoryCostLayerRepository.GetInventoryCostLayersAsync(inventoryId);
        }

        public async Task ExecuteAsync(InventoryCostLayer inventoryCostLayer)
        {
            // Thêm lớp giá vốn mới
            await inventoryCostLayerRepository.AddInventoryCostLayerAsync(inventoryCostLayer);
            
            // Cập nhật giá trung bình của vật liệu
            await UpdateInventoryAveragePrice(inventoryCostLayer.InventoryId);
        }

        private async Task UpdateInventoryAveragePrice(int inventoryId)
        {
            // Lấy tất cả lớp giá vốn của vật liệu
            var costLayers = await inventoryCostLayerRepository.GetInventoryCostLayersAsync(inventoryId);
            var activeLayers = costLayers.Where(layer => layer.RemainingQuantity > 0).ToList();
            
            if (activeLayers.Any())
            {
                // Tính giá trung bình gia quyền
                double totalValue = activeLayers.Sum(layer => layer.RemainingQuantity * layer.UnitCost);
                int totalQuantity = activeLayers.Sum(layer => layer.RemainingQuantity);
                
                if (totalQuantity > 0)
                {
                    double averagePrice = totalValue / totalQuantity;
                    
                    // Cập nhật giá trung bình trong bảng Inventory
                    var inventory = await inventoryRepository.GetInventoryByIdAsync(inventoryId);
                    if (inventory != null)
                    {
                        inventory.Price = averagePrice;
                        await inventoryRepository.UpdateInventoryAsync(inventory);
                    }
                }
            }
        }
    }
}

