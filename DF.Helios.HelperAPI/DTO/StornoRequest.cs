using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class StornoRequest
    {
        /// <summary>
        /// Order ID assigned by eshop
        /// </summary>
        public string EshopID { get; set; }
        /// <summary>
        /// True if we are canceling already paid order
        /// </summary>
        public bool WasPaidOrder { get; set; }
    }
}