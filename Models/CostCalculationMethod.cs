using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.WebApp.Models
{
    public enum CostCalculationMethod
    {
        FIFO = 1,           // First In, First Out
        WeightedAverage = 2 // Bình quân gia quyền
    }
}
