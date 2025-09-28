using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class AppNotifications
    {
        [Key]
        public int ID { get; set; }
        public string UPC { get; set; }
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public string Date { get; set; }
        public string Action { get; set; }
        public int? OldQuantity { get; set; }
        public int? NewQuantity { get; set; }
        public float? OldPrice { get; set; }
        public float? NewPrice { get; set; }
        public string Condition { get; set; }
        public string Description { get; set; }
        public string TimeSpent { get; set; }
        public string AddedByUserEmail { get; set; }
        public Guid TransactionId { get; set; }
        public bool? IsSuccess { get; set; }
        public string StoreName { get; set; }
        public string OrderId { get; set; }
    }
}
