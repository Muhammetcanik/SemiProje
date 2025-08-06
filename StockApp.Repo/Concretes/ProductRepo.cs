using Microsoft.EntityFrameworkCore;
using StockApp.Core.Entities;
using StockApp.Repo.Contexts;
using StockApp.Repo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.Concretes
{
    public class ProductRepo : GenericRepo<Product>, IProductRepo
    {
        public ProductRepo(AppDbContext context) : base(context)
        {
        }

        //ilk GenericRepo dan kalıtım aldık product olarak olarak getirmesi için.
        //daha sonra açtığımız Iproductrepo özel metotlarımızı getiririz.
        public IEnumerable<Product> GetLowStockProduct(int threshold = 5)
        {
            //GenericRepoda product olarak yaptık çünkü burda kullanabilmemiz için
            //burda stoğu 5 den küçük olanları getir metodu
            return _context.Products.Where(p => p.Stock <= threshold).ToList();
        }

        public IEnumerable<Product> GetProductsWithCategory()
        {
            return _context.Products.Include(c => c.Category).ToList();
        }
    }
}
