using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ReportingData
    {

        public List<GetListedUnlistedItemsByStore> GetListedUnlistedItemsByStoreList { get; set; }
        public double ReportItem { get; set; }
        public double NetWorth { get; set; }
        public int RecordCount { get; set; }
        public int LocationCount { get; set; }
    }
    public class GetListedUnlistedItemsByStore
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public string SKU { get; set; }
        public int ListedQuantity { get; set; }
        public int WareHouseQuantity { get; set; }
        public double? ListedPrice { get; set; }
        public double? WareHousePrice { get; set; }
        public double? Price { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public string Images { get; set; }
        public string SkuShippingProfile { get; set; }
        public string skuPackageDepth { get; set; }
        public string skuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public int TotalCount { get; set; }

        public string eBayUrl { get; set; }
        [NotMapped]
        public double MSRPPrice { get; set; }
        [NotMapped]
        public double Percentage { get; set; }
    }
}
