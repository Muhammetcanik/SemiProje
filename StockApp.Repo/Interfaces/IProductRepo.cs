using StockApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.Interfaces
{
    public interface IProductRepo : IGenericRepo<Product>
    {
        //product generic oluşturduk ve kalıtım aldık.
        //sonra kendi özelliklerimizi ekledik.
        IEnumerable<Product> GetProductsWithCategory();

        //stok 5 olanları getir. 5 i default olarak yaptık
        IEnumerable<Product> GetLowStockProduct(int threshold = 5);

    }
}
