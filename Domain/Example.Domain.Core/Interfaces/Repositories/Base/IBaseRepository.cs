using System.Collections.Generic;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Repositories.Base
{
    public interface IBaseRepository<TRequest> where TRequest : class
    {
        Task<TRequest> GetById(int id);

        Task<IEnumerable<TRequest>> Get(int page, int perPage, string filtro, bool desc);

        Task<int> Count(string filtro);


        #region " CRUD "

        Task<TRequest> Add(TRequest entity);

        Task Update(TRequest entity);

        Task Remove(int id);


        #endregion
    }
}