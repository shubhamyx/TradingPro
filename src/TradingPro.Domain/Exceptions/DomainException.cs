using System;
using System.Collections.Generic;
using System.Text;

namespace TradingPro.Domain.Exceptions
{
    public class DomainException : Exception 
    {
        public DomainException(string message) : base(message)
        {

        }
    }
}
