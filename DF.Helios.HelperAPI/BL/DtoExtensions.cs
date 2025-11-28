using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using DF.Helios.HelperAPI.DTO;
using DF.Helios.HelperAPI.Helios.DTO;

namespace DF.Helios.HelperAPI.BL
{
    /// <summary>
    /// Extensions for DTO objects
    /// </summary>
    public static class DtoExtensions
    {
        /// <summary>
        /// Convert helios product representation into out DTO
        /// </summary>
        /// <param name="payload">data object to convert</param>
        /// <returns>EshopProduct instance with preset values from payload</returns>
        public static EshopProduct ToEshopProduct(this TabKmenZboziDto payload)
        {
            EshopProduct result = new EshopProduct();
            Type eshopProductType = result.GetType();
            foreach (var property in payload.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var prop = eshopProductType.GetProperty(property.Name);
                if (prop != null)
                {
                    prop.SetValue(result, property.GetValue(payload));
                }
            }

            return result;
        }

        /// <summary>
        /// Convert Kx flags in category into numeric depth
        /// </summary>
        /// <param name="categoryRawData">raw helios category object</param>
        /// <returns>depth based on K2-5</returns>
        public static int ToDepth(this TabSortiment categoryRawData)
        {
            int result = 0;

            if (!string.IsNullOrWhiteSpace(categoryRawData.K2)) { result++; }
            if (!string.IsNullOrWhiteSpace(categoryRawData.K3)) { result++; }
            if (!string.IsNullOrWhiteSpace(categoryRawData.K4)) { result++; }
            if (!string.IsNullOrWhiteSpace(categoryRawData.K5)) { result++; }

            return result;
        }
    }
}