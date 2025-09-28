using System;
using System.Collections.Generic;
namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper
{
    public class BulkRateShipmentResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class BulkRateShipmentResponseParent
        {
            public string rate_request_id { get; set; }
            public string shipment_id { get; set; }
            public DateTime created_at { get; set; }
            public string status { get; set; }
            public List<object> errors { get; set; }
        }


    }
}
