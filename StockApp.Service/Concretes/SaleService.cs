using StockApp.Core.Entities;
using StockApp.Repo.UnitOfWorks;
using StockApp.Service.DTOs;
using StockApp.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.Concretes
{
    public class SaleService : ISaleService
    {
        //coredeki salerepoya bak kesin ordakilere ilerleyeceğiz

        private readonly IUnitOfWork _unitOfWork;

        public SaleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Add(SaleCreateDTO saleDto)
        {
            if (saleDto is not null)
            {
                _unitOfWork.SaleRepo.Add(new Sale { ProductId = saleDto.ProductId, CustomerId = saleDto.CustomerId, Price = saleDto.Price, Quantity = saleDto.Quantity, SaleDate = saleDto.SaleDate });

                //burda stoktan düştükten sonra güncellemesi için metot yaptık
                var product = _unitOfWork.ProductRepo.GetById(saleDto.ProductId);
                product.DecreaseStock(saleDto.Quantity);
                _unitOfWork.ProductRepo.Update(product);
            }
            else
            {
                throw new Exception("Satış bilgileri eksik veya yetersiz");
            }
        }

        public IEnumerable<SaleDTO> GetAll()
        {
            var sales = _unitOfWork.SaleRepo.GetSalesWithDetails();
            return sales.Select(s => new SaleDTO { Id = s.Id, ProductName = s.Product.Name, CustomerName = s.Customer.FullName, Price = s.Price, Quantity = s.Quantity, SaleDate = s.SaleDate, TotalPrice = s.TotalPrice });
        }

        public IEnumerable<SaleDTO> GetAllByCustomerId(int cusId)
        {
            var sales = _unitOfWork.SaleRepo.GetSalesByCustomerId(cusId);
            return sales.Select(s => new SaleDTO { Id = s.Id, ProductName = s.Product.Name, CustomerName = s.Customer.FullName, Price = s.Price, Quantity = s.Quantity, SaleDate = s.SaleDate, TotalPrice = s.TotalPrice });
        }
    }
}
