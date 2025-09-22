using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Interfaces
{
    public interface ISalesService
    {
        Task<IEnumerable<SaleDto>> GetAllAsync();
        Task<SaleDto?> GetByIdAsync(int id);
        Task<SaleDto> CreateAsync(SaleDto saleDto);
        Task<bool> UpdateAsync(SaleDto saleDto);
        Task<bool> DeleteAsync(int id);
        Task<int> ProcessSaleAsync(SaleDto sale, List<SaleDetailDto> details, PaymentDto payment);
        Task ProcessSaleReturnAsync(int saleId, List<ReturnLineItemDto> returnedItems, string reason, int processedBy, decimal tax = 0, int accountId = 1, bool issueRefund = true);
        Task<List<SaleDto>> SearchSalesAsync(string customerName = null, string customerPhone = null, string invoiceNumber = null);
        Task<InvoiceResponse> GetInvoiceBySaleIdAsync(int saleId);
    }
}
