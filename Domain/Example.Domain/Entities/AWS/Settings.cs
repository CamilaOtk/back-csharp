namespace Example.Domain.Entities.AWS
{
    public class Settings
    {
        public AWS aws { get; set; }
        public class AWS
        {
            public S3Bucket bucket { get; set; }
            public AwsCredentials awsCredentials { get; set; }
            public class AwsCredentials
            {
                public string accessKey { get; set; }
                public string secretKey { get; set; }
            }

            public class S3Bucket
            {
                public string bucketname { get; set; }
                public string bucketregion { get; set; }
            }
        }
    }
}
