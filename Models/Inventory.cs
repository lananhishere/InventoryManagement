using System.ComponentModel.DataAnnotations;

namespace IMS.WebApp.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        
        [Required]
        public string? InventoryName { get; set; } 

        [Range(0, int.MaxValue, ErrorMessage ="Số lượng phải lớn hơn hoặc bằng {0}")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng {0}")]
        public double Price { get; set; }

        public List<ProductInventory>? ProductInventories { get; set; }
    }
}
