using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabSortiment
    {
       

        [JsonPropertyName("TabSortiment.ID")]
        public int ID { get; set; }
        [JsonPropertyName("TabSortiment.IDNadrazene")]
        public int? ParentId { get; set; }


        [JsonPropertyName("TabSortiment.K1")]

        public string? K1 { get; set; }
        [JsonPropertyName("TabSortiment.K2")]

        public string? K2 { get; set; }
        [JsonPropertyName("TabSortiment.K3")]

        public string? K3 { get; set; }
        [JsonPropertyName("TabSortiment.K4")]

        public string? K4 { get; set; }
        [JsonPropertyName("TabSortiment.K5")]

        public string? K5 { get; set; }
        [JsonPropertyName("TabSortiment.Nazev")]

        public string Name { get; set; }
    }
}