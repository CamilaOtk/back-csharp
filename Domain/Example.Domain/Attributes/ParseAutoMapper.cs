using System;
namespace Example.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ParseAutoMapper : Attribute
    {
        public ParseAutoMapper(string columnName)
        {
            ColumnName = columnName;
        }

        public string ColumnName { get; set; }
    }
}
