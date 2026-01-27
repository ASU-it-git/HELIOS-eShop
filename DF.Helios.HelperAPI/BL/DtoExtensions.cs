using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DF.Helios.HelperAPI.DTO;
using DF.Helios.HelperAPI.Helios.DTO;
using Microsoft.AspNetCore.Http.HttpResults;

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

        /// <summary>
        /// Get all properties with direct helios mapping
        /// </summary>
        /// <typeparam name="TDto">DTO container</typeparam>
        /// <param name="dto">container object</param>
        /// <returns>all helios names -> values found on dto</returns>
        public static Dictionary<string, object> GetHeliosMappedProperties<TDto>(this TDto dto)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            foreach (var property in dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var attribute = property.GetCustomAttribute(typeof(HeliosNameAttribute));
                if (attribute != null)
                {
                    object? pval = property.GetValue(dto);
                    if (pval != null)
                    {
                        HeliosNameAttribute typedAttribute = attribute as HeliosNameAttribute;
                        data.Add(typedAttribute.HeliosPropertyName, pval);
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Construct select param value for helios query from DTO object where JsonPropertyName attribute is used on properties
        /// </summary>
        /// <param name="dtoType">object type to extract</param>
        /// <returns>strinng with values separated with commas</returns>
        public static string ToSelectParamsFromJsonPropertyName(this Type dtoType)
        {
            List<string> props = new List<string>();
            foreach (var property in dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var attribute = property.GetCustomAttribute(typeof(JsonPropertyNameAttribute));
                if (attribute != null)
                {
                    JsonPropertyNameAttribute typedAttribute = attribute as JsonPropertyNameAttribute;
                    props.Add(typedAttribute.Name);
                }
            }
            return string.Join(",", props);
        }
    }
}