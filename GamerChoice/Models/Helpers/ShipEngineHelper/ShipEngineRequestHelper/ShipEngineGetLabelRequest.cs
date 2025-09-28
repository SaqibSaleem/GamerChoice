using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper
{
    public class ShipEngineGetLabelRequest
    {
        public class ShipTo
        {
            public string name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
            public string PhoneNo { get; set; }
        }

        public class ShipFrom
        {
            public string name { get; set; }
            public string company_name { get; set; }
            public string phone { get; set; }
            public string address_line1 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class Weight
        {
            public double value { get; set; }
            public string unit { get; set; }
        }

        public class Dimensions
        {
            public int height { get; set; }
            public int width { get; set; }
            public int length { get; set; }
            public string unit { get; set; }
        }

        public class Package
        {
            public Weight weight { get; set; }
            public Dimensions dimensions { get; set; }
        }

        public class Shipment
        {
            public string service_code { get; set; }
            public string packageType { get; set; }
            public ShipTo ship_to { get; set; }
            public ShipFrom ship_from { get; set; }
            public List<Package> packages { get; set; }
            public double? Price { get; set; }
            public int? Quantity { get; set; }
        }
    }
}
