//commenting out all services as they are not needed for part 3
/*

using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CloudPOEPart2.Services
{
    public class AzureQueueService
    {
        private readonly QueueServiceClient _queueServiceClient;
        private readonly HttpClient _httpClient;
        private const string FunctionUrl = "https://st10257909functionabc.azurewebsites.net/api/EnqueueMessageFunction?code=8RD4ujC7l-vs5qRLZev7OMtdWIQce-15nc0jfvRMe_hbAzFuOd5Dhw%3D%3D";

        public AzureQueueService(string connectionString, HttpClient httpClient)
        {
            _queueServiceClient = new QueueServiceClient(connectionString);
            _httpClient = httpClient;
        }

        public async Task SendMessageAsync(string queueName, string message)
        {
            // Enqueue the message using Azure Function
            var content = new StringContent($"{{\"message\":\"{message}\"}}", Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(FunctionUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to enqueue message via Azure Function.");
            }
        }

        public async Task<QueueMessage[]> ReceiveMessagesAsync(string queueName, int maxMessages = 10)
        {
            var queueClient = _queueServiceClient.GetQueueClient(queueName);
            var response = await queueClient.ReceiveMessagesAsync(maxMessages);
            return response.Value.ToArray();
        }
    }
}
*/