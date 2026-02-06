using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class PriceDto
    {
        public string PriceWithoutVAT { get; set; }
        public decimal PriceCZK { get; set; }
        public decimal PriceLevelID { get; set; }
        public int ID { get; set; }
        public string PriceLevelName { get; set; }

        public decimal? DiscountAmount { get; set; }

        /// <summary>
        /// Temporary discounts for product
        /// </summary>
        public List<TemporaryPricesDto> TemporaryPrices { get; set; } = new List<TemporaryPricesDto>();
    }
}