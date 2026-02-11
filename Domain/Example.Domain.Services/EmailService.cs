using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Entities;
using Example.Domain.Services.Base;

namespace Example.Domain.Services
{
    public class EmailService : BaseService<Email>, IEmailService
    {
        private readonly IEmailRepository emailRepository;

        public EmailService(IEmailRepository emailRepository) : base(emailRepository)
        {
            this.emailRepository = emailRepository;
        }
    }
}