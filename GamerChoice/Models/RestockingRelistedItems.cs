using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class RestockingRelistedItems
    {
        [Key]
        public int Id { get; set; }
        public string SKU { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string StoreName { get; set; }
        public DateTime AddedDateTime { get; set; }
    }
}
