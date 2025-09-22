using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Services
{
    public class FinancialAccountService:IFinancialAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FinancialAccountService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FinancialAccountDto>> GetAllAsync()
        {
            var account = await _unitOfWork.FinancialAccountRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<FinancialAccountDto>>(account);
        }

        public async Task<FinancialAccountDto?> GetByIdAsync(int id)
        {
            var account = await _unitOfWork.FinancialAccountRepository.GetByIdAsync(id);
            return account == null ? null : _mapper.Map<FinancialAccountDto>(account);
        }

        public async Task<FinancialAccountDto> CreateAsync(FinancialAccountDto accountDto)
        {
            var account = _mapper.Map<Account>(accountDto);
            await _unitOfWork.FinancialAccountRepository.AddAsync(account);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<FinancialAccountDto>(account);
        }

        public async Task<bool> UpdateAsync(FinancialAccountDto accountDto)
        {
            var account = _mapper.Map<Account>(accountDto);
            await _unitOfWork.FinancialAccountRepository.UpdateAsync(account);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var account = await _unitOfWork.FinancialAccountRepository.GetByIdAsync(id);
            if (account == null) return false;
            await _unitOfWork.FinancialAccountRepository.DeleteAsync(account);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<List<Account>> GetAllCashOrBankAccountsAsync()
        {
            var accounts = await _unitOfWork.FinancialAccountingRepository.GetAllCashOrBankAccountsAsync();
            return accounts;
        }

        public async Task<List<Account>> GetAllPaymentAccountsAsync()
        {
            var accounts = await _unitOfWork.FinancialAccountingRepository.GetAllPaymentAccountsAsync();
            return accounts;
        }

        public async Task<Payment> AddPaymentAsync(PaymentDto paymentDto)
        {
            var payment = _mapper.Map<Payment>(paymentDto);
            var result = await _unitOfWork.FinancialAccountingRepository.AddPaymentAsync(payment);
            return result;
        }

        public async Task UpdateCustomerBalance(int CustomerId)
        {
           await _unitOfWork.FinancialAccountingRepository.UpdateCustomerBalance(CustomerId);
        }

        public async Task UpdateSupplierBalance(int SupplierId)
        {
            await _unitOfWork.FinancialAccountingRepository.UpdateSupplierBalance(SupplierId);
        }

        public async Task<BalanceSheetResult> GetBalanceSheetAsync(DateTime asOfDate)
        {
           var result = await _unitOfWork.FinancialAccountingRepository.GetBalanceSheetAsync(asOfDate);
            return result;
        }

        public async Task<CashFlowReport> GetCashFlowAsync(DateTime startDate, DateTime endDate)
        {
            var result = await _unitOfWork.FinancialAccountingRepository.GetCashFlowAsync(startDate, endDate);
            return result;
        }

        public async Task<ProfitLossReport> GetProfitLossAsync(DateTime startDate, DateTime endDate)
        {
            var result = await _unitOfWork.FinancialAccountingRepository.GetProfitLossAsync(startDate, endDate);
            return result;
        }

        public async Task<TrialBalanceReport> GetTrialBalanceAsync(DateTime startDate, DateTime endDate)
        {
            var result = await _unitOfWork.FinancialAccountingRepository.GetTrialBalanceAsync(startDate, endDate);
            return result;
        }

        public Task<SalesSummaryDto> GetSalesSummary()
        {
           return _unitOfWork.FinancialAccountingRepository.GetSalesSummary();
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int year)
        {
            return await _unitOfWork.FinancialAccountingRepository.GetMonthlyRevenue(year);
        }

        public async Task<List<SalesByCategoryDto>> GetSalesByCategoryAsync(DateTime? startDate, DateTime? endDate)
        {
            return await _unitOfWork.FinancialAccountingRepository.GetSalesByCategoryAsync(startDate, endDate);
        }

        public async Task<List<PaymentModel>> GetPaymentsAsync(DateTime? startDate, DateTime? endDate, string paymentType)
        {
           return await _unitOfWork.FinancialAccountingRepository.GetPaymentsAsync(startDate, endDate, paymentType);
        }

        public async Task<List<StockInOutModel>> GetStockInOutReport(DateTime startDate, DateTime endDate)
        {
            return await _unitOfWork.FinancialAccountingRepository.GetStockInOutReport(startDate, endDate);
        }

        public async Task<Payment> CashTransfer(CashTransferDto dto)
        {
            if (dto.SourceAccountId == dto.DestinationAccountId)
                 new Exception("Source and destination accounts cannot be the same.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1️⃣ Create Payment record
                var payment = new Payment
                {
                    TransactionType = "CashTransfer",
                    PaymentDate = dto.PaymentDate,
                    Amount = dto.Amount,
                    PaymentType = dto.PaymentType,
                    ReferenceType = "CashTransfer",
                    AccountId = dto.SourceAccountId,
                    DestinationAccountId = dto.DestinationAccountId,
                    Notes = dto.Notes
                };
                await _unitOfWork.PaymentRepository.AddAsync(payment);

                // 2️⃣ Create JournalEntry for accounting
                var journal = new JournalEntry
                {
                    EntryDate = dto.PaymentDate,
                    Description = $"Cash Transfer from {dto.SourceAccountName} to {dto.DestinationAccountName}",
                    ReferenceType = "CashTransfer",
                    ReferenceId = payment.PaymentId,
                    FiscalYearId = dto.FiscalYearId,
                    JournalEntryLines = new List<JournalEntryLine>
            {
                new JournalEntryLine
                {
                    AccountId = dto.DestinationAccountId, // Debit destination
                    Debit = dto.Amount,
                    Credit = 0,
                    Description = "Cash Transfer In"
                },
                new JournalEntryLine
                {
                    AccountId = dto.SourceAccountId, // Credit source
                    Debit = 0,
                    Credit = dto.Amount,
                    Description = "Cash Transfer Out"
                }
            }
                };

                await _unitOfWork.JournalEntryRepository.AddAsync(journal);

                await _unitOfWork.CommitTransactionAsync();

                return payment;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task AddOpeningBalanceAsync(decimal? cashAmount, decimal? bankAmount, List<StockOpeningBalanceDto> stockItems)
        {
           await _unitOfWork.FinancialAccountingRepository.AddOpeningBalanceAsync(cashAmount, bankAmount, stockItems);
        }
    }
}
