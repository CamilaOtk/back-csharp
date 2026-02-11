using Example.Domain.Core.Interfaces.Repositories.Base;
using Example.Domain.Core.Interfaces.Services.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Example.Domain.Services.Base
{
    public abstract class BaseService<TRequest> : IBaseService<TRequest> where TRequest : class
    {
        private readonly IBaseRepository<TRequest> baseRepository;

        public BaseService(IBaseRepository<TRequest> baseRepository)
        {
            this.baseRepository = baseRepository;
        }

        public async Task<TRequest> Add(TRequest obj)
        {
            return await baseRepository.Add(obj);
        }

        public async Task<IEnumerable<TRequest>> Get(int page, int perPage, string filter, bool desc)
        {
            return await baseRepository.Get(page, perPage, filter, desc);
        }

        public async Task<TRequest> GetById(int id)
        {
            return await baseRepository.GetById(id);
        }

        public void Remove(int id)
        {
            baseRepository.Remove(id);
        }

        public async Task Update(TRequest obj)
        {
            await baseRepository.Update(obj);
        }

        public async Task<int> Count(string filtro)
        {
            return await baseRepository.Count(filtro);
        }
    }
}