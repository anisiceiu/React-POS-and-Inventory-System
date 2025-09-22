using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

public partial class InventoryTransaction
{
    [Key]
    [Column("TransactionID")]
    public int TransactionId { get; set; }

    [Column("ProductID")]
    public int? ProductId { get; set; }

    [StringLength(50)]
    public string TransactionType { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? UnitCost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }

    [Column("ReferenceID")]
    public int? ReferenceId { get; set; }

    [StringLength(200)]
    public string? Notes { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("InventoryTransactions")]
    public Product Product { get; set; }

}
