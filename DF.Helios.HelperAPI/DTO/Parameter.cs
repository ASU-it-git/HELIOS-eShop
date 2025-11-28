using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class Parameter
    {
        public int ProductId { get; set; }

        public int ParametrId { get; set; }

        public string Name { get; set; }

        public string? Text { get; set; }

        public decimal? Cislo { get; set; }

        public bool? AnoNe { get; set; }

        public string? MJ { get; set; }

        /// <summary>
        /// Variants for Parameter
        /// </summary>
        public List<ProductRelation> Variants { get; set; } = new List<ProductRelation>();


    }
}