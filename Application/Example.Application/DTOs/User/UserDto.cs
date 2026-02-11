using Example.Application.DTOs.Base;
using Example.Domain.Helper;
using System;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.User
{
    public class UserDto : BaseDto
    {
        [StringLength(100)]
        [Required]
        public string Name { get; set; }

        [StringLength(100)]

        public string LastName { get; set; }

        [StringLength(11)]

        public string Cpf { get; set; }

        [StringLength(100)]
        [Required]
        public string Email { get; set; }

        [StringLength(25)]
        [Required]
        public string Password { get; set; }

        [StringLength(200)]
        public string PhotoUser { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        public int CodeTypeUser { get; set; }

        public bool Status { get; set; }

        public DateTime BirthDate { get; set; }

        public override object AsHash()
        {
            return new
            {
                Id,
                Cpf,
                Name,
                Email,
                Phone,
                Status,
                Password,
                LastName,
                BirthDate,
                PhotoUser,
                LastChange,
                CodeTypeUser,
                RegistrationDate
            };
        }
    }

    public class UserPost
    {
        [Required]
        public string Name { get; set; }

        public bool Status { get; set; }

        public string LastName { get; set; }

        public string Cpf { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Phone { get; set; }

        [Required]
        public int CodeTypeUser { get; set; }

        public DateTime BirthDate { get; set; }

        public TermStatus TermUserStatus { get; set; }
    }

    public class UserPostDefault
    {
        [Required]
        public string Name { get; set; }

        public string LastName { get; set; }

        public string Cpf { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Phone { get; set; }

        public DateTime BirthDate { get; set; }
        public TermStatus TermUserStatus { get; set; }
    }


    public class UserPUT
    {
        [Required]
        public string Name { get; set; }

        public bool Status { get; set; }


        public string LastName { get; set; }


        public string Cpf { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Phone { get; set; }

        [Required]
        public int CodeTypeUser { get; set; }

        public DateTime BirthDate { get; set; }
    }
}
