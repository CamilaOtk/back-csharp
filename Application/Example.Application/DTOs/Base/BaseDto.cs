using System;

namespace Example.Application.DTOs.Base
{
    public abstract class BaseDto
    {
        public virtual int Id { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime LastChange { get; set; }

        public virtual object AsHash()
        {
            return new
            {
                Id,
                RegistrationDate,
                LastChange
            };
        }
    }
}