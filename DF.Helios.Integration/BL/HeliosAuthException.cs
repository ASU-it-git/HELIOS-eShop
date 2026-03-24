using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.Integration.BL
{
    public class HeliosAuthException : Exception
    {
        public HeliosAuthException(string message) : base(message: message) { }
    }
}