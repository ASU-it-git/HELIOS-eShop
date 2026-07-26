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
        public int? DiscountId { get; set; }

        public string? DefaultPayment { get; set; }

        public string NPOrder { get; set; }

        public bool NPSummaryFlag { get; set; }

        public bool NPMode { get; set; }
    }
}