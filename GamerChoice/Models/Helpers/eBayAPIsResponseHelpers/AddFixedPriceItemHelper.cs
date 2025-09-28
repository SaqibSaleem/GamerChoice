using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class AddFixedPriceItemHelper
    {
        public class AddFixedPriceList
        {
            public List<AddFixedPrice> ItemsList { get; set; }
        }
        public class FixedPriceItemObj
        {
            public string SKU { get; set; }
            public string UPC { get; set; }
            public string Title { get; set; }
            public string Category { get; set; }
            public int CategoryID { get; set; }
            public string Condition { get; set; }

            public int Quantity { get; set; }
            public int ActualWareHouseQuantity { get; set; }

            public double Start_Price { get; set; }
            public double SkuWeightMajor { get; set; }
            public double SkuWeightMinor { get; set; }
            public string SkuWeightUnit { get; set; }
            public string StoreName { get; set; }
        }
        public class AddFixedPrice
        {
            public string SKU { get; set; }
            public string UPC { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public int CategoryID { get; set; }
            public int ConditionID { get; set; }
            public string Condition { get; set; }
            public int DispatchTimeMax { get; set; }
            public int ListingDuration { get; set; }
            public int PostalCode { get; set; }
            public int Quantity { get; set; }
            public int ActualWareHouseQuantity { get; set; }
            public string ReturnsAcceptedOption { get; set; }
            public string RefundOption { get; set; }
            public int ReturnsWithinDaysOption { get; set; }
            public string ReturnPolicyDescription { get; set; }
            public string WeightMajorUnit { get; set; }
            public string WeightMinorUnit { get; set; }
            public double Start_Price { get; set; }
            public double Weight_Major { get; set; }
            public double Weight_Minor { get; set; }
            public string RefreshToken { get; set; }
            public string Specifics { get; set; }
            public string SpecificsJson { get; set; }
            public string Image { get; set; }
            public string PackageDepth { get; set; } 
            public string PackageLength { get; set; } 
            public string PackageWidth { get; set; } 
            public string SkuPackageType { get; set; } 
            public string SkuShippingProfile { get; set; } 
            public List<NameValueList> NameValueList { get; set; }
        }

        public class NameValueList
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }

        public class ItemSpecificFieldValue
        {
            public string FieldValues { get; set; }
            public string Fields { get; set; }
        }
    }
}
