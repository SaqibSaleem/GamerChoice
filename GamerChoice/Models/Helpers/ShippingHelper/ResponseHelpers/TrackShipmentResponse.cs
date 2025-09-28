using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper.ResponseHelpers
{
    public class TrackShipmentResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Destination
        {
            public string city { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
        }

        public class TrackingEvent
        {
            public DateTime occured_at { get; set; }
            public string event_description { get; set; }
            public string city { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string signed_by { get; set; }
            public string carrier_status_code { get; set; }
        }

        public class TrackShipment
        {
            public string tracking_number { get; set; }
            public string carrier_name { get; set; }
            public object status_code { get; set; }
            public object carrier_status_description { get; set; }
            public object estimated_delivery_date { get; set; }
            public Destination destination { get; set; }
            public List<TrackingEvent> tracking_events { get; set; }
        }


    }
}
