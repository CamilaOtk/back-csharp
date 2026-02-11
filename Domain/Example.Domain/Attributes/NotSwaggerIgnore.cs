using System;
using System.Collections.Generic;
using System.Text;

namespace Example.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class NotSwaggerIgnore : Attribute
    {
    }
}
