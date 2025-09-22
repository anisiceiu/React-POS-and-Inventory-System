using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class SalesByCategoryDto
    {
        public string CategoryName { get; set; }
        public decimal TotalSales { get; set; }
    }
}
