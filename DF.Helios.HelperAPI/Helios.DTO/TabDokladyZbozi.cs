using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabDokladyZbozi
    {
        [JsonPropertyName("TabDokladyZbozi.PopisDodavky")]
        public string? Description {get;set;}

        [JsonPropertyName("TabDokladyZbozi.NavaznaObjednavka")]
        public string EshopOrderId {get;set;}

        [JsonPropertyName("TabDokladyZbozi.TerminDodavkyVydej")]
        public string? DeliveryDateRaw {get;set;}
    }
}