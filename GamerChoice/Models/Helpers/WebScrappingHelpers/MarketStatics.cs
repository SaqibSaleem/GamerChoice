using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.WebScrappingHelpers
{
    public class MarketStatics
    {
        public string HigherPrice_Shipping_All { get; set; }
        public string LowerPrice_Shipping_All { get; set; }
        public string PriceAverage_Shipping_All { get; set; } 
        public string HigherPrice_Shipping_New { get; set; }
        public string LowerPrice_Shipping_New { get; set; }
        public string PriceAverage_Shipping_New { get; set; }
        public string HigherPrice_Shipping_Used { get; set; }
        public string LowerPrice_Shipping_Used { get; set; }
        public string PriceAverage_Shipping_Used { get; set; }
        public string HigherPrice_All { get; set; }
        public string LowerPrice_All { get; set; }
        public string PriceAverage_All { get; set; }
        public string HigherPrice_New { get; set; }
        public string LowerPrice_New { get; set; }
        public string PriceAverage_NewOther { get; set; }
        public string HigherPrice_NewOther { get; set; }
        public string LowerPrice_NewOther { get; set; }
        public string PriceAverage_New { get; set; }
        public string HigherPrice_OpenBox { get; set; }
        public string LowerPrice_OpenBox { get; set; }
        public string PriceAverage_OpenBox { get; set; }
        public string HigherPrice_Refurbished { get; set; }
        public string LowerPrice_Refurbished { get; set; }
        public string PriceAverage_Refurbished { get; set; }
        public string HigherPrice_Used { get; set; }
        public string LowerPrice_Used { get; set; }
        public string PriceAverage_Used { get; set; }
        public string HigherPrice_Parts { get; set; }
        public string LowerPrice_Parts { get; set; }
        public string PriceAverage_Parts { get; set; }
        public string TotalCount { get; set; }
        public string Source { get; set; }
        public string ListingUrl { get; set; }
        public string ActiveListing { get; set; }
        public string LastScrappedDate { get; set; }
        public string HigherPrice_PreOwned { get; set; }
        public string LowerPrice_PreOwned { get; set; }
        public string PriceAverage_PreOwned { get; set; }
        public string PriceAverage_Shipping_PreOwned { get; set; }
        public string HigherPrice_Shipping_PreOwned { get; set; }
        public string LowerPrice_Shipping_PreOwned { get; set; }
        
        public string HigherPrice_BrandNew { get; set; }
        public string LowerPrice_BrandNew { get; set; }
        public string PriceAverage_BrandNew { get; set; }
        public string PriceAverage_Shipping_BrandNew { get; set; }
        public string HigherPrice_Shipping_BrandNew { get; set; }
        public string LowerPrice_Shipping_BrandNew { get; set; }
        public string maxMarketLow { get; set; }
        public string maxMarketHigh { get; set; }

        public string EbayCategoty { get; set; }

        public string InternalCategory { get; set; }

        public List<string> ConditionExclude { get; set; }
    }
}
