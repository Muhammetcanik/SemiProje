using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.Exceptions
{
    public abstract class CoreException : Exception
    {
        //belki burda log tutmak isteriz. hata fırlatma dışında
        //hangi tarihte nasıl bir hata aldık gibi operasyonları yapmak için özelleştirdik. Abstract o yüzden yaptık
        protected CoreException(string message) : base(message)
        {
            
                
        }

    }
}
