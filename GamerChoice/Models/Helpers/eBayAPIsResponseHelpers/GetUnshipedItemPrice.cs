/* 
 Licensed under the Apache License, Version 2.0

 http://www.apache.org/licenses/LICENSE-2.0
 */
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetItemPrice
{
	[XmlRoot(ElementName = "PaginationResult", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class PaginationResult
	{
		[XmlElement(ElementName = "TotalNumberOfPages", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TotalNumberOfPages { get; set; }
		[XmlElement(ElementName = "TotalNumberOfEntries", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TotalNumberOfEntries { get; set; }
	}

	[XmlRoot(ElementName = "ListingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ListingDetails
	{
		[XmlElement(ElementName = "ViewItemURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ViewItemURL { get; set; }
		[XmlElement(ElementName = "ViewItemURLForNaturalSearch", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ViewItemURLForNaturalSearch { get; set; }
	}

	[XmlRoot(ElementName = "SellerInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class SellerInfo
	{
		[XmlElement(ElementName = "AllowPaymentEdit", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AllowPaymentEdit { get; set; }
		[XmlElement(ElementName = "CheckoutEnabled", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CheckoutEnabled { get; set; }
		[XmlElement(ElementName = "CIPBankAccountStored", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CIPBankAccountStored { get; set; }
		[XmlElement(ElementName = "GoodStanding", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string GoodStanding { get; set; }
		[XmlElement(ElementName = "LiveAuctionAuthorized", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string LiveAuctionAuthorized { get; set; }
		[XmlElement(ElementName = "MerchandizingPref", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string MerchandizingPref { get; set; }
		[XmlElement(ElementName = "QualifiesForB2BVAT", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string QualifiesForB2BVAT { get; set; }
		[XmlElement(ElementName = "StoreOwner", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string StoreOwner { get; set; }
		[XmlElement(ElementName = "StoreURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string StoreURL { get; set; }
		[XmlElement(ElementName = "SafePaymentExempt", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SafePaymentExempt { get; set; }
		[XmlElement(ElementName = "TopRatedSeller", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TopRatedSeller { get; set; }
	}

	[XmlRoot(ElementName = "Seller", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Seller
	{
		[XmlElement(ElementName = "AboutMePage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AboutMePage { get; set; }
		[XmlElement(ElementName = "EIASToken", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EIASToken { get; set; }
		[XmlElement(ElementName = "Email", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Email { get; set; }
		[XmlElement(ElementName = "FeedbackScore", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string FeedbackScore { get; set; }
		[XmlElement(ElementName = "PositiveFeedbackPercent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PositiveFeedbackPercent { get; set; }
		[XmlElement(ElementName = "FeedbackPrivate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string FeedbackPrivate { get; set; }
		[XmlElement(ElementName = "IDVerified", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string IDVerified { get; set; }
		[XmlElement(ElementName = "eBayGoodStanding", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EBayGoodStanding { get; set; }
		[XmlElement(ElementName = "NewUser", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string NewUser { get; set; }
		[XmlElement(ElementName = "RegistrationDate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string RegistrationDate { get; set; }
		[XmlElement(ElementName = "Site", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Site { get; set; }
		[XmlElement(ElementName = "Status", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Status { get; set; }
		[XmlElement(ElementName = "UserID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserID { get; set; }
		[XmlElement(ElementName = "UserIDChanged", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserIDChanged { get; set; }
		[XmlElement(ElementName = "UserIDLastChanged", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserIDLastChanged { get; set; }
		[XmlElement(ElementName = "VATStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string VATStatus { get; set; }
		[XmlElement(ElementName = "SellerInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public SellerInfo SellerInfo { get; set; }
	}

	[XmlRoot(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ConvertedCurrentPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "CurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class CurrentPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "SellingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class SellingStatus
	{
		[XmlElement(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }
		[XmlElement(ElementName = "CurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public CurrentPrice CurrentPrice { get; set; }
		[XmlElement(ElementName = "QuantitySold", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string QuantitySold { get; set; }
		[XmlElement(ElementName = "ListingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ListingStatus { get; set; }
	}

	[XmlRoot(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Item
	{
		[XmlElement(ElementName = "AutoPay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AutoPay { get; set; }
		[XmlElement(ElementName = "BuyerProtection", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string BuyerProtection { get; set; }
		[XmlElement(ElementName = "Currency", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Currency { get; set; }
		[XmlElement(ElementName = "ItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ItemID { get; set; }
		[XmlElement(ElementName = "ListingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ListingDetails ListingDetails { get; set; }
		[XmlElement(ElementName = "ListingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ListingType { get; set; }
		[XmlElement(ElementName = "PrivateListing", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PrivateListing { get; set; }
		[XmlElement(ElementName = "Quantity", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Quantity { get; set; }
		[XmlElement(ElementName = "Seller", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Seller Seller { get; set; }
		[XmlElement(ElementName = "SellingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public SellingStatus SellingStatus { get; set; }
		[XmlElement(ElementName = "Site", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Site { get; set; }
		[XmlElement(ElementName = "Title", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Title { get; set; }
		[XmlElement(ElementName = "GetItFast", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string GetItFast { get; set; }
		[XmlElement(ElementName = "SKU", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SKU { get; set; }
		[XmlElement(ElementName = "IntegratedMerchantCreditCardEnabled", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string IntegratedMerchantCreditCardEnabled { get; set; }
		[XmlElement(ElementName = "ConditionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ConditionID { get; set; }
		[XmlElement(ElementName = "ConditionDisplayName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ConditionDisplayName { get; set; }
	}

	[XmlRoot(ElementName = "AmountPaid", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class AmountPaid
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "AdjustmentAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class AdjustmentAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "ConvertedAdjustmentAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ConvertedAdjustmentAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "ShippingAddress", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ShippingAddress
	{
		[XmlElement(ElementName = "Name", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Name { get; set; }
		[XmlElement(ElementName = "Street1", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Street1 { get; set; }
		[XmlElement(ElementName = "CityName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CityName { get; set; }
		[XmlElement(ElementName = "StateOrProvince", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string StateOrProvince { get; set; }
		[XmlElement(ElementName = "Country", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Country { get; set; }
		[XmlElement(ElementName = "CountryName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CountryName { get; set; }
		[XmlElement(ElementName = "Phone", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Phone { get; set; }
		[XmlElement(ElementName = "PostalCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PostalCode { get; set; }
		[XmlElement(ElementName = "AddressID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AddressID { get; set; }
		[XmlElement(ElementName = "AddressOwner", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AddressOwner { get; set; }
		[XmlElement(ElementName = "AddressUsage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AddressUsage { get; set; }
	}

	[XmlRoot(ElementName = "BuyerInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class BuyerInfo
	{
		[XmlElement(ElementName = "ShippingAddress", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ShippingAddress ShippingAddress { get; set; }
	}

	[XmlRoot(ElementName = "Buyer", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Buyer
	{
		[XmlElement(ElementName = "AboutMePage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string AboutMePage { get; set; }
		[XmlElement(ElementName = "EIASToken", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EIASToken { get; set; }
		[XmlElement(ElementName = "Email", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Email { get; set; }
		[XmlElement(ElementName = "FeedbackScore", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string FeedbackScore { get; set; }
		[XmlElement(ElementName = "PositiveFeedbackPercent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PositiveFeedbackPercent { get; set; }
		[XmlElement(ElementName = "FeedbackPrivate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string FeedbackPrivate { get; set; }
		[XmlElement(ElementName = "IDVerified", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string IDVerified { get; set; }
		[XmlElement(ElementName = "eBayGoodStanding", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EBayGoodStanding { get; set; }
		[XmlElement(ElementName = "NewUser", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string NewUser { get; set; }
		[XmlElement(ElementName = "RegistrationDate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string RegistrationDate { get; set; }
		[XmlElement(ElementName = "Site", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Site { get; set; }
		[XmlElement(ElementName = "Status", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Status { get; set; }
		[XmlElement(ElementName = "UserID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserID { get; set; }
		[XmlElement(ElementName = "UserIDChanged", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserIDChanged { get; set; }
		[XmlElement(ElementName = "UserIDLastChanged", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserIDLastChanged { get; set; }
		[XmlElement(ElementName = "VATStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string VATStatus { get; set; }
		[XmlElement(ElementName = "BuyerInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public BuyerInfo BuyerInfo { get; set; }
		[XmlElement(ElementName = "UserAnonymized", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserAnonymized { get; set; }
		[XmlElement(ElementName = "StaticAlias", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string StaticAlias { get; set; }
		[XmlElement(ElementName = "UserFirstName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserFirstName { get; set; }
		[XmlElement(ElementName = "UserLastName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string UserLastName { get; set; }
	}

	[XmlRoot(ElementName = "PackageDepth", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class PackageDepth
	{
		[XmlAttribute(AttributeName = "measurementSystem")]
		public string MeasurementSystem { get; set; }
		[XmlAttribute(AttributeName = "unit")]
		public string Unit { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "PackageLength", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class PackageLength
	{
		[XmlAttribute(AttributeName = "measurementSystem")]
		public string MeasurementSystem { get; set; }
		[XmlAttribute(AttributeName = "unit")]
		public string Unit { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "PackageWidth", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class PackageWidth
	{
		[XmlAttribute(AttributeName = "measurementSystem")]
		public string MeasurementSystem { get; set; }
		[XmlAttribute(AttributeName = "unit")]
		public string Unit { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "PackagingHandlingCosts", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class PackagingHandlingCosts
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "WeightMajor", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class WeightMajor
	{
		[XmlAttribute(AttributeName = "measurementSystem")]
		public string MeasurementSystem { get; set; }
		[XmlAttribute(AttributeName = "unit")]
		public string Unit { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "WeightMinor", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class WeightMinor
	{
		[XmlAttribute(AttributeName = "measurementSystem")]
		public string MeasurementSystem { get; set; }
		[XmlAttribute(AttributeName = "unit")]
		public string Unit { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "CalculatedShippingRate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class CalculatedShippingRate
	{
		[XmlElement(ElementName = "OriginatingPostalCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string OriginatingPostalCode { get; set; }
		[XmlElement(ElementName = "PackageDepth", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public PackageDepth PackageDepth { get; set; }
		[XmlElement(ElementName = "PackageLength", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public PackageLength PackageLength { get; set; }
		[XmlElement(ElementName = "PackageWidth", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public PackageWidth PackageWidth { get; set; }
		[XmlElement(ElementName = "PackagingHandlingCosts", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public PackagingHandlingCosts PackagingHandlingCosts { get; set; }
		[XmlElement(ElementName = "ShippingIrregular", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingIrregular { get; set; }
		[XmlElement(ElementName = "ShippingPackage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingPackage { get; set; }
		[XmlElement(ElementName = "WeightMajor", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public WeightMajor WeightMajor { get; set; }
		[XmlElement(ElementName = "WeightMinor", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public WeightMinor WeightMinor { get; set; }
	}

	[XmlRoot(ElementName = "ShippingServiceOptions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ShippingServiceOptions
	{
		[XmlElement(ElementName = "ShippingService", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingService { get; set; }
		[XmlElement(ElementName = "ShippingServicePriority", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingServicePriority { get; set; }
		[XmlElement(ElementName = "ExpeditedService", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ExpeditedService { get; set; }
		[XmlElement(ElementName = "ShippingTimeMin", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingTimeMin { get; set; }
		[XmlElement(ElementName = "ShippingTimeMax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingTimeMax { get; set; }
	}

	[XmlRoot(ElementName = "InternationalShippingServiceOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class InternationalShippingServiceOption
	{
		[XmlElement(ElementName = "ShippingService", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingService { get; set; }
		[XmlElement(ElementName = "ShippingServicePriority", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingServicePriority { get; set; }
		[XmlElement(ElementName = "ShipToLocation", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<string> ShipToLocation { get; set; }
	}

	[XmlRoot(ElementName = "TaxJurisdiction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxJurisdiction
	{
		[XmlElement(ElementName = "JurisdictionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string JurisdictionID { get; set; }
		[XmlElement(ElementName = "SalesTaxPercent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SalesTaxPercent { get; set; }
		[XmlElement(ElementName = "ShippingIncludedInTax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingIncludedInTax { get; set; }
	}

	[XmlRoot(ElementName = "TaxTable", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxTable
	{
		[XmlElement(ElementName = "TaxJurisdiction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxJurisdiction TaxJurisdiction { get; set; }
	}

	[XmlRoot(ElementName = "ShippingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ShippingDetails
	{
		[XmlElement(ElementName = "CalculatedShippingRate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public CalculatedShippingRate CalculatedShippingRate { get; set; }
		[XmlElement(ElementName = "ChangePaymentInstructions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ChangePaymentInstructions { get; set; }
		[XmlElement(ElementName = "PaymentEdited", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PaymentEdited { get; set; }
		[XmlElement(ElementName = "ShippingServiceOptions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public List<ShippingServiceOptions> ShippingServiceOptions { get; set; }
		[XmlElement(ElementName = "InternationalShippingServiceOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public InternationalShippingServiceOption InternationalShippingServiceOption { get; set; }
		[XmlElement(ElementName = "ShippingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingType { get; set; }
		[XmlElement(ElementName = "SellingManagerSalesRecordNumber", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string SellingManagerSalesRecordNumber { get; set; }
		[XmlElement(ElementName = "ThirdPartyCheckout", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ThirdPartyCheckout { get; set; }
		[XmlElement(ElementName = "TaxTable", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxTable TaxTable { get; set; }
		[XmlElement(ElementName = "GetItFast", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string GetItFast { get; set; }
	}

	[XmlRoot(ElementName = "ConvertedAmountPaid", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ConvertedAmountPaid
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "ConvertedTransactionPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ConvertedTransactionPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "Status", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Status
	{
		[XmlElement(ElementName = "eBayPaymentStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EBayPaymentStatus { get; set; }
		[XmlElement(ElementName = "CheckoutStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CheckoutStatus { get; set; }
		[XmlElement(ElementName = "LastTimeModified", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string LastTimeModified { get; set; }
		[XmlElement(ElementName = "PaymentMethodUsed", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PaymentMethodUsed { get; set; }
		[XmlElement(ElementName = "CompleteStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CompleteStatus { get; set; }
		[XmlElement(ElementName = "BuyerSelectedShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string BuyerSelectedShipping { get; set; }
		[XmlElement(ElementName = "PaymentHoldStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PaymentHoldStatus { get; set; }
		[XmlElement(ElementName = "IntegratedMerchantCreditCardEnabled", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string IntegratedMerchantCreditCardEnabled { get; set; }
		[XmlElement(ElementName = "InquiryStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string InquiryStatus { get; set; }
		[XmlElement(ElementName = "ReturnStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ReturnStatus { get; set; }
		[XmlElement(ElementName = "PaymentInstrument", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PaymentInstrument { get; set; }
	}

	[XmlRoot(ElementName = "TransactionPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TransactionPrice
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "ShippingServiceCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ShippingServiceCost
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "ShippingPackageInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ShippingPackageInfo
	{
		[XmlElement(ElementName = "EstimatedDeliveryTimeMin", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EstimatedDeliveryTimeMin { get; set; }
		[XmlElement(ElementName = "EstimatedDeliveryTimeMax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EstimatedDeliveryTimeMax { get; set; }
	}

	[XmlRoot(ElementName = "ShippingServiceSelected", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ShippingServiceSelected
	{
		[XmlElement(ElementName = "ShippingService", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ShippingService { get; set; }
		[XmlElement(ElementName = "ShippingServiceCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ShippingServiceCost ShippingServiceCost { get; set; }
		[XmlElement(ElementName = "ShippingPackageInfo", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ShippingPackageInfo ShippingPackageInfo { get; set; }
	}

	[XmlRoot(ElementName = "TotalTaxAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TotalTaxAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "TaxAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "TaxOnSubtotalAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxOnSubtotalAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "TaxOnShippingAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxOnShippingAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "TaxOnHandlingAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxOnHandlingAmount
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "TaxDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TaxDetails
	{
		[XmlElement(ElementName = "Imposition", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Imposition { get; set; }
		[XmlElement(ElementName = "TaxDescription", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TaxDescription { get; set; }
		[XmlElement(ElementName = "TaxAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxAmount TaxAmount { get; set; }
		[XmlElement(ElementName = "TaxOnSubtotalAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxOnSubtotalAmount TaxOnSubtotalAmount { get; set; }
		[XmlElement(ElementName = "TaxOnShippingAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxOnShippingAmount TaxOnShippingAmount { get; set; }
		[XmlElement(ElementName = "TaxOnHandlingAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxOnHandlingAmount TaxOnHandlingAmount { get; set; }
	}

	[XmlRoot(ElementName = "Taxes", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Taxes
	{
		[XmlElement(ElementName = "TotalTaxAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TotalTaxAmount TotalTaxAmount { get; set; }
		[XmlElement(ElementName = "TaxDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TaxDetails TaxDetails { get; set; }
	}

	[XmlRoot(ElementName = "ActualShippingCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ActualShippingCost
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "ActualHandlingCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class ActualHandlingCost
	{
		[XmlAttribute(AttributeName = "currencyID")]
		public string CurrencyID { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[XmlRoot(ElementName = "Transaction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class Transaction
	{
		[XmlElement(ElementName = "AmountPaid", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public AmountPaid AmountPaid { get; set; }
		[XmlElement(ElementName = "AdjustmentAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public AdjustmentAmount AdjustmentAmount { get; set; }
		[XmlElement(ElementName = "ConvertedAdjustmentAmount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ConvertedAdjustmentAmount ConvertedAdjustmentAmount { get; set; }
		[XmlElement(ElementName = "Buyer", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Buyer Buyer { get; set; }
		[XmlElement(ElementName = "ShippingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ShippingDetails ShippingDetails { get; set; }
		[XmlElement(ElementName = "ConvertedAmountPaid", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ConvertedAmountPaid ConvertedAmountPaid { get; set; }
		[XmlElement(ElementName = "ConvertedTransactionPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ConvertedTransactionPrice ConvertedTransactionPrice { get; set; }
		[XmlElement(ElementName = "CreatedDate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string CreatedDate { get; set; }
		[XmlElement(ElementName = "DepositType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string DepositType { get; set; }
		[XmlElement(ElementName = "QuantityPurchased", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string QuantityPurchased { get; set; }
		[XmlElement(ElementName = "Status", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Status Status { get; set; }
		[XmlElement(ElementName = "TransactionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TransactionID { get; set; }
		[XmlElement(ElementName = "TransactionPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TransactionPrice TransactionPrice { get; set; }
		[XmlElement(ElementName = "BestOfferSale", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string BestOfferSale { get; set; }
		[XmlElement(ElementName = "ShippingServiceSelected", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ShippingServiceSelected ShippingServiceSelected { get; set; }
		[XmlElement(ElementName = "PaidTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PaidTime { get; set; }
		[XmlElement(ElementName = "TransactionSiteID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TransactionSiteID { get; set; }
		[XmlElement(ElementName = "Platform", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Platform { get; set; }
		[XmlElement(ElementName = "PayPalEmailAddress", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PayPalEmailAddress { get; set; }
		[XmlElement(ElementName = "Taxes", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Taxes Taxes { get; set; }
		[XmlElement(ElementName = "ActualShippingCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ActualShippingCost ActualShippingCost { get; set; }
		[XmlElement(ElementName = "ActualHandlingCost", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public ActualHandlingCost ActualHandlingCost { get; set; }
		[XmlElement(ElementName = "OrderLineItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string OrderLineItemID { get; set; }
		[XmlElement(ElementName = "IsMultiLegShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string IsMultiLegShipping { get; set; }
		[XmlElement(ElementName = "IntangibleItem", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string IntangibleItem { get; set; }
		[XmlElement(ElementName = "ExtendedOrderID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ExtendedOrderID { get; set; }
		[XmlElement(ElementName = "eBayPlusTransaction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string EBayPlusTransaction { get; set; }
	}

	[XmlRoot(ElementName = "TransactionArray", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class TransactionArray
	{
		[XmlElement(ElementName = "Transaction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Transaction Transaction { get; set; }
	}

	[XmlRoot(ElementName = "GetItemTransactionsResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
	public class GetItemTransactionsResponse
	{
		[XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Timestamp { get; set; }
		[XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Ack { get; set; }
		[XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Version { get; set; }
		[XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string Build { get; set; }
		[XmlElement(ElementName = "PaginationResult", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public PaginationResult PaginationResult { get; set; }
		[XmlElement(ElementName = "HasMoreTransactions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string HasMoreTransactions { get; set; }
		[XmlElement(ElementName = "TransactionsPerPage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string TransactionsPerPage { get; set; }
		[XmlElement(ElementName = "PageNumber", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PageNumber { get; set; }
		[XmlElement(ElementName = "ReturnedTransactionCountActual", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string ReturnedTransactionCountActual { get; set; }
		[XmlElement(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public Item Item { get; set; }
		[XmlElement(ElementName = "TransactionArray", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public TransactionArray TransactionArray { get; set; }
		[XmlElement(ElementName = "PayPalPreferred", Namespace = "urn:ebay:apis:eBLBaseComponents")]
		public string PayPalPreferred { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}

}
