using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class ParameterReferences_hvw_ANStVarianty
    {
        [JsonPropertyName("hvw_ANStVarianty.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStVarianty.vyssi")]
        public int HigherProductId
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStVarianty.nizsi")]
        public int LowerProductId
        {
            get; set;
        }
        [JsonPropertyName("hvw_ANStVarianty.IDParametr")]
        public int? ParameterId
        {
            get; set;
        }
    }
}