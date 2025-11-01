using IMS.WebApp.Models;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IMS.WebApp.Controllers
{
    [Authorize]
    public class CostCalculationController : Controller
    {
        private readonly IManageInventoryCostLayersUseCase manageInventoryCostLayersUseCase;
        private readonly ICalculateProductCostUseCase calculateProductCostUseCase;
        private readonly IViewProductCostReportUseCase viewProductCostReportUseCase;
        private readonly IViewInventoriesByNameUseCase viewInventoriesByNameUseCase;
        private readonly IViewProductsByNameUseCase viewProductsByNameUseCase;

        public CostCalculationController(
            IManageInventoryCostLayersUseCase manageInventoryCostLayersUseCase,
            ICalculateProductCostUseCase calculateProductCostUseCase,
            IViewProductCostReportUseCase viewProductCostReportUseCase,
            IViewInventoriesByNameUseCase viewInventoriesByNameUseCase,
            IViewProductsByNameUseCase viewProductsByNameUseCase)
        {
            this.manageInventoryCostLayersUseCase = manageInventoryCostLayersUseCase;
            this.calculateProductCostUseCase = calculateProductCostUseCase;
            this.viewProductCostReportUseCase = viewProductCostReportUseCase;
            this.viewInventoriesByNameUseCase = viewInventoriesByNameUseCase;
            this.viewProductsByNameUseCase = viewProductsByNameUseCase;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> InventoryCostLayers(int inventoryId)
        {
            var costLayers = await manageInventoryCostLayersUseCase.ExecuteAsync(inventoryId);
            var inventories = await viewInventoriesByNameUseCase.ExecuteAsync();
            var inventory = inventories.FirstOrDefault(i => i.InventoryId == inventoryId);
            
            ViewBag.Inventory = inventory;
            ViewBag.Inventories = inventories;
            return View(costLayers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCostLayer(InventoryCostLayer costLayer)
        {
            if (ModelState.IsValid)
            {
                await manageInventoryCostLayersUseCase.ExecuteAsync(costLayer);
                TempData["SuccessMessage"] = "Thêm lớp giá vốn thành công!";
            }
            return RedirectToAction(nameof(InventoryCostLayers), new { inventoryId = costLayer.InventoryId });
        }

        public async Task<IActionResult> CalculateProductCost()
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync();
            ViewBag.Products = products;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CalculateProductCost(int productId, CostCalculationMethod method)
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync();
            var product = products.FirstOrDefault(p => p.ProductId == productId);
            
            if (product != null)
            {
                var (cost, details) = await calculateProductCostUseCase.ExecuteWithDetailsAsync(product, method, User.Identity?.Name ?? "System");
                ViewBag.CalculatedCost = cost;
                ViewBag.CostDetails = details;
                ViewBag.SelectedProduct = product;
                ViewBag.SelectedMethod = method;
            }

            ViewBag.Products = products;
            return View();
        }

        public async Task<IActionResult> ProductCostReport(DateTime? fromDate, DateTime? toDate)
        {
            var reports = await viewProductCostReportUseCase.ExecuteAsync(fromDate, toDate);
            return View(reports);
        }
    }
}
