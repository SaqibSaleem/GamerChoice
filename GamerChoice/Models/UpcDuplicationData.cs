using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class UpcDuplicationData
    {
        [Key]
        public long Id { get; set; }
        public long UniqueId { get; set; }
        public string UPC { get; set; }
        public string SKU { get; set; }
        public string Description { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateTime { get; set; }
    }
}
