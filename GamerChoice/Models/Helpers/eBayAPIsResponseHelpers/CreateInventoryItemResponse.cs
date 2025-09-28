using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class CreateInventoryItemResponses
    {
        public List<CreateInventoryItemResponse> responses { get; set; }
        public List<CreateInventoryItemWarning> warnings { get; set; }
        public List<CreateInventoryItemError> errors { get; set; }
    }

    public class CreateInventoryItemWarning
    {
        public string category { get; set; }
        public string domain { get; set; }
        public int errorId { get; set; }
        public string[] inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public string[] outputRefIds { get; set; }
        public List<CreateInventoryItemParameter> parameters { get; set; }
        public string subdomain { get; set; }
    }

    public class CreateInventoryItemParameter
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class CreateInventoryItemResponse
    {
        public int statusCode { get; set; }
        public string sku { get; set; }
        public string locale { get; set; }
        public List<Warning> warnings { get; set; }
        public List<CreateInventoryItemError> errors { get; set; }
    }

    public class CreateInventoryItemError
    {
        public int errorId { get; set; }
        public string domain { get; set; }
        public string category { get; set; }
        public string message { get; set; }
        public string longMessage { get; set; }
        public List<CreateInventoryItemParameter> parameters { get; set; }
    }

}
