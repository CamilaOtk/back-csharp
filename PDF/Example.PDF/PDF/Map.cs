using Example.PDF.Extensions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Example.PDF.PDF
{
    public class Map
    {
        public static string Properties<IMap>(IMap map, string html)
        {
            foreach (var item in map.GetType().GetProperties())
            {
                dynamic finalValue;
                if (html.Contains("@" + item.Name) == true)
                {
                    foreach (var reg in Regex.Matches(html, @$"([@]\b{item.Name}\b+[\.a-zA-Z]+|[@]\b{item.Name}\b+)").Cast<Match>().Select(m => m.Value))
                    {
                        finalValue = GetValueInProperty(map, item, reg);

                        html = html.Replace(reg, finalValue.ToString());
                    }
                }
            }

            return html;
        }

        public static string PropertiesTypeList<IMap, IPropMap>(IMap map, IEnumerable<IPropMap> propTypeListmap, string namePropTypeListMap, string html)
        {
            var prop = map.GetType().GetProperty(namePropTypeListMap);
            if (html.Contains($"@Start_Foreach({prop.Name})") == true && html.Contains($"End_Foreach({prop.Name})@"))
            {
                var oldtable = GetBetween(html, $"@Start_Foreach({prop.Name})", $"End_Foreach({prop.Name})@");
                if (oldtable == null || oldtable == string.Empty)
                    return html;
                if (propTypeListmap == null || propTypeListmap.Count() == 0)
                {
                    html = html.Replace(GetBetween(html, $"@Start_Foreach({prop.Name})", $"End_Foreach({prop.Name})@"), "Sem registros.");
                    html = html.Replace($"@Start_Foreach({prop.Name})", string.Empty);
                    html = html.Replace($"End_Foreach({prop.Name})@", string.Empty);
                    return html;
                }
                var newTable = OfT(propTypeListmap, oldtable);

                html = html.Replace(GetBetween(html, $"@Start_Foreach({prop.Name})", $"End_Foreach({prop.Name})@"), newTable);
                html = html.Replace($"@Start_Foreach({prop.Name})", string.Empty);
                html = html.Replace($"End_Foreach({prop.Name})@", string.Empty);
            }

            return html;
        }

        public static string OfT<IMap>(IEnumerable<IMap> list, string html)
        {
            var properties = list.FirstOrDefault().GetType().GetProperties();

            var columnProp = string.Empty;

            string column = GetBetween(html, "<tr class=\"@@start_columns@@\">", "</tr class=\"@@end_columns@@\">");
            foreach (var property in properties)
            {
                var isDisplayProp = property.IsDefined(typeof(DisplayAttribute), false);

                column = column.Replace($"@property_item_list_{property.Name}@", isDisplayProp ? property.GetDisplayName() : property.Name);
            }
            columnProp += column;

            var columnsvalues = string.Empty;

            foreach (var item in list)
            {
                string value = GetBetween(html, "<tbody>", "</tbody>");
                foreach (var property in properties)
                {
                    var name = property.Name;

                    try
                    {
                        var finalValue = GetValueInProperty(item, property, name);
                        value = value.Replace("@value_property_item_list_" + name + "@", finalValue.ToString());
                    }
                    catch
                    {
                        // Ignore exception convert
                    }
                }
                columnsvalues += value;
            }

            if (columnProp != string.Empty)
                html = html.Replace(GetBetween(html, "<tr class=\"@@start_columns@@\">", "</tr class=\"@@end_columns@@\">"), columnProp);

            if (columnsvalues != string.Empty)
                html = html.Replace(GetBetween(html, "<tbody>", "</tbody>"), columnsvalues);

            return html;
        }

        public static dynamic GetValueInProperty<IMap>(IMap map, PropertyInfo item, string property)
        {
            dynamic value = null;
            foreach (var prop in property.Replace("@", "").Split("."))
            {
                if (value == null)
                {
                    value = item.GetValue(map);
                }
                else if (value != null)
                {
                    var _prop = value.GetType().GetProperty(prop);
                    value = _prop.GetValue(value);
                }
            }

            return value ?? string.Empty;
        }



        public static string GetBetween(string strSource, string strStart, string strEnd)
        {
            if (strSource.Contains(strStart) || strSource.Contains(strEnd))
            {
                int Start, End;
                Start = strSource.IndexOf(strStart, 0) + strStart.Length;
                End = strSource.IndexOf(strEnd, Start);
                return strSource.Substring(Start, End - Start);
            }

            return string.Empty;
        }
    }
}
