using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DF.Helios.Integration.BL
{
    /// <summary>
    /// Extensions for DTO objects
    /// </summary>
    public static class DtoExtensions
    {
        /// <summary>
        /// Get all properties with direct helios mapping
        /// </summary>
        /// <typeparam name="TDto">DTO container</typeparam>
        /// <param name="dto">container object</param>
        /// <returns>all helios names -> values found on dto</returns>
        public static Dictionary<string, object> GetHeliosMappedProperties<TDto>(this TDto dto)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            if (dto == null) { return data; }
            foreach (var property in dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var attribute = property.GetCustomAttribute(typeof(HeliosNameAttribute));
                if (attribute != null)
                {
                    object? pval = property.GetValue(dto);
                    if (pval != null)
                    {
                        HeliosNameAttribute? typedAttribute = attribute as HeliosNameAttribute;
                        data.Add(typedAttribute!.HeliosPropertyName, pval);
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
                    JsonPropertyNameAttribute? typedAttribute = attribute as JsonPropertyNameAttribute;
                    props.Add(typedAttribute!.Name);
                }
            }
            return string.Join(",", props);
        }
    }
}