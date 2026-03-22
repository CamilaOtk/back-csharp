using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumCardLabelService : BaseService<ScrumCardLabel>, IScrumCardLabelService
    {
        private readonly IScrumCardLabelRepository scrumCardLabelRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumCardLabelService(IScrumCardLabelRepository scrumCardLabelRepository) : base(scrumCardLabelRepository)
        {
            this.scrumCardLabelRepository = scrumCardLabelRepository;
        }
    }
}