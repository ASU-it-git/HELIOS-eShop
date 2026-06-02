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
        /// <summary>
        /// Convert company name to Helios Db name using the provided mapping from configuration
        /// </summary>
        /// <param name="databases">mapping from AutomatonSettings.DatabaseMapping</param>
        /// <param name="companyName">company name</param>
        /// <param name="throwExForNull">true if missing records consider as exception</param>
        /// <returns>db name, null/exception if not found</returns>
        public static string? GetDatabaseName(Dictionary<string, string> databases, string companyName, bool throwExForNull = true)
        {
            if (databases.TryGetValue(companyName, out var heliosId))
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