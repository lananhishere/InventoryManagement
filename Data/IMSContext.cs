using IMS.WebApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Data
{
    public class IMSContext : DbContext
    {
        public IMSContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductInventory> ProductInventories { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<ProductTransaction> ProductTransactions { get; set; }
        public DbSet<ProductCostCalculation> ProductCostCalculations { get; set; }
        public DbSet<InventoryCostLayer> InventoryCostLayers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //build relationships
            modelBuilder.Entity<ProductInventory>()
                .HasKey(pi => new { pi.ProductId, pi.InventoryId });

            modelBuilder.Entity<ProductInventory>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductInventories)
                .HasForeignKey(pi => pi.ProductId);

            modelBuilder.Entity<ProductInventory>()
                .HasOne(pi => pi.Inventory)
                .WithMany(i => i.ProductInventories)
                .HasForeignKey(pi => pi.InventoryId);

            // Configure ProductCostCalculation
            modelBuilder.Entity<ProductCostCalculation>()
                .HasOne(pcc => pcc.Product)
                .WithMany()
                .HasForeignKey(pcc => pcc.ProductId);

            // Configure InventoryCostLayer
            modelBuilder.Entity<InventoryCostLayer>()
                .HasOne(icl => icl.Inventory)
                .WithMany()
                .HasForeignKey(icl => icl.InventoryId);

            //seeding data
            modelBuilder.Entity<Inventory>().HasData(
                new Inventory { InventoryId = 1, InventoryName = "Gas Engine", Price = 1000, Quantity = 1 },
                new Inventory { InventoryId = 2, InventoryName = "Body", Price = 400, Quantity = 1},
                new Inventory { InventoryId = 3, InventoryName = "Wheel", Quantity = 4, Price = 100 },
                new Inventory { InventoryId = 4, InventoryName = "Seat", Price = 50, Quantity = 5 },
                new Inventory { InventoryId = 5, InventoryName = "Electric Engine", Price = 8000, Quantity = 2 },
                new Inventory { InventoryId = 6, InventoryName = "Battery", Price = 400, Quantity = 5 }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Gas Car", Price = 20000, Quantity = 1 },
                new Product { ProductId = 2, ProductName = "Electric Car", Price = 15000, Quantity = 1 }
            );

            modelBuilder.Entity<ProductInventory>().HasData(
                new ProductInventory { ProductId = 1, InventoryId = 1, InventoryQuantity = 1}, // engine
                new ProductInventory { ProductId = 1, InventoryId = 2, InventoryQuantity = 1 }, // body
                new ProductInventory { ProductId = 1, InventoryId = 3, InventoryQuantity = 4 }, //4 wheels
                new ProductInventory { ProductId = 1, InventoryId = 4, InventoryQuantity = 5 } //5 seats
            );

            modelBuilder.Entity<ProductInventory>().HasData(
                new ProductInventory { ProductId = 2, InventoryId = 5, InventoryQuantity = 1 }, // engine
                new ProductInventory { ProductId = 2, InventoryId = 2, InventoryQuantity = 1 }, // body
                new ProductInventory { ProductId = 2, InventoryId = 3, InventoryQuantity = 4 }, //4 wheels
                new ProductInventory { ProductId = 2, InventoryId = 4, InventoryQuantity = 5 }, //5 seats
                new ProductInventory { ProductId = 2, InventoryId = 6, InventoryQuantity = 1 } // battery
            );

            // Seed data for InventoryCostLayers
            modelBuilder.Entity<InventoryCostLayer>().HasData(
                new InventoryCostLayer { InventoryCostLayerId = 1, InventoryId = 1, UnitCost = 1000, Quantity = 10, PurchaseDate = DateTime.Now.AddDays(-30), PONumber = "PO001", RemainingQuantity = 10 },
                new InventoryCostLayer { InventoryCostLayerId = 2, InventoryId = 2, UnitCost = 400, Quantity = 5, PurchaseDate = DateTime.Now.AddDays(-25), PONumber = "PO002", RemainingQuantity = 5 },
                new InventoryCostLayer { InventoryCostLayerId = 3, InventoryId = 3, UnitCost = 100, Quantity = 20, PurchaseDate = DateTime.Now.AddDays(-20), PONumber = "PO003", RemainingQuantity = 20 },
                new InventoryCostLayer { InventoryCostLayerId = 4, InventoryId = 4, UnitCost = 50, Quantity = 25, PurchaseDate = DateTime.Now.AddDays(-15), PONumber = "PO004", RemainingQuantity = 25 },
                new InventoryCostLayer { InventoryCostLayerId = 5, InventoryId = 5, UnitCost = 8000, Quantity = 3, PurchaseDate = DateTime.Now.AddDays(-10), PONumber = "PO005", RemainingQuantity = 3 },
                new InventoryCostLayer { InventoryCostLayerId = 6, InventoryId = 6, UnitCost = 400, Quantity = 8, PurchaseDate = DateTime.Now.AddDays(-5), PONumber = "PO006", RemainingQuantity = 8 }
            );
        }
    }
}
