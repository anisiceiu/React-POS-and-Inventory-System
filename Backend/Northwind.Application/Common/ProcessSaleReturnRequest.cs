using Northwind.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class ProcessSaleReturnRequest
    {
        public int SaleId { get; set; }
        public List<ReturnLineItemDto> ReturnedItems { get; set; }
        public string Reason { get; set; }
        public int accountId { get; set; } = 1;
        public int ProcessedBy { get; set; }
        public bool IssueRefund { get; set; } = true;
        public decimal tax { get; set; }
    }
}
