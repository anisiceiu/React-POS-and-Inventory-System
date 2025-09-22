using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class PurchaseReturnMaster
    {
        public int PurchaseReturnMasterID { get; set; }
        public int PurchaseID { get; set; }
        public DateTime ReturnDate { get; set; } = DateTime.Now;
        public string? Reason { get; set; }
        public int ProcessedBy { get; set; }
        public decimal TotalAmount { get; set; }

        // Navigation
        public Purchase Purchase { get; set; } = null!;
        public ICollection<PurchaseReturnDetail> PurchaseReturnDetails { get; set; } = new List<PurchaseReturnDetail>();
    }
}
