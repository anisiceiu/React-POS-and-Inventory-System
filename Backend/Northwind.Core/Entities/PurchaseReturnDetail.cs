using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class PurchaseReturnDetail
    {
        public int PurchaseReturnDetailID { get; set; }
        public int PurchaseReturnMasterID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        // Optional: store Tax per line if needed
        public decimal TaxAmount { get; set; }

        // Total amount for this line including tax
        public decimal LineTotal => (Quantity * UnitPrice) + TaxAmount;

        // Optional: store COGS for reporting
        public decimal COGS { get; set; }
        // Navigation
        public PurchaseReturnMaster PurchaseReturnMaster { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
