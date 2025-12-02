using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DF.Helios.HelperAPI.BL;

namespace DF.Helios.HelperAPI.DTO
{
    /// <summary>
    /// Single item on order
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Helios product id
        /// </summary>       
        public int ProductId { get; set; }
        /// <summary>
        /// Amount in basket
        /// </summary>
        [HeliosName("TabPohybyZbozi.Mnozstvi")]
        public int Amount { get; set; }

        /// <summary>
        /// Total line price without vat and with discount if applicable - it's not unit price
        /// </summary>
        [HeliosName("TabPohybyZbozi.PrimarniCena")]
        public decimal PriceWithoutVAT { get; set; }

        /// <summary>
        /// VAT rate for line item - 21,5,10,0
        /// </summary>
        [HeliosName("TabPohybyZbozi.SazbaDPH")]
        public decimal VatRate { get; set; }

        /// <summary>
        /// Line item discount in decimal format, 0.10 for 10% (original price 50, result price in PriceWithoutVAT 45)
        /// </summary>
        public decimal Discount { get; set; }
    }
}