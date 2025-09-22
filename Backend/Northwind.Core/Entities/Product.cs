using Northwind.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Northwind.Domain.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public int? SupplierId { get; set; }

    public int? CategoryId { get; set; }

    public string? QuantityPerUnit { get; set; }

    public decimal? UnitPrice { get; set; }// Selling price
    public decimal? CostPrice { get; set; } // New column: Cost of the product
    public int UnitsInStock { get; set; }

    public int? UnitsOnOrder { get; set; }

    public int ReorderLevel { get; set; }

    public bool Discontinued { get; set; }

    public virtual Category? Category { get; set; }

    //public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Supplier? Supplier { get; set; }

    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
    public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
    public ICollection<SaleDetail> SaleDetails { get; set; }
    public ICollection<StockAdjustment> StockAdjustments { get; set; }

    // ✅ Inventory Valuation(calculated field)
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalValue { get; set; }   // UnitsInStock * UnitPrice
    public string? Barcode { get; set; } // Add barcode field
    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxRate { get; set; }

}
