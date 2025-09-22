using Northwind.Application.DTOs;
using Northwind.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Interfaces
{
    public interface IFinancialAccountService
    {
        Task<IEnumerable<FinancialAccountDto>> GetAllAsync();
        Task<FinancialAccountDto?> GetByIdAsync(int id);
        Task<FinancialAccountDto> CreateAsync(FinancialAccountDto accountDto);
        Task<bool> UpdateAsync(FinancialAccountDto accountDto);
        Task<bool> DeleteAsync(int id);
        Task<List<Account>> GetAllCashOrBankAccountsAsync();
        Task<List<Account>> GetAllPaymentAccountsAsync();
        Task<Payment> AddPaymentAsync(PaymentDto payment);
        Task UpdateCustomerBalance(int CustomerId);
        Task UpdateSupplierBalance(int SupplierId);
        Task<BalanceSheetResult> GetBalanceSheetAsync(DateTime asOfDate);
        Task<CashFlowReport> GetCashFlowAsync(DateTime startDate, DateTime endDate);
        Task<ProfitLossReport> GetProfitLossAsync(DateTime startDate, DateTime endDate);
        Task<TrialBalanceReport> GetTrialBalanceAsync(DateTime startDate, DateTime endDate);
        Task<SalesSummaryDto> GetSalesSummary();
        Task <List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year);
        Task<List<SalesByCategoryDto>> GetSalesByCategoryAsync(DateTime? startDate, DateTime? endDate);
        Task<List<PaymentModel>>GetPaymentsAsync(DateTime? startDate, DateTime? endDate, string paymentType);
        Task<List<StockInOutModel>> GetStockInOutReport(DateTime startDate, DateTime endDate);
        Task<Payment> CashTransfer(CashTransferDto dto);
        Task AddOpeningBalanceAsync(decimal? cashAmount,decimal? bankAmount,List<StockOpeningBalanceDto> stockItems);
    }
}
