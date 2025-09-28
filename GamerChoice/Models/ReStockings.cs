using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ReStockings
    {
        [Key]
        public long Id { get; set; }
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public long? UniqueID { get; set; }
        public int? LogsKey { get; set; }
        public bool IsProcessed { get; set; } = false;
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
        public bool SoftDelete { get; set; } = false;
        public long? NewLogId { get; set; }
        public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
        public bool? SkuImagesPending { get; set; }
        public bool? DimensionPending { get; set; }
    }
}
