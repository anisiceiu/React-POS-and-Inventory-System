using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

public partial class StockAdjustment
{
    [Key]
    [Column("AdjustmentID")]
    public int AdjustmentId { get; set; }

    [Column("ProductID")]
    public int? ProductId { get; set; }

    public int QuantityAdjusted { get; set; }

    [StringLength(200)]
    public string? Reason { get; set; }

    public int? AdjustedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AdjustmentDate { get; set; }

    [ForeignKey(nameof(AdjustedBy))]
    [InverseProperty(nameof(User.StockAdjustments))]
    public User AdjustedByNavigation { get; set; }

    [ForeignKey(nameof(ProductId))]
    [InverseProperty(nameof(Product.StockAdjustments))]
    public Product Product { get; set; }
}
