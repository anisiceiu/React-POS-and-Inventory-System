using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Northwind.Core.Entities;

public partial class Payment
{
    [Key]
    [Column("PaymentID")]
    public int PaymentId { get; set; }

    [StringLength(50)]
    public string TransactionType { get; set; } = null!;

    [Column("TransactionID")]
    public int TransactionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PaymentDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(200)]
    public string? Notes { get; set; }
    public string PaymentType { get; set; } // Cash, Bank, Card
    public string ReferenceType { get; set; } // Sale, Purchase, Expense
    public int ReferenceId { get; set; }
    public int AccountId { get; set; }
    public int? CustomerId { get; set; }
    public int? SupplierId { get; set; }
    public int? DestinationAccountId { get; set; }
    //public Account Account { get; set; }
}
