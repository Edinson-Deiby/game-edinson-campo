using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Application.Exceptions
{

    public class InfrastructureException : Exception
    {
        public InfrastructureException(string message) : base(message) { }
        public InfrastructureException(string message, Exception innerException)
            : base(message, innerException) { }
    }

}
