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
    public class InventoryTransactionRepository : IInventoryTransactionRepository
    {
        private readonly IMSContext context;

        public InventoryTransactionRepository(IMSContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<InventoryTransaction>> GetInventoryTransactionsAsync(string inventoryName, DateTime? dateFrom, DateTime? dateTo, InventoryTransactionType? transactionType)
        {
            var query = context.InventoryTransactions
                .Include(x => x.Inventory)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(inventoryName))
            {
                query = query.Where(x => x.Inventory.InventoryName.Contains(inventoryName));
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(x => x.TransactionDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(x => x.TransactionDate <= dateTo.Value);
            }

            if (transactionType.HasValue)
            {
                query = query.Where(x => x.ActivityType == transactionType.Value);
            }

            return await query.ToListAsync();
        }

        public async Task ProduceAsync(string productionNumber, Inventory inventory, int quantity, double unitPrice, string doneBy)
        {
            var inv = await context.Inventories.FindAsync(inventory.InventoryId);
            if (inv != null)
            {
                var quantityBefore = inv.Quantity;
                inv.Quantity -= quantity;
                var quantityAfter = inv.Quantity;

                context.InventoryTransactions.Add(new InventoryTransaction
                {
                    InventoryId = inventory.InventoryId,
                    QuantityBefore = quantityBefore,
                    ActivityType = InventoryTransactionType.ProduceProduct,
                    QuantityAfter = quantityAfter,
                    ProductionNumber = productionNumber,
                    UnitPrice = unitPrice,
                    TransactionDate = DateTime.UtcNow,
                    DoneBy = doneBy
                });

                await context.SaveChangesAsync();
            }
        }

        public async Task ConsumeAsync(string referenceNumber, Inventory inventory, int quantity, double unitPrice, string doneBy)
        {
            var inv = await context.Inventories.FindAsync(inventory.InventoryId);
            if (inv != null)
            {
                var quantityBefore = inv.Quantity;
                inv.Quantity -= quantity;
                var quantityAfter = inv.Quantity;

                context.InventoryTransactions.Add(new InventoryTransaction
                {
                    InventoryId = inventory.InventoryId,
                    QuantityBefore = quantityBefore,
                    ActivityType = InventoryTransactionType.ProduceProduct, // Vẫn dùng ProduceProduct vì đây là việc sử dụng vật liệu
                    QuantityAfter = quantityAfter,
                    ProductionNumber = referenceNumber,
                    UnitPrice = unitPrice,
                    TransactionDate = DateTime.UtcNow,
                    DoneBy = doneBy
                });

                // Cập nhật RemainingQuantity trong cost layers theo FIFO
                await UpdateCostLayersFIFO(inventory.InventoryId, quantity);
            }
        }

        private async Task UpdateCostLayersFIFO(int inventoryId, int quantityToConsume)
        {
            var costLayers = await context.InventoryCostLayers
                .Where(layer => layer.InventoryId == inventoryId && layer.RemainingQuantity > 0)
                .OrderBy(layer => layer.PurchaseDate)
                .ToListAsync();

            int remainingQuantity = quantityToConsume;

            foreach (var layer in costLayers)
            {
                if (remainingQuantity <= 0) break;

                int quantityToUse = Math.Min(remainingQuantity, layer.RemainingQuantity);
                layer.RemainingQuantity -= quantityToUse;
                remainingQuantity -= quantityToUse;
            }
        }

        public async Task PurchaseAsync(string poNumber, Inventory inventory, int quantity, double unitPrice, string doneBy)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var inv = await context.Inventories.FindAsync(inventory.InventoryId);
                if (inv != null)
                {
                    var quantityBefore = inv.Quantity;
                    inv.Quantity += quantity;
                    var quantityAfter = inv.Quantity;

                    context.InventoryTransactions.Add(new InventoryTransaction
                    {
                        InventoryId = inventory.InventoryId,
                        QuantityBefore = quantityBefore,
                        ActivityType = InventoryTransactionType.PurchaseInventory,
                        QuantityAfter = quantityAfter,
                        PONumber = poNumber,
                        UnitPrice = unitPrice,
                        TransactionDate = DateTime.UtcNow,
                        DoneBy = doneBy
                    });

                    // Tạo cost layer mới
                    context.InventoryCostLayers.Add(new InventoryCostLayer
                    {
                        InventoryId = inventory.InventoryId,
                        UnitCost = unitPrice,
                        Quantity = quantity,
                        RemainingQuantity = quantity,
                        PurchaseDate = DateTime.UtcNow,
                        PONumber = poNumber
                    });

                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
