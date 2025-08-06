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
    public class SaleRepo : GenericRepo<Sale>, ISaleRepo
    {
        public SaleRepo(AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Sale> GetSalesByCustomerId(int customerId)
        {

            return _context.Sales
                .Where(s => s.CustomerId == customerId)
                .Include(s => s.Product)
                .ToList();
        }

        public IEnumerable<Sale> GetSalesWithDetails()
        {
           return _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .ToList();
        }
    }
}
