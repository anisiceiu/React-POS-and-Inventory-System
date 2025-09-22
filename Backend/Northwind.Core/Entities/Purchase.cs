using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

[Index(nameof(PurchaseInvoiceNumber), IsUnique = true)]
public partial class Purchase
{
    [Key]
    [Column("PurchaseID")]
    public int PurchaseId { get; set; }
    [StringLength(20)]
    public string PurchaseInvoiceNumber { get; set; } = null!;

    [Column("SupplierID")]
    public int? SupplierId { get; set; }

    [Column("UserID")]
    public int? UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PurchaseDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [InverseProperty("Purchase")]
    public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("Purchases")]
    public virtual Supplier? Supplier { get; set; }

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(User.Purchases))]
    public User User { get; set; }

    public decimal PaidAmount { get; set; }   // sum of related payments
    public decimal BalanceAmount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
}
