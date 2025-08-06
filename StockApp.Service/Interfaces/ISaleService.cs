using StockApp.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.Interfaces
{
   public interface ISaleService
    {
        IEnumerable<SaleDTO> GetAll();
        IEnumerable<SaleDTO> GetAllByCustomerId(int cusId);

        void Add(SaleCreateDTO saleDto);

    }
}
