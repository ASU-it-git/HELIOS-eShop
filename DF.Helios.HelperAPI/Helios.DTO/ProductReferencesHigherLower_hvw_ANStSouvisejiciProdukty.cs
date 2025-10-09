using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class ProductReferencesHigherLower_hvw_ANStSouvisejiciProdukty
    {

        [JsonPropertyName("hvw_ANStSouvisejiciProdukty.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStSouvisejiciProdukty.vyssi")]
        public int HigherProductId
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStSouvisejiciProdukty.nizsi")]
        public int LowerProductId
        {
            get; set;
        }
    }
}