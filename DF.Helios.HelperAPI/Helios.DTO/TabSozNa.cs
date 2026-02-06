using System.Text.Json.Serialization;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabSozNa
    {
        [JsonPropertyName("TabSozNa.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabSozNa.CenovaUroven")]
        public int? CenovaUroven
        {
            get; set;
        }
        [JsonPropertyName("TabSozNa.IDKmenZbo")]
        public int IDKmenZbo
        {
            get; set;
        }
        [JsonPropertyName("TabSozNa.IDSoz")]
        public int IDSoz
        {
            get; set;
        }
    }
}