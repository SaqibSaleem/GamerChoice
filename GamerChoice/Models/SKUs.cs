using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class SKUs
    {
        [Key]
        public int Id { get; set; }
        public string SKU { get; set; }
        public string SkuTitle { get; set; }
        public string UPC { get; set; }
        public double? UniqueID { get; set; }
        public string Condition { get; set; }
    }
}
