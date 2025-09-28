using System;

namespace Sku_scanning_app.Models
{
    public class WalMartApiResult
    {
        public int Id { get; set; }
        public string itemId { get; set; }
        public bool isMarketPlaceItem { get; set; }
        public string images { get; set; }
        public string customerRating { get; set; }
        public bool freeShipping { get; set; }
        public int offerCount { get; set; }
        public string price { get; set; }
        public string title { get; set; }
        public string brand { get; set; }
        public string productType { get; set; }
        public string categories { get; set; }

        public int? numReviews { get; set; }

        public DateTime InsertedDate { get; set; }

        public string upc { get; set; }
    }
}
