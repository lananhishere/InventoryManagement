using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Models
{
    public class ProductCostDetail
    {
        public string InventoryName { get; set; } = string.Empty;
        public int RequiredQuantity { get; set; }
        public double UnitCost { get; set; }
        public double TotalCost { get; set; }
        public string CostSource { get; set; } = string.Empty; // "CostLayers" hoặc "Inventory"
    }
}
