using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetFulfillmentPolicyResponse
    {
        public Categorytype[] categoryTypes { get; set; }
        public string description { get; set; }
        public string freightShipping { get; set; }
        public string fulfillmentPolicyId { get; set; }
        public string globalShipping { get; set; }
        public Handlingtime handlingTime { get; set; }
        public string localPickup { get; set; }
        public string marketplaceId { get; set; }
        public string name { get; set; }
        public string pickupDropOff { get; set; }
        public Shippingoption[] shippingOptions { get; set; }
        public Shiptolocations shipToLocations { get; set; }
    }

    public class Handlingtime
    {
        public string unit { get; set; }
        public string value { get; set; }
    }

    public class Shiptolocations
    {
        public Regionexcluded[] regionExcluded { get; set; }
        public Regionincluded[] regionIncluded { get; set; }
    }

    public class Regionexcluded
    {
        public string regionName { get; set; }
        public string regionType { get; set; }
    }

    public class Regionincluded
    {
        public string regionName { get; set; }
        public string regionType { get; set; }
    }

    public class Categorytype
    {
        public string _default { get; set; }
        public string name { get; set; }
    }

    public class Shippingoption
    {
        public string costType { get; set; }
        public Price insuranceFee { get; set; }
        public string insuranceOffered { get; set; }
        public string optionType { get; set; }
        public Price packageHandlingCost { get; set; }
        public string rateTableId { get; set; }
        public Shippingservice[] shippingServices { get; set; }
    }
    public class Shippingservice
    {
        public Price additionalShippingCost { get; set; }
        public string buyerResponsibleForPickup { get; set; }
        public string buyerResponsibleForShipping { get; set; }
        public Price cashOnDeliveryFee { get; set; }
        public string freeShipping { get; set; }
        public string shippingCarrierCode { get; set; }
        public Price shippingCost { get; set; }
        public string shippingServiceCode { get; set; }
        public Shiptolocations shipToLocations { get; set; }
        public string sortOrder { get; set; }
        public Price surcharge { get; set; }
    }
}
