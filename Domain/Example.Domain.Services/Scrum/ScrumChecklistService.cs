using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumChecklistService : BaseService<ScrumChecklist>, IScrumChecklistService
    {
        private readonly IScrumChecklistRepository scrumChecklistRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumChecklistService(IScrumChecklistRepository scrumChecklistRepository) : base(scrumChecklistRepository)
        {
            this.scrumChecklistRepository = scrumChecklistRepository;
        }
    }
}