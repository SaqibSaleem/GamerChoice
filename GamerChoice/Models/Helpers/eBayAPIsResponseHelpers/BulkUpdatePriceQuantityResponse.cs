using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class BulkUpdatePriceQuantityResponses
    {
        public List<BulkUpdatePriceQuantityResponse> responses { get; set; }
        public List<Error> errors { get; set; }
    }

    public class BulkUpdatePriceQuantityResponse
    {
        public List<Error> errors { get; set; }
        public string offerId { get; set; }
        public string sku { get; set; }
        public int statusCode { get; set; }
        public List<Warning> warnings { get; set; }
    }
}
