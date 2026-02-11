using System;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.Email.CRUD.Base
{
    public class EmailBase
    {
        [Required]
        public string Name { get; set; }


    }
}
