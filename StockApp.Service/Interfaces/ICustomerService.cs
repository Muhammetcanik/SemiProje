using StockApp.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.Interfaces
{
   public interface ICustomerService
    {
        //void add içerisi kalabalık olucaktı name last name email tek tek isteyecekti.
        //biz customercreatedto oluşturduk orda istedik hepsini
        public void Add(CustomerCreateDTO customerDTO);
        IEnumerable<CustomerDTO> GetAll();
    }
}
