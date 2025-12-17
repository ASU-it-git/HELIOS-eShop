using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class UserChange
    {
        [JsonPropertyName("TabCisOrg.CisloOrg")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabCisOrg.CenovaUroven")]
        public int? PriceLevel
        {
            get; set;
        }

        [JsonPropertyName("TabCisOrg.IDSOZsleva")]
        public int? Discount { get; set; }

        [JsonPropertyName("TabCisOrg.FormaUhrady")]
        public string? DefaultPayment { get; set; }
    }
}