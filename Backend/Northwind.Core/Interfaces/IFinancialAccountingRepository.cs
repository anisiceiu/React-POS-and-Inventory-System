using Northwind.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Interfaces
{
    public interface IFinancialAccountingRepository 
    {
        Task<FiscalYear?> GetCurrentFiscalYearAsync();
        Task<Account?> GetByCodeAsync(string accountCode);
        Task<AccountBalance?> GetByAccountAndFiscalYearAsync(int accountId, int fiscalYearId);
        Task<List<Account>> GetAllCashOrBankAccountsAsync();
        Task<List<Account>> GetAllPaymentAccountsAsync();
        Task<Payment> AddPaymentAsync(Payment payment);
        Task UpdateCustomerBalance(int CustomerId);
        Task UpdateSupplierBalance(int SupplierId);
        Task<BalanceSheetResult> GetBalanceSheetAsync(DateTime asOfDate);
        Task<CashFlowReport> GetCashFlowAsync(DateTime startDate, DateTime endDate);
        Task<ProfitLossReport> GetProfitLossAsync(DateTime startDate, DateTime endDate);
        Task<TrialBalanceReport> GetTrialBalanceAsync(DateTime startDate, DateTime endDate);
        Task<SalesSummaryDto> GetSalesSummary();
        Task<List<MonthlyRevenueDto>> GetMonthlyRevenue(int year);
        Task<List<SalesByCategoryDto>> GetSalesByCategoryAsync(DateTime? startDate, DateTime? endDate);
        Task<List<PaymentModel>> GetPaymentsAsync(DateTime? startDate, DateTime? endDate, string paymentType);
        Task<List<StockInOutModel>> GetStockInOutReport(DateTime startDate, DateTime endDate);
        Task AddOpeningBalanceAsync(decimal? cashAmount, decimal? bankAmount, List<StockOpeningBalanceDto> stockItems);
    }
}
