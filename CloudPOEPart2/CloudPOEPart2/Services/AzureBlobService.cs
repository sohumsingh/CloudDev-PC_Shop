//commenting out all services as they are not needed for part 3
/*

using Azure.Storage.Blobs;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace CloudPOEPart2.Services
{
    public class AzureBlobService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly HttpClient _httpClient;
        private readonly string _functionUrl = "https://st10257909functionabc.azurewebsites.net/api/UploadBlobFunction?code=H_NVyNXi4elLe0lYeMPC695l4Xax6sDgPQDyEbahlMfAAzFuQROgcw%3D%3D";

        public AzureBlobService(string connectionString)
        {
            _blobServiceClient = new BlobServiceClient(connectionString);
            _httpClient = new HttpClient();
        }

        public async Task<string> UploadBlobAsync(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                using (var content = new MultipartFormDataContent())
                {
                    using (var stream = file.OpenReadStream())
                    {
                        var fileContent = new StreamContent(stream);
                        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType);
                        content.Add(fileContent, "file", file.FileName);

                        var response = await _httpClient.PostAsync(_functionUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            return "File uploaded successfully.";
                        }
                        else
                        {
                            return "Error uploading file: " + response.ReasonPhrase;
                        }
                    }
                }
            }
            return "No file selected.";
        }

        public async Task<List<string>> ListBlobsAsync(string containerName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobItems = containerClient.GetBlobsAsync();

            var blobNames = new List<string>();
            await foreach (var blobItem in blobItems)
            {
                blobNames.Add(blobItem.Name);
            }

            return blobNames;
        }

        public string GetBlobUrl(string containerName, string blobName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            return blobClient.Uri.AbsoluteUri;
        }
    }
}
*/