using Northwind.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class ProcessPurchaseReturnRequest
    {
        public int purchaseId { get; set; }
        public List<PurchaseReturnLineItemDto> returnedItems { get; set; }
        public string reason { get; set; }
        public int processedBy { get; set; }
        public int accountId { get; set; }
        public bool issueRefund { get; set; } = true;
        public decimal tax { get; set; }
        public PaymentInfo? payment { get; set; }
    }

    public class PaymentInfo
    {
        public string paymentMethod { get; set; }
        public string paymentType { get; set; }

    }
}
