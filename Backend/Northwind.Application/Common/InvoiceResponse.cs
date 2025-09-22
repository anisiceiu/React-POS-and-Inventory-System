using Northwind.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class InvoiceResponse
    {
        public SaleDto Sale { get; set; }
        public List<SaleDetailDto> SaleDetails { get; set; }
    }
}
