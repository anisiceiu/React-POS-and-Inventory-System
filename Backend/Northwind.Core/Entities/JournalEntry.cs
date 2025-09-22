using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class JournalEntry
    {
        public int JournalEntryId { get; set; }
        public DateTime EntryDate { get; set; }
        public string Description { get; set; }
        public string ReferenceType { get; set; } // Sale, Purchase, Adjustment, Payment
        public int ReferenceId { get; set; }
        public int FiscalYearId { get; set; }

       // public FiscalYear FiscalYear { get; set; }
        public ICollection<JournalEntryLine> JournalEntryLines { get; set; }
    }
}
