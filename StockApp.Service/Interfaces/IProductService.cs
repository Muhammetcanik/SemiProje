using StockApp.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.Interfaces
{
  public  interface IProductService
    {
        IEnumerable<ProductDTO> GetAll(); // prodakları normal getiren DTO ile aldık
        IEnumerable<ProductWithCatDTO> GetAllWithCategory(); // Prodak ve categorileri birlikte getiren DTO ile getirdik.

        IEnumerable<ProductDTO> GetByStock(int stock); // paremetreli verdik stok ile getir diye

        void Add(ProductCreateDTO productCreateDTO);



    }
}
