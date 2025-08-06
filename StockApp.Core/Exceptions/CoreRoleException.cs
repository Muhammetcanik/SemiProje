using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core.Exceptions
{
    public class CoreRoleException : CoreException
    {
        public CoreRoleException(string message,string ruleName) : base($"Rule Name : [{ruleName}] - {message} at {DateTime.Now}")
        {
        }
    }
}
