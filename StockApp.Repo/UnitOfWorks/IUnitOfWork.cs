using StockApp.Repo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable // kullanılmayan nesneleri belli bi zaman sonra öldürmeye yarar.
    {
        //burda tüm repoları toplamak için bunu yaptık
        IProductRepo ProductRepo { get; }
        ICustomerRepo CustomerRepo { get; }
        ICategoryRepo CategoryRepo { get; }
        ISaleRepo SaleRepo { get; }


    }
}
