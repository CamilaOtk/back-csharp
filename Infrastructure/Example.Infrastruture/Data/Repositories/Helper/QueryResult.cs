using System;

namespace Example.Infrastruture.Data.Repositories.Helper
{
    public class QueryResult
    {
        private readonly Tuple<string, dynamic> _result;

        public QueryResult(string sql, dynamic param)
        {
            _result = new Tuple<string, dynamic>(sql, param);
        }

        public string Sql => _result.Item1;

        public dynamic Param => _result.Item2;
    }
}