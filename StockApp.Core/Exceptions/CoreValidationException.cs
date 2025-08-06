using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.Exceptions
{
    public class CoreValidationException : CoreException
    {
        public string ProductName { get; set; }
        //coreExceptiondan kalıtım aldık o da exceptiondan kalıtım aldı

        //burda kendi özel hata kodumuzu yazdık.
        //şu prodak isimili yerde şu hatayı aldık şu tarihte gibi...
        public CoreValidationException(string message,string productName) : base($"Product Name : [{productName}] - {message} at {DateTime.Now}")
        {
            ProductName = productName;

        }
    }
}
