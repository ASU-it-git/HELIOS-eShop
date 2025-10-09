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
            foreach (var property in payload.GetType().GetProperties(BindingFlags.Public| BindingFlags.Instance))
            {
                eshopProductType.GetProperty(property.Name)!.SetValue(result, property.GetValue(payload));
            }

            return result;
        }
    }
}