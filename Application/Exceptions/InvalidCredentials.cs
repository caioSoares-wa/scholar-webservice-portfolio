using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class InvalidCredentials : Exception
    {
        public InvalidCredentials(string message) : base(message)  { }
    }
}
