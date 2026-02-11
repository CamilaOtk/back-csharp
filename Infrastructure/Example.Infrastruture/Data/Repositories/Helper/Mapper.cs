using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;

namespace Example.Infrastruture.Data.Repositories.Helper
{
    public static class Mapper<T> where T : class
    {
        static Mapper()
        {
            PropertyMap =
                typeof(T)
                    .GetProperties()
                    .ToDictionary(
                        p => p.Name.ToLower(),
                        p => p
                    );
        }

        internal static Dictionary<string, PropertyInfo> PropertyMap { get; }

        public static void Map(ExpandoObject source, T destination)
        {
            // Might as well take care of null references early.
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));

            // By iterating the KeyValuePair<string, object> of
            // source we can avoid manually searching the keys of
            // source as we see in your original code.
            foreach (var kv in source)
            {
                PropertyInfo p;
                if (PropertyMap.TryGetValue(kv.Key.ToLower(), out p))
                {
                    var propType = p.PropertyType;
                    if (kv.Value == null)
                    {
                        if (!propType.IsByRef && propType.Name != "Nullable`1")
                        {
                            if (propType.Name != "String")
                                throw new ArgumentException("not nullable");
                        }

                    }
                    //else if (kv.Value.GetType() != propType)
                    //{
                    //    // You could make this a bit less strict 
                    //    // but I don't recommend it.
                    //    throw new ArgumentException("type mismatch");
                    //}
                    p.SetValue(destination, kv.Value, null);
                }
            }
        }
    }
}