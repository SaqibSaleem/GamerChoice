using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class TempMultipleUPCData
    {
        [Key]
        public int Id { get; set; }
        public string OldUPC { get; set; }
        public string NewUPC { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        public string Location { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
    }
}
