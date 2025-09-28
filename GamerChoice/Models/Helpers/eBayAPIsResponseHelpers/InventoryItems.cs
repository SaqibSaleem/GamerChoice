using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class InventoryItems
    {
        public string href { get; set; }
        public List<InventoryItem> inventoryItems { get; set; }
        public string limit { get; set; }
        public string next { get; set; }
        public string prev { get; set; }
        public string size { get; set; }
        public string total { get; set; }
    }

    public class InventoryItem
    {
        public Availability availability { get; set; }
        public string condition { get; set; }
        public string conditionDescription { get; set; }
        public string[] groupIds { get; set; }
        public string[] inventoryItemGroupKeys { get; set; }
        public string locale { get; set; }
        public Packageweightandsize packageWeightAndSize { get; set; }
        public Product product { get; set; }
        public string sku { get; set; }
    }

    public class Availability
    {
        public List<Pickupatlocationavailability> pickupAtLocationAvailability { get; set; }
        public Shiptolocationavailability shipToLocationAvailability { get; set; }
    }

    public class Shiptolocationavailability
    {
        public Allocationbyformat allocationByFormat { get; set; }
        public Availabilitydistribution[] availabilityDistributions { get; set; }
        public string quantity { get; set; }
    }

    public class Allocationbyformat
    {
        public string auction { get; set; }
        public string fixedPrice { get; set; }
    }

    public class Availabilitydistribution
    {
        public Fulfillmenttime fulfillmentTime { get; set; }
        public string merchantLocationKey { get; set; }
        public string quantity { get; set; }
    }

    public class Fulfillmenttime
    {
        public string unit { get; set; }
        public string value { get; set; }
    }

    public class Pickupatlocationavailability
    {
        public string availabilityType { get; set; }
        public Fulfillmenttime fulfillmentTime { get; set; }
        public string merchantLocationKey { get; set; }
        public string quantity { get; set; }
    }

    public class Packageweightandsize
    {
        public Dimensions dimensions { get; set; }
        public string packageType { get; set; }
        public Weight weight { get; set; }
    }

    public class Dimensions
    {
        public string height { get; set; }
        public string length { get; set; }
        public string unit { get; set; }
        public string width { get; set; }
    }

    public class Weight
    {
        public string unit { get; set; }
        public string value { get; set; }
    }

    public class Product
    {
        public Aspects aspects { get; set; }
        public string aspect { get; set; }
        public string brand { get; set; }
        public string description { get; set; }
        public string[] ean { get; set; }
        public string epid { get; set; }
        public string[] imageUrls { get; set; }
        public string[] isbn { get; set; }
        public string mpn { get; set; }
        public string subtitle { get; set; }
        public string title { get; set; }
        public string[] upc { get; set; }
        public string[] videoIds { get; set; }
    }
    public class Aspects
    {
        public Name Name { get; set; }
        public Value[] Values { get; set; }
    }
}
