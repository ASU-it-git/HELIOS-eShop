using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class Address
    {
        public string City { get; set; }
        public string Street { get; set; }

        public string BuildingNumber { get; set; }
        public string OrientationNumber { get; set; }

        public string ZIP { get; set; }
        public string CountryIsoCode { get; set; }
    }
}