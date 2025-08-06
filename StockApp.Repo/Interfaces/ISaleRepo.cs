using StockApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.Interfaces
{
    public interface ISaleRepo : IGenericRepo<Sale>
    {
        IEnumerable<Sale> GetSalesWithDetails();

        IEnumerable<Sale> GetSalesByCustomerId(int customerId);

    }
}
