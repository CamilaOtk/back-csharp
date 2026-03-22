using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;

namespace Example.Infrastruture.Data.Repositories.Scrum
{
    public class ScrumCardMemberRepository : BaseRepository<ScrumCardMember>, IScrumCardMemberRepository
    {
        public ScrumCardMemberRepository(IConnectionFactory connectionFactory) : base("tb_scrum_card_members", connectionFactory)
        {
        }

    }
}