using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.Integration.Helios.DTO
{
    /// <summary>
    /// Structure representing row data object
    /// </summary>
    /// <typeparam name="TDto">Type of object representing row record</typeparam>
    public class HeliosListRowResponseDto<TDto>
    {
        /// <summary>
        /// Row from list converted to Data object
        /// </summary>
        public TDto Row { get; set; }
    }
}