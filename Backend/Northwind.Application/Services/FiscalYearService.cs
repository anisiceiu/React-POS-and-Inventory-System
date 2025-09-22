using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Services
{
    public class FiscalYearService : IFiscalYearService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FiscalYearService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<IEnumerable<FiscalYearDto>> GetAllAsync()
        {
            var fiscalYears = await _unitOfWork.FiscalYearRepository.GetAllAsync();

            return fiscalYears.Select(fy => new FiscalYearDto
            {
                FiscalYearId = fy.FiscalYearId,
                Name = fy.Name,
                StartDate = fy.StartDate,
                EndDate = fy.EndDate,
                IsCurrent = fy.IsCurrent
            })
                .ToList();
        }

        public async Task<FiscalYearDto> GetByIdAsync(int id)
        {
            var fy = await _unitOfWork.FiscalYearRepository.FindByCondition(c=> c.FiscalYearId == id,false).FirstOrDefaultAsync();
            if (fy == null) return null;

            return new FiscalYearDto
            {
                FiscalYearId = fy.FiscalYearId,
                Name = fy.Name,
                StartDate = fy.StartDate,
                EndDate = fy.EndDate,
                IsCurrent = fy.IsCurrent
            };
        }

        public async Task<FiscalYearDto> CreateAsync(FiscalYearDto dto)
        {
            // Ensure only one fiscal year is current
            if (dto.IsCurrent)
            {
                var currentFy = await _unitOfWork.FiscalYearRepository.FindByCondition(f => f.IsCurrent,false).FirstOrDefaultAsync();
                if (currentFy != null)
                {
                    currentFy.IsCurrent = false;
                }
            }

            var fy = new FiscalYear
            {
                Name = dto.Name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsCurrent = dto.IsCurrent
            };

            await _unitOfWork.FiscalYearRepository.AddAsync(fy);
            await _unitOfWork.SaveChangesAsync();

            dto.FiscalYearId = fy.FiscalYearId;
            return dto;
        }

        public async Task<bool> UpdateAsync(FiscalYearDto dto)
        {
            var fy = await _unitOfWork.FiscalYearRepository.FindByCondition(d=> dto.FiscalYearId == d.FiscalYearId,false).FirstOrDefaultAsync();
            if (fy == null) return false;

            if (dto.IsCurrent && !fy.IsCurrent)
            {
                // Unset other current fiscal year
                var currentFy = await _unitOfWork.FiscalYearRepository.FindByCondition(f => f.IsCurrent,false).FirstOrDefaultAsync();
                if (currentFy != null && currentFy.FiscalYearId != fy.FiscalYearId)
                {
                    currentFy.IsCurrent = false;
                }
            }

            fy.Name = dto.Name;
            fy.StartDate = dto.StartDate;
            fy.EndDate = dto.EndDate;
            fy.IsCurrent = dto.IsCurrent;

            await _unitOfWork.FiscalYearRepository.UpdateAsync(fy);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var fy = await _unitOfWork.FiscalYearRepository.FindByCondition(d => id == d.FiscalYearId, false).FirstOrDefaultAsync(); 

            if (fy == null) return false;

            await _unitOfWork.FiscalYearRepository.DeleteAsync(fy);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
