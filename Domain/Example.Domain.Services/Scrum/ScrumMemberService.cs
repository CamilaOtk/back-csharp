using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumMemberService : BaseService<ScrumMember>, IScrumMemberService
    {
        private readonly IScrumMemberRepository scrumMemberRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumMemberService(IScrumMemberRepository scrumMemberRepository) : base(scrumMemberRepository)
        {
            this.scrumMemberRepository = scrumMemberRepository;
        }
    }
}