namespace Example.Infrastructure.Helper.Email.Models
{
    public class EmailTo
    {
        public string[] EmailsTo { get; set; }
        public string Subject { get; set; }
        public string SmtpAddress { get; set; }
        public bool EnableSSL { get; set; }
        public int PortNumber { get; set; }
    }
}