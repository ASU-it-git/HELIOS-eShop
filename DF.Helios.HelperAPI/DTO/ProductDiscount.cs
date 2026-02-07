using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class ProductDiscount
    {
        public int? PriceLevelId { get; set; }
        public int DiscountId { get; set; }
        public decimal? DiscountAmount { get; set; }
    }
}