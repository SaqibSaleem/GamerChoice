using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetCategorySpecificsTaxonomyResult
    {

        public class GetCategorySpecificsTaxonomyResponse
        {
            public Aspect[] aspects { get; set; }
        }

        public class Aspect
        {
            public string localizedAspectName { get; set; }
            public Aspectconstraint aspectConstraint { get; set; }
            public Aspectvalue[] aspectValues { get; set; }
        }

        public class Aspectconstraint
        {
            public string aspectDataType { get; set; }
            public string itemToAspectCardinality { get; set; }
            public string aspectMode { get; set; }
            public bool aspectRequired { get; set; }
            public string aspectUsage { get; set; }
            public bool aspectEnabledForVariations { get; set; }
            public string[] aspectApplicableTo { get; set; }
            public int aspectMaxLength { get; set; }
        }

        public class Aspectvalue
        {
            public string localizedValue { get; set; }
        }

    }
}
