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
    public class ProductTransactionRepository : IProductTransactionRepository
    {
        private readonly IMSContext context;
        private readonly IInventoryTransactionRepository inventoryTransactionRepository;

        public ProductTransactionRepository(IMSContext context, IInventoryTransactionRepository inventoryTransactionRepository)
        {
            this.context = context;
            this.inventoryTransactionRepository = inventoryTransactionRepository;
        }

        public async Task<IEnumerable<ProductTransaction>> GetProductTransactionsAsync(string productName, DateTime? dateFrom, DateTime? dateTo, ProductTransactionType? transactionType)
        {
            var query = context.ProductTransactions
                .Include(x => x.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(productName))
            {
                query = query.Where(x => x.Product.ProductName.Contains(productName));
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

        public async Task ProduceAsync(string productionNumber, Product product, int quantity, double unitPrice, string doneBy, double? actualUnitCost = null)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var prod = await context.Products
                    .Include(p => p.ProductInventories)
                    .ThenInclude(pi => pi.Inventory)
                    .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);
                    
                if (prod != null)
                {
                    // Tăng số lượng sản phẩm
                    var quantityBefore = prod.Quantity;
                    prod.Quantity += quantity;
                    var quantityAfter = prod.Quantity;

                // Tạo transaction cho sản phẩm
                context.ProductTransactions.Add(new ProductTransaction
                {
                    ProductId = product.ProductId,
                    QuantityBefore = quantityBefore,
                    ActivityType = ProductTransactionType.ProduceProduct,
                    QuantityAfter = quantityAfter,
                    ProductionNumber = productionNumber,
                    UnitPrice = actualUnitCost ?? unitPrice, // Sử dụng giá thực tế nếu có
                    TransactionDate = DateTime.UtcNow,
                    DoneBy = doneBy
                });

                    // Trừ đi số lượng vật liệu từ kho
                    if (prod.ProductInventories != null)
                    {
                        foreach (var productInventory in prod.ProductInventories)
                        {
                            var inventory = productInventory.Inventory;
                            if (inventory != null)
                            {
                                var inventoryQuantityToDeduct = productInventory.InventoryQuantity * quantity;
                                await inventoryTransactionRepository.ConsumeAsync(
                                    productionNumber, 
                                    inventory, 
                                    inventoryQuantityToDeduct, 
                                    0, // Không có giá cho vật liệu khi sản xuất
                                    doneBy
                                );
                            }
                        }
                    }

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

        public async Task SellAsync(string salesOrderNumber, Product product, int quantity, double unitPrice, string doneBy)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var prod = await context.Products
                    .Include(p => p.ProductInventories)
                    .ThenInclude(pi => pi.Inventory)
                    .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);
                    
                if (prod != null)
                {
                    // Giảm số lượng sản phẩm
                    var quantityBefore = prod.Quantity;
                    prod.Quantity -= quantity;
                    var quantityAfter = prod.Quantity;

                    // Tạo transaction cho sản phẩm
                    context.ProductTransactions.Add(new ProductTransaction
                    {
                        ProductId = product.ProductId,
                        QuantityBefore = quantityBefore,
                        ActivityType = ProductTransactionType.SellProduct,
                        QuantityAfter = quantityAfter,
                        SalesOrderNumber = salesOrderNumber,
                        UnitPrice = unitPrice,
                        TransactionDate = DateTime.UtcNow,
                        DoneBy = doneBy
                    });

                    // KHÔNG trừ vật liệu khi bán sản phẩm vì sản phẩm đã được sản xuất rồi
                    // Chỉ trừ số lượng sản phẩm trong kho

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
