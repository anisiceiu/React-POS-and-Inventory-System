using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class BalanceSheet
    {
        public string Category { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public decimal? Balance { get; set; }
    }

    public class BalanceSheetResult
    {
        public List<BalanceSheet> Assets { get; set; } = new List<BalanceSheet>();
        public List<BalanceSheet> Liabilities { get; set; } = new List<BalanceSheet>();
        public List<BalanceSheet> Equity { get; set; } = new List<BalanceSheet>();
    }
}
