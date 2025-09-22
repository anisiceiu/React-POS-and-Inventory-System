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
    public class InvoiceCounterRepository : Repository<InvoiceCounter>, IInvoiceCounterRepository
    {
        public InvoiceCounterRepository(POSContext context) : base(context) { }

        public async Task<InvoiceCounter> GetForUpdateAsync()
        {
            return await _context.InvoiceCounters
                .FromSqlRaw("SELECT * FROM InvoiceCounters WITH (UPDLOCK, ROWLOCK) WHERE Id = 1")
                .FirstAsync();
        }
    }
}
