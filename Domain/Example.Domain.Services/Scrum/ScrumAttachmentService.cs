using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;

namespace Example.Domain.Services.Scrum
{
    public class ScrumAttachmentService : BaseService<ScrumAttachment>, IScrumAttachmentService
    {
        private readonly IScrumAttachmentRepository scrumAttachmentRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public ScrumAttachmentService(IScrumAttachmentRepository scrumAttachmentRepository) : base(scrumAttachmentRepository)
        {
            this.scrumAttachmentRepository = scrumAttachmentRepository;
        }
    }
}