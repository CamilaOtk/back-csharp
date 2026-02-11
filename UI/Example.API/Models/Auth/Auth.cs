using Example.API.Services.Auth;
using Example.Application.DTOs.User;
using System.ComponentModel.DataAnnotations;

namespace Example.API.Models.Auth
{
    public class Auth
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class ResponseAuth
    {
        public UserDto User { get; set; }
        public TokenService.Generated Auth { get; set; }
    }
}