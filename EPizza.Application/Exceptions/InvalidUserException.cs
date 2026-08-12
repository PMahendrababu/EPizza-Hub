using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Application.Exceptions
{
    public class InvalidUserException : Exception
    {
        public InvalidUserException(string message) : base(message)
        {
            
        }
    }
}


// ado.net
