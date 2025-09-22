using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class SearchSalesRequest
    {
        public string? customerName { get; set; }
        public string? customerPhone { get; set; }
        public string? invoiceNumber { get; set; }
    }
}
