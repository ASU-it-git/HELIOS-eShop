using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DF.Helios.HelperAPI.BL;
using DF.Helios.Integration.BL;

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

        [HeliosName("TabPohybyZbozi.ZamknoutCenu")]
        public bool LockPrine { get { return true; } }

        /// <summary>
        /// Line item discount in decimal format, 0.10 for 10% (original price 50, result price in PriceWithoutVAT 45)
        /// </summary>
        [HeliosName("TabPohybyZbozi.SlevaZboKmen")]
        public decimal Discount { get; set; }

        [HeliosName("TabPohybyZbozi.NastaveniSlevaZboKmen")]
        public int DiscountType { get; set; } = 2;

        /// <summary>
        /// Helios Field Cena pro partnerskou DB
        /// </summary>
        [HeliosName("TabPohybyZbozi._CenaProPartnerskouDB")]
        public decimal PartnerPrice { get; set; } = 2;

        [HeliosName("TabPohybyZbozi.TerminSlevaProc")]
        public decimal TemporaryDiscountPercent { get; set; } = 0;
        [HeliosName("TabPohybyZbozi.SlevaCastka")]
        public decimal DiscountAmount { get; set; } = 0;
    }
}