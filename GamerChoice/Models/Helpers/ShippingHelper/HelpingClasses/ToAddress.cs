namespace Sku_scanning_app.Models.Helpers.ShippingHelper.HelpingClasses
{
    public class ToAddress
    {
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string city { get; set; }
        public string postalCode { get; set; }
        public string countryCode { get; set; }
        public string stateOrProvince { get; set; }
        
    }
    public class SaleRecordNumberJsonString
    {
        public string SalesRecordNumber { get; set; }
    }
}
