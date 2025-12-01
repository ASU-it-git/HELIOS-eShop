using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class OrderStatus
    {
        public int OrderID { get; set; }
        public string? EshopOrderId { get; set; }

        public string OrderStatusCode { get; set; }
    }
}