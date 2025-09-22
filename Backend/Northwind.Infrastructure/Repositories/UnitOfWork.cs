using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using Northwind.Domain.Entities;
using Northwind.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly POSContext _context;
        private IDbContextTransaction? _transaction;
        public UnitOfWork(POSContext context)
        {
            _context = context;
            CategoryRepository = new Repository<Category>(_context);
            ProductRepository = new Repository<Product>(_context);
            AccountRepository = new Repository<User>(_context);
            SupplierRepository = new Repository<Supplier>(_context);
            CustomerRepository = new Repository<Customer>(_context);
            EmployeeRepository = new Repository<Employee>(_context);
            ShipperRepository = new Repository<Shipper>(_context);
            TerritoryRepository = new Repository<Territory>(_context);
            UserRepository = new Repository<User>(_context);
            SaleRepository = new Repository<Sale>(_context);
            SaleDetailRepository = new Repository<SaleDetail>(_context);
            InventoryTransactionRepository = new Repository<InventoryTransaction>(_context);
            PaymentRepository = new Repository<Payment>(_context);
            AccountingRepository = new Repository<Account>(_context);
            PurchaseRepository = new Repository<Purchase>(_context);
            PurchaseDetailRepository = new Repository<PurchaseDetail>(_context);
            FinancialAccountRepository = new Repository<Account>(_context);
            InvoiceCounterRepository = new InvoiceCounterRepository(_context);
            PurchaseInvoiceCounterRepository = new PurchaseInvoiceCounterRepository(_context);
            ReturnMasterRepository = new Repository<ReturnMaster>(_context);
            ReturnDetailRepository = new Repository<ReturnDetail>(_context);
            PurchaseReturnMasterRepository = new Repository<PurchaseReturnMaster>(_context);
            PurchaseReturnDetailRepository = new Repository<PurchaseReturnDetail>(_context);
            FiscalYearRepository = new Repository<FiscalYear>(_context);
            JournalEntryRepository = new Repository<JournalEntry>(_context);
            JournalEntryLineRepository = new Repository<JournalEntryLine>(_context);
            AccountBalanceRepository = new Repository<AccountBalance>(_context);
        }

        public IRepository<Category> CategoryRepository { get; }
        public IRepository<Product> ProductRepository { get; }
        public IRepository<User> AccountRepository { get; }
        public IRepository<Supplier> SupplierRepository { get; }
        public IRepository<Customer> CustomerRepository { get; }
        public IRepository<Employee> EmployeeRepository { get; }
        public IRepository<Shipper> ShipperRepository { get; }
        public IRepository<Territory> TerritoryRepository { get; }
        public IRepository<User> UserRepository { get; }
        public IRepository<FiscalYear> FiscalYearRepository { get; }
        public IRepository<Sale> SaleRepository  { get; }

        public IRepository<SaleDetail> SaleDetailRepository { get; }

        public IRepository<InventoryTransaction> InventoryTransactionRepository { get; }

        public IRepository<Payment> PaymentRepository { get; }

        public IRepository<Account> AccountingRepository { get; }
        public IRepository<Purchase> PurchaseRepository { get; }
        public IRepository<PurchaseDetail> PurchaseDetailRepository { get; }
        public IRepository<Account> FinancialAccountRepository { get; }

        public IInvoiceCounterRepository InvoiceCounterRepository { get; }
        public IPurchaseInvoiceCounterRepository PurchaseInvoiceCounterRepository { get; }

        public IRepository<ReturnMaster> ReturnMasterRepository { get; }
        public IRepository<ReturnDetail> ReturnDetailRepository { get; }

        public IRepository<AccountBalance> AccountBalanceRepository { get; }
        public IRepository<JournalEntry> JournalEntryRepository { get; }
        public IRepository<JournalEntryLine> JournalEntryLineRepository { get; }
        public IRepository<PurchaseReturnMaster> PurchaseReturnMasterRepository { get; }
        public IRepository<PurchaseReturnDetail> PurchaseReturnDetailRepository { get; }

        public IFinancialAccountingRepository FinancialAccountingRepository => new FinancialAccountingRepository(_context);
        public async Task<List<T>> SqlQueryAsync<T>(string sql, params object[] parameters) where T : class
        {
            return await _context.Database.SqlQueryRaw<T>(sql, parameters).ToListAsync();
        }

        public async Task<int> ExecuteSqlAsync(string sql, params object[] parameters)
        {
            return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction == null)
                _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await SaveChangesAsync();
                await _transaction!.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                await _transaction!.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
