using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class PickingCorrection
    {
        [Key]
        public long Id { get; set; }
        public long? LogId { get; set; }
        public string Location { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string SKU { get; set; }
        public string ItemNumber { get; set; }
        public string UPC { get; set; }
        public double? SalesPrice { get; set; }
        public int? SalesRecordNumber { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDateTime { get; set; } = DateTime.UtcNow;
    }
}
