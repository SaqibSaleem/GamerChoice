using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers
{

    public class BulkCreateOfferRequest
    {
        public List<CreateOfferRequest> createOfferRequests { get; set; }
    }

    public class CreateOfferRequest
    {
        public string availableQuantity { get; set; }
        public string categoryId { get; set; }
        public Charity charity { get; set; }
        public Extendedproducerresponsibility extendedProducerResponsibility { get; set; }
        public string format { get; set; }
        public string hideBuyerDetails { get; set; }
        public string includeCatalogProductDetails { get; set; }
        public string listingDescription { get; set; }
        public string listingDuration { get; set; }
        public Listingpolicies listingPolicies { get; set; }
        public string listingStartDate { get; set; }
        public string lotSize { get; set; }
        public string marketplaceId { get; set; }
        public string merchantLocationKey { get; set; }
        public Pricingsummary pricingSummary { get; set; }
        public string quantityLimitPerBuyer { get; set; }
        public string secondaryCategoryId { get; set; }
        public string sku { get; set; }
        public string[] storeCategoryNames { get; set; }
        public Tax tax { get; set; }
        public string Condition { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
    }

    public class Charity
    {
        public string charityId { get; set; }
        public string donationPercentage { get; set; }
    }

    public class Extendedproducerresponsibility
    {
        public string producerProductId { get; set; }
        public string productPackageId { get; set; }
        public string shipmentPackageId { get; set; }
        public string productDocumentationId { get; set; }
        public Price ecoParticipationFee { get; set; }
    }

    public class Listingpolicies
    {
        public Bestofferterms bestOfferTerms { get; set; }
        public string eBayPlusIfEligible { get; set; }
        public string fulfillmentPolicyId { get; set; }
        public string paymentPolicyId { get; set; }
        public string[] productCompliancePolicyIds { get; set; }
        public string returnPolicyId { get; set; }
        public Shippingcostoverride[] shippingCostOverrides { get; set; }
        public string takeBackPolicyId { get; set; }
    }

    public class Bestofferterms
    {
        public Price autoAcceptPrice { get; set; }
        public Price autoDeclinePrice { get; set; }
        public string bestOfferEnabled { get; set; }
    }

    public class Shippingcostoverride
    {
        public Price additionalShippingCost { get; set; }
        public string priority { get; set; }
        public Price shippingCost { get; set; }
        public string shippingServiceType { get; set; }
        public Price surcharge { get; set; }
    }

    public class Pricingsummary
    {
        public Price auctionReservePrice { get; set; }
        public Price auctionStartPrice { get; set; }
        public Price minimumAdvertisedPrice { get; set; }
        public string originallySoldForRetailPriceOn { get; set; }
        public Price originalRetailPrice { get; set; }
        public Price price { get; set; }
        public string pricingVisibility { get; set; }
    }

    public class Price
    {
        public string currency { get; set; }
        public string value { get; set; }
    }

    public class Tax
    {
        public string applyTax { get; set; }
        public string thirdPartyTaxCategory { get; set; }
        public string vatPercentage { get; set; }
    }
}
