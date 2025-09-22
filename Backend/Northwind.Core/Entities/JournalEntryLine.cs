using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.Entities
{
    public class JournalEntryLine
    {
        public int JournalEntryLineId { get; set; }
        public int JournalEntryId { get; set; }
        public int AccountId { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }

        public JournalEntry JournalEntry { get; set; }
        public Account Account { get; set; }
        public string? Description { get; set; }
    }
}
