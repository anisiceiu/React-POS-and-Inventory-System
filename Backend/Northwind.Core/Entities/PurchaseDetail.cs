using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

public partial class PurchaseDetail
{
    [Key]
    [Column("PurchaseDetailID")]
    public int PurchaseDetailId { get; set; }

    [Column("PurchaseID")]
    public int? PurchaseId { get; set; }

    [Column("ProductID")]
    public int? ProductId { get; set; }
    [StringLength(50)]
    public string? BatchNo { get; set; }
    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(29, 2)")]
    public decimal? TotalPrice { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("PurchaseDetails")]
    //[ForeignKey(nameof(ProductId))]
    //[InverseProperty(nameof(Product.PurchaseDetails))]
    public Product Product { get; set; }

    [ForeignKey("PurchaseId")]
    [InverseProperty("PurchaseDetails")]
    public virtual Purchase? Purchase { get; set; }

    public decimal TaxRate { get; set; }     // e.g. 0.15 for 15%
    public decimal TaxAmount { get; set; }   // Quantity * UnitPrice * TaxRate

}
