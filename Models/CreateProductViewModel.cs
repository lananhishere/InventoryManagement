using IMS.WebApp.Models;
using System.ComponentModel.DataAnnotations;

namespace IMS.WebApp.Models
{
    public class CreateProductViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá")]
        public double Price { get; set; }

        [Display(Name = "Sản phẩm hoạt động")]
        public bool IsActive { get; set; } = true;

        // Danh sách các inventory có sẵn
        public List<Inventory> AvailableInventories { get; set; } = new List<Inventory>();

        // Danh sách các inventory được chọn cho sản phẩm
        public List<ProductInventoryItem> SelectedInventories { get; set; } = new List<ProductInventoryItem>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Kiểm tra nếu có chọn inventory
            var selectedInventories = SelectedInventories?.Where(x => x.IsSelected && x.RequiredQuantity > 0).ToList();
            
            if (selectedInventories != null && selectedInventories.Any())
            {
                // Tính tổng giá trị vật liệu
                double totalInventoryCost = selectedInventories.Sum(x => x.InventoryPrice * x.RequiredQuantity);
                
                // Kiểm tra giá sản phẩm phải cao hơn tổng giá vật liệu
                if (Price < totalInventoryCost)
                {
                    yield return new ValidationResult(
                        $"Giá sản phẩm ({Price:C}) phải cao hơn tổng giá trị vật liệu ({totalInventoryCost:C})",
                        new[] { nameof(Price) });
                }
            }
        }
    }

    public class ProductInventoryItem
    {
        public int InventoryId { get; set; }
        public string InventoryName { get; set; } = string.Empty;
        public double InventoryPrice { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int RequiredQuantity { get; set; } = 1;
        
        public bool IsSelected { get; set; }
    }
}
