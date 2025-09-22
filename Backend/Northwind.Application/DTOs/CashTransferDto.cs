using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class CashTransferDto
    {
        public int SourceAccountId { get; set; }          // Account from which money is withdrawn
        public int DestinationAccountId { get; set; }     // Account where money is deposited
        public decimal Amount { get; set; }               // Transfer amount
        public DateTime PaymentDate { get; set; }         // Date of transfer
        public string? Notes { get; set; }                // Optional remarks
        public string PaymentType { get; set; } = "Cash"; // Cash / Bank / Other
        public int FiscalYearId { get; set; }            // Fiscal year of transfer

        // Optional: For descriptive purposes in JournalEntry
        public string? SourceAccountName { get; set; }
        public string? DestinationAccountName { get; set; }
    }
}
