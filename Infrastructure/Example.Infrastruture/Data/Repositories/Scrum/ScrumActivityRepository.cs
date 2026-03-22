using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;

namespace Example.Infrastruture.Data.Repositories
{
    public class ScrumActivityRepository : BaseRepository<ScrumActivity>, IScrumActivityRepository
    {
        public ScrumActivityRepository(IConnectionFactory connectionFactory) : base("tb_scrum_activities", connectionFactory)
        {
        }

    }
}