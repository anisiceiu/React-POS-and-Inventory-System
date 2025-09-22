using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Northwind.Core.Entities;

public partial class Account
{
    [Key]
    [Column("AccountId")]
    public int AccountId { get; set; }

    [StringLength(100)]
    public string AccountName { get; set; } = null!;

    [StringLength(50)]
    public string AccountType { get; set; } = null!;// Asset, Liability, Revenue, Expense, Contra
    public string AccountCode { get; set; }
    public bool IsActive { get; set; }

    public ICollection<JournalEntryLine> JournalEntryLines { get; set; }
    public ICollection<AccountBalance> AccountBalances { get; set; }


}
