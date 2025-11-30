using System.Text.Json.Serialization;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabStavSkladu
    {
        [JsonPropertyName("TabStavSkladu.ID")]
        public int ID
        {
            get; set;
        }
    }
}