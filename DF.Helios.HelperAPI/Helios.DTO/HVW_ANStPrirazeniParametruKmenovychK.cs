using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class HVW_ANStPrirazeniParametruKmenovychK
    {
        [JsonPropertyName("hvw_ANStPrirazeniParametruKmenovychK.IDKmenZbozi")]
        public int ProductId { get; set; }

        [JsonPropertyName("hvw_ANStPrirazeniParametruKmenovychK.IDParametr")]
        public int ParametrId { get; set; }

        [JsonPropertyName("hvw_ANStPrirazeniParametruKmenovychK.Text")]
        public string? Text { get; set; }
        
        [JsonPropertyName("hvw_ANStPrirazeniParametruKmenovychK.Cislo")]
        public decimal? Cislo { get; set; }

        [JsonPropertyName("hvw_ANStPrirazeniParametruKmenovychK.AnoNe")]
        public bool? AnoNe { get; set; }

        [JsonPropertyName("hvw_ANStPrirazeniParametruKmenovychK.MJ")]
        public string? MJ { get; set; }
    }
}