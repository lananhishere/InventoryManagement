using IMS.WebApp.Models;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IMS.WebApp.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly IViewInventoriesByNameUseCase viewInventoriesByNameUseCase;
        private readonly IViewInventoryByIdUseCase viewInventoryByIdUseCase;
        private readonly IAddInventoryUseCase addInventoryUseCase;
        private readonly IEditInventoryUseCase editInventoryUseCase;

        public InventoryController(
            IViewInventoriesByNameUseCase viewInventoriesByNameUseCase,
            IViewInventoryByIdUseCase viewInventoryByIdUseCase,
            IAddInventoryUseCase addInventoryUseCase,
            IEditInventoryUseCase editInventoryUseCase)
        {
            this.viewInventoriesByNameUseCase = viewInventoriesByNameUseCase;
            this.viewInventoryByIdUseCase = viewInventoryByIdUseCase;
            this.addInventoryUseCase = addInventoryUseCase;
            this.editInventoryUseCase = editInventoryUseCase;
        }

        public async Task<IActionResult> Index(string name = "")
        {
            var inventories = await viewInventoriesByNameUseCase.ExecuteAsync(name);
            return View(inventories);
        }

        public async Task<IActionResult> Details(int id)
        {
            var inventory = await viewInventoryByIdUseCase.ExecuteAsync(id);
            if (inventory == null)
            {
                return NotFound();
            }
            return View(inventory);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                await addInventoryUseCase.ExecuteAsync(inventory);
                return RedirectToAction(nameof(Index));
            }
            return View(inventory);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var inventory = await viewInventoryByIdUseCase.ExecuteAsync(id);
            if (inventory == null)
            {
                return NotFound();
            }
            return View(inventory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Inventory inventory)
        {
            if (id != inventory.InventoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await editInventoryUseCase.ExecuteAsync(inventory);
                return RedirectToAction(nameof(Index));
            }
            return View(inventory);
        }
    }
}
