using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class StockLevelDto2
    {
        public int ProductId { get; set; }
        public decimal? _StavSkladuDispoVydejSKL1 { get; set; }

        public decimal? _StavSkladuDispoVydejSKL2 { get; set; }

        public decimal? _StavSkladuDispoVydejSKL3 { get; set; }
    }
}