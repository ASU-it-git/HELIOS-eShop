using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    public class Category
    {
        public int ID { get; set; }
        public List<Category> Subcategories { get; set; } = new List<Category>();

        public string? K1 { get; set; }
        public string? K2 { get; set; }
        public string? K3 { get; set; }
        public string? K4 { get; set; }
        public string? K5 { get; set; }
        public string Depth { get; set; } //(CASE WHEN K2 IS NOT NULL THEN 1 ELSE 0 END) + (CASE WHEN K3 IS NOT NULL THEN 1 ELSE 0 END) + (CASE WHEN K4 IS NOT NULL THEN 1 ELSE 0 END) + (CASE WHEN K5 IS NOT NULL THEN 1 ELSE 0 END) AS depth

        public string Name { get; set; }
    }
}