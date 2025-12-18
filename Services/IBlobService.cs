namespace AzureBlobProject.Services
{
    public interface IBlobService
    {
        Task<List<string>> GetAllBlobs();
        Task<string> GetBlob();
        Task CreateContainer(string containerName);
        Task DeleteContainer(string containerName);
    }
}
