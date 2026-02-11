using System.Collections.Generic;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Services.Base
{
    public interface IBaseService<TRequest> where TRequest : class
    {
        Task<TRequest> Add(TRequest obj);

        Task Update(TRequest obj);

        void Remove(int Id);

        Task<IEnumerable<TRequest>> Get(int page, int perPage, string filter, bool desc);

        Task<TRequest> GetById(int id);

        Task<int> Count(string filtro);
    }
}