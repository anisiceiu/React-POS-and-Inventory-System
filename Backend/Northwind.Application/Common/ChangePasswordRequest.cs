using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Common
{
    public class ChangePasswordRequest
    {
        public int UserId { get; set; } // Or get from JWT claims
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
