using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.DTOs
{
   public class SaleDTO
    {
        public string ProductName { get; set; }
        public string CustomerName { get; set; }
        public int Id { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }

        public DateTime SaleDate { get; set; }


    }
}
