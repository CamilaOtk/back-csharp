namespace Example.Application.DTOs.User.Auth
{
    public class RetrieveAccount
    {
        public string Cpf { get; set; }
    }

    public class RetrieveAccountNewPassword
    {
        public string Key { get; set; }
        public string NewPassword { get; set; }
    }
}
