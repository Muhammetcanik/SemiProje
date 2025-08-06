using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.DTOs
{
   public class CategoryDTO
    {
        //ben kullanıcının bunları görmesini istediğim için DTO oluşturduk
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
