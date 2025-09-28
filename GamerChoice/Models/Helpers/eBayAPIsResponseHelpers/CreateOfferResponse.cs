using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class BulkCreateOfferResponse
    {
        public List<BulkOfferResponse> responses { get; set; }
        public List<BulkCreateOfferResponseError> errors { get; set; }
    }
    public class CreateOfferWarning
    {
        public string category { get; set; }
        public string domain { get; set; }
        public string errorId { get; set; }
        public List<string> inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public List<string> outputRefIds { get; set; }
        public List<CreateOfferParameter> parameters { get; set; }
        public string subdomain { get; set; }
    }

    public class CreateOfferParameter
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class CreateOfferError
    {
        public int errorId { get; set; }
        public string domain { get; set; }
        public string subdomain { get; set; }
        public string category { get; set; }
        public string message { get; set; }
        public List<CreateOfferParameter> parameters { get; set; }
    }

    public class BulkOfferResponse
    {
        public List<BulkCreateOfferResponseError> errors { get; set; }
        public string format { get; set; }
        public string marketplaceId { get; set; }
        public string offerId { get; set; }
        public string sku { get; set; }
        public string statusCode { get; set; }
        public List<CreateOfferWarning> warnings { get; set; }
    }

    public class BulkCreateOfferResponseError
    {
        public string category { get; set; }
        public string domain { get; set; }
        public string errorId { get; set; }
        public List<string> inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public List<string> outputRefIds { get; set; }
        public string subdomain { get; set; }
        public List<CreateOfferParameter> parameters { get; set; }
    }
}
