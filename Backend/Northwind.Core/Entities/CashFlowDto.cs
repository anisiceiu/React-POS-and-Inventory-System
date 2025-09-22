using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class CashFlowDto
    {
        public string FlowType { get; set; } = "";  // Inflow / Outflow
        public string AccountCode { get; set; } = "";
        public string AccountName { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class CashFlowReport
    {
        public List<CashFlowDto> Inflows { get; set; } = new();
        public List<CashFlowDto> Outflows { get; set; } = new();
        public decimal NetCashFlow { get; set; }
    }
}
