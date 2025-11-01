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
    public class ProductRepository : IProductRepository
    {
        private readonly IMSContext context;

        public ProductRepository(IMSContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
        {
            return await context.Products
                .Where(x => x.ProductName.Contains(name))
                .Include(x => x.ProductInventories)
                .ThenInclude(x => x.Inventory)
                .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await context.Products
                .Include(x => x.ProductInventories)
                .ThenInclude(x => x.Inventory)
                .FirstOrDefaultAsync(x => x.ProductId == productId);
        }

        public async Task AddProductAsync(Product product)
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            var prod = await context.Products
                .Include(x => x.ProductInventories)
                .FirstOrDefaultAsync(x => x.ProductId == product.ProductId);
                
            if (prod != null)
            {
                prod.ProductName = product.ProductName;
                prod.Quantity = product.Quantity;
                prod.Price = product.Price;
                prod.IsActive = product.IsActive;
                
                // Cập nhật ProductInventories
                if (product.ProductInventories != null)
                {
                    // Xóa các ProductInventory cũ nếu có
                    if (prod.ProductInventories != null && prod.ProductInventories.Any())
                    {
                        context.ProductInventories.RemoveRange(prod.ProductInventories);
                    }
                    
                    // Thêm các ProductInventory mới
                    foreach (var pi in product.ProductInventories)
                    {
                        context.ProductInventories.Add(new ProductInventory
                        {
                            ProductId = prod.ProductId,
                            InventoryId = pi.InventoryId,
                            InventoryQuantity = pi.InventoryQuantity
                        });
                    }
                }
                else
                {
                    // Nếu không có ProductInventories mới, xóa tất cả cũ
                    if (prod.ProductInventories != null && prod.ProductInventories.Any())
                    {
                        context.ProductInventories.RemoveRange(prod.ProductInventories);
                    }
                }
                
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteProductAsync(int productId)
        {
            var product = await context.Products.FindAsync(productId);
            if (product != null)
            {
                context.Products.Remove(product);
                await context.SaveChangesAsync();
            }
        }
    }
}
