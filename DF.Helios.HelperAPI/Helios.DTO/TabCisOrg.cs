using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class TabCisOrg
    {
        [JsonPropertyName("TabCisOrg.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabCisOrg.CisloOrg")]
        public int? OrgId
        {
            get; set;
        }
    }
}