using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Wardrobe.Model;
using Wardrobe.Repo;

namespace Wardrobe.Services
{
    public class BlobService : IBlobService
    {
        private readonly BlobServiceClient _blobServiceClient ; 
        public BlobService(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient ;
        }

        public async Task<BlobInfo> GetBlobAsync(string blobName) {
            var containerClient = _blobServiceClient.GetBlobContainerClient("wardrobe") ;

            var blobClient = containerClient.GetBlobClient(blobName);
            
           var blobDownloadInfo =  await  blobClient.DownloadAsync();

            return new BlobInfo(blobDownloadInfo.Value.Content , blobDownloadInfo.Value.ContentType   );
        }


        public async Task<IEnumerable<string>> ListBlobsAsync()
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient("wardrobe") ;
            var items = new List<string>();

            await foreach (var blobItem in containerClient.GetBlobsAsync())
            {
                items.Add(blobItem.Name); 
            };

            return items; 
        }


        public async Task UploadFileAsync(string filePath , string fileName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient("wardrobe");
            var blobClient = containerClient.GetBlobClient(fileName);
            await blobClient.UploadAsync(filePath, new BlobHttpHeaders {ContentType = filePath.GetContentType() } );
        }

        public async Task DeleteBlobAsync(string blobName) {
            var containerClient = _blobServiceClient.GetBlobContainerClient("wardrobe");
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync();
        }

        public string GetBlobUrl(string blobName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient("wardrobe");
            var blobClient = containerClient.GetBlobClient(blobName);
            return blobClient.Uri.ToString();
        }



    }
}
