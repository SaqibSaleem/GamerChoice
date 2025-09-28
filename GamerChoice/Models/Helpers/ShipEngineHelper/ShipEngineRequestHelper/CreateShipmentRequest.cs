using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper
{
    public class CreateShipmentRequest
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class CreateShipmentShipTo
        {
            public string name { get; set; }
            public string phone { get; set; }
            public string address_line1 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class CreateShipmentShipFrom
        {
            public string company_name { get; set; }
            public string name { get; set; }
            public string phone { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class CreateShipmentAdvancedOptions
        {
        }

        public class CreateShipmentWeight
        {
            public double value { get; set; }
            public string unit { get; set; }
        }

        public class CreateShipmentPackage
        {
            public CreateShipmentWeight weight { get; set; }
        }

        public class CreateShipmentShipment
        {
            public string validate_address { get; set; }
            public string service_code { get; set; }
            public string external_shipment_id { get; set; }
            public CreateShipmentShipTo ship_to { get; set; }
            public CreateShipmentShipFrom ship_from { get; set; }
            public string confirmation { get; set; }
            public CreateShipmentAdvancedOptions advanced_options { get; set; }
            public string insurance_provider { get; set; }
            public List<object> tags { get; set; }
            public List<CreateShipmentPackage> packages { get; set; }
        }

        public class CreateShipmentRequestParent
        {
            public List<CreateShipmentShipment> shipments { get; set; }
        }
    }
}
