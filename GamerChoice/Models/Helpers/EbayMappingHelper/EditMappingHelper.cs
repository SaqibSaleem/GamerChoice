using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.EbayMappingHelper
{
    public class EditMappingHelper
    {
        public List<CategorySpecifics> Specifics { get; set; }
        public eBayMapping mapping { get; set; }
        public List<string> eBayCondition { get; set; }
        public List<double?> ConditionIdListing { get; set; }
        public List<double?> ConditionIdPricing { get; set; }

    }
}
