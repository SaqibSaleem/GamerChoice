using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class BulkCreateInventoryItemRequest
    {
        public List<CreateInventoryItemRequest> createInventoryItemRequests { get; set; }
    }
    public class CreateInventoryItemRequest
    {
        public Availability availability { get; set; }
        public string condition { get; set; }
        public string eBayConditionEnum { get; set; }
        public string conditionDescription { get; set; }
        public Packageweightandsize packageWeightAndSize { get; set; }
        public Product product { get; set; }
        public string sku { get; set; }
        public string Category { get; set; }
        public int CategoryID { get; set; }
        public int ConditionID { get; set; }
        public string StartPrice { get; set; }
        public bool GetConditions { get; set; }
    }
}
