using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Models
{
    /// <summary>
    /// Lớp đại diện cho từng lớp giá vốn của nguyên vật liệu
    /// Sử dụng cho phương pháp FIFO và LIFO
    /// </summary>
    public class InventoryCostLayer
    {
        public int InventoryCostLayerId { get; set; }
        
        [Required]
        public int InventoryId { get; set; }
        public Inventory? Inventory { get; set; }
        
        [Required]
        public double UnitCost { get; set; }
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public DateTime PurchaseDate { get; set; }
        
        public string? PONumber { get; set; }
        
        [Required]
        public int RemainingQuantity { get; set; }
        
        public bool IsFullyConsumed => RemainingQuantity <= 0;
    }
}
