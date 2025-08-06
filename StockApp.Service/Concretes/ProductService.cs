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
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Add(ProductCreateDTO productCreateDTO)
        {
            if (productCreateDTO is not null)
            {
                _unitOfWork.ProductRepo.Add(new Product(productCreateDTO.Name, productCreateDTO.Stock, productCreateDTO.UnitPrice, productCreateDTO.CatId));
            }
            else
            {
                throw new Exception("Eksik ve yetersiz bilgi");
            }
        }

        public IEnumerable<ProductDTO> GetAll()
        {
            var products = _unitOfWork.ProductRepo.GetAll();
            return products.Select(p => new ProductDTO { Id = p.Id, Name = p.Name, Stock = p.Stock, UnitPrice = p.UnitPrice });
        }

        public IEnumerable<ProductWithCatDTO> GetAllWithCategory()
        {
            var products = _unitOfWork.ProductRepo.GetProductsWithCategory(); //bu metodu repoda Iproduct içerisinde yaptık
            //cağırırken selct ile include kullandığımız için category p.category.name olarak çağırdık...
            return products.Select(p => new ProductWithCatDTO { Id = p.Id, Name = p.Name, Stock = p.Stock, UnitPrice = p.UnitPrice, CategoryName = p.Category.Name });
        }

        public IEnumerable<ProductDTO> GetByStock(int stock)
        {
            var products = _unitOfWork.ProductRepo.GetLowStockProduct(stock);
            return products.Select(p => new ProductDTO { Id = p.Id, Name = p.Name, Stock = p.Stock, UnitPrice = p.UnitPrice });
        }
    }
}
