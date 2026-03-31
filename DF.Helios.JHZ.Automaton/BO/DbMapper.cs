using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.JHZ.Automaton.BO
{
    /// <summary>
    /// Helper class with mapping of company names to helios db names
    /// </summary>
    public static class DbMapper
    {
        private static Dictionary<string, string> _databases = new Dictionary<string, string>
        {
            { "INEX Česká republika", "Helios001" },
            { "Aseta Cleaning a.s.", "Helios003" },
            { "Aseta Support", "Heliois004" },
            { "Aseta Services s.r.o.", "Helios005" },
            { "Aseta Group a.s.", "Helios006" },
            { "Clarima s.r.o.", "Helios010" },
            { "Aseta Handicap s.r.o.", "Helios011" },
            { "TIDEA s.r.o.", "Helios012" },
        };

        /// <summary>
        /// Convert company name to Helios Db name
        /// </summary>
        /// <param name="companyName">company name</param>
        /// <param name="throwExForNull">true if missing records consider as exception</param>
        /// <returns>db name, null/exception if not found</returns>
        public static string? GetDatabaseName(string companyName, bool throwExForNull = true)
        {
            if (_databases.TryGetValue(companyName, out var heliosId))
            {
                return heliosId;
            }
            else
            {
                if (throwExForNull)
                {
                    throw new KeyNotFoundException($"No mapping for company '{companyName}'");
                }
                else
                {
                    return null;
                }
            }
        }
    }
}