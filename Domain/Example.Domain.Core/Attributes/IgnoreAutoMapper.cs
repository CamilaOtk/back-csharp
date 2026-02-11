using System;

namespace Example.Domain.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class IgnoreAutoMapper : Attribute
    {
    }
}