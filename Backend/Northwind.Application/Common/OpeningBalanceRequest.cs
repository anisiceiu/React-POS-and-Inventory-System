using Northwind.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class OpeningBalanceRequest
    {

        // Optional amounts
        public decimal? CashAmount { get; set; }
        public decimal? BankAmount { get; set; }

        // Stock opening balances
        public List<StockOpeningBalanceDto> StockItems { get; set; } = new();
    }
}
