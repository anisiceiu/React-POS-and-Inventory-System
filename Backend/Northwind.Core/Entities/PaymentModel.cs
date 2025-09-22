using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class PaymentModel
    {
        public int PaymentID { get; set; }
        public string? TransactionType { get; set; }
        public int? TransactionID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
        public int? AccountId { get; set; }
        public string? PaymentType { get; set; }
        public int? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
        public int? CustomerId { get; set; }
        public int? SupplierId { get; set; }
        public string? PartyName { get; set; }
    }

}
