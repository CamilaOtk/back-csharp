using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumChecklistItemService : BaseService<ScrumChecklistItem>, IScrumChecklistItemService
    {
        private readonly IScrumChecklistItemRepository scrumChecklistItemRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumChecklistItemService(IScrumChecklistItemRepository scrumChecklistItemRepository) : base(scrumChecklistItemRepository)
        {
            this.scrumChecklistItemRepository = scrumChecklistItemRepository;
        }
    }
}