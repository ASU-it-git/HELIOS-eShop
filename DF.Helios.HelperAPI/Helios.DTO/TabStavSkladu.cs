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
        [JsonPropertyName("TabStavSkladu.IDKmenZbozi")]
        public int ProductId
        {
            get; set;
        }
        [JsonPropertyName("TabStavSkladu.IDSklad")]
        public int WarehouseId
        {
            get; set;
        }
        [JsonPropertyName("TabStavSkladu.Mnozstvi")]
        public decimal Amount
        {
            get; set;
        }
    }
}