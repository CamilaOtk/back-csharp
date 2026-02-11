using Example.Domain.Attributes;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Example.Domain.Entities.Interfaces.Entities
{
    public class QueryFiltros<TEntity>
    {
        [CustomSwaggerIgnore]
        public IEnumerable<TEntity> Dados { get; set; }

        [CustomSwaggerIgnore]
        public int? Total { get; set; }

        [CustomSwaggerIgnore]
        public int Pages { get; set; }

        public int? Index { get; set; } = 1;

        public int? PerPage { get; set; } = 10;

        public string Filter { get; set; }

        public object AsHash(string hashType = "AsHash")
        {
            return new
            {
                Index,
                Pages,
                PerPage,
                Total,
                Dados = Dados.Select(v =>
                    v.GetType().InvokeMember(hashType, BindingFlags.InvokeMethod, null, v, null)
                ).Where(v => v != null)
            };
        }
    }
}
