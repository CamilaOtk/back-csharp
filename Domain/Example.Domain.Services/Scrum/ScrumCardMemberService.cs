using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumCardMemberService : BaseService<ScrumCardMember>, IScrumCardMemberService
    {
        private readonly IScrumCardMemberRepository scrumCardMemberRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumCardMemberService(IScrumCardMemberRepository scrumCardMemberRepository) : base(scrumCardMemberRepository)
        {
            this.scrumCardMemberRepository = scrumCardMemberRepository;
        }
    }
}