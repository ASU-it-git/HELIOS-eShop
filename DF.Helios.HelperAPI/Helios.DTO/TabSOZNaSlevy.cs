using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabSOZNaSlevy
    {
        [JsonPropertyName("TabSOZNaSlevy.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabSOZNaSlevy.IDSozNa")]
        public int IDParent
        {
            get; set;
        }
        [JsonPropertyName("TabSOZNaSlevy.Sleva")]
        public decimal? DiscountValue
        {
            get; set;
        }
    }
}