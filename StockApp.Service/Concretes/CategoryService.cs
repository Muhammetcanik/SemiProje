using StockApp.Core.Entities;
using StockApp.Core.Enums;
using StockApp.Repo.UnitOfWorks;
using StockApp.Service.DTOs;
using StockApp.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Service.Concretes
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Add(string name)
        {
            var cat = new Category(name);
            bool result = _unitOfWork.CategoryRepo.Add(cat);

            if (!result)
                throw new Exception("Category eklenemedi!");
        }

        public void Delete(int id, bool softDelete = true)
        {
            if (softDelete)
            {
                bool result = _unitOfWork.CategoryRepo.SoftDelete(id);

                if (!result)
                    throw new Exception("Category soft silenemedi!");
            }
            else
            {
                bool result = _unitOfWork.CategoryRepo.Delete(id);

                if (!result)
                    throw new Exception("Category silenemedi!");
            }
        }

        public IEnumerable<CategoryDTO> GetAll()
        {
            var cats = _unitOfWork.CategoryRepo.GetAll(SoftDelete:false);

            if (cats is not null)
                return cats.Select(c => new CategoryDTO { Id = c.Id, Name = c.Name });
            else
                throw new Exception("Henüz hiç bir kategory yok!");
        }

        public IEnumerable<CategoryDTO> GetAllActive()
        {
            var cats = _unitOfWork.CategoryRepo.GetAll();

            if (cats is not null)
                return cats.Select(c => new CategoryDTO { Id = c.Id, Name = c.Name });
            else
                throw new Exception("Henüz hiç bir kategory yok!");
        }

        public IEnumerable<CategoryDTO> GetAllInactive()
        {
            // burda kendi yaptığımız findcondition koşulumuzu çağaırarak sadece inactive olanları getirdik
            //burda softdalet parametresini false yapmayaı unutmamalıyız
            var cats = _unitOfWork.CategoryRepo.FindCondition(x => x.Status == EntityStatus.Inacvite,SoftDelete:false);
            if (cats is not null)
            
                return cats.Select(c => new CategoryDTO { Id = c.Id, Name = c.Name });
            
            else
                throw new Exception("Henüz hiç bir kategory yok!");

        }

        public CategoryDTO? GetById(int id)
        {
            var cat = _unitOfWork.CategoryRepo.GetById(id);

            if (cat is not null)
                return new CategoryDTO { Id = cat.Id, Name = cat.Name };
            else
                throw new Exception($"{id}'ye ait kategori bulunamadı!");
        }

        public void Return(int id)
        {
            var cat = _unitOfWork.CategoryRepo.GetById(id,SoftDelete:false);
            if (cat is not null)
            {
                cat.MarkAsActive(); // bu metodumuz ile sildiğimiz veriyi geri alıyoruz.
                                    //bu metodu daha basede ilk başta core de yaptık
                var result = _unitOfWork.CategoryRepo.Update(cat);
                if (!result)
                    throw new Exception("Kategori Aktif Edilemedi");
            }
            else
            {
                throw new Exception($"Kategori {id} bulunamadı...");
            }
            
        }

        public void Update(int id, string newName)
        {
            var cat = _unitOfWork.CategoryRepo.GetById(id);

            if (cat is null)
                throw new Exception($"{id}'ye ait kategori bulunamadı!");

            cat.Name = newName;
            var result = _unitOfWork.CategoryRepo.Update(cat);

            if (!result)
                throw new Exception("Category güncellenemedi!");
        }
    }
}
