using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.BO
{
    /// <summary>
    /// Business object for request with username and password
    /// </summary>
    /// <param name="Username">username</param>
    /// <param name="Password">password</param>
    public record LoginRequest(string Username, string Password);
}