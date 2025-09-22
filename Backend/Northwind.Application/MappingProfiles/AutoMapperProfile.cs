using AutoMapper;
using Northwind.Application.DTOs;
using Northwind.Core.Entities;
using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.MappingProfiles
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Supplier, SupplierDto>().ReverseMap();
            CreateMap<Customer, CustomerDto>().ReverseMap();
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<Shipper, ShipperDto>().ReverseMap();
            CreateMap<Territory, TerritoryDto>().ReverseMap();
            CreateMap<SaleDto, Sale>().ReverseMap();
            CreateMap<SaleDetailDto, SaleDetail>().ReverseMap();
            CreateMap<PaymentDto, Payment>().ReverseMap();
            CreateMap<PurchaseDto, Purchase>().ReverseMap();
            CreateMap<PurchaseDetailDto, PurchaseDetail>().ReverseMap();
            CreateMap<FinancialAccountDto, Account>().ReverseMap();
            CreateMap<FiscalYear, FiscalYearDto>().ReverseMap();
        }
    }
}
