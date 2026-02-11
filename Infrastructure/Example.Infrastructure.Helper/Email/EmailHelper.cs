using Example.Infrastructure.Helper.Email.DynamoDB;
using Example.Infrastructure.Helper.Email.Models;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Notification;
using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Example.Infrastructure.Helper.Email
{
    /// <summary>
    /// Class for Email Methods
    /// </summary>
    public class EmailHelper : IEmailHelper
    {
        private readonly Credential credential;
        private readonly RetrieveAccountRepository _retrieveAccountRepository;

        public EmailHelper(Credential credentialEmail, string accessKeyDynamoDB, string secretKeyDynamoDB)
        {
            credential = credentialEmail;
            _retrieveAccountRepository = new RetrieveAccountRepository(accessKeyDynamoDB, secretKeyDynamoDB);
        }

        public UserRetrieveAccount GetKeyRetrieveAccount(string key)
        {
            return _retrieveAccountRepository.GetByKey(key).FirstOrDefault();
        }

        public async Task DeleteKeyRetrieveAccount(string key)
        {
            var result = _retrieveAccountRepository.GetByKey(key).FirstOrDefault();

            if (result != null)
                await _retrieveAccountRepository.DeleteRequest(result);
        }

        /// <summary>
        /// Method to Send Mail RetrieveAccount
        /// </summary>
        /// <param name="RetrieveAccount"></param>
        /// <returns>Error message in case of Error</returns>
        public void SendEmailMessage(EmailFrom from, EmailTo to, string message)
        {
            try
            {
                //var result = _retrieveAccountRepository.GetByOriginId(email.OriginId);

                //foreach (var item in result)
                //    await _retrieveAccountRepository.DeleteRequest(item);

                using (MailMessage mail = new MailMessage())
                {
                    var cred = credential;

                    mail.From = new MailAddress(from.From);

                    foreach (string item in to.EmailsTo)
                        mail.To.Add(new MailAddress(item));

                    mail.Subject = to.Subject;
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;

                    mail.IsBodyHtml = false;
                    mail.Body = message;
                    mail.BodyEncoding = System.Text.Encoding.UTF8;

                    mail.Priority = MailPriority.Normal;

                    var key = new Random();

                    var randomKey = key.Next().ToString();

                    //UserRetrieveAccount userRetrieveAccount = new ()
                    //{
                    //    Key = randomKey,
                    //    OriginId = email.OriginId,
                    //    Date = DateTime.UtcNow
                    //};

                    using (SmtpClient smtp = new SmtpClient())
                    {
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        smtp.EnableSsl = from.EnableSSL;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = /*new NetworkCredential("example@example.com.br", "senha1234"); */ new NetworkCredential(from.From, from.Password);
                        smtp.Host = /*"email-ssl.com.br";*/ from.SmtpAddress;
                        smtp.Port = from.PortNumber;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.Send(mail);
                    }
                    mail.Dispose();

                    // await _retrieveAccountRepository.AddRequest(userRetrieveAccount);
                }
            }
            catch (SmtpFailedRecipientException exception)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), exception.Message, exception.StatusCode.ToString()));
            }
            catch (Exception ex)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), ex.Message, null));
            }
        }


        /// <summary>
        /// Method to Send Mail RetrieveAccount
        /// </summary>
        /// <param name="RetrieveAccount"></param>
        /// <returns>Error message in case of Error</returns>
        public async void RetrieveAccount(RetrieveAccount email)
        {
            try
            {
                var result = _retrieveAccountRepository.GetByOriginId(email.OriginId);

                foreach (var item in result)
                    await _retrieveAccountRepository.DeleteRequest(item);

                using (MailMessage mail = new MailMessage())
                {
                    var cred = credential;

                    mail.From = new MailAddress(cred.EmailFrom);
                    mail.To.Add(email.EmailTo);

                    mail.Subject = "Recuperação de senha";
                    mail.IsBodyHtml = true;

                    mail.Body = @"<!doctype html>
                    <html>
                    <head>
                        <meta name='viewport' content='width=device-width' />
                        <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
                        <title>Simple Transactional Email</title>
                        <style>
                        </style>
                    </head>
                    <body class=''>
                        @content
                    </body>
                    </html>";
                    var key = new Random();

                    var randomKey = key.Next().ToString();

                    UserRetrieveAccount userRetrieveAccount = new UserRetrieveAccount()
                    {
                        Key = randomKey,
                        OriginId = email.OriginId,
                        Date = DateTime.UtcNow
                    };

                    mail.Body = mail.Body.Replace("@content", randomKey);

                    mail.IsBodyHtml = true;

                    using (SmtpClient smtp = new SmtpClient())
                    {
                        smtp.EnableSsl = cred.EnableSSL;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(cred.EmailFrom, cred.Password);
                        smtp.Host = cred.SmtpAddress;
                        smtp.Port = cred.PortNumber;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.Send(mail);
                    }

                    await _retrieveAccountRepository.AddRequest(userRetrieveAccount);
                }
            }
            catch (SmtpFailedRecipientException exception)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), exception.Message, exception.StatusCode.ToString()));
            }
            catch (Exception ex)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), ex.Message, null));
            }
        }
    }
}