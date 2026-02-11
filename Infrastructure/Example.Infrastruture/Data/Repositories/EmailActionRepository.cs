using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Entities;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;

namespace Example.Infrastruture.Data.Repositories
{
    public class EmailActionRepository : BaseRepository<EmailAction>, IEmailActionRepository
    {
        public EmailActionRepository(IConnectionFactory connectionFactory) : base("tb_AcoesEmail", connectionFactory)
        {

        }


    }
}
