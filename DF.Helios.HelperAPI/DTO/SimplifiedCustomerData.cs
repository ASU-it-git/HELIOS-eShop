using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class SimplifiedCustomerData
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FirmName { get; set; }

        public string? IC { get; set; }
        public string? DIC { get; set; }

        public string? Phone {get;set;}
        public string? Email {get;set;}
        
    }
}