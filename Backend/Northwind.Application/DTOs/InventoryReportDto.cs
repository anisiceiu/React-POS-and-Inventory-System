using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class InventoryReportDto
    {
        public string ReportType { get; set; }       // "StockOnHand", "Movement", "LowStock"
        public string Label { get; set; }            // ProductName

        // StockOnHand / LowStock
        public int? StockQty { get; set; }           // Current stock quantity
        public int? Threshold { get; set; }          // ReorderLevel

        // Movement
        public int? OpeningStock { get; set; }
        public int? PurchasedQty { get; set; }
        public int? SoldQty { get; set; }

        // Optional for future use
        public int? ClosingStock =>
            (OpeningStock ?? 0) + (PurchasedQty ?? 0) - (SoldQty ?? 0);
    }
}
