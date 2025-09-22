using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class AccountBalance
    {
        [Key]
        public int AccountBalanceId { get; set; }
        public int AccountId { get; set; }
        public int FiscalYearId { get; set; }
        public DateTime BalanceDate { get; set; }
        public decimal DebitTotal { get; set; }
        public decimal CreditTotal { get; set; }
        public decimal ClosingBalance { get; set; }

        public Account Account { get; set; }
        public FiscalYear FiscalYear { get; set; }
    }

}
