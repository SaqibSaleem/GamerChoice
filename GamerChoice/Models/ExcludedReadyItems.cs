using System;
using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class ExcludedReadyItems
    {
        [Key]
        public int Id { get; set; }
        public string SKU { get; set; }
        public DateTime AddedDateTime { get; set; } = DateTime.Now;
    }
    
    public class ExcludedReadyItemsHelper
    {
        public string SKU { get; set; }
    }
}
