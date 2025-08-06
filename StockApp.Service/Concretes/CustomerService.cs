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
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void Add(CustomerCreateDTO customerDTO)
        {
            if (customerDTO is not null)
            {
               var customer = new Customer(customerDTO.FirstName, customerDTO.LastName, customerDTO.Email);
               var result = _unitOfWork.CustomerRepo.Add(customer);
                if (!result)
                {
                    throw new Exception("Müşteri kayıt edilemedi");
                }
            }
            else
            {
                throw new Exception("müşteri bilgilerini eksik girdiniz");
            }
            

        }

        public IEnumerable<CustomerDTO> GetAll()
        {
            var customers = _unitOfWork.CustomerRepo.GetAll();
            if (customers is not null)
            {
                return customers.Select(c => new CustomerDTO { Id = c.Id, FullName = c.FullName, Email = c.Email });

            }
            else
            {
                throw new Exception("Henüz müşteri bulunamadı");
            }
        }
    }
}
