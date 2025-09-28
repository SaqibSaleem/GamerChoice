using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class UPC_Helpers
    {
        public class UPCandSKU
        {
            public int Id { get; set; }
            public string UPC { get; set; }
            public string SKU { get; set; }
            public double? UniqueID { get; set; }
            public string ProductName { get; set; }
            public string Platform { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string ASIN { get; set; }
            public double? EPID { get; set; }
            public string ProductShortName { get; set; }
            public string RealeaseYear { get; set; }
            public string Verified { get; set; }
            public string GameName { get; set; }
            public string CoverPicture { get; set; }
            public string Brand { get; set; }
            public string CompatibleProduct { get; set; }
            public string Type { get; set; }
            public string Connectivity { get; set; }
            public string CompatibleModel { get; set; }
            public string Color { get; set; }
            public string Material { get; set; }
            public string CableLength { get; set; }
            public string MPN { get; set; }
            public string Features { get; set; }
            public string WirelessRange { get; set; }
            public string BundleDescription { get; set; }
            public DateTime AaddedDateTime { get; set; } 
            public DateTime UpdatedDateTime { get; set; } 
            public List<SKUs> SkuList { get; set; }
        }


        public class Helper_UPCs
        { 
            public int Id { get; set; }
            public string UPC { get; set; }
            public object SKU { get; set; }
            public double? UniqueID { get; set; }
            public string ProductName { get; set; }
            public string Platform { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string ASIN { get; set; }
            public double? EPID { get; set; }
            public string ProductShortName { get; set; }
            public string RealeaseYear { get; set; }
            public string Verified { get; set; }
            public string GameName { get; set; }
            public string CoverPicture { get; set; }
            public string Brand { get; set; }
            public string CompatibleProduct { get; set; }
            public string Type { get; set; }
            public string Connectivity { get; set; }
            public string CompatibleModel { get; set; }
            public string Color { get; set; }
            public string Material { get; set; }
            public string CableLength { get; set; }
            public string MPN { get; set; }
            public string Features { get; set; }
            public string WirelessRange { get; set; }
            public string BundleDescription { get; set; }
            public DateTime AaddedDateTime { get; set; } = DateTime.Now;
            public DateTime UpdatedDateTime { get; set; } = DateTime.Now;
        }
    }
}
