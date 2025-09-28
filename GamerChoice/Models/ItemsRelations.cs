using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class ItemsRelations
    {
        [Key]
        public int Id { get; set; }
        public int ParentId { get; set; } = 0;
        public string SKU { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string Platform { get; set; }
        public string Condition { get; set; }
        public bool IsVerified { get; set; } = false;
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
        public DateTime? UpdatedDateTime { get; set; }
    }
}
