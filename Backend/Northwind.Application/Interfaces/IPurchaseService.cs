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
    public interface IPurchaseService
    {
        Task<IEnumerable<PurchaseDto>> GetAllAsync();
        Task<PurchaseDto?> GetByIdAsync(int id);
        Task<PurchaseDto> CreateAsync(PurchaseDto purchaseDto);
        Task<bool> UpdateAsync(PurchaseDto purchaseDto);
        Task<bool> DeleteAsync(int id);
        Task<int> ProcessPurchaseAsync(PurchaseDto purchase, List<PurchaseDetailDto> items, PaymentDto payment);
        Task ProcessPurchaseReturnAsync(int purchaseId,List<PurchaseReturnLineItemDto> returnedItems,string reason,int processedBy,string paymentType, decimal tax=0,int accountId = 1, bool issueRefund = true);
        Task<List<PurchaseDto>> SearchPurchasesAsync(string supplierName = null, string supplierPhone = null, string invoiceNumber = null);
        Task<PurchaseInvoiceResponse> GetInvoiceByPurchaseIdAsync(int purchaseId);
    }
}
