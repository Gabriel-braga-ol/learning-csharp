using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Excecao.Entities.Exceptions
{
    class DomainException : ApplicationException
    {
        public DomainException(string message) : base(message)
        {
        }
    }
}
