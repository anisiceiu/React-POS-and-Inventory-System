using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

[Index(nameof(InvoiceNumber), IsUnique = true)]
public partial class Sale
{
    [Key]
    [Column("SaleID")]
    public int SaleId { get; set; }
    [StringLength(20)]
    public string InvoiceNumber { get; set; } = null!;

    [Column("CustomerID")]
    public int? CustomerId { get; set; }

    [Column("UserID")]
    public int? UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SaleDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Discount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Tax { get; set; }

    [StringLength(50)]
    public string? PaymentType { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Sales")]
    public virtual Customer? Customer { get; set; }

    [InverseProperty("Sale")]
    public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(User.Sales))]
    public User User { get; set; }
    public decimal PaidAmount { get; set; }   // sum of related payments
    public decimal BalanceAmount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }

}


public enum PaymentStatus
{
    Unpaid = 0,   // No payment made yet
    Partial = 1,  // Payment made but balance still due
    Paid = 2      // Fully paid
}