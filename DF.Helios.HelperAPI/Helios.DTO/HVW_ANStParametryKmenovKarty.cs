using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class HVW_ANStParametryKmenovKarty
    {
        [JsonPropertyName("hvw_ANStParametryKmenovKarty.Parametr")]
        public string? Parametr { get; set; }

        [JsonPropertyName("hvw_ANStParametryKmenovKarty.ID")]
        public int ID
        {
            get; set;
        }
    }
}