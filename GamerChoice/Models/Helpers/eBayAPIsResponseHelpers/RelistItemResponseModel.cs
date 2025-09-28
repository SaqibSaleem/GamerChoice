using Sku_scanning_app.Enums;
using System;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class RelistItemResponseModel
    {
		[XmlRoot(ElementName = "Fee", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class Fee
		{
			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }
			[XmlText]
			public string Text { get; set; }
		}

		[XmlRoot(ElementName = "PromotionalDiscount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class PromotionalDiscount
		{
			[XmlAttribute(AttributeName = "currencyID")]
			public string CurrencyID { get; set; }
			[XmlText]
			public string Text { get; set; }
		}

		[XmlRoot(ElementName = "Fees", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class Fees
		{
			[XmlElement(ElementName = "Fee", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public Fee Fee { get; set; }
		}

		[XmlRoot(ElementName = "ProductSuggestion", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class ProductSuggestion
		{
			[XmlElement(ElementName = "EPID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string EPID { get; set; }
			[XmlElement(ElementName = "Recommended", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Recommended { get; set; }
			[XmlElement(ElementName = "StockPhoto", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string StockPhoto { get; set; }
			[XmlElement(ElementName = "Title", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Title { get; set; }
		}

		[XmlRoot(ElementName = "ProductSuggestions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class ProductSuggestions
		{
			[XmlElement(ElementName = "ProductSuggestion", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public ProductSuggestion ProductSuggestion { get; set; }
		}

		[XmlRoot(ElementName = "DuplicateInvocationDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class DuplicateInvocationDetails
		{
			[XmlElement(ElementName = "DuplicateInvocationID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string DuplicateInvocationID { get; set; }
			[XmlElement(ElementName = "InvocationTrackingID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string InvocationTrackingID { get; set; }
			[XmlElement(ElementName = "Status", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Status { get; set; }
		}

		[XmlRoot(ElementName = "ErrorParameters", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class ErrorParameters
		{
			[XmlElement(ElementName = "Value", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Value { get; set; }
			[XmlAttribute(AttributeName = "ParamID")]
			public string ParamID { get; set; }
		}

		[XmlRoot(ElementName = "Errors", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class Errors
		{
			[XmlElement(ElementName = "ErrorClassification", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ErrorClassification { get; set; }
			[XmlElement(ElementName = "ErrorCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ErrorCode { get; set; }
			[XmlElement(ElementName = "ErrorParameters", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public ErrorParameters ErrorParameters { get; set; }
			[XmlElement(ElementName = "LongMessage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string LongMessage { get; set; }
			[XmlElement(ElementName = "SeverityCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string SeverityCode { get; set; }
			[XmlElement(ElementName = "ShortMessage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ShortMessage { get; set; }
			[XmlElement(ElementName = "UserDisplayHint", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string UserDisplayHint { get; set; }
		}

		[XmlRoot(ElementName = "RelistItemResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public class RelistItemResponse
		{
			[XmlElement(ElementName = "Category2ID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Category2ID { get; set; }
			[XmlElement(ElementName = "CategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string CategoryID { get; set; }
			[XmlElement(ElementName = "DiscountReason", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string DiscountReason { get; set; }
			[XmlElement(ElementName = "EndTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string EndTime { get; set; }
			[XmlElement(ElementName = "Fees", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public Fees Fees { get; set; }
			[XmlElement(ElementName = "ItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string ItemID { get; set; }
			[XmlElement(ElementName = "ProductSuggestions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public ProductSuggestions ProductSuggestions { get; set; }
			[XmlElement(ElementName = "StartTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string StartTime { get; set; }
			[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Ack { get; set; }
			[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Build { get; set; }
			[XmlElement(ElementName = "CorrelationID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string CorrelationID { get; set; }
			[XmlElement(ElementName = "DuplicateInvocationDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public DuplicateInvocationDetails DuplicateInvocationDetails { get; set; }
			[XmlElement(ElementName = "Errors", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public Errors Errors { get; set; }
			[XmlElement(ElementName = "HardExpirationWarning", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string HardExpirationWarning { get; set; }
			[XmlElement(ElementName = "Message", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Message { get; set; }
			[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Timestamp { get; set; }
			[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
			public string Version { get; set; }
			[XmlAttribute(AttributeName = "xmlns")]
			public string Xmlns { get; set; }
		}

	}
}
