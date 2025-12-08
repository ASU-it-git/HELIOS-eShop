using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabNCTermin
    {        
        [JsonPropertyName("hvw_TabNCTermin.IDNC")]
        public int PriceLevelId
        {
            get; set;
        }

        [JsonPropertyName("hvw_TabNCTermin.IDTS")]
        public int DiscountDefinitionId
        {
            get; set;
        }
    }
}