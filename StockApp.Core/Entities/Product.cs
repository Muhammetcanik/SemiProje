using StockApp.Core.BaseEntities;
using StockApp.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.Entities
{
    public class Product : BaseEntity
    {
        private int stock;
        private decimal unitPrice;

        public Product()
        {
                
        }

        public Product(string name, int stock ,decimal unitPrice,int catId)
        {
            Name = name;
            Stock = stock;
            UnitPrice = unitPrice;
            CategoryId = catId;

                
        }
        public string Name { get; set; } = null!; // kesinlikle boş geçilemez.

        public int Stock 
        {
            get { return stock; }

            set
            {
                if (value>=0)
                {
                    stock = value;
                }
                else
                {
                    //burda özelleştirdiğimiz hata kodumuz da bizden bir mesaj ve hangi prodakta hata olduğunu belirtiriz.
                    throw new CoreValidationException("Stok sıfırdan küçük olamaz", Name);
                }
                
            
            
            }
        
        }

        public decimal UnitPrice 
        { 
            get { return unitPrice; }
            set
            {
                if (value>0)
                {
                    unitPrice = value;
                }
                else
                {
                    throw new CoreValidationException("Fiyat sıfırdan küçük olamaz", Name);
                }
            }
        
        }

        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }

        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();


        public void IncreaseStock(int amount)
        {
            stock += amount;
        }

        public void DecreaseStock(int amount)
        {
            if (amount>stock)
            {
                throw new CoreRoleException("Stok Kontrol", "Girilen miktar stoktan büyük olamaz");
            }
            else
            {
                stock -= amount;
            }
           
        }



    }
}
