using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class ReturnDetail
    {
        public int ReturnDetailID { get; set; }
        public int ReturnMasterID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Amount => Quantity * UnitPrice;

        // Navigation
        public ReturnMaster ReturnMaster { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
