using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class TabDosleObjH02
    {
        [JsonPropertyName("TabDosleObjH02.ID")]
        public int OrderID { get; set; }
        [JsonPropertyName("TabDosleObjH02.ExterniCislo")]
        public string? EshopOrderId { get; set; }
        [JsonPropertyName("TabDosleObjH02.StavKryti")]
        public int OrderStatusCode { get; set; }
    }
}