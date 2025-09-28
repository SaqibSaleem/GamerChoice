using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers
{
    public class BulkUpdatePriceQuantityRequest
    {
        public List<UpdatePriceQuantityRequest> requests { get; set; }
    }

    public class UpdatePriceQuantityRequest
    {
        public Offer offers { get; set; }
        public string sku { get; set; }
        public string StoreName { get; set; }

    }

    public class Offer
    {
        public string availableQuantity { get; set; }
        public string offerId { get; set; }
        public string ItemId { get; set; }
        public string Condition { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int? OldQuantityAvailable { get; set; }
        public Price price { get; set; }
    }
}
