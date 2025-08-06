using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.DTOs
{
   public class CustomerCreateDTO
    {
       // bunları burda oluşturup category servicede çağırırız
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

    }
}
