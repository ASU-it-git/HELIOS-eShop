using System.Text.Json.Serialization;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabNC
    {
        [JsonPropertyName("TabNC.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabNC.IDKmenZbozi")]
        public int ProductBaseId
        {
            get; set;
        }

        [JsonPropertyName("TabNC.CenaKC")]
        public decimal PriceCZK { get; set; }

        [JsonPropertyName("TabNC.CenovaUroven")]
        public int PriceLevelId
        {
            get; set;
        }

        [JsonPropertyName("TabNC.BezDPH")]
        public string VatInfo
        {
            get; set;
        }
        [JsonPropertyName("TabNC.SazbaDPHVystup")]
        public decimal VatRate
        {
            get; set;
        }
    }
}