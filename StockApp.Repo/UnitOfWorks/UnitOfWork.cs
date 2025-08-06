using StockApp.Repo.Concretes;
using StockApp.Repo.Contexts;
using StockApp.Repo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        //interfacede ki interfacelerimizi kullandık.

        private readonly Lazy<IProductRepo> _productRepo;
        private readonly Lazy<ICustomerRepo> _customerRepo;
        private readonly Lazy<ICategoryRepo> _categoryRepo;
        private readonly Lazy<ISaleRepo> _saleRepo;

        public UnitOfWork(AppDbContext context)
        {
            //bunu yaparak hazır olarak bellekte tutuyoruz.
            //çağırdığımızda çalışıyor.
            _context = context;

            _productRepo = new Lazy<IProductRepo>(() => new ProductRepo(_context));
            _customerRepo = new Lazy<ICustomerRepo>(() => new CustomerRepo(_context));
            _categoryRepo = new Lazy<ICategoryRepo>(() => new CategoryRepo(_context));
            _saleRepo = new Lazy<ISaleRepo>(() => new SaleRepo(_context));
        }

        public IProductRepo ProductRepo => _productRepo.Value;

        public ICustomerRepo CustomerRepo => _customerRepo.Value;

        public ICategoryRepo CategoryRepo => _categoryRepo.Value;

        public ISaleRepo SaleRepo => _saleRepo.Value;

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
