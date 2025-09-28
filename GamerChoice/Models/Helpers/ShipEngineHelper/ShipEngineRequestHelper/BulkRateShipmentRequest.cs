using System.Collections.Generic;
using System;
namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper
{
    public class BulkRateShipmentRequest
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class RateOptions
        {
            public List<string> carrier_ids { get; set; }
        }

        public class BulkRateShipmentRequestParent
        {
            public List<string> shipment_ids { get; set; }
            public RateOptions rate_options { get; set; }
        }
        public class BulkRateShipment
        {
            public string shipment_ids { get; set; }
            public string carrier_ids { get; set; }
        }

    }
}
