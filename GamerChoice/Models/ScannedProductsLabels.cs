using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ScannedProductsLabels
    {
        [Key]
        public int Id { get; set; }
        public string ImagePath { get; set; }
        public string UPC { get; set; }
        public string SKU { get; set; }
        //public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.UtcNow;
    }
}
