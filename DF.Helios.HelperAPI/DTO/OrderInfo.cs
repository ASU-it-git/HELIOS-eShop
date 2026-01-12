using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class OrderInfo
    {
        public string Status { get; set; }
        public DateTime? ExpeditionDate { get; set; }
        public string OrderEshopId {get;set;}
    }
}