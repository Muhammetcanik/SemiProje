using StockApp.Core.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.Entities
{
    public class Category : BaseEntity
    {

        public Category()
        {
                
        }

        public Category(string name)
        {
            Name = name;
        }

        public string Name { get; set; } = null!;

        //her katagorinin birden fazla prodagı olabilir.
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
