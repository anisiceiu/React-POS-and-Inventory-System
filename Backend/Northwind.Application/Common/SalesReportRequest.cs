using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class SalesReportRequest
    {
        public DateTime? startDate { get; set; }
        public DateTime? endDate { get; set; }
        public int? productId { get; set; }
        public int? categoryId { get; set; }
    }

    public class  BalanaceSheetRequest
    {
         public DateTime asOfDate { get; set; } = DateTime.Now;
    }

    public class CashFlowRequest
    {
        public DateTime startDate { get; set; } = DateTime.Now.AddMonths(-1);
        public DateTime endDate { get; set; } = DateTime.Now;
    }
}
