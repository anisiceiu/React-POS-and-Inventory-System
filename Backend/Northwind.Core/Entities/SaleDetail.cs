using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

public partial class SaleDetail
{
    [Key]
    [Column("SaleDetailID")]
    public int SaleDetailId { get; set; }

    [Column("SaleID")]
    public int? SaleId { get; set; }

    [Column("ProductID")]
    public int? ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Discount { get; set; }

    [Column(TypeName = "decimal(30, 2)")]
    public decimal? TotalPrice { get; set; }

    [ForeignKey(nameof(ProductId))]
    [InverseProperty(nameof(Product.SaleDetails))]
    public Product Product { get; set; }

    [ForeignKey("SaleId")]
    [InverseProperty("SaleDetails")]
    public virtual Sale? Sale { get; set; }
    public decimal TaxRate { get; set; }     // e.g., 0.15 for 15%
    public decimal TaxAmount { get; set; }   // Quantity * UnitPrice * TaxRate
}
