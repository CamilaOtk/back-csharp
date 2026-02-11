using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Services.Aws
{
    public interface IBuckets3AWS
    {
        Task<string> uploadStreamToS3Async(Stream streamfile, string contentType, string filePath, string fileName);
        string uploadStreamToS3(Stream streamfile, string contentType, string filePath, string fileName);
        Task<Dictionary<string, string>> GetFilesBucketS3();
        byte[] DownloadFileZipBucketS3FromFilePath(string filePath);
        Stream Download(string filePath);
        Task Delete(string filePath);
        string GetKeyFile(string url);

    }
}
