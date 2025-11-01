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

namespace IMS.WebApp.Services.Implementations.Validations
{
    public class ValidateEnoughInventoriesForProducingUseCase : IValidateEnoughInventoriesForProducingUseCase
    {
        private readonly IInventoryRepository inventoryRepository;

        public ValidateEnoughInventoriesForProducingUseCase(IInventoryRepository inventoryRepository)
        {
            this.inventoryRepository = inventoryRepository;
        }

        public async Task<bool> ExecuteAsync(Product product, int quantity)
        {
            if (product.ProductInventories == null || product.ProductInventories.Count <= 0)
                return false;

            foreach (var productInventory in product.ProductInventories)
            {
                var inventory = await inventoryRepository.GetInventoryByIdAsync(productInventory.InventoryId);
                if (inventory == null)
                    return false;

                if (inventory.Quantity < productInventory.InventoryQuantity * quantity)
                    return false;
            }

            return true;
        }
    }
}

