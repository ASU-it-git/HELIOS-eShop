using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.Helios.DTO
{
    public class UserChange
    {
        [JsonPropertyName("TabCisOrg.ID")]
        public int ID
        {
            get; set;
        }
        [JsonPropertyName("TabCisOrg.CenovaUroven")]
        public int? PriceLevel
        {
            get; set;
        }

        [JsonPropertyName("TabCisOrg.CisloOrg")]
        public int? OrgId
        {
            get; set;
        }

        [JsonPropertyName("TabCisOrg.IDSOZsleva")]
        public int? Discount { get; set; }

        [JsonPropertyName("TabCisOrg.FormaUhrady")]
        public string? DefaultPayment { get; set; }

        [JsonPropertyName("TabCisOrg.ICO")]
        public string? IC { get; set; }
        [JsonPropertyName("TabCisOrg.DIC")]
        public string? DIC { get; set; }
        [JsonPropertyName("TabCisOrg.PravniForma")]
        public int? LegalForm { get; set; }

        [JsonPropertyName("TabCisOrg.Nazev")]
        public string? Name { get; set; }

        [JsonPropertyName("TabCisOrg.Misto")]
        public string? City { get; set; }

        [JsonPropertyName("TabCisOrg.Ulice")]
        public string? Street { get; set; }

        [JsonPropertyName("TabCisOrg.PopCislo")]
        public string? HouseNr { get; set; }

        [JsonPropertyName("TabCisOrg.OrCislo")]
        public string? HouseOrNr { get; set; }

        [JsonPropertyName("TabCisOrg.PSC")]
        public string? ZIP { get; set; }

        [JsonPropertyName("TabCisOrg.Poznamka")]
        public string Note { get; set; }

        [JsonPropertyName("TabCisOrg._NPZakazka")]
        public string NPOrder { get; set; }

        [JsonPropertyName("TabCisOrg._SouhrnF")]
        public bool NPSummaryFlag { get; set; }

        [JsonPropertyName("TabCisOrg._NP")]
        public bool NPMode { get; set; }
    }
}