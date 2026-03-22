using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumListService : BaseService<ScrumList>, IScrumListService
    {
        private readonly IScrumListRepository scrumListRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumListService(IScrumListRepository scrumListRepository) : base(scrumListRepository)
        {
            this.scrumListRepository = scrumListRepository;
        }
    }
}