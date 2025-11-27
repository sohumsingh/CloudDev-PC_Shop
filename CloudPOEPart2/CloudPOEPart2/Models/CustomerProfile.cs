namespace CloudPOEPart2.Models;
using Azure;
using Azure.Data.Tables;
using System.ComponentModel.DataAnnotations.Schema;

public class CustomerProfile : ITableEntity
{
    public string PartitionKey { get; set; }
    public string RowKey { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string CustomerId { get; set; }
    public DateTimeOffset? Timestamp { get; set; }

    [NotMapped]
    public ETag ETag { get; set; }

}
