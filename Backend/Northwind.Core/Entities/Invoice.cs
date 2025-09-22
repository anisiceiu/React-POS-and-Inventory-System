using Northwind.Core.Entities;
using System;
using System.Collections.Generic;

namespace Northwind.Domain.Entities;

public partial class Invoice
{
    public int InvoiceID { get; set; }
    public string InvoiceNumber { get; set; }
    public int SaleID { get; set; }
    public int? CustomerID { get; set; }
    public int UserID { get; set; }
    public DateTime InvoiceDate { get; set; } = DateTime.Now;
    public string PaymentType { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Completed";
    public string Notes { get; set; }

    public Sale Sale { get; set; }
    public ICollection<InvoiceItem> InvoiceItems { get; set; }
}
