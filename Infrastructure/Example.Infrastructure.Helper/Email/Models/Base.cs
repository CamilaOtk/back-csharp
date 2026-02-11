namespace Example.Infrastructure.Helper.Email.Models
{
    public abstract class Base
    {
        public string EmailTo { get; set; }
        public string Subject { get; set; }
        public string SmtpAddress { get; set; }
        public bool EnableSSL { get; set; }
        public int PortNumber { get; set; }
    }
}