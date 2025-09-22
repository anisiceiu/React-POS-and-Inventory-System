using Northwind.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Interfaces
{
    public interface IFiscalYearService
    {
        Task<IEnumerable<FiscalYearDto>> GetAllAsync();
        Task<FiscalYearDto> GetByIdAsync(int id);
        Task<FiscalYearDto> CreateAsync(FiscalYearDto fiscalYearDto);
        Task<bool> UpdateAsync(FiscalYearDto fiscalYearDto);
        Task<bool> DeleteAsync(int id);
    }
}
