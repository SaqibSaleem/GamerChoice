using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
	[XmlRoot(ElementName = "primaryCategory", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class PrimaryCategory
	{
		[XmlElement(ElementName = "categoryId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string CategoryId { get; set; }
		[XmlElement(ElementName = "categoryName", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string CategoryName { get; set; }
	}

	[XmlRoot(ElementName = "productId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class ProductId
	{
		[XmlAttribute(AttributeName = "type")]
		public string Type { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "sellerInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class SellerInfo
	{
		[XmlElement(ElementName = "sellerUserName", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string SellerUserName { get; set; }
		[XmlElement(ElementName = "feedbackScore", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string FeedbackScore { get; set; }
		[XmlElement(ElementName = "positiveFeedbackPercent", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string PositiveFeedbackPercent { get; set; }
		[XmlElement(ElementName = "feedbackRatingStar", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string FeedbackRatingStar { get; set; }
		[XmlElement(ElementName = "topRatedSeller", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string TopRatedSeller { get; set; }
	}

	[XmlRoot(ElementName = "shippingServiceCost", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class ShippingServiceCost
	{
		[XmlAttribute(AttributeName = "currencyId")]
		public string CurrencyId { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "shippingInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class ShippingInfo
	{
		[XmlElement(ElementName = "shippingServiceCost", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public ShippingServiceCost ShippingServiceCost { get; set; }
		[XmlElement(ElementName = "shippingType", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ShippingType { get; set; }
		[XmlElement(ElementName = "shipToLocations", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ShipToLocations { get; set; }
		[XmlElement(ElementName = "expeditedShipping", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ExpeditedShipping { get; set; }
		[XmlElement(ElementName = "oneDayShippingAvailable", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string OneDayShippingAvailable { get; set; }
		[XmlElement(ElementName = "handlingTime", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string HandlingTime { get; set; }
	}

	[XmlRoot(ElementName = "currentPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class CurrentPrice
	{
		[XmlAttribute(AttributeName = "currencyId")]
		public string CurrencyId { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "convertedCurrentPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class ConvertedCurrentPrice
	{
		[XmlAttribute(AttributeName = "currencyId")]
		public string CurrencyId { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "sellingStatus", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class SellingStatus
	{
		[XmlElement(ElementName = "currentPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public CurrentPrice CurrentPrice { get; set; }
		[XmlElement(ElementName = "convertedCurrentPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }
		[XmlElement(ElementName = "sellingState", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string SellingState { get; set; }
		[XmlElement(ElementName = "timeLeft", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string TimeLeft { get; set; }
		[XmlElement(ElementName = "bidCount", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string BidCount { get; set; }
	}

	[XmlRoot(ElementName = "listingInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class ListingInfo
	{
		[XmlElement(ElementName = "bestOfferEnabled", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string BestOfferEnabled { get; set; }
		[XmlElement(ElementName = "buyItNowAvailable", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string BuyItNowAvailable { get; set; }
		[XmlElement(ElementName = "startTime", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string StartTime { get; set; }
		[XmlElement(ElementName = "endTime", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string EndTime { get; set; }
		[XmlElement(ElementName = "listingType", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ListingType { get; set; }
		[XmlElement(ElementName = "gift", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Gift { get; set; }
		[XmlElement(ElementName = "watchCount", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string WatchCount { get; set; }
		[XmlElement(ElementName = "buyItNowPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public BuyItNowPrice BuyItNowPrice { get; set; }
		[XmlElement(ElementName = "convertedBuyItNowPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public ConvertedBuyItNowPrice ConvertedBuyItNowPrice { get; set; }
	}

	[XmlRoot(ElementName = "condition", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class Condition
	{
		[XmlElement(ElementName = "conditionId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ConditionId { get; set; }
		[XmlElement(ElementName = "conditionDisplayName", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ConditionDisplayName { get; set; }
	}

	[XmlRoot(ElementName = "item", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class Item
	{
		[XmlElement(ElementName = "itemId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ItemId { get; set; }
		[XmlElement(ElementName = "title", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Title { get; set; }
		[XmlElement(ElementName = "globalId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string GlobalId { get; set; }
		[XmlElement(ElementName = "primaryCategory", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public PrimaryCategory PrimaryCategory { get; set; }
		[XmlElement(ElementName = "galleryURL", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string GalleryURL { get; set; }
		[XmlElement(ElementName = "viewItemURL", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ViewItemURL { get; set; }
		[XmlElement(ElementName = "productId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public ProductId ProductId { get; set; }
		[XmlElement(ElementName = "autoPay", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string AutoPay { get; set; }
		[XmlElement(ElementName = "postalCode", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string PostalCode { get; set; }
		[XmlElement(ElementName = "location", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Location { get; set; }
		[XmlElement(ElementName = "country", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Country { get; set; }
		[XmlElement(ElementName = "sellerInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public SellerInfo SellerInfo { get; set; }
		[XmlElement(ElementName = "shippingInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public ShippingInfo ShippingInfo { get; set; }
		[XmlElement(ElementName = "sellingStatus", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public SellingStatus SellingStatus { get; set; }
		[XmlElement(ElementName = "listingInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public ListingInfo ListingInfo { get; set; }
		[XmlElement(ElementName = "returnsAccepted", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ReturnsAccepted { get; set; }
		[XmlElement(ElementName = "condition", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public Condition Condition { get; set; }
		[XmlElement(ElementName = "isMultiVariationListing", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string IsMultiVariationListing { get; set; }
		[XmlElement(ElementName = "topRatedListing", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string TopRatedListing { get; set; }
		[XmlElement(ElementName = "subtitle", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Subtitle { get; set; }
		[XmlElement(ElementName = "paymentMethod", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string PaymentMethod { get; set; }
		[XmlElement(ElementName = "charityId", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string CharityId { get; set; }
		[XmlElement(ElementName = "discountPriceInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public DiscountPriceInfo DiscountPriceInfo { get; set; }
	}

	[XmlRoot(ElementName = "originalRetailPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class OriginalRetailPrice
	{
		[XmlAttribute(AttributeName = "currencyId")]
		public string CurrencyId { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "discountPriceInfo", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class DiscountPriceInfo
	{
		[XmlElement(ElementName = "originalRetailPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public OriginalRetailPrice OriginalRetailPrice { get; set; }
		[XmlElement(ElementName = "minimumAdvertisedPriceExposure", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string MinimumAdvertisedPriceExposure { get; set; }
		[XmlElement(ElementName = "pricingTreatment", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string PricingTreatment { get; set; }
	}

	[XmlRoot(ElementName = "buyItNowPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class BuyItNowPrice
	{
		[XmlAttribute(AttributeName = "currencyId")]
		public string CurrencyId { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "convertedBuyItNowPrice", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class ConvertedBuyItNowPrice
	{
		[XmlAttribute(AttributeName = "currencyId")]
		public string CurrencyId { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "searchResult", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class SearchResult
	{
		[XmlElement(ElementName = "item", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public List<Item> Item { get; set; }
		[XmlAttribute(AttributeName = "count")]
		public string Count { get; set; }
	}

	[XmlRoot(ElementName = "paginationOutput", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class PaginationOutput
	{
		[XmlElement(ElementName = "pageNumber", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string PageNumber { get; set; }
		[XmlElement(ElementName = "entriesPerPage", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string EntriesPerPage { get; set; }
		[XmlElement(ElementName = "totalPages", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string TotalPages { get; set; }
		[XmlElement(ElementName = "totalEntries", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string TotalEntries { get; set; }
	}

	[XmlRoot(ElementName = "findItemsByKeywordsResponse", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
	public class FindItemsByKeywordsResponse
	{
		[XmlElement(ElementName = "ack", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Ack { get; set; }
		[XmlElement(ElementName = "version", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Version { get; set; }
		[XmlElement(ElementName = "timestamp", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string Timestamp { get; set; }
		[XmlElement(ElementName = "searchResult", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public SearchResult SearchResult { get; set; }
		[XmlElement(ElementName = "paginationOutput", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public PaginationOutput PaginationOutput { get; set; }
		[XmlElement(ElementName = "itemSearchURL", Namespace = "http://www.ebay.com/marketplace/search/v1/services")]
		public string ItemSearchURL { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}
}
