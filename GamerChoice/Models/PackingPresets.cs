using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class PackingPresets
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string SkuPackageDepth { get; set; }
        public string SkuPackageLength { get; set; }
        public string SkuPackagewidth { get; set; }
        public string SkuPackingType { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightunit { get; set; }
        public int? CategoryId { get; set; }
    }
}
