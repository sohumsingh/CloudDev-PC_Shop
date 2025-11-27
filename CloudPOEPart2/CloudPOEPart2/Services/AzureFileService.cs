//commenting out all services as they are not needed for part 3
/*

using Azure.Storage.Files.Shares;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace CloudPOEPart2.Services
{
    public class AzureFileService
    {
        private readonly ShareServiceClient _shareServiceClient;
        private readonly HttpClient _httpClient;
        private const string FunctionUrl = "https://st10257909functionabc.azurewebsites.net/api/UploadFileFunction?code=PB295XX7lBuBVC8uaw1_0KEnkqRJHeIbbRkCbTB65tJpAzFuiKXdMw%3D%3D";

        public AzureFileService(string connectionString, HttpClient httpClient)
        {
            _shareServiceClient = new ShareServiceClient(connectionString);
            _httpClient = httpClient;
        }

        public async Task UploadFileAsync(string shareName, string directoryName, string fileName, Stream fileStream)
        {
            using (var content = new MultipartFormDataContent())
            {
                var streamContent = new StreamContent(fileStream);
                streamContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
                content.Add(streamContent, "file", fileName);

                var response = await _httpClient.PostAsync(FunctionUrl, content);
                response.EnsureSuccessStatusCode();
            }
        }

        public async Task<Stream> DownloadFileAsync(string shareName, string directoryName, string fileName)
        {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var directoryClient = shareClient.GetDirectoryClient(directoryName);
            var fileClient = directoryClient.GetFileClient(fileName);
            var downloadInfo = await fileClient.DownloadAsync();
            return downloadInfo.Value.Content;
        }

        public async Task<List<string>> ListFilesAsync(string shareName, string directoryName)
        {
            var shareClient = _shareServiceClient.GetShareClient(shareName);
            var directoryClient = shareClient.GetDirectoryClient(directoryName);
            var files = new List<string>();
            await foreach (var item in directoryClient.GetFilesAndDirectoriesAsync())
            {
                if (!item.IsDirectory)
                {
                    files.Add(item.Name);
                }
            }
            return files;
        }
    }
}
*/