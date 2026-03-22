using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumBoardService : BaseService<ScrumBoard>, IScrumBoardService
    {
        private readonly IScrumBoardRepository scrumBoardRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumBoardService(IScrumBoardRepository scrumBoardRepository) : base(scrumBoardRepository)
        {
            this.scrumBoardRepository = scrumBoardRepository;
        }
    }
}