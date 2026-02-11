using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Entities;
using Example.Domain.Services.Base;

namespace Example.Domain.Services
{
    public class EmailActionService : BaseService<EmailAction>, IEmailActionService
    {
        private readonly IEmailActionRepository emailActionRepository;

        public EmailActionService(IEmailActionRepository emailActionRepository) : base(emailActionRepository)
        {
            this.emailActionRepository = emailActionRepository;
        }
    }
}