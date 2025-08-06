using Microsoft.EntityFrameworkCore;
using StockApp.Core.BaseEntities;
using StockApp.Core.Enums;
using StockApp.Repo.Contexts;
using StockApp.Repo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.Concretes
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {

        //Igeneric oluştuduk daha sonra concretes ile reposunu oluşturduk.

        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbset; // datayı çekmek için kullanırız.
        // dbset yaptık ekleme silme güncelleme gibi yerlerde _context.product.add yapmak yerine daha kısa olarak
        //dbset.add(entity) yazarak bitiririz T zaten eklemek istediğimiz yeri alacak.

        public GenericRepo(AppDbContext context)
        {
            _context = context;
            _dbset = _context.Set<T>();
        }
        public bool Add(T entity)
        {
            _dbset.Add(entity);
            return _context.SaveChanges() > 0 ? true : false;
            
        }

        public bool Delete(int id)
        {
            var entity = GetById(id,SoftDelete:false);
            _dbset.Remove(entity);
            return _context.SaveChanges() > 0 ? true : false;
        }

        public IEnumerable<T> FindCondition(Expression<Func<T, bool>> predicate, bool isTrack = true, bool SoftDelete = true)
        {
            IQueryable<T> query = _dbset; 
            if (SoftDelete)

                query = query.Where(x => x.Status == EntityStatus.Active);

            if (!isTrack)
               query = query.AsNoTracking();

            return query.Where(predicate).ToList();
        }

        public T? FirstOrDefault(Expression<Func<T, bool>> predicate, bool SoftDelete = true)
        {
            if (SoftDelete)
               return _dbset.Where(x => x.Status == EntityStatus.Active).FirstOrDefault(predicate);

            return _dbset.FirstOrDefault(predicate);    
        }

        public T? GetById(int Id, bool SoftDelete = true)
        {
            if (SoftDelete)
            {
                //Id bulmam yeterli değil hemn ıd hemde aktif olaranları
                return _dbset.FirstOrDefault(x => x.Id == Id && x.Status == EntityStatus.Active);
            }
            else
            {
                //eger aktif olmayanları işaretlersek sadece ıd olanı getiririz.
                //yani softDelete false olursa
                return _dbset.Find(Id);
            }
        }

        public IEnumerable<T> GetAll(bool isTrack = true, bool SoftDelete = true)
        {
            //paremetremize göre koşulumuzu getiriyor.
            //koşulumu database atmak istiyorum o yüzden IQueryable kullanıcaz
            //burda select*from product çağırdım örnek verilirse
            IQueryable<T> query = _dbset; // eger tolist ekleseydik sonuna database göndermiş olucaktık.
            if (SoftDelete)
            
                query = query.Where(x => x.Status == EntityStatus.Active);
            
            if (!isTrack)
            
                //traklamıcaksak bu koşulla çağıracağız
                query = query.AsNoTracking();

            //eger is track true softdelete false seçildi hiç birine girmeyecek bu koşulu çalıştıracak diğerleride tam tersleri
            return query.ToList();
            
            
        }

        public bool SoftDelete(int id)
        {
            var entity = GetById(id);
            entity.MarkAsInActive();
            return _context.SaveChanges() > 0 ? true : false;
        }

        public bool Update(T entity)
        {
            _dbset.Update(entity);
            return _context.SaveChanges() > 0 ? true : false;
        }
    }
}
