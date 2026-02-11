using Amazon.DynamoDBv2.DataModel;
using System;

namespace Example.Infrastructure.Helper.Email.Models
{
    public class RetrieveAccount
    {
        public string EmailTo { get; set; }
        public int OriginId { get; set; }
        public string OriginName { get; set; }
    }

    [DynamoDBTable("ExampleRetrieveAccount")]
    public class UserRetrieveAccount
    {
        [DynamoDBHashKey]
        [DynamoDBProperty("OriginId")]
        public int OriginId { get; set; }

        [DynamoDBProperty("Key")]
        public string Key { get; set; }

        [DynamoDBProperty("Date")]
        public DateTime Date { get; set; }
    }
}