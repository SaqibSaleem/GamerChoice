using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Packages
    {
        [Key]
        public int Id { get; set; }
        public string PackageDepth { get; set; }
        public string PackageLength { get; set; }
        public string PackageName { get; set; }
        public int? PackagePosition { get; set; }
        public string? PackageWidth{ get; set; }
        public long? PackageCategoryId { get; set; }
    }
    public class PresetsInfo
    {
        public string PresetsInfoDepth { get; set; }
        public string PresetsInfoLength { get; set; }
        public string PresetsInfoWidth { get; set; }
        public string PresetsInfoName { get; set; }
        public string PresetsInfoCategoryName { get; set; }
    }
}
