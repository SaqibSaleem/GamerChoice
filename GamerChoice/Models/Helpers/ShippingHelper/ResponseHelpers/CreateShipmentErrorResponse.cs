using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class CreateShipmentErrorResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Error
        {
            public string error_source { get; set; }
            public string error_type { get; set; }
            public string error_code { get; set; }
            public string message { get; set; }
            public string field_name { get; set; }
            public string field_value { get; set; }
        }

        public class CreateShipmentErrorResponseParent
        {
            public string request_id { get; set; }
            public List<Error> errors { get; set; }
        }


    }
}
