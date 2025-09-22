using Northwind.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Interfaces
{
    public interface IPurchaseInvoiceCounterRepository : IRepository<PurchaseInvoiceCounter>
    {
        Task<PurchaseInvoiceCounter> GetForUpdateAsync();
    }
}
