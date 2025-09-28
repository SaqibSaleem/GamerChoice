using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class GetRatesErrorResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class GetRatesErrorResponseError
        {
            public string error_source { get; set; }
            public string error_type { get; set; }
            public string error_code { get; set; }
            public string message { get; set; }
            public string carrier_id { get; set; }
            public string carrier_code { get; set; }
            public string carrier_name { get; set; }
        }

        public class GetRatesErrorResponseParent
        {
            public List<object> rates { get; set; }
            public List<object> invalid_rates { get; set; }
            public string rate_request_id { get; set; }
            public string shipment_id { get; set; }
            public DateTime created_at { get; set; }
            public string status { get; set; }
            public List<GetRatesErrorResponseError> errors { get; set; }
        }


    }
}
