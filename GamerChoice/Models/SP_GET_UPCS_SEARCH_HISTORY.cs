using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models
{
    public class SP_GET_UPCS_SEARCH_HISTORY
    {
        public string Upc { get; set; }
        public string Title { get; set; }
        public string UpdatedDateTime { get; set; }
    }
    public class GetItemsConditions
    {
        public double? SalePrice { get; set; }
        public string Condition { get; set; }
        public DateTime SaleDate { get; set; }
        public long rk { get; set; }
    }
    public class UrlOnCondition
    {
        public string SKU { get; set; }
        public string Condition { get; set; }
        public string eBayUrl { get; set; }
        public string LSKU { get; set; }
    }

    public class UrlAndPriceOnCondition
    {
        public string SKU { get; set; }
        public string Condition { get; set; }
        public string eBayUrl { get; set; }
        public string LSKU { get; set; }

        public double? Price { get; set; }
 
        public DateTime ListedDate { get; set; }
      
    }

}
