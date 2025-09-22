using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class MonthlyRevenueDto
    {
        public string MonthName { get; set; }
        public int MonthNumber { get; set; }
        public decimal Revenue { get; set; }
    }
}
