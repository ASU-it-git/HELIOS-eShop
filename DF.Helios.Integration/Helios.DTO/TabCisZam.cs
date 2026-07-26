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
        public int? RodinnyStav { get; set; }

        [JsonPropertyName("TabCisZam.Pohlavi")]
        [HeliosName("TabCisZam.Pohlavi")]
        public int Pohlavi { get; set; } = 2;

        // Identity documents

        [JsonPropertyName("TabCisZam.StatniPrislus")]
        [HeliosName("TabCisZam.StatniPrislus")]
        public string? StatniPrislus { get; set; }

        [JsonPropertyName("TabCisZam.CisloOP")]
        [HeliosName("TabCisZam.CisloOP")]
        public string? CisloOP { get; set; }

        [JsonPropertyName("TabCisZam.CisloPasu")]
        [HeliosName("TabCisZam.CisloPasu")]
        public string? CisloPasu { get; set; }

        [JsonPropertyName("TabCisZam.PlatnostOP")]
        [HeliosName("TabCisZam.PlatnostOP")]
        public DateTime? PlatnostOp { get; set; }

        [JsonPropertyName("TabCisZam.PlatnostPasu")]
        [HeliosName("TabCisZam.PlatnostPasu")]
        public DateTime? PlatnostPasu { get; set; }

        [JsonPropertyName("TabCisZam.PasVydal_Zeme")]
        [HeliosName("TabCisZam.PasVydal_Zeme")]
        public string? PasCountry { get; set; }

        [JsonPropertyName("TabCisZam.RC_Cizinec")]
        [HeliosName("TabCisZam.RC_Cizinec")]
        public string? FRC { get; set; }

        [JsonPropertyName("TabCisZam.SkupinaRP")]
        [HeliosName("TabCisZam.SkupinaRP")]
        public string? DrivingLicense { get; set; }

        [JsonPropertyName("TabCisZam.PlatnostRP")]
        [HeliosName("TabCisZam.PlatnostRP")]
        public DateTime? DrivingLicenseValid { get; set; }

        // Address

        [JsonPropertyName("TabCisZam.AdrTrvUlice")]
        [HeliosName("TabCisZam.AdrTrvUlice")]
        public string? AdrTrvUlice { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvPopCislo")]
        [HeliosName("TabCisZam.AdrTrvPopCislo")]
        public string? AdrTrvPopCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvOrCislo")]
        [HeliosName("TabCisZam.AdrTrvOrCislo")]
        public string? AdrTrvOrCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvMisto")]
        [HeliosName("TabCisZam.AdrTrvMisto")]
        public string? AdrTrvMisto { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvPSC")]
        [HeliosName("TabCisZam.AdrTrvPSC")]
        public string? AdrTrvPSC { get; set; }

        [JsonPropertyName("TabCisZam.AdrTrvZeme")]
        [HeliosName("TabCisZam.AdrTrvZeme")]
        public string? AdrTrvZeme { get; set; }

        [JsonPropertyName("TabCisZam.AdrKontUlice")]
        [HeliosName("TabCisZam.AdrKontUlice")]
        public string? AdrKorUlice { get; set; }

        [JsonPropertyName("TabCisZam.AdrKontPopCislo")]
        [HeliosName("TabCisZam.AdrKontPopCislo")]
        public string? AdrKorPopCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrKontOrCislo")]
        [HeliosName("TabCisZam.AdrKontOrCislo")]
        public string? AdrKorOrCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrKontMisto")]
        [HeliosName("TabCisZam.AdrKontMisto")]
        public string? AdrKorMisto { get; set; }

        [JsonPropertyName("TabCisZam.AdrKontPSC")]
        [HeliosName("TabCisZam.AdrKontPSC")]
        public string? AdrKorPSC { get; set; }

        [JsonPropertyName("TabCisZam.AdrKontZeme")]
        [HeliosName("TabCisZam.AdrKontZeme")]
        public string? AdrKorZeme { get; set; }

        [JsonPropertyName("TabCisZam.AdrPrechUlice")]
        [HeliosName("TabCisZam.AdrPrechUlice")]
        public string? AdrPrechUlice { get; set; }

        [JsonPropertyName("TabCisZam.AdrPrechPopCislo")]
        [HeliosName("TabCisZam.AdrPrechPopCislo")]
        public string? AdrPrechPopCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrPrechOrCislo")]
        [HeliosName("TabCisZam.AdrPrechOrCislo")]
        public string? AdrPrechOrCislo { get; set; }

        [JsonPropertyName("TabCisZam.AdrPrechMisto")]
        [HeliosName("TabCisZam.AdrPrechMisto")]
        public string? AdrPrechMisto { get; set; }

        [JsonPropertyName("TabCisZam.AdrPrechPSC")]
        [HeliosName("TabCisZam.AdrPrechPSC")]
        public string? AdrPrechPSC { get; set; }

        [JsonPropertyName("TabCisZam.AdrPrechZeme")]
        [HeliosName("TabCisZam.AdrPrechZeme")]
        public string? AdrPrechZeme { get; set; }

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

        [JsonPropertyName("TabCisZam.ProfeseAPI")]
        [HeliosName("TabCisZam.ProfeseAPI")]
        public string? Position
        {
            get; set;
        }

        [JsonPropertyName("TabCisZam.Narodnost")]
        [HeliosName("TabCisZam.Narodnost")]
        public string? Narodnost
        {
            get; set;
        }

        [JsonPropertyName("TabCisZam.StatNarozeni")]
        [HeliosName("TabCisZam.StatNarozeni")]
        public string? StatNarozeni
        {
            get; set;
        }

        [JsonPropertyName("TabCisZam.Cislo")]
        [HeliosName("TabCisZam.Cislo")]
        public int PersonalNumber
        {
            get; set;
        }
    }
}