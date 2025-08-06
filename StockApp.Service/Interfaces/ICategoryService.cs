using StockApp.Core.Entities;
using StockApp.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.Interfaces
{
  public interface ICategoryService
    {

        //burda kullanıcının işine yarayacağı özellikleri getireceğiz
        //son kullanıcıyı düşünerek senorya yapıyoruz

        IEnumerable<CategoryDTO> GetAll(); // tüm kategoriyi getir
        IEnumerable<CategoryDTO> GetAllActive(); // aktif kategorileri getir

        IEnumerable<CategoryDTO> GetAllInactive();
        CategoryDTO? GetById(int id);
        void Add(string name);
        void Update(int id, string newName);
        void Delete(int id, bool softDelete = true);

        void Return(int id);


    }
}
