using StockApp.Core.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Repo.Interfaces
{
    public interface IGenericRepo<T> where T : BaseEntity
    {
        //ilk olarak sözleşmenin şartlarını yapıyoruz burda.

        //trucklama yani takip olsun mu olmasın mı bunu yapmak istedik default olarak true yaptık.
        //silme işleminde de aynı şeyi yaptık.pasif ürünlerde gelsin mi yoksa gelmesin mi gibi.
        //dokunmazsak buna trucklayarak getir aktif olanları getir.
        IEnumerable<T> GetAll(bool isTrack=true, bool SoftDelete=true);
        T? GetById(int Id, bool SoftDelete = true);

        //kendi koşullu datamızı isteyeceğimiz zaman bu metodu kullanıcaz.
        IEnumerable<T> FindCondition(Expression<Func<T, bool>> predicate, bool isTrack = true, bool SoftDelete = true);

        T? FirstOrDefault(Expression<Func<T, bool>> predicate, bool SoftDelete = true);

        bool Add(T entity);

        bool Update(T entity);

        bool Delete(int id); // Fiziksel silme.

        bool SoftDelete(int id); // Mantıksal silme.


    }
}
