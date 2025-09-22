using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class PurchaseInvoiceCounter
    {
        [Key]
        public int Id { get; set; }
        public int LastNumber { get; set; }
    }
}
