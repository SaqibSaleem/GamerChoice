namespace Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers
{
    public class ValidateAnAddress
    {

        public class AddressToShip

        {
            public string company_name { get; set; }
            public string name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public string address_line3 { get; set; }
            public string city { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string phone { get; set; }
            public string email { get; set; }
            public string residential_indicator { get; set; }
            public string formatted_address { get; set; }
        }
        public class AddressToShipUpdate

        {
            public string company_name { get; set; }
            public string name { get; set; }
            public string address_line1 { get; set; }
            public string address_line2 { get; set; }
            public string city { get; set; }
            public string state_province { get; set; }
            public string postal_code { get; set; }
            public string country_code { get; set; }
            public string phone { get; set; }
            public string OrderId { get; set; }
            public string Address { get; set; }
        }

    }
}
