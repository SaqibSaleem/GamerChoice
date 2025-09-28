using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class SkuPackingInfo
    {
        [Key]
        public int Id { get; set; }
        public DateTime? DateCreated { get; set; }
        public string SkuPackageDepth { get; set; }
        public string SkuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageTypeEnum { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuTitle { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string UserEmail { get; set; }
        public string Username { get; set; }
        //public long? UserID { get; set; }
        public long? PackingPresetId { get; set; }

    }
}
