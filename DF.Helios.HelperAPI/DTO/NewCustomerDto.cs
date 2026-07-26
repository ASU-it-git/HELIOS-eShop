using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    /// <summary>
    /// Payload for creating new customer - both FO and PO
    /// </summary>
    public class NewCustomerDto
    {
        public bool IsFirm { get; set; }
        public Address BillingAddress { get; set; }

        public string? Phone { get; set; }
        public string? Email { get; set; }

        public string? FirmName { get; set; }

        public string? IC { get; set; }
        public string? DIC { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? TitleBefore { get; set; }
        public string? TitleAfter { get; set; }

        public string Position { get; set; }
        public string Department { get; set; }

        public string LoginEmail { get; set; }

        public string Note { get; set; }

        public int? ParentOrganization { get; set; }

        public string NPOrder { get; set; }

        public bool NPSummaryFlag { get; set; }

        public bool NPMode { get; set; }

    }
}