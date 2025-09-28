using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{

    public class PublishOfferResponse
    {
        public string listingId { get; set; }
        public PublishOfferError[] errors { get; set; }
        public PublishOfferWarning[] warnings { get; set; }
    }

    public class PublishOfferWarning
    {
        public string category { get; set; }
        public string domain { get; set; }
        public string errorId { get; set; }
        public string[] inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public string[] outputRefIds { get; set; }
        public PublishOfferParameter[] parameters { get; set; }
        public string subdomain { get; set; }
    }

    public class PublishOfferParameter
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class PublishOfferError
    {
        public int errorId { get; set; }
        public string domain { get; set; }
        public string subdomain { get; set; }
        public string category { get; set; }
        public string message { get; set; }
    }

    public class BulkPublishOfferResponse
    {
        public List<BulkPublishOfferResponses> responses { get; set; }
    }

    public class BulkPublishOfferResponses
    {
        public BulkPublishOfferError[] errors { get; set; }
        public string listingId { get; set; }
        public string offerId { get; set; }
        public string statusCode { get; set; }
        public PublishOfferWarning[] warnings { get; set; }
    }

    public class BulkPublishOfferError
    {
        public string category { get; set; }
        public string domain { get; set; }
        public string errorId { get; set; }
        public string[] inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public string[] outputRefIds { get; set; }
        public PublishOfferParameter[] parameters { get; set; }
        public string subdomain { get; set; }
    }
}
