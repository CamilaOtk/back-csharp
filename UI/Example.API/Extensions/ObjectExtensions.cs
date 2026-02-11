using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Example.API.Extensions
{
    public static class ObjectExtensions
    {
        public static TTarget Convert<TTarget>(this object sourceItem)
        {
            if (null == sourceItem)
                return default;

            var deserializeSettings = new JsonSerializerSettings { ObjectCreationHandling = ObjectCreationHandling.Replace };

            var serializedObject = JsonConvert.SerializeObject(sourceItem, deserializeSettings);

            return JsonConvert.DeserializeObject<TTarget>(serializedObject);
        }

        /*Classe para transferir ids da classe principal para seus respectivos objetos*/
        public static T PopulateObjectsToPost<T>(this T destObject, object transferValues, List<PropertyInfo> ids)
        {
            ids.ForEach(id =>
            {
#pragma warning disable CS8604 // Possível argumento de referência nula.
                int value = int.Parse(id.GetValue(transferValues).ToString());
                if (value != 0)
                {
                    string simpleObject = id.Name.Replace("Id", string.Empty);
                    PropertyInfo result = destObject.GetType().GetProperty(simpleObject);
                    object instance = Activator.CreateInstance(result.PropertyType);
                    result.PropertyType.BaseType.GetProperty("Id").SetValue(instance, value);
                    result.SetValue(destObject, instance);
                }
            });
            return destObject;
        }

        public static string GetDisplayName(this PropertyInfo property)
        {
            var displayAttribute = property.GetCustomAttributes(typeof(DisplayAttribute), false).GetValue(0);

            return ((DisplayAttribute)displayAttribute).Name;
        }
    }
}
