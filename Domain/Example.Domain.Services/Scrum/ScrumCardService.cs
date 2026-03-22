using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumCardService : BaseService<ScrumCard>, IScrumCardService
    {
        private readonly IScrumCardRepository scrumCardRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumCardService(IScrumCardRepository scrumCardRepository) : base(scrumCardRepository)
        {
            this.scrumCardRepository = scrumCardRepository;
        }
    }
}