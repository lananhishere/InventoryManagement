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
    public class InventoryRepository : IInventoryRepository
    {
        private readonly IMSContext context;

        public InventoryRepository(IMSContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name)
        {
            return await context.Inventories
                .Where(x => x.InventoryName.Contains(name))
                .ToListAsync();
        }

        public async Task<Inventory?> GetInventoryByIdAsync(int inventoryId)
        {
            return await context.Inventories
                .Include(x => x.ProductInventories)
                .FirstOrDefaultAsync(x => x.InventoryId == inventoryId);
        }

        public async Task AddInventoryAsync(Inventory inventory)
        {
            context.Inventories.Add(inventory);
            await context.SaveChangesAsync();
        }

        public async Task UpdateInventoryAsync(Inventory inventory)
        {
            var inv = await context.Inventories.FindAsync(inventory.InventoryId);
            if (inv != null)
            {
                inv.InventoryName = inventory.InventoryName;
                inv.Quantity = inventory.Quantity;
                inv.Price = inventory.Price;
                await context.SaveChangesAsync();
            }
        }
    }
}
