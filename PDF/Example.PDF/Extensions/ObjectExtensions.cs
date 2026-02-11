using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Example.PDF.Extensions
{
    public static class ObjectExtensions
    {
        public static string GetDisplayName(this PropertyInfo property)
        {
            DisplayAttribute displayAttribute = (DisplayAttribute)property.GetCustomAttributes(typeof(DisplayAttribute), false).GetValue(0);

            return displayAttribute.Name;
        }
    }
}
