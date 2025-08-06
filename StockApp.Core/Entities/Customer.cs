using StockApp.Core.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.Entities
{
    public class Customer : BaseEntity
    {

        private string firstName;
        private string lastName;

        public Customer()
        {
                
        }

        public Customer(string firstName , string lastName , string email )
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }
        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName 
        {
            get { return lastName; }
            set { lastName = value; }
        
        }

        //fullname sadece okunabilir yaptık.    
        public string FullName => firstName + " " + lastName;

        public string Email { get; set; }

        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    }
}
