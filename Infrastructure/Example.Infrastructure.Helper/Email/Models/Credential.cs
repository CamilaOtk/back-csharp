namespace Example.Infrastructure.Helper.Email.Models
{
    public class Credential
    {
        public string EmailFrom { get; set; }
        public string Password { get; set; }
        public string SmtpAddress { get; set; }
        public bool EnableSSL { get; set; }
        public int PortNumber { get; set; }
    }
}