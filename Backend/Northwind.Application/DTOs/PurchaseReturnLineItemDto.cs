using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class PurchaseReturnLineItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
