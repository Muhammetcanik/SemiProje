using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.DTOs
{
    public class CustomerDTO
    {
        //Burda müşterinin yani kullanıcının göreceği şeyleri yazarız.
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }
    }
}
