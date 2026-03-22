using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumBoardMemberService : BaseService<ScrumBoardMember>, IScrumBoardMemberService
    {
        private readonly IScrumBoardMemberRepository scrumBoardMemberRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumBoardMemberService(IScrumBoardMemberRepository scrumBoardMemberRepository) : base(scrumBoardMemberRepository)
        {
            this.scrumBoardMemberRepository = scrumBoardMemberRepository;
        }
    }
}