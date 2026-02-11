using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Example.Infrastruture.Data.Repositories.Helper
{
    public static class ArrayExtensions
    {

        public static IEnumerable<T> DistinctBy<T>(this IEnumerable<T> target, string field)
            where T : class, new()
        {
            target = target ?? new List<T>();
            return target.GroupBy(c => c.GetType().GetProperty(field).GetValue(c)).Select(c => c.FirstOrDefault());
        }
    }
}
