using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class PurchaseDto
    {
        public int PurchaseId { get; set; }
        public int? SupplierId { get; set; }
        public int? UserId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? SupplierName { get; set; }
        public string? UserName { get; set; }
        public string? PurchaseInvoiceNumber { get; set; }
        public string? SupplierPhone { get; set; }
    }
}
