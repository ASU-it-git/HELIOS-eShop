using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.Integration.Helios.DTO
{
    /// <summary>
    /// Generic list response from Helios API
    /// </summary>
    /// <typeparam name="TDto">Type of object representing row record</typeparam>
    public class HeliosListResponseDto<TDto>
    {
        /// <summary>
        /// Number of records
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// All rows in list returned by API
        /// </summary>
        public List<HeliosListRowResponseDto<TDto>> Rows { get; set; } = new List<HeliosListRowResponseDto<TDto>>();
    }
}