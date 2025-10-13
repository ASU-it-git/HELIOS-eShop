using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    /// <summary>
    /// Helios IDs assigned to customer
    /// </summary>
    public class NewCustomerData
    {
        /// <summary>
        /// TabCisOrg.ID
        /// </summary>
        public int OrganizationId { get; set; }
        /// <summary>
        /// TabKontakty.ID
        /// </summary>
        public int? ContactId { get; set; }
        /// <summary>
        /// TabCisKOs.ID
        /// </summary>
        public int? ContactPersonId { get; set; }
    }
}