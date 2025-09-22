using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.DTOs
{
    public class SupplierDto
    {
        public int SupplierId { get; set; }

      
        public string Name { get; set; } = null!;

      
        public string? ContactName { get; set; }

      
        public string? Email { get; set; }

   
        public string? Phone { get; set; }

 
        public string? Address { get; set; }

        
        public DateTime? CreatedAt { get; set; }

    
        public DateTime? UpdatedAt { get; set; }
        public decimal BalanceDue { get; set; } = 0;
    }
}
