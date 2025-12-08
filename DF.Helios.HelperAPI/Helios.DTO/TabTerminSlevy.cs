using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabTerminSlevy
    {
        [JsonPropertyName("TabTerminSlevy.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabTerminSlevy.UpravaCeny")]
        public int DiscountPercent
        {
            get; set;
        }
    }
}