using System.Text.Json.Serialization;

namespace DF.Helios.HelperAPI.Helios.DTO
{

    public class TabKmenZboziDto
    {
        [JsonPropertyName("TabKmenZbozi.ID")]
        public int ID { get; set; }

        [JsonPropertyName("TabKmenZbozi.SkupZbo")]
        public string SkupZbo { get; set; }

        [JsonPropertyName("TabKmenZbozi.RegCis")]
        public string RegCis { get; set; }

        [JsonPropertyName("TabKmenZbozi.Nazev1")]
        public string Nazev1 { get; set; }

        [JsonPropertyName("TabKmenZbozi.SKP")]
        public string SKP { get; set; }

        [JsonPropertyName("TabKmenZbozi.Poznamka")]
        public string Poznamka { get; set; }

        [JsonPropertyName("TabKmenZbozi.MJEvidence")]
        public string MJEvidence { get; set; }

        [JsonPropertyName("TabKmenZbozi.SazbaDPHAktVystup")]
        public int? SazbaDPHVystup { get; set; }

        [JsonPropertyName("TabKmenZbozi.Hmotnost")]
        public double Hmotnost { get; set; }

        [JsonPropertyName("TabKmenZbozi.Objem")]
        public double Objem { get; set; }

        [JsonPropertyName("TabKmenZbozi.Vyska")]
        public double Vyska { get; set; }

        [JsonPropertyName("TabKmenZbozi.Sirka")]
        public double Sirka { get; set; }

        [JsonPropertyName("TabKmenZbozi.Hloubka")]
        public double Hloubka { get; set; }

        [JsonPropertyName("TabKmenZbozi.DatZmeny")]
        public DateTime? DatZmeny { get; set; }

        [JsonPropertyName("TabKmenZbozi.IdSortiment")]
        public int? IdSortiment { get; set; }

        [JsonPropertyName("TabKmenZbozi.Vyrobce")]
        public int? Vyrobce { get; set; }

        [JsonPropertyName("TabKmenZbozi._WebovyPriznak")]
        public int _WebovyPriznak { get; set; }

        [JsonPropertyName("TabKmenZbozi.Minimum_Odberatel")]
        public int Minimum_Odberatel { get; set; }

        [JsonPropertyName("TabKmenZbozi.Minimum_Baleni_Dodavatel")]
        public int Minimum_Baleni_Dodavatel { get; set; }

        [JsonPropertyName("TabKmenZbozi._VOCBasic")]
        public double? _VOCBasic { get; set; }

        [JsonPropertyName("TabKmenZbozi._VOCBronze")]
        public double? _VOCBronze { get; set; }

        [JsonPropertyName("TabKmenZbozi._VOCGold")]
        public double? _VOCGold { get; set; }

        [JsonPropertyName("TabKmenZbozi._VOCSilver")]
        public double? _VOCSilver { get; set; }

        [JsonPropertyName("TabKmenZbozi._Priorita")]
        public int? _Priorita { get; set; }

        [JsonPropertyName("TabKmenZbozi._CeskyVyrobek")]
        public bool? _CeskyVyrobek { get; set; }

        [JsonPropertyName("TabKmenZbozi._Eco")]
        public bool? _Eco { get; set; }

        [JsonPropertyName("TabKmenZbozi._Novinka")]
        public bool? _Novinka { get; set; }

        // [JsonPropertyName("TabKmenZbozi._Sleva")]
        // public bool? _Sleva { get; set; }

        [JsonPropertyName("TabKmenZbozi._Doporucujeme")]
        public bool? _Doporucujeme { get; set; }

        [JsonPropertyName("TabKmenZbozi._Vyprodej")]
        public bool? _Vyprodej { get; set; }

        [JsonPropertyName("TabKmenZbozi._ExckluzivneUNas")]
        public bool? _ExckluzivneUNas { get; set; }

        [JsonPropertyName("TabKmenZbozi._PouzeNaICO")]
        public bool? _PouzeNaICO { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS01")]
        public bool? _GHS01 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS02")]
        public bool? _GHS02 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS03")]
        public bool? _GHS03 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS04")]
        public bool? _GHS04 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS05")]
        public bool? _GHS05 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS06")]
        public bool? _GHS06 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS07")]
        public bool? _GHS07 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS08")]
        public bool? _GHS08 { get; set; }

        [JsonPropertyName("TabKmenZbozi._GHS09")]
        public bool? _GHS09 { get; set; }

        [JsonPropertyName("TabKmenZbozi._Doprava")]
        public int? _Doprava { get; set; }

        [JsonPropertyName("TabKmenZbozi._Znacka")]
        public string? _Znacka { get; set; }

        [JsonPropertyName("TabKmenZbozi.PocetBaleniVeVrstve")]
        public int PocetBaleniVeVrstve { get; set; }

        [JsonPropertyName("TabKmenZbozi._ProdejPoBalenich")]
        public bool _ProdejPoBalenich { get; set; }

        [JsonPropertyName("TabKmenZbozi._SkladoveDostupnosti")]
        public int? _SkladoveDostupnosti { get; set; }

        [JsonPropertyName("TabKmenZbozi._ADR")]
        public bool _ADR { get; set; }

        [JsonPropertyName("TabKmenZbozi._GaranceCeny")]
        public bool? _GaranceCeny { get; set; }

        [JsonPropertyName("TabKmenZbozi._StavSkladuDispoVydejSKL1")]
        public decimal? _StavSkladuDispoVydejSKL1 { get; set; }

        [JsonPropertyName("TabKmenZbozi._StavSkladuDispoVydejSKL2")]
        public decimal? _StavSkladuDispoVydejSKL2 { get; set; }

        [JsonPropertyName("TabKmenZbozi._StavSkladuDispoVydejSKL3")]
        public decimal? _StavSkladuDispoVydejSKL3 { get; set; }

        [JsonPropertyName("TabKmenZbozi._TermSlevaSilver")]
        public bool? _TermSlevaSilver { get; set; }

        [JsonPropertyName("TabKmenZbozi._TermSlevaGold")]
        public bool? _TermSlevaGold { get; set; }

        [JsonPropertyName("TabKmenZbozi._TermSlevaBronze")]
        public bool? _TermSlevaBronze { get; set; }

        [JsonPropertyName("TabKmenZbozi._TermSlevaBasic")]
        public bool? _TermSlevaBasic { get; set; }

        [JsonPropertyName("TabKmenZbozi._MOC")]
        public decimal? _MOC { get; set; }

        [JsonPropertyName("TabKmenZbozi._CenaBasicR")]
        public decimal? _CenaBasicR { get; set; }

        [JsonPropertyName("TabKmenZbozi._CenaBronzeR")]
        public decimal? _CenaBronzeR { get; set; }

        [JsonPropertyName("TabKmenZbozi._CenaSilverR")]
        public decimal? _CenaSilverR { get; set; }

        [JsonPropertyName("TabKmenZbozi._CenaGoldR")]
        public decimal? _CenaGoldR { get; set; }

        [JsonPropertyName("TabKmenZbozi._RSlevaBasic")]
        public bool? _RSlevaBasic { get; set; }
        [JsonPropertyName("TabKmenZbozi._RSlevaBronze")]
        public bool? _RSlevaBronze { get; set; }
        [JsonPropertyName("TabKmenZbozi._RSlevaSilver")]
        public bool? _RSlevaSilver { get; set; }
        [JsonPropertyName("TabKmenZbozi._RSlevaGold")]
        public bool? _RSlevaGold { get; set; }
        /*
        _RSlevaBasic / _RSlevaBronze / _RSlevaSilver / _RSlevaGold
        */

    }

}