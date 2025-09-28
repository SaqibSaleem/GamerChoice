using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class SkuHelpers
    { 
        public class SkuAndSkuImages
        {
            public long Id { get; set; }
            public DateTime? DateCreated { get; set; }
            public string SkuTitle { get; set; }
            public string UserEmail { get; set; }
            public string UserName { get; set; }
            public string SkuImagesList { get; set; }
        }
        public class SkuImage
        { 
            public long Id { get; set; }
            public string ImageUrl { get; set; }
            public string EditedImageUrl { get; set; }

        }

        public class SKUs
        {
            public string SkuTitle { get; set; }
            public List<string> SkuImages { get; set; }
        }

        public class SkuImages
        {
            public string imageUrl { get; set; }
            [JsonProperty("EditedImageUrl")]
            public string EditedImageUrl { get; set; }
        }
        public class InventoryUpdateData
        {
            public string UPC { get; set; }
            public string SKU { get; set; }
            public double? Quantity { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public float? FinalPrice { get; set; }
            public Int64? rk { get; set; }
            public Int64 PricingId { get; set; }
            public string PricingSku { get; set; }
            public string SkuWeightMinor { get; set; }
            public string SkuWeightMajor { get; set; }
            public string PackingSKU { get; set; }
            public string FieldUPC { get; set; }
            public int? CategoryId { get; set; }

        }
        public class eBayMappingUpdateData
        {
            public string UPC { get; set; }
            public string SKU { get; set; }
            public double? Quantity { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string ListingSKU { get; set; }
            //public int? SDCategoryId { get; set; }
            public string SDCategory { get; set; }
            //public float? FinalPrice { get; set; }
            //public Int64? rk { get; set; }
            //public Int64 PricingId { get; set; }
            //public string PricingSku { get; set; }
            //public string SkuWeightMinor { get; set; }
            //public string SkuWeightMajor { get; set; }
            //public string PackingSKU { get; set; }
            //public string FieldUPC { get; set; }
            //public int? CategoryId { get; set; }

        }

        public class listedSkuTitle
        {
            public string SKU { get; set; }
            public string ItemId { get; set; }
            public string Store { get; set; }
        }

    }
}
