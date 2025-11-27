namespace CloudPOEPart2.Models
{
    using Azure;
    using Azure.Data.Tables;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class ProductInfo : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTimeOffset? Timestamp { get; set; }

        [NotMapped]
        public ETag ETag { get; set; }
    }
}
