using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class SearchPurchasesRequest
    {
        public string? supplierName { get; set; }
        public string? supplierPhone { get; set; }
        public string? invoiceNumber { get; set; }
    }
}
