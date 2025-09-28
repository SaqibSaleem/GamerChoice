using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{

    public class GetOffersResponse
    {
        public string href { get; set; }
        public string limit { get; set; }
        public string next { get; set; }
        public List<GetOfferResponse> offers { get; set; }
        public string prev { get; set; }
        public string size { get; set; }
        public string total { get; set; }
    }

    public class GetOfferResponse
    {
        public string availableQuantity { get; set; }
        public string categoryId { get; set; }
        public Charity charity { get; set; }
        public Extendedproducerresponsibility extendedProducerResponsibility { get; set; }
        public string format { get; set; }
        public string hideBuyerDetails { get; set; }
        public string includeCatalogProductDetails { get; set; }
        public Listing listing { get; set; }
        public string listingDescription { get; set; }
        public string listingDuration { get; set; }
        public Listingpolicies listingPolicies { get; set; }
        public string listingStartDate { get; set; }
        public string lotSize { get; set; }
        public string marketplaceId { get; set; }
        public string merchantLocationKey { get; set; }
        public string offerId { get; set; }
        public Pricingsummary pricingSummary { get; set; }
        public string quantityLimitPerBuyer { get; set; }
        public string secondaryCategoryId { get; set; }
        public string sku { get; set; }
        public string status { get; set; }
        public string[] storeCategoryNames { get; set; }
        public Tax tax { get; set; }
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
    public class Listing
    {
        public string listingId { get; set; }
        public string listingStatus { get; set; }
        public string soldQuantity { get; set; }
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

    public class Tax
    {
        public string applyTax { get; set; }
        public string thirdPartyTaxCategory { get; set; }
        public string vatPercentage { get; set; }
    }
}
