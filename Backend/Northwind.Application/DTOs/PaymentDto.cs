using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public string TransactionType { get; set; } = null!;// "Sale","Purchase","Manual","SaleReturn","PurchaseReturn"
        public int TransactionId { get; set; } // saleId / purchaseId when applicable
        public DateTime? PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; } // Cash/Bank/Card/Mobile
        public string? Notes { get; set; }
        public int? AccountId { get; set; }  // cash/bank account
        public int? CustomerId { get; set; }
        public int? SupplierId { get; set; }
        public int CreatedBy { get; set; }
        public int FiscalYearId { get; set; }
    }
}
