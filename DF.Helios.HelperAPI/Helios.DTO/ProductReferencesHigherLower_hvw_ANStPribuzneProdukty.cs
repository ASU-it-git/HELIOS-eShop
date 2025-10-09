using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class ProductReferencesHigherLower_hvw_ANStPribuzneProdukty
    {

        [JsonPropertyName("hvw_ANStPribuzneProdukty.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStPribuzneProdukty.vyssi")]
        public int HigherProductId
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStPribuzneProdukty.nizsi")]
        public int LowerProductId
        {
            get; set;
        }
    }
}