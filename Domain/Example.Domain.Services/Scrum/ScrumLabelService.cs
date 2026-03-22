using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumLabelService : BaseService<ScrumLabel>, IScrumLabelService
    {
        private readonly IScrumLabelRepository scrumLabelRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumLabelService(IScrumLabelRepository scrumLabelRepository) : base(scrumLabelRepository)
        {
            this.scrumLabelRepository = scrumLabelRepository;
        }
    }
}