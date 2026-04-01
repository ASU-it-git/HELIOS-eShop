using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.Integration.Helios.DTO
{
    public class TabObdobi
    {
        [JsonPropertyName("TabObdobi.ID")]
        public int ID
        {
            get; set;
        }
    }
}