using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetSellerListingResponse
    {
		// using System.Xml.Serialization;
		// XmlSerializer serializer = new XmlSerializer(typeof(GetSellerListResponse));
		// using (StringReader reader = new StringReader(xml))
		// {
		//    var test = (GetSellerListResponse)serializer.Deserialize(reader);
		// }

		[XmlRoot(ElementName = "PaginationResult")]
		public class PaginationResult
		{

			[XmlElement(ElementName = "TotalNumberOfPages")]
			public int TotalNumberOfPages { get; set; }

			[XmlElement(ElementName = "TotalNumberOfEntries")]
			public int TotalNumberOfEntries { get; set; }
		}

		[XmlRoot(ElementName = "ListingDetails")]
		public class ListingDetails
		{

			[XmlElement(ElementName = "StartTime")]
			public DateTime StartTime { get; set; }

			[XmlElement(ElementName = "EndTime")]
			public DateTime EndTime { get; set; }

			[XmlElement(ElementName = "ViewItemURL")]
			public string ViewItemURL { get; set; }

			[XmlElement(ElementName = "HasUnansweredQuestions")]
			public bool HasUnansweredQuestions { get; set; }

			[XmlElement(ElementName = "HasPublicMessages")]
			public bool HasPublicMessages { get; set; }

			[XmlElement(ElementName = "ViewItemURLForNaturalSearch")]
			public string ViewItemURLForNaturalSearch { get; set; }

			[XmlElement(ElementName = "EndingReason")]
			public string EndingReason { get; set; }
		}

		[XmlRoot(ElementName = "PrimaryCategory")]
		public class PrimaryCategory
		{

			[XmlElement(ElementName = "CategoryID")]
			public int CategoryID { get; set; }

			[XmlElement(ElementName = "CategoryName")]
			public string CategoryName { get; set; }
		}

		[XmlRoot(ElementName = "ReviseStatus")]
		public class ReviseStatus
		{

			[XmlElement(ElementName = "ItemRevised")]
			public bool ItemRevised { get; set; }
		}

		[XmlRoot(ElementName = "BidIncrement")]
		public class BidIncrement
		{

			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }

			[XmlText]
			public double Text { get; set; }
		}

		[XmlRoot(ElementName = "ConvertedCurrentPrice")]
		public class ConvertedCurrentPrice
		{

			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }

			[XmlText]
			public double Text { get; set; }
		}

		[XmlRoot(ElementName = "CurrentPrice")]
		public class CurrentPrice
		{

			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }

			[XmlText]
			public double Text { get; set; }
		}

		[XmlRoot(ElementName = "MinimumToBid")]
		public class MinimumToBid
		{

			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }

			[XmlText]
			public double Text { get; set; }
		}

		[XmlRoot(ElementName = "SellingStatus")]
		public class SellingStatus
		{

			[XmlElement(ElementName = "BidCount")]
			public int BidCount { get; set; }

			[XmlElement(ElementName = "BidIncrement")]
			public BidIncrement BidIncrement { get; set; }

			[XmlElement(ElementName = "ConvertedCurrentPrice")]
			public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }

			[XmlElement(ElementName = "CurrentPrice")]
			public CurrentPrice CurrentPrice { get; set; }

			[XmlElement(ElementName = "MinimumToBid")]
			public MinimumToBid MinimumToBid { get; set; }

			[XmlElement(ElementName = "QuantitySold")]
			public int QuantitySold { get; set; }

			[XmlElement(ElementName = "SecondChanceEligible")]
			public bool SecondChanceEligible { get; set; }

			[XmlElement(ElementName = "ListingStatus")]
			public string ListingStatus { get; set; }

			[XmlElement(ElementName = "HighBidder")]
			public HighBidder HighBidder { get; set; }
		}

		[XmlRoot(ElementName = "ShippingDetails")]
		public class ShippingDetails
		{

			[XmlElement(ElementName = "ShippingDiscountProfileID")]
			public int ShippingDiscountProfileID { get; set; }

			[XmlElement(ElementName = "InternationalShippingDiscountProfileID")]
			public int InternationalShippingDiscountProfileID { get; set; }
		}

		[XmlRoot(ElementName = "Storefront")]
		public class Storefront
		{

			[XmlElement(ElementName = "StoreCategoryID")]
			public int StoreCategoryID { get; set; }

			[XmlElement(ElementName = "StoreCategory2ID")]
			public int StoreCategory2ID { get; set; }

			[XmlElement(ElementName = "StoreURL")]
			public string StoreURL { get; set; }
		}

		[XmlRoot(ElementName = "PictureDetails")]
		public class PictureDetails
		{

			[XmlElement(ElementName = "PhotoDisplay")]
			public string PhotoDisplay { get; set; }

			[XmlElement(ElementName = "PictureURL")]
			public List<string> PictureURL { get; set; }
		}

		[XmlRoot(ElementName = "BuyerGuaranteePrice")]
		public class BuyerGuaranteePrice
		{

			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }

			[XmlText]
			public double Text { get; set; }
		}

		[XmlRoot(ElementName = "ReturnPolicy")]
		public class ReturnPolicy
		{

			[XmlElement(ElementName = "RefundOption")]
			public string RefundOption { get; set; }

			[XmlElement(ElementName = "Refund")]
			public string Refund { get; set; }

			[XmlElement(ElementName = "ReturnsWithinOption")]
			public string ReturnsWithinOption { get; set; }

			[XmlElement(ElementName = "ReturnsWithin")]
			public string ReturnsWithin { get; set; }

			[XmlElement(ElementName = "ReturnsAcceptedOption")]
			public string ReturnsAcceptedOption { get; set; }

			[XmlElement(ElementName = "ReturnsAccepted")]
			public string ReturnsAccepted { get; set; }

			[XmlElement(ElementName = "ShippingCostPaidByOption")]
			public string ShippingCostPaidByOption { get; set; }

			[XmlElement(ElementName = "ShippingCostPaidBy")]
			public string ShippingCostPaidBy { get; set; }

			[XmlElement(ElementName = "InternationalRefundOption")]
			public string InternationalRefundOption { get; set; }

			[XmlElement(ElementName = "InternationalReturnsAcceptedOption")]
			public string InternationalReturnsAcceptedOption { get; set; }

			[XmlElement(ElementName = "InternationalReturnsWithinOption")]
			public string InternationalReturnsWithinOption { get; set; }

			[XmlElement(ElementName = "InternationalShippingCostPaidByOption")]
			public string InternationalShippingCostPaidByOption { get; set; }
		}

		[XmlRoot(ElementName = "SellerShippingProfile")]
		public class SellerShippingProfile
		{

			[XmlElement(ElementName = "ShippingProfileID")]
			public double ShippingProfileID { get; set; }

			[XmlElement(ElementName = "ShippingProfileName")]
			public string ShippingProfileName { get; set; }
		}

		[XmlRoot(ElementName = "SellerReturnProfile")]
		public class SellerReturnProfile
		{

			[XmlElement(ElementName = "ReturnProfileID")]
			public double ReturnProfileID { get; set; }

			[XmlElement(ElementName = "ReturnProfileName")]
			public string ReturnProfileName { get; set; }
		}

		[XmlRoot(ElementName = "SellerPaymentProfile")]
		public class SellerPaymentProfile
		{

			[XmlElement(ElementName = "PaymentProfileID")]
			public double PaymentProfileID { get; set; }

			[XmlElement(ElementName = "PaymentProfileName")]
			public string PaymentProfileName { get; set; }
		}

		[XmlRoot(ElementName = "SellerProfiles")]
		public class SellerProfiles
		{

			[XmlElement(ElementName = "SellerShippingProfile")]
			public SellerShippingProfile SellerShippingProfile { get; set; }

			[XmlElement(ElementName = "SellerReturnProfile")]
			public SellerReturnProfile SellerReturnProfile { get; set; }

			[XmlElement(ElementName = "SellerPaymentProfile")]
			public SellerPaymentProfile SellerPaymentProfile { get; set; }
		}

		[XmlRoot(ElementName = "Item")]
		public class Item
		{

			[XmlElement(ElementName = "AutoPay")]
			public bool AutoPay { get; set; }

			[XmlElement(ElementName = "BuyerProtection")]
			public string BuyerProtection { get; set; }

			[XmlElement(ElementName = "Country")]
			public string Country { get; set; }

			[XmlElement(ElementName = "Currency")]
			public string Currency { get; set; }

			[XmlElement(ElementName = "HitCounter")]
			public string HitCounter { get; set; }

			[XmlElement(ElementName = "ItemID")]
			public double ItemID { get; set; }

			[XmlElement(ElementName = "ListingDetails")]
			public ListingDetails ListingDetails { get; set; }

			[XmlElement(ElementName = "ListingDuration")]
			public string ListingDuration { get; set; }

			[XmlElement(ElementName = "Location")]
			public string Location { get; set; }

			[XmlElement(ElementName = "PrimaryCategory")]
			public PrimaryCategory PrimaryCategory { get; set; }

			[XmlElement(ElementName = "Quantity")]
			public int Quantity { get; set; }

			[XmlElement(ElementName = "ReviseStatus")]
			public ReviseStatus ReviseStatus { get; set; }

			[XmlElement(ElementName = "SellingStatus")]
			public SellingStatus SellingStatus { get; set; }

			[XmlElement(ElementName = "ShippingDetails")]
			public ShippingDetails ShippingDetails { get; set; }

			[XmlElement(ElementName = "ShipToLocations")]
			public List<string> ShipToLocations { get; set; }

			[XmlElement(ElementName = "Site")]
			public string Site { get; set; }

			[XmlElement(ElementName = "Storefront")]
			public Storefront Storefront { get; set; }

			[XmlElement(ElementName = "TimeLeft")]
			public string TimeLeft { get; set; }

			[XmlElement(ElementName = "Title")]
			public string Title { get; set; }

			[XmlElement(ElementName = "WatchCount")]
			public int WatchCount { get; set; }

			[XmlElement(ElementName = "LocationDefaulted")]
			public bool LocationDefaulted { get; set; }

			[XmlElement(ElementName = "BuyerResponsibleForShipping")]
			public bool BuyerResponsibleForShipping { get; set; }

			[XmlElement(ElementName = "SKU")]
			public int SKU { get; set; }

			[XmlElement(ElementName = "PostalCode")]
			public int PostalCode { get; set; }

			[XmlElement(ElementName = "PictureDetails")]
			public PictureDetails PictureDetails { get; set; }

			[XmlElement(ElementName = "ProxyItem")]
			public bool ProxyItem { get; set; }

			[XmlElement(ElementName = "BuyerGuaranteePrice")]
			public BuyerGuaranteePrice BuyerGuaranteePrice { get; set; }

			[XmlElement(ElementName = "ReturnPolicy")]
			public ReturnPolicy ReturnPolicy { get; set; }

			[XmlElement(ElementName = "ConditionID")]
			public int ConditionID { get; set; }

			[XmlElement(ElementName = "ConditionDisplayName")]
			public string ConditionDisplayName { get; set; }

			[XmlElement(ElementName = "PostCheckoutExperienceEnabled")]
			public bool PostCheckoutExperienceEnabled { get; set; }

			[XmlElement(ElementName = "SellerProfiles")]
			public SellerProfiles SellerProfiles { get; set; }

			[XmlElement(ElementName = "HideFromSearch")]
			public bool HideFromSearch { get; set; }

			[XmlElement(ElementName = "eBayPlus")]
			public bool EBayPlus { get; set; }

			[XmlElement(ElementName = "eBayPlusEligible")]
			public bool EBayPlusEligible { get; set; }

			[XmlElement(ElementName = "IsSecureDescription")]
			public bool IsSecureDescription { get; set; }
		}

		[XmlRoot(ElementName = "HighBidder")]
		public class HighBidder
		{

			[XmlElement(ElementName = "Email")]
			public string Email { get; set; }

			[XmlElement(ElementName = "UserID")]
			public string UserID { get; set; }
		}

		[XmlRoot(ElementName = "ItemArray")]
		public class ItemArray
		{

			[XmlElement(ElementName = "Item")]
			public List<Item> Item { get; set; }
		}

		[XmlRoot(ElementName = "GetSellerListResponse")]
		public class GetSellerListResponse
		{

			[XmlElement(ElementName = "Timestamp")]
			public DateTime Timestamp { get; set; }

			[XmlElement(ElementName = "Ack")]
			public string Ack { get; set; }

			[XmlElement(ElementName = "Version")]
			public int Version { get; set; }

			[XmlElement(ElementName = "Build")]
			public string Build { get; set; }

			[XmlElement(ElementName = "PaginationResult")]
			public PaginationResult PaginationResult { get; set; }

			[XmlElement(ElementName = "HasMoreItems")]
			public bool HasMoreItems { get; set; }

			[XmlElement(ElementName = "ItemArray")]
			public ItemArray ItemArray { get; set; }

			[XmlElement(ElementName = "ItemsPerPage")]
			public int ItemsPerPage { get; set; }

			[XmlElement(ElementName = "PageNumber")]
			public int PageNumber { get; set; }

			[XmlElement(ElementName = "ReturnedItemCountActual")]
			public int ReturnedItemCountActual { get; set; }

			[XmlAttribute(AttributeName = "xmlns")]
			public string Xmlns { get; set; }

			[XmlText]
			public string Text { get; set; }
		}


	}
}

