using System;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.EmailAction.CRUD.Base
{
    public class EmailActionBase
    {
        [Required]
        public int EmailId { get; set; }

        public int AcaoId { get; set; }

    }
}
