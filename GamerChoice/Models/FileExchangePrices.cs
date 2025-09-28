using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class FileExchangePrices
    {
        [Key]
        public int Id { get; set; }
        public string Action { get; set; }
        public string ItemId { get; set; }
        public double?  StartPrice { get; set; }
        public double?  Quantity { get; set; }
        public double? RowIndex { get; set; }
        public string CustomLabel { get; set; }
        public DateTime? AddedDateTime  { get; set; }
        public DateTime? UpdatedDateTime  { get; set; }
    }
}
