using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    /// <summary>
    /// Payload for updating customer
    /// </summary>
    public class UpdateCustomerDto
    {        
        public Address? BillingAddress { get; set; }
        public Address? ShippingAddress { get; set; }

        public string? FirmName { get; set; }

        public string? IC { get; set; }
        public string? DIC { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? TitleBefore { get; set; }
        public string? TitleAfter { get; set; } 

        public string? Phone { get; set; }
        public string? Email { get; set; }


    }
}