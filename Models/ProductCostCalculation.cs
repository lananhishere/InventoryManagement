using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Models
{
    public class ProductCostCalculation
    {
        public int ProductCostCalculationId { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        
        [Required]
        public CostCalculationMethod Method { get; set; }
        
        [Required]
        public DateTime CalculationDate { get; set; }
        
        [Required]
        public double UnitCost { get; set; }
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public double TotalCost { get; set; }
        
        public string? Notes { get; set; }
        
        [Required]
        public string CalculatedBy { get; set; } = string.Empty;
    }
}
