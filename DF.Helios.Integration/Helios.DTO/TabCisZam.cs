using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DF.Helios.Integration.BL;

namespace DF.Helios.Integration.Helios.DTO
{
    public class TabCisZam
    {
        [JsonPropertyName("TabCisZam.ID")]
        public int ID
        {
            get; set;
        }
        // Personal identity

        [JsonPropertyName("TabCisZam.Prijmeni")]
        [HeliosName("TabCisZam.Prijmeni")]
        public string? Prijmeni { get; set; }

        [JsonPropertyName("TabCisZam.Jmeno")]
        [HeliosName("TabCisZam.Jmeno")]
        public string? Jmeno { get; set; }

        [JsonPropertyName("TabCisZam.RodnePrijmeni")]
        [HeliosName("TabCisZam.RodnePrijmeni")]
        public string? RodnePrijmeni { get; set; }

        [JsonPropertyName("TabCisZam.DatumNarozeni")]
        [HeliosName("TabCisZam.DatumNarozeni")]
        public DateTime? DatumNarozeni { get; set; }

        [JsonPropertyName("TabCisZam.MistoNarozeni")]
        [HeliosName("TabCisZam.MistoNarozeni")]
        public string? MistoNarozeni { get; set; }

        [JsonPropertyName("TabCisZam.RodneCislo")]
        [HeliosName("TabCisZam.RodneCislo")]
        public string? RodneCislo { get; set; }

        [JsonPropertyName("TabCisZam.RodinnyStav")]
        [HeliosName("TabCisZam.RodinnyStav")]
        public string? RodinnyStav { get; set; }

        [JsonPropertyName("TabCisZam.Pohlavi")]
        [HeliosName("TabCisZam.Pohlavi")]
        public string? Pohlavi { get; set; }

        // Identity documents

        [JsonPropertyName("TabCisZam.StatniPrislus")]
        [HeliosName("TabCisZam.StatniPrislus")]
        public string? StatniPrislus { get; set; }

        [JsonPropertyName("TabCisZam.CisloOP")]
        [HeliosName("TabCisZam.CisloOP")]
        public string? CisloOP { get; set; }

        // Address

        [JsonPropertyName("TabCisZam.AdrTrvUlice")]
        [HeliosName("TabCisZam.AdrTrvUlice")]
        public string? AdrTrvUlice { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvPopCislo")]
        [HeliosName("TabCisZam.AdrTrvPopCislo")]
        public string? AdrTrvPopCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvMisto")]
        [HeliosName("TabCisZam.AdrTrvMisto")]
        public string? AdrTrvMisto { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvPSC")]
        [HeliosName("TabCisZam.AdrTrvPSC")]
        public string? AdrTrvPSC { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvZeme")]
        [HeliosName("TabCisZam.AdrTrvZeme")]
        public string? AdrTrvZeme { get; set; }

        // Bank

        [JsonPropertyName("TabBankSpojeni.CisloUctu")]
        [HeliosName("TabBankSpojeni.CisloUctu")]
        public string? CisloUctu { get; set; }

        [JsonPropertyName("TabBankSpojeni.IDUstavu")]
        [HeliosName("TabBankSpojeni.IDUstavu")]
        public string? IDUstavu { get; set; }

        // Employment

        [JsonPropertyName("TabCisZam.Stredisko")]
        [HeliosName("TabCisZam.Stredisko")]
        public string? Stredisko { get; set; }

        [JsonPropertyName("TabCisZam.Zakazka")]
        [HeliosName("TabCisZam.Zakazka")]
        public string? Zakazka { get; set; }

        [JsonPropertyName("TabCisZam.NakladovyOkruh")]
        [HeliosName("TabCisZam.NakladovyOkruh")]
        public string? NakladovyOkruh { get; set; }
    }
}