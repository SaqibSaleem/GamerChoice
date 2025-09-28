using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper
{
    public class ShipEngineValidateAddressResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class OriginalAddress
        {
            public object name { get; set; }
            public object phone { get; set; }
            public object company_name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public object address_line3 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class MatchedAddress
        {
            public object name { get; set; }
            public object phone { get; set; }
            public object company_name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public object address_line3 { get; set; }
            public string city_locality { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string address_residential_indicator { get; set; }
        }

        public class ParentValidateAddress
        {
            public string status { get; set; }
            public OriginalAddress original_address { get; set; }
            public MatchedAddress matched_address { get; set; }
            public List<messages> messages { get; set; }
        }
        public class messages
        {
            public string code { get; set; }
            public string message { get; set; }
            public string type { get; set; }
            public string detail_code { get; set; }
            
        }


    }
}
