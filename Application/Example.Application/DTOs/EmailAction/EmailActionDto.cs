using Example.Application.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.EmailAction
{
    public class EmailActionDto : BaseDto
    {
        [Required]
        public int EmailId { get; set; }

        public int AcaoId { get; set; }



        public override object AsHash()
        {
            return new
            {
                Id,
                EmailId,
                AcaoId,
                LastChange,
                RegistrationDate
            };
        }

        public class EmailActionPOST
        {
            [Required]
            public int EmailId { get; set; }

            public int AcaoId { get; set; }

        }


        public class EmailActionPUT
        {
            [Required]
            public int EmailId { get; set; }

            public int AcaoId { get; set; }

        }
    }
}
