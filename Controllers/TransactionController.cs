using IMS.WebApp.Models;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IMS.WebApp.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly IPurchaseInventoryUseCase purchaseInventoryUseCase;
        private readonly IProduceProductUseCase produceProductUseCase;
        private readonly ISellProductUseCase sellProductUseCase;
        private readonly ISearchInventoryTransactionsUseCase searchInventoryTransactionsUseCase;
        private readonly ISearchProductTransactionsUseCase searchProductTransactionsUseCase;
        private readonly IViewInventoriesByNameUseCase viewInventoriesByNameUseCase;
        private readonly IViewProductsByNameUseCase viewProductsByNameUseCase;
        private readonly IValidateEnoughInventoriesForProducingUseCase validateEnoughInventoriesForProducingUseCase;

        public TransactionController(
            IPurchaseInventoryUseCase purchaseInventoryUseCase,
            IProduceProductUseCase produceProductUseCase,
            ISellProductUseCase sellProductUseCase,
            ISearchInventoryTransactionsUseCase searchInventoryTransactionsUseCase,
            ISearchProductTransactionsUseCase searchProductTransactionsUseCase,
            IViewInventoriesByNameUseCase viewInventoriesByNameUseCase,
            IViewProductsByNameUseCase viewProductsByNameUseCase,
            IValidateEnoughInventoriesForProducingUseCase validateEnoughInventoriesForProducingUseCase)
        {
            this.purchaseInventoryUseCase = purchaseInventoryUseCase;
            this.produceProductUseCase = produceProductUseCase;
            this.sellProductUseCase = sellProductUseCase;
            this.searchInventoryTransactionsUseCase = searchInventoryTransactionsUseCase;
            this.searchProductTransactionsUseCase = searchProductTransactionsUseCase;
            this.viewInventoriesByNameUseCase = viewInventoriesByNameUseCase;
            this.viewProductsByNameUseCase = viewProductsByNameUseCase;
            this.validateEnoughInventoriesForProducingUseCase = validateEnoughInventoriesForProducingUseCase;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> PurchaseInventory()
        {
            var inventories = await viewInventoriesByNameUseCase.ExecuteAsync();
            ViewBag.Inventories = inventories;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PurchaseInventory(string poNumber, int inventoryId, int quantity, double unitPrice)
        {
            var inventories = await viewInventoriesByNameUseCase.ExecuteAsync();
            var inventory = inventories.FirstOrDefault(i => i.InventoryId == inventoryId);
            
            if (inventory != null)
            {
                await purchaseInventoryUseCase.ExecuteAsync(poNumber, inventory, quantity, unitPrice, User.Identity?.Name ?? "System");
                TempData["SuccessMessage"] = "Mua hàng thành công!";
                return RedirectToAction(nameof(InventoryTransactions));
            }

            ViewBag.Inventories = inventories;
            ModelState.AddModelError("", "Không tìm thấy nguyên vật liệu!");
            return View();
        }

        public async Task<IActionResult> ProduceProduct()
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync();
            ViewBag.Products = products;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProduceProduct(string productionNumber, int productId, int quantity)
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync();
            var product = products.FirstOrDefault(p => p.ProductId == productId);
            
            if (product != null)
            {
                // Kiểm tra đủ vật liệu để sản xuất
                var hasEnoughInventories = await validateEnoughInventoriesForProducingUseCase.ExecuteAsync(product, quantity);
                if (!hasEnoughInventories)
                {
                    ViewBag.Products = products;
                    ModelState.AddModelError("", "Không đủ vật liệu trong kho để sản xuất!");
                    return View();
                }

                // Sản xuất với giá = 0 (không cần nhập giá)
                var (success, totalCost, message) = await produceProductUseCase.ExecuteAsync(productionNumber, product, quantity, 0, User.Identity?.Name ?? "System");
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Sản xuất thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = message;
                }
                
                return RedirectToAction(nameof(ProductTransactions));
            }

            ViewBag.Products = products;
            ModelState.AddModelError("", "Không tìm thấy sản phẩm!");
            return View();
        }

        public async Task<IActionResult> SellProduct()
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync();
            ViewBag.Products = products;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SellProduct(string salesOrderNumber, int productId, int quantity, double unitPrice)
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync();
            var product = products.FirstOrDefault(p => p.ProductId == productId);
            
            if (product != null)
            {
                // Kiểm tra đủ sản phẩm trong kho để bán
                if (product.Quantity < quantity)
                {
                    ViewBag.Products = products;
                    ModelState.AddModelError("", $"Không đủ sản phẩm trong kho! Hiện tại có {product.Quantity} sản phẩm, cần {quantity} sản phẩm.");
                    return View();
                }

                // Không cần kiểm tra vật liệu khi bán vì sản phẩm đã được sản xuất rồi

                await sellProductUseCase.ExecuteAsync(salesOrderNumber, product, quantity, unitPrice, User.Identity?.Name ?? "System");
                TempData["SuccessMessage"] = "Bán hàng thành công!";
                return RedirectToAction(nameof(ProductTransactions));
            }

            ViewBag.Products = products;
            ModelState.AddModelError("", "Không tìm thấy sản phẩm!");
            return View();
        }

        public async Task<IActionResult> InventoryTransactions(string inventoryName, DateTime? dateFrom, DateTime? dateTo, InventoryTransactionType? transactionType)
        {
            var transactions = await searchInventoryTransactionsUseCase.ExecuteAsync(inventoryName, dateFrom, dateTo, transactionType);
            return View(transactions);
        }

        public async Task<IActionResult> ProductTransactions(string productName, DateTime? dateFrom, DateTime? dateTo, ProductTransactionType? transactionType)
        {
            var transactions = await searchProductTransactionsUseCase.ExecuteAsync(productName, dateFrom, dateTo, transactionType);
            return View(transactions);
        }
    }
}
