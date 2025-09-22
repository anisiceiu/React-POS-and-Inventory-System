using Microsoft.EntityFrameworkCore;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Infrastructure.Repositories
{
    public class PurchaseInvoiceCounterRepository : Repository<PurchaseInvoiceCounter>, IPurchaseInvoiceCounterRepository
    {
        public PurchaseInvoiceCounterRepository(POSContext context) : base(context) { }

        public async Task<PurchaseInvoiceCounter> GetForUpdateAsync()
        {
            return await _context.PurchaseInvoiceCounters
                .FromSqlRaw("SELECT * FROM PurchaseInvoiceCounters WITH (UPDLOCK, ROWLOCK) WHERE Id = 1")
                .FirstAsync();
        }
    }
}
