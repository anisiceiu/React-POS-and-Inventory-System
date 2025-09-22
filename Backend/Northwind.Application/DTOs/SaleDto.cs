using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class SaleDto
    {
        public int SaleId { get; set; }
        public int? CustomerId { get; set; }
        public int? UserId { get; set; }
        public DateTime? SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Tax { get; set; }
        public string? PaymentType { get; set; }
        public string? Status { get; set; }
        public string? CustomerName { get; set; }
        public string? UserName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? CustomerPhone { get; set; }
    }
}
