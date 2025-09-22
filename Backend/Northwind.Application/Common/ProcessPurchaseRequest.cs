using Northwind.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class ProcessPurchaseRequest
    {
        public PurchaseDto Purchase { get; set; }
        public List<PurchaseDetailDto> PurchaseDetails { get; set; }
        public PaymentDto Payment { get; set; }
    }
}
