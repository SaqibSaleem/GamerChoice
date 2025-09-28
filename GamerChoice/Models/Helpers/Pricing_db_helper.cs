using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class Pricing_db_helper
    {
        public Pricing_DB pricing_DB { get; set; }
        public string eBaySalesUrl { get; set; }
        public string eBayMarketUrl { get; set; }
    }  
    
    public class UpcOtherConditionPricing
    { 
        public string LogsSku { get; set; }
        public string ItemId { get; set; }
        public string listingSKU { get; set; }
        public string condition { get; set; }
        public string sku { get; set; }
        public double? CurrentPrice { get; set; }
        public double? BuyItNowPrice { get; set; }
        public double? Quantity { get; set; }
        public double? QuantityAvailable { get; set; } 
        public bool? IsListed { get; set; }
 
    }
    public class UpcOtherConditionPricing1
    {
        public string LogsSku { get; set; }
        public string ItemId { get; set; }
        public string listingSKU { get; set; }
        public string condition { get; set; }
        public string sku { get; set; }
        public int logsquantity { get; set; }
        public double? CurrentPrice { get; set; }
        public double? BuyItNowPrice { get; set; }
        public double? Quantity { get; set; }
        public double? QuantityAvailable { get; set; }
        public bool? IsListed { get; set; }

    }

}
