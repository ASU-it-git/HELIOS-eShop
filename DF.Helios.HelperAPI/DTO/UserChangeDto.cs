using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class UserChangeDto
    {
        public int ID { get; set; }
        public int? PriceLevel { get; set; }
        public decimal? Discount { get; set; }
    }
}