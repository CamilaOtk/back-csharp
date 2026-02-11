using Example.Infrastructure.Helper.Email.Models;
using System.Threading.Tasks;

namespace Example.Infrastructure.Helper.Interfaces.Helper
{
    public interface IEmailHelper
    {
        void RetrieveAccount(RetrieveAccount email);
        UserRetrieveAccount GetKeyRetrieveAccount(string key);
        Task DeleteKeyRetrieveAccount(string key);
        void SendEmailMessage(EmailFrom from, EmailTo to, string message);
    }
}