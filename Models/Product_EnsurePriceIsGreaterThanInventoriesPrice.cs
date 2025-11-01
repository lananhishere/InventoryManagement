using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMS.WebApp.Models;

namespace IMS.WebApp.Models.Validations
{
    internal class Product_EnsurePriceIsGreaterThanInventoriesPrice: ValidationAttribute
    {        
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {   
            var product = validationContext.ObjectInstance as Product;
            if (product != null)
            {
                if (!product.ValidatePricing())
                    return new ValidationResult($"Giá sản phẩm thấp hơn tổng giá trị vật liệu: {product.TotalInventoryCost()} !", 
                        new[] { validationContext.MemberName}); 
            }

            return ValidationResult.Success; 
        }
    }
}
