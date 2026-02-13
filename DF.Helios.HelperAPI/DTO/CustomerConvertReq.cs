using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class CustomerConvertReq
    {
        public int OrganizationId { get; set; }
        public string LoginName { get; set; } = "";
    }
}