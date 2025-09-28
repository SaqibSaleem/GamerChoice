using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetItemConditionByCategoryIdResponse
    {

        public class GetItemConditionsList
        {
            public Itemconditionpolicy[] itemConditionPolicies { get; set; }
        }

        public class Itemconditionpolicy
        {
            public string categoryTreeId { get; set; }
            public string categoryId { get; set; }
            public bool itemConditionRequired { get; set; }
            public Itemcondition[] itemConditions { get; set; }
        }

        public class Itemcondition
        {
            public string conditionId { get; set; }
            public string conditionDescription { get; set; }
        }

    }
}
