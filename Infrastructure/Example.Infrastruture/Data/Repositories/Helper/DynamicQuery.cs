using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Example.Infrastruture.Data.Repositories.Helper
{
    public class DynamicQuery
    {
        public static string GetInsertQuery(string tableName, dynamic item)
        {
            var columns = GetInsertQueryColumns(item);
            var values = GetInsertQueryValues(item, string.Empty);

            var insertCommand = $"INSERT INTO {tableName} ({string.Join(",", columns)}) VALUES (@{string.Join(",@", values)})";

            return insertCommand;
        }

        public static string GetUpdateQuery(string tableName, dynamic item)
        {
            var columns = new List<string>();
            var and = new List<string>();

            foreach (var prop in item)
            {
                switch (prop.Key)
                {
                    case "Id":
                        continue;
                    case "DataCriacao":
                        continue;
                    case "Notifications":
                        continue;
                    default:
                        columns.Add(prop.Key);
                        break;
                }
            }

            var parameters = columns.Select(name => name + "= @" + name).ToList();
            var andFilters = and.Select(name => name + "= @" + name).ToList();

            return and.Any()
                ? string.Format("UPDATE {0} SET {1} WHERE Id = @Id AND {2}", tableName, string.Join(",", parameters),
                    string.Join(",", andFilters))
                : string.Format("UPDATE {0} SET {1} WHERE Id = @Id", tableName, string.Join(",", parameters));
        }

        public static QueryResult GetDynamicQuery<T>(string tableName, Expression<Func<T, bool>> expression)
        {
            var queryProperties = new List<QueryParameter>();
            var body = (BinaryExpression)expression.Body;
            IDictionary<string, object> expando = new ExpandoObject();
            var builder = new StringBuilder();

            WalkTree(body, ExpressionType.Default, ref queryProperties);

            builder.Append("SELECT * FROM ");
            builder.Append(tableName);
            builder.Append(" WHERE ");

            for (var i = 0; i < queryProperties.Count; i++)
            {
                var item = queryProperties[i];

                if (!string.IsNullOrEmpty(item.LinkingOperator) && i > 0)
                    builder.Append(string.Format("{0} {1} {2} @{1} ", item.LinkingOperator, item.PropertyName,
                        item.QueryOperator));
                else
                    builder.Append(string.Format("{0} {1} @{0} ", item.PropertyName, item.QueryOperator));

                expando[item.PropertyName] = item.PropertyValue;
            }

            return new QueryResult(builder.ToString().TrimEnd(), expando);
        }

        private static void WalkTree(BinaryExpression body, ExpressionType linkingType,
            ref List<QueryParameter> queryProperties)
        {
            while (true)
            {
                if (body.NodeType != ExpressionType.AndAlso && body.NodeType != ExpressionType.OrElse)
                {
                    var propertyName = GetPropertyName(body);
                    dynamic propertyValue = body.Right;
                    var opr = GetOperator(body.NodeType);
                    var link = GetOperator(linkingType);

                    queryProperties.Add(new QueryParameter(link, propertyName, propertyValue.Value, opr));
                }
                else
                {
                    WalkTree((BinaryExpression)body.Left, body.NodeType, ref queryProperties);
                    var body1 = body;
                    body = (BinaryExpression)body.Right;
                    linkingType = body1.NodeType;
                    continue;
                }
                break;
            }
        }

        private static string GetPropertyName(BinaryExpression body)
        {
            var propertyName = body.Left.ToString().Split('.')[1];

            if (body.Left.NodeType == ExpressionType.Convert)
                propertyName = propertyName.Replace(")", string.Empty);

            return propertyName;
        }

        private static string GetOperator(ExpressionType type)
        {
            switch (type)
            {
                case ExpressionType.Equal:
                    return "=";
                case ExpressionType.NotEqual:
                    return "!=";
                case ExpressionType.LessThan:
                    return "<";
                case ExpressionType.GreaterThan:
                    return ">";
                case ExpressionType.AndAlso:
                case ExpressionType.And:
                    return "AND";
                case ExpressionType.Or:
                case ExpressionType.OrElse:
                    return "OR";
                case ExpressionType.Default:
                    return string.Empty;
                default:
                    throw new NotImplementedException();
            }
        }

        public static List<string> GetInsertQueryColumns(dynamic item)
        {
            var columns = new List<string>();
            foreach (var prop in item)
            {
                if (prop.Key == "Id" || prop.Key == "Notifications")
                    continue;

                columns.Add(prop.Key);
            }

            return columns;
        }

        public static List<string> GetInsertQueryValues(dynamic item, string parent)
        {
            var columns = new List<string>();
            foreach (var prop in item)
            {
                if (prop.Key == "Id" || prop.Key == "Notifications")
                    continue;

                columns.Add(parent + prop.Key);
            }

            return columns;
        }
    }

    internal class QueryParameter
    {
        internal QueryParameter(string linkingOperator, string propertyName, object propertyValue, string queryOperator)
        {
            LinkingOperator = linkingOperator;
            PropertyName = propertyName;
            PropertyValue = propertyValue;
            QueryOperator = queryOperator;
        }

        public string LinkingOperator { get; set; }
        public string PropertyName { get; set; }
        public object PropertyValue { get; set; }
        public string QueryOperator { get; set; }
    }

}
