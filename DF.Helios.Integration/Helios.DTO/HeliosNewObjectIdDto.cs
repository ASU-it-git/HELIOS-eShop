using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.Integration.Helios.DTO
{
    public class HeliosNewObjectIdDto
    {
        public int Id { get; set; }

        public override string ToString()
        {
            return this.Id.ToString();
        }
    }
}