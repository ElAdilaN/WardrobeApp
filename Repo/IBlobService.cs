using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Wardrobe.Model;

namespace Wardrobe.Repo
{
    public interface  IBlobService
    {

        public  Task<BlobInfo> GetBlobAsync(string blobName);


        public  Task<IEnumerable<string>> ListBlobsAsync();


        public  Task UploadFileAsync(string filePath, string fileName);

        public  Task DeleteBlobAsync(string blobName);

        public string GetBlobUrl(string blobName);



    }
}
