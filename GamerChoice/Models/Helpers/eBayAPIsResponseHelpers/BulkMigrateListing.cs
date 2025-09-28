using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class BulkMigrateListing
    {
        public List<Respons> responses { get; set; }
    }

    public class Respons
    {
        public List<Error> errors { get; set; }
        public string inventoryItemGroupKey { get; set; }
        public List<BulkMigrateListingInventoryItem> inventoryItems { get; set; }
        public string listingId { get; set; }
        public string marketplaceId { get; set; }
        public string statusCode { get; set; }
        public List<Warning> warnings { get; set; }
    }

    public class Error
    {
        public string category { get; set; }
        public string domain { get; set; }
        public string errorId { get; set; }
        public string[] inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public string[] outputRefIds { get; set; }
        public List<Parameter> parameters { get; set; }
        public string subdomain { get; set; }
    }
    public class BulkMigrateListingInventoryItem
    {
        public string offerId { get; set; }
        public string sku { get; set; }
    }

    public class Name
    {
        public string value { get; set; }
    }

    public class Value
    {
        public string value { get; set; }
    }

    public class Warning
    {
        public string category { get; set; }
        public string domain { get; set; }
        public string errorId { get; set; }
        public string[] inputRefIds { get; set; }
        public string longMessage { get; set; }
        public string message { get; set; }
        public string[] outputRefIds { get; set; }
        public List<Parameter> parameters { get; set; }
        public string subdomain { get; set; }
    }
    public class Parameter
    {
        public string name { get; set; }
        public string value { get; set; }
    }
}
