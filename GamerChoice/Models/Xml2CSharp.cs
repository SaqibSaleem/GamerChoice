/* 
 Licensed under the Apache License, Version 2.0

 http://www.apache.org/licenses/LICENSE-2.0
 */
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Xml2CSharp
{
	[XmlRoot(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ConvertedCurrentPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "NameValueList", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class NameValueList
	{
		[XmlElement(ElementName = "Name", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Name { get; set; }
		[XmlElement(ElementName = "Value", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<string> Value { get; set; }
	}

	[XmlRoot(ElementName = "ItemSpecifics", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ItemSpecifics
	{
		[XmlElement(ElementName = "NameValueList", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<NameValueList> NameValueList { get; set; }
	}

	[XmlRoot(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Item
	{
		[XmlElement(ElementName = "ItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ItemID { get; set; }
		[XmlElement(ElementName = "EndTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EndTime { get; set; }
		[XmlElement(ElementName = "ViewItemURLForNaturalSearch", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ViewItemURLForNaturalSearch { get; set; }
		[XmlElement(ElementName = "ListingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ListingType { get; set; }
		[XmlElement(ElementName = "Location", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Location { get; set; }
		[XmlElement(ElementName = "GalleryURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string GalleryURL { get; set; }
		[XmlElement(ElementName = "PictureURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<string> PictureURL { get; set; }
		[XmlElement(ElementName = "PrimaryCategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PrimaryCategoryID { get; set; }
		[XmlElement(ElementName = "PrimaryCategoryName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PrimaryCategoryName { get; set; }
		[XmlElement(ElementName = "BidCount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string BidCount { get; set; }
		[XmlElement(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }
		[XmlElement(ElementName = "ListingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ListingStatus { get; set; }
		[XmlElement(ElementName = "TimeLeft", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TimeLeft { get; set; }
		[XmlElement(ElementName = "Title", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Title { get; set; }
		[XmlElement(ElementName = "ItemSpecifics", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ItemSpecifics ItemSpecifics { get; set; }
		[XmlElement(ElementName = "Country", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Country { get; set; }
		[XmlElement(ElementName = "AutoPay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AutoPay { get; set; }
		[XmlElement(ElementName = "ConditionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ConditionID { get; set; }
		[XmlElement(ElementName = "ConditionDisplayName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ConditionDisplayName { get; set; }
		[XmlElement(ElementName = "GlobalShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string GlobalShipping { get; set; }
		[XmlElement(ElementName = "ConditionDescription", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ConditionDescription { get; set; }
		[XmlElement(ElementName = "BuyItNowAvailable", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string BuyItNowAvailable { get; set; }
		[XmlElement(ElementName = "ConvertedBuyItNowPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ConvertedBuyItNowPrice ConvertedBuyItNowPrice { get; set; }
		[XmlElement(ElementName = "QuantityAvailableHint", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string QuantityAvailableHint { get; set; }
		[XmlElement(ElementName = "QuantityThreshold", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string QuantityThreshold { get; set; }
		[XmlElement(ElementName = "DiscountPriceInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public DiscountPriceInfo DiscountPriceInfo { get; set; }
	}

	[XmlRoot(ElementName = "ConvertedBuyItNowPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ConvertedBuyItNowPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "OriginalRetailPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class OriginalRetailPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "DiscountPriceInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class DiscountPriceInfo
	{
		[XmlElement(ElementName = "OriginalRetailPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public OriginalRetailPrice OriginalRetailPrice { get; set; }
		[XmlElement(ElementName = "PricingTreatment", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PricingTreatment { get; set; }
		[XmlElement(ElementName = "SoldOneBay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SoldOneBay { get; set; }
		[XmlElement(ElementName = "SoldOffeBay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SoldOffeBay { get; set; }
	}

	[XmlRoot(ElementName = "GetMultipleItemsResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class GetMultipleItemsResponsetest
	{
		[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Timestamp { get; set; }
		[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Ack { get; set; }
		[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Build { get; set; }
		[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Version { get; set; }
		[XmlElement(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<Item> Item { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}

}
