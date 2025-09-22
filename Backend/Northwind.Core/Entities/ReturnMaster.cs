using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class ReturnMaster
    {
        public int ReturnMasterID { get; set; }
        public int SaleID { get; set; }
        public DateTime ReturnDate { get; set; } = DateTime.Now;
        public string? Reason { get; set; }
        public int ProcessedBy { get; set; }
        public decimal TotalAmount { get; set; }

        // Navigation
        public Sale Sale { get; set; } = null!;
        public ICollection<ReturnDetail> ReturnDetails { get; set; } = new List<ReturnDetail>();
    }
}
