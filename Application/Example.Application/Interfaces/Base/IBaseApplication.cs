using Example.Domain.Entities.Interfaces.Entities;
using System.Threading.Tasks;

namespace Example.Application.Interfaces.Base
{
    public interface IBaseApplication<TResponse>
    {
        Task<TResponse> Add(TResponse obj);

        Task Update(TResponse obj);

        void Remove(int Id);

        Task<QueryFiltros<TResponse>> Get(int page = 1, int perPage = 10, string filter = null, bool desc = true);

        Task<TResponse> GetById(int id);
    }
}