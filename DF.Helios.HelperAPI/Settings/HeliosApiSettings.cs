using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Settings
{
    public class HeliosApiSettings
    {
        public string BaseUrl { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string DbName { get; set; }

        public string TokenEndpoint { get; set; }
    }
}