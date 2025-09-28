using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.EbayMappingHelper
{
    public class AddEbayMappingHelper
    {
        public List<CategorySpecifics> CategorySpecifics { get; set; }
        public List<string> eBayCondition { get; set; }
        public List<double?> ConditionIdListing { get; set; }
        public List<double?> ConditionIdPricing { get; set; }
        public class eBayConditions
        {
            public string eBayCondition { get; set; }
        }
        public class ConditionIdListings
        {
            public double? ConditionIdListing { get; set; }
        }
        public class ConditionIdPricings
        {
            public double? ConditionIdPricing { get; set; }
        }
    }
}
