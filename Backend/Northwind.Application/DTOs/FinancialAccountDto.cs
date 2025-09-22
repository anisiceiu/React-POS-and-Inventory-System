using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class FinancialAccountDto
    {
        public int AccountId { get; set; }
        public string AccountName { get; set; } = null!;
        public string AccountType { get; set; } = null!;// Asset, Liability, Revenue, Expense, Contra
        public string AccountCode { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
