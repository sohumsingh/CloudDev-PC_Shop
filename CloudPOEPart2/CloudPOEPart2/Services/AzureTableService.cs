//commenting out all services as they are not needed for part 3
/*

namespace CloudPOEPart2.Services
{
    using Azure.Data.Tables;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class AzureTableService
    {
        private readonly TableServiceClient _tableServiceClient;

        // URLs for Azure Functions
        public string ProductFunctionUrl { get; set; }
        public string CustomerFunctionUrl { get; set; }

        public AzureTableService(string connectionString)
        {
            _tableServiceClient = new TableServiceClient(connectionString);
            // Initialize the function URLs here
            ProductFunctionUrl = "https://st10257909functionabc.azurewebsites.net/api/AddProduct?code=Mw7OATVxHpd51CHtEECo7e_LXhVzD9DQmyc236I9q2DkAzFux8CwZQ%3D%3D";
            CustomerFunctionUrl = "https://st10257909functionabc.azurewebsites.net/api/AddCustomer?code=d-zkNBEi0uLSXDMU02r5N_He6I8AcwvejvhSS9aYZ7xQAzFu1S-rYQ%3D%3D";
        }

        public async Task AddEntityAsync<T>(string tableName, T entity) where T : class, ITableEntity, new()
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.UpsertEntityAsync(entity);
        }

        public async Task<List<T>> GetEntitiesAsync<T>(string tableName) where T : class, ITableEntity, new()
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var entities = new List<T>();
            await foreach (var entity in tableClient.QueryAsync<T>())
            {
                entities.Add(entity);
            }
            return entities;
        }
    }
}

*/