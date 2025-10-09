using System.Text.Json.Serialization;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabCisNC
    {
        [JsonPropertyName("TabCisNC.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabCisNC.Nazev")]
        public string PriceLevelName
        {
            get; set;
        }
        [JsonPropertyName("TabCisNC.CenovaUroven")]
        public int PriceLevelID
        {
            get; set;
        }
    }
}