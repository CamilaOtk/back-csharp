using System;

namespace Example.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CustomSwaggerIgnore : Attribute
    {
    }
}
