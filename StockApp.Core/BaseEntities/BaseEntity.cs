using StockApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.BaseEntities
{
   public abstract class BaseEntity
    {
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        //silme işlemi yapıldığında incactive atarız ve nezaman silmiş tarihine bakabiliriz.
        public DateTime? DeletedDate { get; set; } 

        //yani eklenen nesnenin aktif olduğunu otomatik belirtmesi.
        public EntityStatus Status { get; set; } = EntityStatus.Active;

        //statuste inaktifse aktife çekme metodunu yaptık..
        //aktife çevirdikten sonra tekrardan tarih atsın..
        //yani direkt aktife çekme metodu
        public void MarkAsActive()
        {
            if (Status==EntityStatus.Inacvite)
            {
                Status = EntityStatus.Active;
                CreatedDate = DateTime.Now;
            }
        }
        //burda da tam tersini yaptık.
        public void MarkAsInActive()
        {
            if (Status==EntityStatus.Active)
            {
                Status = EntityStatus.Inacvite;
                DeletedDate = DateTime.Now;
            }
        }

    }
}
