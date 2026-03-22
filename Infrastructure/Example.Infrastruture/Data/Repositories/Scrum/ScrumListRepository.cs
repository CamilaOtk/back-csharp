using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;

namespace Example.Infrastruture.Data.Repositories.Scrum
{
    public class ScrumListRepository : BaseRepository<ScrumList>, IScrumListRepository
    {
        public ScrumListRepository(IConnectionFactory connectionFactory) : base("tb_scrum_lists", connectionFactory)
        {
        }

    }
}