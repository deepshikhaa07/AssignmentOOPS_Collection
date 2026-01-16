using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class InvalidBasicException : Exception
    {
        public InvalidBasicException(string message) : base(message) { }
    }
}
