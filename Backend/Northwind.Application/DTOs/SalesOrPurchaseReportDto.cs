using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class SalesOrPurchaseReportDto
    {
        public string ReportType { get; set; }    // ByDate, ByProduct, ByCategory
        public string Label { get; set; }         // Date, ProductName, or CategoryName
        public int TotalQuantity { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalInvoices { get; set; }
    }

}
