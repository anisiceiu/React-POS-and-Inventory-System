using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public decimal Amount { get; set; }
        public int AccountId { get; set; }
        public string Description { get; set; }
        public bool Paid { get; set; }

        public Account Account { get; set; }
    }
}
