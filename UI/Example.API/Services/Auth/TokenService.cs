using Example.Application.DTOs.User;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Example.API.Services.Auth
{
    public abstract class TokenService
    {
        public static Generated GenerateToken(UserDto user, string Secret)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Secret);

            DateTime Created = DateTime.UtcNow;
            DateTime expires = Created.AddHours(24);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                new Claim(ClaimTypes.Name, JsonConvert.SerializeObject(user)),
                new Claim(ClaimTypes.DateOfBirth, user.BirthDate.ToString())
                }),
                Expires = expires,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new Generated()
            {
                Token = "Bearer " + tokenHandler.WriteToken(token),
                Created = Created,
                Expires = expires
            };
        }

        public class Generated
        {
            public string Token { get; set; }
            public DateTime Created { get; set; }
            public DateTime Expires { get; set; }
        }
    }
}