using System.Text.Json.Serialization;

namespace DF.Helios.Integration.Helios.DTO
{
    public class TabKontakty
    {
        [JsonPropertyName("TabKontakty.ID")]
        public int ID
        {
            get; set;
        }

        [JsonPropertyName("TabKontakty.Druh")]
        public int ContactType { get; set; }
    }
}