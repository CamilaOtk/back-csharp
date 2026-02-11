using Example.Infrastruture.Notification;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Example.Domain.Entities.Base
{
    public abstract class BaseEntity : Notifiable
    {
        [Description("ColumnTable=Id;")]
        public virtual int Id { get; set; }

        [Description("ColumnTable=DataCriacao;")]
        public DateTime CreatedAt { get; set; }

        [Description("ColumnTable=UltimaAtualizacao;")]
        public DateTime? UpdatedAt { get; set; }

        public string[] GetDescriptionsPropertys()
        {
            List<string> descriptions = new List<string>();

            typeof(User).GetProperties().ToList().ToList().ForEach((prop) =>
            {
                try
                {
                    var description = ((DescriptionAttribute)prop.GetCustomAttributes
                        (typeof(DescriptionAttribute), true)[0]).Description;

                    descriptions.Add(description.Split(";")[0].Split("=")[1]);
                }
                catch
                {
                    throw new Exception($"Property does not have a description attribute ({prop.Name}).");
                }
            });

            return descriptions.ToArray();
        }

        public virtual bool IsValid()
        {
            Runtime.DataAnnotationValidator(ClassGuid, this);
            return Runtime.IsValid(ClassGuid);
        }
    }
}