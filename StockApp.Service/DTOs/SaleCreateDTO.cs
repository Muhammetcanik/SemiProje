using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.DTOs
{
   public class SaleCreateDTO
    {
        public int ProductId { get; set; }

        public int CustomerId { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public DateTime SaleDate { get; set; }


    }
}
