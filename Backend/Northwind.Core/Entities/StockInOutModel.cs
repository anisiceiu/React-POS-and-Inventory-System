using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class StockInOutModel
    {
        public int productId { get; set; }
        public string productName { get; set; } = string.Empty;
        public int stockIn { get; set; }
        public int stockOut { get; set; }
        public int currentStock { get; set; }
    }
}
