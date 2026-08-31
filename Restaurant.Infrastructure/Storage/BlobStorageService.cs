using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;
using Restaurants.Domain.Interfaces;
using Restaurants.Infrastructure.Configurations;

namespace Restaurants.Infrastructure.Storage;

public class BlobStorageService(IOptions<BlobStorageSettings> blobStorageSettingsOptions) : IBlobStorageService
{
    private readonly BlobStorageSettings _blobStorageSettings = blobStorageSettingsOptions.Value;

    public Task<string> UploadToBlobAsync(Stream data, string fileName) =>
        UploadAsync(data, fileName, _blobStorageSettings.LogosContainerName);

    public Task<string> UploadDishPhotoAsync(Stream data, string fileName) =>
        UploadAsync(data, fileName, _blobStorageSettings.DishesContainerName);

    private async Task<string> UploadAsync(Stream data, string fileName, string containerName)
    {
        if (string.IsNullOrWhiteSpace(containerName))
        {
            throw new InvalidOperationException("Blob container name is not configured.");
        }

        var blobServiceClient = new BlobServiceClient(_blobStorageSettings.ConnectionString);
        var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
        await blobContainerClient.CreateIfNotExistsAsync();

        var blobName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var blobClient = blobContainerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(data, overwrite: true);
        return blobClient.Uri.ToString();
    }
}
