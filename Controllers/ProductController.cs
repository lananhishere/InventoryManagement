using IMS.WebApp.Models;
using IMS.WebApp.Services.Interfaces;
using IMS.WebApp.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IMS.WebApp.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IViewProductsByNameUseCase viewProductsByNameUseCase;
        private readonly IViewProductByIdUseCase viewProductByIdUseCase;
        private readonly IAddProductUseCase addProductUseCase;
        private readonly IEditProductUseCase editProductUseCase;
        private readonly IDeleteProductUseCase deleteProductUseCase;
        private readonly IViewInventoriesByNameUseCase viewInventoriesByNameUseCase;
        private readonly IViewInventoryByIdUseCase viewInventoryByIdUseCase;

        public ProductController(
            IViewProductsByNameUseCase viewProductsByNameUseCase,
            IViewProductByIdUseCase viewProductByIdUseCase,
            IAddProductUseCase addProductUseCase,
            IEditProductUseCase editProductUseCase,
            IDeleteProductUseCase deleteProductUseCase,
            IViewInventoriesByNameUseCase viewInventoriesByNameUseCase,
            IViewInventoryByIdUseCase viewInventoryByIdUseCase)
        {
            this.viewProductsByNameUseCase = viewProductsByNameUseCase;
            this.viewProductByIdUseCase = viewProductByIdUseCase;
            this.addProductUseCase = addProductUseCase;
            this.editProductUseCase = editProductUseCase;
            this.deleteProductUseCase = deleteProductUseCase;
            this.viewInventoriesByNameUseCase = viewInventoriesByNameUseCase;
            this.viewInventoryByIdUseCase = viewInventoryByIdUseCase;
        }

        public async Task<IActionResult> Index(string name = "")
        {
            var products = await viewProductsByNameUseCase.ExecuteAsync(name);
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await viewProductByIdUseCase.ExecuteAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public async Task<IActionResult> Create()
        {
            var inventories = await viewInventoriesByNameUseCase.ExecuteAsync("");
            var model = new CreateProductViewModel
            {
                AvailableInventories = inventories.ToList(),
                SelectedInventories = inventories.Select(i => new ProductInventoryItem
                {
                    InventoryId = i.InventoryId,
                    InventoryName = i.InventoryName,
                    InventoryPrice = i.Price,
                    RequiredQuantity = 0,
                    IsSelected = false
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Lấy danh sách inventory đã chọn
                var selectedInventories = model.SelectedInventories
                    .Where(si => si.IsSelected && si.RequiredQuantity > 0)
                    .ToList();

                // Tạo ProductInventories với đầy đủ thông tin Inventory
                var productInventories = new List<ProductInventory>();
                foreach (var selected in selectedInventories)
                {
                    var inventory = await viewInventoryByIdUseCase.ExecuteAsync(selected.InventoryId);
                    if (inventory != null)
                    {
                        productInventories.Add(new ProductInventory
                        {
                            InventoryId = selected.InventoryId,
                            InventoryQuantity = selected.RequiredQuantity,
                            Inventory = inventory
                        });
                    }
                }

                var product = new Product
                {
                    ProductName = model.ProductName,
                    Quantity = model.Quantity,
                    Price = model.Price,
                    IsActive = model.IsActive,
                    ProductInventories = productInventories
                };

                await addProductUseCase.ExecuteAsync(product);
                return RedirectToAction(nameof(Index));
            }

            // Reload inventories if validation fails
            model.AvailableInventories = (await viewInventoriesByNameUseCase.ExecuteAsync("")).ToList();
            model.SelectedInventories = model.AvailableInventories.Select(i => new ProductInventoryItem
            {
                InventoryId = i.InventoryId,
                InventoryName = i.InventoryName,
                InventoryPrice = i.Price,
                RequiredQuantity = model.SelectedInventories?.FirstOrDefault(si => si.InventoryId == i.InventoryId)?.RequiredQuantity ?? 0,
                IsSelected = model.SelectedInventories?.FirstOrDefault(si => si.InventoryId == i.InventoryId)?.IsSelected ?? false
            }).ToList();
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await viewProductByIdUseCase.ExecuteAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var inventories = await viewInventoriesByNameUseCase.ExecuteAsync("");
            var model = new CreateProductViewModel
            {
                ProductName = product.ProductName,
                Quantity = product.Quantity,
                Price = product.Price,
                IsActive = product.IsActive,
                AvailableInventories = inventories.ToList(),
                SelectedInventories = inventories.Select(i => new ProductInventoryItem
                {
                    InventoryId = i.InventoryId,
                    InventoryName = i.InventoryName,
                    InventoryPrice = i.Price,
                    RequiredQuantity = product.ProductInventories?.FirstOrDefault(pi => pi.InventoryId == i.InventoryId)?.InventoryQuantity ?? 0,
                    IsSelected = product.ProductInventories?.Any(pi => pi.InventoryId == i.InventoryId) ?? false
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateProductViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Lấy danh sách inventory đã chọn
                    var selectedInventories = model.SelectedInventories
                        .Where(si => si.IsSelected && si.RequiredQuantity > 0)
                        .ToList();

                    // Tạo ProductInventories với đầy đủ thông tin Inventory
                    var productInventories = new List<ProductInventory>();
                    foreach (var selected in selectedInventories)
                    {
                        var inventory = await viewInventoryByIdUseCase.ExecuteAsync(selected.InventoryId);
                        if (inventory != null)
                        {
                            productInventories.Add(new ProductInventory
                            {
                                InventoryId = selected.InventoryId,
                                InventoryQuantity = selected.RequiredQuantity,
                                Inventory = inventory
                            });
                        }
                    }

                    var product = new Product
                    {
                        ProductId = id,
                        ProductName = model.ProductName,
                        Quantity = model.Quantity,
                        Price = model.Price,
                        IsActive = model.IsActive,
                        ProductInventories = productInventories
                    };

                    await editProductUseCase.ExecuteAsync(product);
                    TempData["SuccessMessage"] = "Sản phẩm đã được cập nhật thành công!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Log validation errors
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Edit: {ex.Message}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật sản phẩm: " + ex.Message;
            }

            // Reload inventories if validation fails
            model.AvailableInventories = (await viewInventoriesByNameUseCase.ExecuteAsync("")).ToList();
            model.SelectedInventories = model.AvailableInventories.Select(i => new ProductInventoryItem
            {
                InventoryId = i.InventoryId,
                InventoryName = i.InventoryName,
                InventoryPrice = i.Price,
                RequiredQuantity = model.SelectedInventories?.FirstOrDefault(si => si.InventoryId == i.InventoryId)?.RequiredQuantity ?? 0,
                IsSelected = model.SelectedInventories?.FirstOrDefault(si => si.InventoryId == i.InventoryId)?.IsSelected ?? false
            }).ToList();
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await viewProductByIdUseCase.ExecuteAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await deleteProductUseCase.ExecuteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
