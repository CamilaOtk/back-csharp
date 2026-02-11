using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Example.Application.DTOs.Email
{
    public class EmailDto : Base.BaseDto
    {
        [StringLength(120)]
        [Required]
        public string Name { get; set; }

        public IEnumerable<ActionEmail.ActionEmailDto> ActionEmails { get; set; }
        public IEnumerable<EmailAction.EmailActionDto> EmailActions { get; set; }

        public override object AsHash()
        {
            return new
            {
                Id,
                Name,
                ActionEmails,
                EmailActions,
                LastChange,
                RegistrationDate
            };
        }

        public class EmailPOST
        {
            [Required]
            public string Name { get; set; }

        }


        public class EmailPUT
        {
            [Required]
            public string Name { get; set; }

        }
    }
}
