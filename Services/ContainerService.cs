
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.ComponentModel;

namespace AzureBlobProject.Services
{
    public class ContainerService : IContainerService
    {
        private readonly BlobServiceClient _blobClient;
        public ContainerService(BlobServiceClient blobService)
        {
            _blobClient = blobService;
        }
        public async Task CreateContainer(string conatinerName)
        {
            BlobContainerClient blobContainerClient = _blobClient.GetBlobContainerClient(conatinerName);
            await blobContainerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

        }

        public async Task DeleteContainer(string conatinerName)
        {
            BlobContainerClient blobContainerClient = _blobClient.GetBlobContainerClient(conatinerName);
            await blobContainerClient.DeleteIfExistsAsync();
        }



        public async Task<List<string>> GetAllContainer()
        {
            List<string> containerName = new();
            await foreach (BlobContainerItem blobContainerItem in _blobClient.GetBlobContainersAsync())
            {
                containerName.Add(blobContainerItem.Name);
            }
            return containerName;
        }


        public Task<List<string>> GetAllContainerAndBlobs()
        {
            throw new NotImplementedException();
        }
    }
}
