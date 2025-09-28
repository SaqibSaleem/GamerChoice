using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper
{
    public class GetShipmentRatesRequest
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class RatesWeight
        {
            public double value { get; set; }
            public string unit { get; set; }
        }

        public class RatesDimensions
        {
            public string unit { get; set; }
            public double length { get; set; }
            public double width { get; set; }
            public double height { get; set; }
        }

        public class GetShipmentRatesRequestParent
        {
            public string carrier_id { get; set; }
            public string from_country_code { get; set; }
            public string from_postal_code { get; set; }
            public string to_country_code { get; set; }
            public string to_postal_code { get; set; }
            public string to_city_locality { get; set; }
            public string to_state_province { get; set; }
            public RatesWeight weight { get; set; }
            public RatesDimensions dimensions { get; set; }
            public string confirmation { get; set; }
            public string address_residential_indicator { get; set; }
            public int? salesRecordNumber { get;set; }
        }


    }
}
