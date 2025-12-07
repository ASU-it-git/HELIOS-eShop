using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Settings
{
    public class HeliosApiSettings
    {
        public required string BaseUrl { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required string DbName { get; set; }

        public required string TokenEndpoint { get; set; }

        public required string FileBaseUnc { get; set; }
    }
}