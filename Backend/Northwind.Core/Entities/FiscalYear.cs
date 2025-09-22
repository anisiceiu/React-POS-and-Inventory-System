using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class FiscalYear
    {
        public int FiscalYearId { get; set; }
        public string Name { get; set; } // e.g., "FY 2025-26"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }

        public ICollection<JournalEntry> JournalEntries { get; set; }
        public ICollection<AccountBalance> AccountBalances { get; set; }
    }
}
