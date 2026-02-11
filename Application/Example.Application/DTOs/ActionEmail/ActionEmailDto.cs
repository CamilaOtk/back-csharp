using Example.Application.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.ActionEmail
{
    public class ActionEmailDto : BaseDto
    {
        [Required]
        public string Name { get; set; }

        public override object AsHash()
        {
            return new
            {
                Id,
                Name,
                LastChange,
                RegistrationDate
            };
        }

        public class EmailActionPOST
        {
            [Required]
            public string Name { get; set; }
        }

        public class EmailActionPUT
        {
            [Required]
            public string Name { get; set; }
        }
    }
}
