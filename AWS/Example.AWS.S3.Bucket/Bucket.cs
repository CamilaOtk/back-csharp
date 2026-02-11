using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Example.Domain.Core.Interfaces.Services.Aws;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace Example.AWS.S3.Bucket
{
    public class Bucket : IBuckets3AWS
    {
        private string bucketName { get; set; }
        private string accesskey { get; set; }
        private string secretkey { get; set; }

        public Bucket(Domain.Entities.AWS.Settings settings)
        {
            bucketName = settings.aws.bucket.bucketname;
            accesskey = settings.aws.awsCredentials.accessKey;
            secretkey = settings.aws.awsCredentials.secretKey;
        }

        public async Task<string> uploadStreamToS3Async(Stream streamfile, string contentType, string filePath, string fileName)
        {
            IAmazonS3 s3Client = new AmazonS3Client(accesskey, secretkey, RegionEndpoint.USEast1);

            var fileTransferUtility = new TransferUtility(s3Client);

            var fileTransferUtilityRequest = new TransferUtilityUploadRequest
            {
                BucketName = bucketName,
                InputStream = streamfile,
                ContentType = contentType,
                PartSize = 6291456, // 6 MB.
                Key = filePath + "/" + fileName,
            };

            await fileTransferUtility.UploadAsync(fileTransferUtilityRequest);

            GetPreSignedUrlRequest request1 = new GetPreSignedUrlRequest
            {
                BucketName = bucketName,
                Key = filePath + "/" + fileName,
                Expires = DateTime.Now.AddYears(15)
            };
            return s3Client.GetPreSignedURL(request1);
        }

        public string uploadStreamToS3(Stream streamfile, string contentType, string filePath, string fileName)
        {
            IAmazonS3 s3Client = new AmazonS3Client(accesskey, secretkey, RegionEndpoint.USEast1);

            var fileTransferUtility = new TransferUtility(s3Client);

            var fileTransferUtilityRequest = new TransferUtilityUploadRequest
            {
                BucketName = bucketName,
                InputStream = streamfile,
                ContentType = contentType,
                PartSize = 6291456, // 6 MB.
                Key = filePath + @"/" + fileName,
            };

            fileTransferUtility.Upload(fileTransferUtilityRequest);

            GetPreSignedUrlRequest request1 = new GetPreSignedUrlRequest
            {
                BucketName = bucketName,
                Key = filePath + @"/" + fileName,
                Expires = DateTime.Now.AddYears(15)
            };
            return s3Client.GetPreSignedURL(request1);
        }

        public async Task<Dictionary<string, string>> GetFilesBucketS3()
        {
            IAmazonS3 s3Client = new AmazonS3Client(accesskey, secretkey, RegionEndpoint.USEast1);

            ListObjectsRequest listRequest = new ListObjectsRequest
            {
                BucketName = bucketName,
            };

            Dictionary<string, string> list = new Dictionary<string, string>();

            ListObjectsResponse listResponse;
            do
            {
                listResponse = await s3Client.ListObjectsAsync(listRequest);
                foreach (S3Object obj in listResponse.S3Objects)
                {
                    list.Add(obj.Key, " Size - " + obj.Size);
                }

                listRequest.Marker = listResponse.NextMarker;
            } while (listResponse.IsTruncated);

            return list;
        }

        public Stream Download(string filePath)
        {
            TransferUtility fileTransferUtility = new TransferUtility(new AmazonS3Client(accesskey, secretkey, RegionEndpoint.USEast1));

            // Note the 'fileName' is the 'key' of the object in S3 (which is usually just the file name)
            //fileTransferUtility.Download(filePath, bucketName, filePath);
            return fileTransferUtility.OpenStream(bucketName, filePath);
        }

        public byte[] DownloadFileZipBucketS3FromFilePath(string filePath)
        {
            WebClient webClient = new WebClient();
            webClient.Headers.Add("Accept: text/html, application/xhtml+xml, */*");
            webClient.Headers.Add("User-Agent: Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0)");
            return webClient.DownloadData(new Uri(filePath));
        }

        /// <summary>
        /// Delete file from BUCKET
        /// </summary>
        /// <param name="filePath">Key File</param>
        /// <returns></returns>
        public async Task Delete(string filePath)
        {
            IAmazonS3 s3Client = new AmazonS3Client(accesskey, secretkey, RegionEndpoint.USEast1);
            await s3Client.DeleteObjectAsync(new DeleteObjectRequest { BucketName = bucketName, Key = filePath });
        }

        /// <summary>
        /// GET KEY FILE FROM URL
        /// </summary>
        /// <param name="url">URL FILE BUCKET</param>
        /// <returns></returns>
        public string GetKeyFile(string url)
        {
            var spliturl = url.Replace("https://example-bucket.s3.amazonaws.com/", string.Empty).Split("/");
            spliturl[spliturl.Length - 1] = spliturl[spliturl.Length - 1].Split("?")[0];
            return string.Join("/", spliturl);
        }
    }
}

