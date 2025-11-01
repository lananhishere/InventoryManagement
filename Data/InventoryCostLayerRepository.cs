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
    public class InventoryCostLayerRepository : IInventoryCostLayerRepository
    {
        private readonly IMSContext context;

        public InventoryCostLayerRepository(IMSContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<InventoryCostLayer>> GetInventoryCostLayersAsync(int inventoryId)
        {
            return await context.InventoryCostLayers
                .Include(x => x.Inventory)
                .Where(x => x.InventoryId == inventoryId)
                .OrderBy(x => x.PurchaseDate)
                .ToListAsync();
        }

        public async Task AddInventoryCostLayerAsync(InventoryCostLayer inventoryCostLayer)
        {
            context.InventoryCostLayers.Add(inventoryCostLayer);
            await context.SaveChangesAsync();
        }

        public async Task UpdateInventoryCostLayerAsync(InventoryCostLayer inventoryCostLayer)
        {
            var layer = await context.InventoryCostLayers.FindAsync(inventoryCostLayer.InventoryCostLayerId);
            if (layer != null)
            {
                layer.UnitCost = inventoryCostLayer.UnitCost;
                layer.Quantity = inventoryCostLayer.Quantity;
                layer.RemainingQuantity = inventoryCostLayer.RemainingQuantity;
                layer.PurchaseDate = inventoryCostLayer.PurchaseDate;
                layer.PONumber = inventoryCostLayer.PONumber;
                await context.SaveChangesAsync();
            }
        }
    }
}
