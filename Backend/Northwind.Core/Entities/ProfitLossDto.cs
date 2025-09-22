using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class ProfitLossDto
    {
        public string Category { get; set; } = "";  // Revenue / Expense
        public string AccountCode { get; set; } = "";
        public string AccountName { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class ProfitLossReport
    {
        public List<ProfitLossDto> Revenues { get; set; } = new();
        public List<ProfitLossDto> Expenses { get; set; } = new();
        public decimal NetProfit { get; set; }
    }
}
