using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumActivityService : BaseService<ScrumActivity>, IScrumActivityService
    {
        private readonly IScrumActivityRepository scrumActivityRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumActivityService(IScrumActivityRepository scrumActivityRepository) : base(scrumActivityRepository)
        {
            this.scrumActivityRepository = scrumActivityRepository;
        }
    }
}