using Microsoft.EntityFrameworkCore;
using Northwind.Core.Entities;
using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Category> CategoryRepository { get; }
        IRepository<Product> ProductRepository { get; }
        IRepository<User> AccountRepository { get; }
        IRepository<Supplier> SupplierRepository { get; }
        IRepository<Customer> CustomerRepository { get; }
        IRepository<Employee> EmployeeRepository { get; }
        IRepository<Shipper> ShipperRepository { get; }
        IRepository<Territory> TerritoryRepository { get; }
        IRepository<User> UserRepository { get; }
        // Add other repositories as needed
        IRepository<Sale> SaleRepository { get; }
        IRepository<SaleDetail> SaleDetailRepository { get; }
        IRepository<InventoryTransaction> InventoryTransactionRepository { get; }
        IRepository<Payment> PaymentRepository { get; }
        IRepository<Account> AccountingRepository { get; }
        IRepository<Purchase> PurchaseRepository { get; }
        IRepository<PurchaseDetail> PurchaseDetailRepository { get; }
        IRepository<Account> FinancialAccountRepository { get; }

        IInvoiceCounterRepository InvoiceCounterRepository { get; }
        IPurchaseInvoiceCounterRepository PurchaseInvoiceCounterRepository { get; }

        IRepository<ReturnMaster> ReturnMasterRepository { get; }
        IRepository<ReturnDetail> ReturnDetailRepository { get; }
        IRepository<PurchaseReturnMaster> PurchaseReturnMasterRepository { get; }
        IRepository<PurchaseReturnDetail> PurchaseReturnDetailRepository { get; }
        IFinancialAccountingRepository FinancialAccountingRepository { get; }
        IRepository<FiscalYear> FiscalYearRepository { get; }
        IRepository<JournalEntry> JournalEntryRepository { get; }
        IRepository<JournalEntryLine> JournalEntryLineRepository { get; }
        IRepository<AccountBalance> AccountBalanceRepository { get; }
        // Generic SQL query method
        Task<List<T>> SqlQueryAsync<T>(string sql, params object[] parameters) where T : class;
        Task<int> ExecuteSqlAsync(string sql, params object[] parameters);

        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<int> SaveChangesAsync();
    }
}
