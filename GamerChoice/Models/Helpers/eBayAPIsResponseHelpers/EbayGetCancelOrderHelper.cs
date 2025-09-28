using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class EbayGetCancelOrderHelper
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
        public class RequestRefundAmount
        {
            public double value { get; set; }
            public string currency { get; set; }
        }

        public class CancelRequestDate
        {
            public DateTime value { get; set; }
        }

        public class CancelCloseDate
        {
            public DateTime value { get; set; }
        }

        public class LineItem
        {
            public string itemId { get; set; }
            public string transactionId { get; set; }
            public string itemTitle { get; set; }
            public int cancelQuantity { get; set; }
            public string relistEligibilityCodeEnum { get; set; }
            public int relistedItemId { get; set; }
        }

        public class SellerResponseDueDate
        {
            public DateTime value { get; set; }
        }

        public class Cancellation
        {
            public string cancelId { get; set; }
            public string marketplaceId { get; set; }
            public string legacyOrderId { get; set; }
            public string requestorType { get; set; }
            public string cancelReason { get; set; }
            public string cancelState { get; set; }
            public string cancelStatus { get; set; }
            public string cancelCloseReason { get; set; }
            public string partialOrderType { get; set; }
            public string paymentStatus { get; set; }
            public RequestRefundAmount requestRefundAmount { get; set; }
            public CancelRequestDate cancelRequestDate { get; set; }
            public CancelCloseDate cancelCloseDate { get; set; }
            public List<LineItem> lineItems { get; set; }
            public object buyerId { get; set; }
            public int sellerId { get; set; }
            public SellerResponseDueDate sellerResponseDueDate { get; set; }
        }

        public class CancelOrderPaginationOutput
        {
            public int offset { get; set; }
            public int limit { get; set; }
            public int totalPages { get; set; }
            public int totalEntries { get; set; }
        }

        public class ParentEbayGetCancelOrder
        {
            public List<Cancellation> cancellations { get; set; }
            public int total { get; set; }
            public CancelOrderPaginationOutput CancelOrderPaginationOutput { get; set; }
        }


    }
}
