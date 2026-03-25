using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.Integration.BL
{
    /// <summary>
    /// Helper attribute to keep helios attribute names mapping (table.column notation)
    /// </summary>
    [AttributeUsage(validOn: AttributeTargets.Property)]
    public class HeliosNameAttribute : Attribute
    {
        public HeliosNameAttribute(string heliosPropertyName)
        {
            this.HeliosPropertyName = heliosPropertyName;
        }

        /// <summary>
        /// Helios name (table.column notation)
        /// </summary>
        public string HeliosPropertyName { get; set; }
    }
}