using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    /// <summary>
    /// DTO object representing single item for eshop catalog
    /// </summary>
    public class EshopProduct
    {
        public int ID { get; set; }
        public string SkupZbo { get; set; }
        public string RegCis { get; set; }
        public string Nazev1 { get; set; }
        public string SKP { get; set; }
        public string Poznamka { get; set; }
        public string MJEvidence { get; set; }
        public int? SazbaDPHVystup { get; set; }
        public double Hmotnost { get; set; }
        public double Objem { get; set; }
        public double Vyska { get; set; }
        public double Sirka { get; set; }
        public double Hloubka { get; set; }
        public DateTime DatZmeny { get; set; }
        public int? IdSortiment { get; set; }
        public int? Vyrobce { get; set; }
        public int _WebovyPriznak { get; set; }
        public int Minimum_Odberatel { get; set; }
        public int Minimum_Baleni_Dodavatel { get; set; }
        public double? _VOCBasic { get; set; }
        public double? _VOCBronze { get; set; }
        public double? _VOCGold { get; set; }
        public double? _VOCSilver { get; set; }
        public int? _Priorita { get; set; }
        public bool? _CeskyVyrobek { get; set; }
        public bool? _Eco { get; set; }
        public bool? _Novinka { get; set; }
        // public bool? _Sleva { get; set; }
        public bool? _Doporucujeme { get; set; }
        public bool? _Vyprodej { get; set; }
        public bool? _ExckluzivneUNas { get; set; }
        public bool? _PouzeNaICO { get; set; }
        public bool? _GHS01 { get; set; }
        public bool? _GHS02 { get; set; }
        public bool? _GHS03 { get; set; }
        public bool? _GHS04 { get; set; }
        public bool? _GHS05 { get; set; }
        public bool? _GHS06 { get; set; }
        public bool? _GHS07 { get; set; }
        public bool? _GHS08 { get; set; }
        public bool? _GHS09 { get; set; }
        public int? _Doprava { get; set; }
        public string? _Znacka { get; set; }
        public int PocetBaleniVeVrstve { get; set; }
        public bool _ProdejPoBalenich { get; set; }
        public int? _SkladoveDostupnosti { get; set; }

        public bool? _TermSlevaSilver { get; set; }

        public bool? _TermSlevaGold { get; set; }

        public bool? _TermSlevaBronze { get; set; }

        public bool? _TermSlevaBasic { get; set; }

        public decimal? _MOC { get; set; }

        public decimal? _CenaBasicR { get; set; }
        public decimal? _CenaBronzeR { get; set; }
        public decimal? _CenaSilverR { get; set; }
        public decimal? _CenaGoldR { get; set; }

        public bool? _RSlevaBasic { get; set; }
        public bool? _RSlevaBronze { get; set; }
        public bool? _RSlevaSilver { get; set; }
        public bool? _RSlevaGold { get; set; }
        
        public bool _ADR { get; set; }
        public bool? _GaranceCeny { get; set; }

        /// <summary>
        /// Alternative products list
        /// </summary>
        public List<ProductRelation> Alternatives { get; set; } = new List<ProductRelation>();
        /// <summary>
        /// Related products list
        /// </summary>
        public List<ProductRelation> RelatedProducts { get; set; } = new List<ProductRelation>();

        /// <summary>
        /// All prices for product
        /// </summary>
        public List<PriceDto> Prices { get; set; } = new List<PriceDto>();

        /// <summary>
        /// All discounts for product
        /// </summary>
        public List<ProductDiscount> Discounts { get; set; } = new List<ProductDiscount>();

        /// <summary>
        /// Parameters associeated with product
        /// </summary>
        public List<Parameter> Parameters { get; set; } = new List<Parameter>();
    }
}