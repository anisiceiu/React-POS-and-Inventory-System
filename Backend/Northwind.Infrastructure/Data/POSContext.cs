using Microsoft.EntityFrameworkCore;
using Northwind.Domain.Entities;

namespace Northwind.Core.Entities;

public partial class POSContext : DbContext
{
    //public POSContext()
    //{
    //}

    public POSContext(DbContextOptions<POSContext> options)
        : base(options)
    {
    }



    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<InventoryTransaction> InventoryTransactions { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<PurchaseDetail> PurchaseDetails { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SaleDetail> SaleDetails { get; set; }

    public virtual DbSet<StockAdjustment> StockAdjustments { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<User> Users { get; set; }
    public DbSet<InvoiceCounter> InvoiceCounters { get; set; }
    public DbSet<PurchaseInvoiceCounter> PurchaseInvoiceCounters { get; set; }

    public DbSet<ReturnMaster> ReturnMasters { get; set; } = null!;
    public DbSet<ReturnDetail> ReturnDetails { get; set; } = null!;
    public DbSet<PurchaseReturnMaster> PurchaseReturnMasters { get; set; } = null!;
    public DbSet<PurchaseReturnDetail> PurchaseReturnDetails { get; set; } = null!;

    #region Accounting DbSets
    // Accounting Tables
    public DbSet<FiscalYear> FiscalYears { get; set; }
    public DbSet<AccountBalance> AccountBalances { get; set; }
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<JournalEntryLine> JournalEntryLines { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Account> Accounts { get; set; } // COA Chart of Accounts
    #endregion

    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A2BEDD24165");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B8A00EC6C5");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Inventor__55433A4BBE650165");

            entity.Property(e => e.TransactionDate).HasDefaultValueSql("(getdate())");

            //entity.HasOne(d => d.Product).WithMany(p => p.InventoryTransactions).HasConstraintName("FK__Inventory__Produ__6383C8BA");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A581AB53196");

            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Products__B40CC6ED12ECFF49");

            //entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ReorderLevel).HasDefaultValue((short)0);
            entity.Property(e => e.UnitsInStock).HasDefaultValue((short)0);
            entity.Property(p => p.UnitPrice).HasPrecision(18, 2);


            entity.HasOne(d => d.Category).WithMany(p => p.Products).HasConstraintName("FK__Products__Catego__440B1D61");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Products).HasConstraintName("FK__Products__Suppli__44FF419A");
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.PurchaseId).HasName("PK__Purchase__6B0A6BDE830FB6B4");

            entity.Property(e => e.PurchaseDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Received");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Purchases).HasConstraintName("FK__Purchases__Suppl__59FA5E80");

            //entity.HasOne(d => d.User).WithMany(p => p.Purchases).HasConstraintName("FK__Purchases__UserI__5AEE82B9");
        });

        modelBuilder.Entity<PurchaseDetail>(entity =>
        {
            entity.HasKey(e => e.PurchaseDetailId).HasName("PK__Purchase__88C328D593881D05");

            entity.Property(e => e.TotalPrice).HasComputedColumnSql("([Quantity]*[UnitPrice])", true);

            //entity.HasOne(d => d.Product).WithMany(p => p.PurchaseDetails).HasConstraintName("FK__PurchaseD__Produ__60A75C0F");

            entity.HasOne(d => d.Purchase).WithMany(p => p.PurchaseDetails).HasConstraintName("FK__PurchaseD__Purch__5FB337D6");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3A193E0BE9");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("PK__Sales__1EE3C41F8E398492");

            entity.Property(e => e.Discount).HasDefaultValue(0m);
            entity.Property(e => e.SaleDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Completed");
            entity.Property(e => e.Tax).HasDefaultValue(0m);

            entity.HasOne(d => d.Customer).WithMany(p => p.Sales).HasConstraintName("FK__Sales__CustomerI__4D94879B");

            //entity.HasOne(d => d.User).WithMany(p => p.Sales).HasConstraintName("FK__Sales__UserID__4E88ABD4");
        });

        modelBuilder.Entity<SaleDetail>(entity =>
        {
            entity.HasKey(e => e.SaleDetailId).HasName("PK__SaleDeta__70DB141EEAAF139C");

            entity.Property(e => e.Discount).HasDefaultValue(0m);
            entity.Property(e => e.TotalPrice).HasComputedColumnSql("([Quantity]*[UnitPrice]-[Discount])", true);

            //entity.HasOne(d => d.Product).WithMany(p => p.SaleDetails).HasConstraintName("FK__SaleDetai__Produ__5629CD9C");

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleDetails).HasConstraintName("FK__SaleDetai__SaleI__5535A963");
        });

        modelBuilder.Entity<StockAdjustment>(entity =>
        {
            entity.HasKey(e => e.AdjustmentId).HasName("PK__StockAdj__E60DB8B30C12CD4B");

            entity.Property(e => e.AdjustmentDate).HasDefaultValueSql("(getdate())");

            //entity.HasOne(d => d.AdjustedByNavigation).WithMany(p => p.StockAdjustments).HasConstraintName("FK__StockAdju__Adjus__68487DD7");

            //entity.HasOne(d => d.Product).WithMany(p => p.StockAdjustments).HasConstraintName("FK__StockAdju__Produ__6754599E");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__4BE666945AFB23FD");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<User>(entity =>
        {
            //entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACF6E66130");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<InvoiceCounter>().HasData(
          new InvoiceCounter
          {
              Id = 1,
              LastNumber = 0   // Seed with 0
          }
      );

        modelBuilder.Entity<PurchaseInvoiceCounter>().HasData(
            new PurchaseInvoiceCounter
            {
                Id = 1,
                LastNumber = 0
            }
        );

        // Sale return relationships
        modelBuilder.Entity<ReturnMaster>()
            .HasMany(rm => rm.ReturnDetails)
            .WithOne(rd => rd.ReturnMaster)
            .HasForeignKey(rd => rd.ReturnMasterID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ReturnDetail>()
            .HasOne(rd => rd.Product)
            .WithMany()
            .HasForeignKey(rd => rd.ProductID)
            .OnDelete(DeleteBehavior.Restrict);

        // Purchase return relationships
        modelBuilder.Entity<PurchaseReturnMaster>()
            .HasMany(prm => prm.PurchaseReturnDetails)
            .WithOne(prd => prd.PurchaseReturnMaster)
            .HasForeignKey(prd => prd.PurchaseReturnMasterID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PurchaseReturnDetail>()
            .HasOne(prd => prd.Product)
            .WithMany()
            .HasForeignKey(prd => prd.ProductID)
            .OnDelete(DeleteBehavior.Restrict);

        //Accounting configurations
        // FiscalYear
        modelBuilder.Entity<FiscalYear>(entity =>
        {
            entity.HasKey(fy => fy.FiscalYearId);
            entity.Property(fy => fy.Name).IsRequired().HasMaxLength(50);
            entity.Property(fy => fy.StartDate).IsRequired();
            entity.Property(fy => fy.EndDate).IsRequired();
        });

        // AccountBalances
        modelBuilder.Entity<AccountBalance>(entity =>
        {
            entity.HasKey(ab => ab.AccountBalanceId);
            entity.Property(ab => ab.BalanceDate).IsRequired();
            entity.Property(ab => ab.DebitTotal).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            entity.Property(ab => ab.CreditTotal).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            entity.Property(ab => ab.ClosingBalance).HasColumnType("decimal(18,2)").HasDefaultValue(0);

            entity.HasOne(ab => ab.Account)
                  .WithMany(a => a.AccountBalances)
                  .HasForeignKey(ab => ab.AccountId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ab => ab.FiscalYear)
                  .WithMany(fy => fy.AccountBalances)
                  .HasForeignKey(ab => ab.FiscalYearId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AccountBalance>()
        .HasKey(ab => ab.AccountBalanceId);

        modelBuilder.Entity<AccountBalance>()
            .Property(ab => ab.AccountBalanceId)
            .ValueGeneratedOnAdd();

        // JournalEntries
        modelBuilder.Entity<JournalEntry>(entity =>
        {
            entity.HasKey(je => je.JournalEntryId);
            entity.Property(je => je.EntryDate).IsRequired();
            entity.Property(je => je.Description).HasMaxLength(250);

            //entity.HasOne(je => je.FiscalYear)
            //      .WithMany(fy => fy.JournalEntries)
            //      .HasForeignKey(je => je.FiscalYearId)
            //      .OnDelete(DeleteBehavior.Restrict);
        });

        // JournalEntryLines
        modelBuilder.Entity<JournalEntryLine>(entity =>
        {
            entity.HasKey(jel => jel.JournalEntryLineId);
            entity.Property(jel => jel.Debit).HasColumnType("decimal(18,2)");
            entity.Property(jel => jel.Credit).HasColumnType("decimal(18,2)");

            entity.HasOne(jel => jel.JournalEntry)
                  .WithMany(je => je.JournalEntryLines)
                  .HasForeignKey(jel => jel.JournalEntryId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(jel => jel.Account)
                  .WithMany(a => a.JournalEntryLines)
                  .HasForeignKey(jel => jel.AccountId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Payments
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);
            entity.Property(p => p.PaymentDate).IsRequired();
            entity.Property(p => p.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(p => p.PaymentType).HasMaxLength(50);
            entity.Property(p => p.ReferenceType).HasMaxLength(50);

            //entity.HasOne(p => p.Account)
            //      .WithMany()
            //      .HasForeignKey(p => p.AccountId)
            //      .OnDelete(DeleteBehavior.Restrict);
        });

        // Expenses
        //modelBuilder.Entity<Expense>(entity =>
        //{
        //    entity.HasKey(e => e.ExpenseId);
        //    entity.Property(e => e.ExpenseDate).IsRequired();
        //    entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
        //    entity.Property(e => e.Description).HasMaxLength(250);
        //    entity.Property(e => e.Paid).HasDefaultValue(false);

        //    entity.HasOne(e => e.Account)
        //          .WithMany()
        //          .HasForeignKey(e => e.AccountId)
        //          .OnDelete(DeleteBehavior.Restrict);
        //});

        // Seed Accounts (optional)
        modelBuilder.Entity<Account>().HasData(
            new Account { AccountId = 101, AccountCode = "101", AccountName = "Cash", AccountType = "Asset", IsActive = true },
            new Account { AccountId = 102, AccountCode = "102", AccountName = "Bank", AccountType = "Asset", IsActive = true },
            new Account { AccountId = 1201, AccountCode = "1201", AccountName = "Inventory", AccountType = "Asset", IsActive = true },
            new Account { AccountId = 1202, AccountCode = "1202", AccountName = "Accounts Receivable", AccountType = "Asset", IsActive = true },
            new Account { AccountId = 2001, AccountCode = "2001", AccountName = "Accounts Payable", AccountType = "Liability", IsActive = true },
            new Account { AccountId = 2201, AccountCode = "2201", AccountName = "Sales Tax Payable", AccountType = "Liability", IsActive = true },
            new Account { AccountId = 4001, AccountCode = "4001", AccountName = "Sales Revenue", AccountType = "Revenue", IsActive = true },
            new Account { AccountId = 4002, AccountCode = "4002", AccountName = "Sales Returns", AccountType = "Contra Revenue", IsActive = true },
            new Account { AccountId = 5001, AccountCode = "5001", AccountName = "Cost of Goods Sold", AccountType = "Expense", IsActive = true },
            new Account { AccountId = 5101, AccountCode = "5101", AccountName = "Stock Loss / Expense", AccountType = "Expense", IsActive = true },
            new Account { AccountId = 5201, AccountCode = "5201", AccountName = "Office Expense", AccountType = "Expense", IsActive = true },
            new Account { AccountId = 5301, AccountCode = "5301", AccountName = "Salary Expense", AccountType = "Expense", IsActive = true },
            new Account { AccountId = 5401, AccountCode = "5401", AccountName = "Investment Expense", AccountType = "Expense", IsActive = true },
            new Account { AccountId = 6001, AccountCode = "6001", AccountName = "Adjustment Account", AccountType = "Expense / Adjustment", IsActive = true }
        );

        modelBuilder.Entity<Role>().HasData
            (
            new Role { RoleId = 1, RoleName = "Admin" },
            new Role { RoleId = 2, RoleName = "Cashier" },
            new Role { RoleId = 3, RoleName = "Manager" }
        );

        // 1️⃣ Seed Permissions
        var permissions = new List<Permission>
        {
            new Permission { PermissionId = 1, PermissionName = "VIEW_DASHBOARD" },
            new Permission { PermissionId = 2, PermissionName = "MANAGE_PRODUCTS" },
            new Permission { PermissionId = 3, PermissionName = "MANAGE_SALES" },
            new Permission { PermissionId = 4, PermissionName = "CREATE_SALE" },
            new Permission { PermissionId = 5, PermissionName = "SALE_RETURN" },
            new Permission { PermissionId = 6, PermissionName = "MANAGE_CUSTOMERS" },
            new Permission { PermissionId = 7, PermissionName = "CREATE_PURCHASE" },
            new Permission { PermissionId = 8, PermissionName = "PURCHASE_RETURN" },
            new Permission { PermissionId = 9, PermissionName = "INVENTORY_LIST" },
            new Permission { PermissionId = 10, PermissionName = "MANAGE_ACCOUNTS" },
            new Permission { PermissionId = 11, PermissionName = "STOCK_ADJUSTMENT" },
            new Permission { PermissionId = 12, PermissionName = "MANAGE_CATEGORIES" },
            new Permission { PermissionId = 13, PermissionName = "MANAGE_PURCHASES" },
            new Permission { PermissionId = 14, PermissionName = "MANAGE_SUPPLIERS" },
            new Permission { PermissionId = 15, PermissionName = "MANAGE_INVENTORY" },
            new Permission { PermissionId = 16, PermissionName = "MANAGE_USERS" },
            new Permission { PermissionId = 17, PermissionName = "MANAGE_EXPENSES" },
            new Permission { PermissionId = 18, PermissionName = "MANAGE_PAYMENTS" },
            new Permission { PermissionId = 19, PermissionName = "VIEW_REPORTS" },
        };
        modelBuilder.Entity<Permission>().HasData(permissions);
        // 2️⃣ Seed Role: Admin
        var adminRole = new Role { RoleId = 1, RoleName = "Admin" };

        // 3️⃣ Seed RolePermissions (all permissions for Admin)
        var rolePermissions = permissions.Select(p => new RolePermission
        {
            RoleId = adminRole.RoleId,
            PermissionId = p.PermissionId
        }).ToList();
        modelBuilder.Entity<RolePermission>().HasData(rolePermissions);

        // 4️⃣ Seed Admin User
        // Generated hash and salt for password "123456"

        var adminUser = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@example.com",
            PasswordHash = new byte[]
        {
            0x72,0x72,0xD0,0x20,0x9E,0x32,0x96,0x5F,0x10,0x34,0x80,0xDB,0x7F,0x62,0x0C,0x32,
            0x29,0x69,0xCA,0xD9,0x3A,0xC6,0xE5,0x6C,0x55,0x07,0xBD,0x1F,0x22,0x99,0xA3,0xEF,
            0x17,0x71,0xD3,0x6E,0x56,0xC6,0x7F,0x98,0x39,0x52,0x6C,0xA8,0xEB,0xEF,0x5A,0x3A,
            0xA1,0xC7,0xD1,0xDB,0xEA,0x28,0xFE,0xFD,0x86,0x1B,0x92,0xE3,0x50,0xF2,0x57,0xE8
        },
            PasswordSalt = new byte[]
        {
            0xCF,0x1D,0xF3,0x42,0x78,0x82,0x36,0xE5,0xE8,0x29,0x3F,0x57,0xBD,0x6B,0xAC,0x2E,
            0xEC,0xB2,0x1D,0x24,0x35,0x58,0x58,0xEF,0x5F,0x30,0x96,0x89,0x42,0x71,0xA8,0x68,
            0xAD,0xC8,0x8E,0x48,0x46,0xD2,0x2B,0x82,0x2D,0x72,0x5B,0xC5,0xFF,0x64,0xD2,0x01,
            0xB5,0x8B,0xA7,0x13,0x5E,0x01,0x5E,0x67,0x0D,0xCD,0xE6,0x03,0x11,0xF6,0x53,0x51,
            0x94,0x06,0x8F,0xC3,0xB4,0x75,0xBB,0xA4,0x28,0x2B,0xFC,0x54,0x62,0xC2,0x7F,0x7A,
            0x7F,0xD0,0xF6,0xF9,0x6B,0x00,0xFA,0x18,0x23,0xCC,0x81,0xA0,0xBB,0x1B,0x0C,0x69,
            0x7B,0x2B,0x84,0x0F,0xF8,0x53,0x1F,0xEF,0xEE,0xEF,0x51,0xF2,0x14,0x12,0x2E,0xF0,
            0xF5,0x9A,0x8C,0xBA,0x51,0x40,0x82,0x24,0xEA,0x4B,0xAC,0xE5,0x49,0xA6,0x89,0x82
        },
            RoleId = adminRole.RoleId,
            IsActive = true,
            CreatedAt = new DateTime(2025, 9, 19, 15, 0, 0, DateTimeKind.Utc)
        };
        modelBuilder.Entity<User>().HasData(adminUser);

        // 5️⃣ Optional: Seed UserRole if you use many-to-many UserRole table
        var adminUserRole = new UserRole
        {
            UserId = adminUser.Id,
            RoleId = adminRole.RoleId
        };
        modelBuilder.Entity<UserRole>().HasData(adminUserRole);
        OnModelCreatingPartial(modelBuilder);

    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
