using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class StockAdjustmentRequest
    {
        public int ProductId { get; set; }
        public int AdjustmentQty { get; set; }  // +10 add, -5 reduce
        public string Reason { get; set; } = string.Empty;
    }
}
