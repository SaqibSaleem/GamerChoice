namespace Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper
{
    public class ShipEngineValidateAddressRequest
    {
        public string address_line1 { get; set; }
        public string address_line2 { get; set; }
        public string city_locality { get; set; }
        public string state_province { get; set; }
        public string postal_code { get; set; }
        public string country_code { get; set; }
    }
    public class GetRateAmount
    {
        public double Amount { get; set; }
    }
}
