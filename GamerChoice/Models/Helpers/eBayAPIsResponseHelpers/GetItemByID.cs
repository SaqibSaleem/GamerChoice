using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers
{
    public class GetItemByID
    { 
        [XmlRoot(ElementName = "BuyItNowPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class BuyItNowPrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ConvertedBuyItNowPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ConvertedBuyItNowPrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ConvertedStartPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ConvertedStartPrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ConvertedReservePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ConvertedReservePrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ListingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ListingDetails
        {
            [XmlElement(ElementName = "Adult", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Adult { get; set; }
            [XmlElement(ElementName = "BindingAuction", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string BindingAuction { get; set; }
            [XmlElement(ElementName = "CheckoutEnabled", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CheckoutEnabled { get; set; }
            [XmlElement(ElementName = "ConvertedBuyItNowPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ConvertedBuyItNowPrice ConvertedBuyItNowPrice { get; set; }
            [XmlElement(ElementName = "ConvertedStartPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ConvertedStartPrice ConvertedStartPrice { get; set; }
            [XmlElement(ElementName = "ConvertedReservePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ConvertedReservePrice ConvertedReservePrice { get; set; }
            [XmlElement(ElementName = "HasReservePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string HasReservePrice { get; set; }
            [XmlElement(ElementName = "StartTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string StartTime { get; set; }
            [XmlElement(ElementName = "EndTime", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string EndTime { get; set; }
            [XmlElement(ElementName = "ViewItemURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ViewItemURL { get; set; }
            [XmlElement(ElementName = "HasUnansweredQuestions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string HasUnansweredQuestions { get; set; }
            [XmlElement(ElementName = "HasPublicMessages", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string HasPublicMessages { get; set; }
            [XmlElement(ElementName = "ViewItemURLForNaturalSearch", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ViewItemURLForNaturalSearch { get; set; }
        }

        [XmlRoot(ElementName = "PrimaryCategory", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class PrimaryCategory
        {
            [XmlElement(ElementName = "CategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CategoryID { get; set; }
            [XmlElement(ElementName = "CategoryName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string CategoryName { get; set; }
        }

        [XmlRoot(ElementName = "ReservePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ReservePrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ReviseStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ReviseStatus
        {
            [XmlElement(ElementName = "ItemRevised", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ItemRevised { get; set; }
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
            [XmlElement(ElementName = "MotorsDealer", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string MotorsDealer { get; set; }
        }

        [XmlRoot(ElementName = "BidIncrement", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class BidIncrement
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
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

        [XmlRoot(ElementName = "MinimumToBid", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class MinimumToBid
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "SellingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SellingStatus
        {
            [XmlElement(ElementName = "BidCount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string BidCount { get; set; }
            [XmlElement(ElementName = "BidIncrement", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public BidIncrement BidIncrement { get; set; }
            [XmlElement(ElementName = "ConvertedCurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ConvertedCurrentPrice ConvertedCurrentPrice { get; set; }
            [XmlElement(ElementName = "CurrentPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public CurrentPrice CurrentPrice { get; set; }
            [XmlElement(ElementName = "LeadCount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string LeadCount { get; set; }
            [XmlElement(ElementName = "MinimumToBid", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public MinimumToBid MinimumToBid { get; set; }
            [XmlElement(ElementName = "QuantitySold", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string QuantitySold { get; set; }
            [XmlElement(ElementName = "ReserveMet", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReserveMet { get; set; }
            [XmlElement(ElementName = "SecondChanceEligible", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SecondChanceEligible { get; set; }
            [XmlElement(ElementName = "ListingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ListingStatus { get; set; }
            [XmlElement(ElementName = "QuantitySoldByPickupInStore", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string QuantitySoldByPickupInStore { get; set; }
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

        [XmlRoot(ElementName = "SalesTax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SalesTax
        {
            [XmlElement(ElementName = "SalesTaxPercent", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SalesTaxPercent { get; set; }
            [XmlElement(ElementName = "ShippingIncludedInTax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingIncludedInTax { get; set; }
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
            [XmlElement(ElementName = "FreeShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string FreeShipping { get; set; }
        }

        [XmlRoot(ElementName = "DiscountProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class DiscountProfile
        {
            [XmlElement(ElementName = "DiscountProfileID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string DiscountProfileID { get; set; }
        }

        [XmlRoot(ElementName = "CalculatedShippingDiscount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class CalculatedShippingDiscount
        {
            [XmlElement(ElementName = "DiscountName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string DiscountName { get; set; }
            [XmlElement(ElementName = "DiscountProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public DiscountProfile DiscountProfile { get; set; }
        }

        [XmlRoot(ElementName = "ShippingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ShippingDetails
        {
            [XmlElement(ElementName = "ApplyShippingDiscount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ApplyShippingDiscount { get; set; }
            [XmlElement(ElementName = "GlobalShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string GlobalShipping { get; set; }
            [XmlElement(ElementName = "CalculatedShippingRate", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public CalculatedShippingRate CalculatedShippingRate { get; set; }
            [XmlElement(ElementName = "SalesTax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SalesTax SalesTax { get; set; }
            [XmlElement(ElementName = "ShippingServiceOptions", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public List<ShippingServiceOptions> ShippingServiceOptions { get; set; }
            [XmlElement(ElementName = "ShippingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingType { get; set; }
            [XmlElement(ElementName = "ThirdPartyCheckout", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ThirdPartyCheckout { get; set; }
            [XmlElement(ElementName = "ShippingDiscountProfileID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingDiscountProfileID { get; set; }
            [XmlElement(ElementName = "CalculatedShippingDiscount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public CalculatedShippingDiscount CalculatedShippingDiscount { get; set; }
            [XmlElement(ElementName = "InternationalShippingDiscountProfileID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string InternationalShippingDiscountProfileID { get; set; }
            [XmlElement(ElementName = "SellerExcludeShipToLocationsPreference", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SellerExcludeShipToLocationsPreference { get; set; }
        }

        [XmlRoot(ElementName = "StartPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class StartPrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "Storefront", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class Storefront
        {
            [XmlElement(ElementName = "StoreCategoryID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string StoreCategoryID { get; set; }
            [XmlElement(ElementName = "StoreCategory2ID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string StoreCategory2ID { get; set; }
            [XmlElement(ElementName = "StoreURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string StoreURL { get; set; }
        }

        [XmlRoot(ElementName = "PictureDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class PictureDetails
        {
            [XmlElement(ElementName = "GalleryType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string GalleryType { get; set; }
            [XmlElement(ElementName = "GalleryURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string GalleryURL { get; set; }
            [XmlElement(ElementName = "PhotoDisplay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PhotoDisplay { get; set; }
            [XmlElement(ElementName = "PictureURL", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PictureURL { get; set; }
        }

        [XmlRoot(ElementName = "BuyerGuaranteePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class BuyerGuaranteePrice
        {
            [XmlAttribute(AttributeName = "currencyID")]
            public string CurrencyID { get; set; }
            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ReturnPolicy", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ReturnPolicy
        {
            [XmlElement(ElementName = "RefundOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string RefundOption { get; set; }
            [XmlElement(ElementName = "Refund", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Refund { get; set; }
            [XmlElement(ElementName = "ReturnsWithinOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReturnsWithinOption { get; set; }
            [XmlElement(ElementName = "ReturnsWithin", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReturnsWithin { get; set; }
            [XmlElement(ElementName = "ReturnsAcceptedOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReturnsAcceptedOption { get; set; }
            [XmlElement(ElementName = "ReturnsAccepted", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReturnsAccepted { get; set; }
            [XmlElement(ElementName = "ShippingCostPaidByOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingCostPaidByOption { get; set; }
            [XmlElement(ElementName = "ShippingCostPaidBy", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingCostPaidBy { get; set; }
            [XmlElement(ElementName = "InternationalRefundOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string InternationalRefundOption { get; set; }
            [XmlElement(ElementName = "InternationalReturnsAcceptedOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string InternationalReturnsAcceptedOption { get; set; }
            [XmlElement(ElementName = "InternationalReturnsWithinOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string InternationalReturnsWithinOption { get; set; }
            [XmlElement(ElementName = "InternationalShippingCostPaidByOption", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string InternationalShippingCostPaidByOption { get; set; }
        }

        [XmlRoot(ElementName = "SellerShippingProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SellerShippingProfile
        {
            [XmlElement(ElementName = "ShippingProfileID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingProfileID { get; set; }
            [XmlElement(ElementName = "ShippingProfileName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingProfileName { get; set; }
        }

        [XmlRoot(ElementName = "SellerReturnProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SellerReturnProfile
        {
            [XmlElement(ElementName = "ReturnProfileID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReturnProfileID { get; set; }
            [XmlElement(ElementName = "ReturnProfileName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ReturnProfileName { get; set; }
        }

        [XmlRoot(ElementName = "SellerPaymentProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SellerPaymentProfile
        {
            [XmlElement(ElementName = "PaymentProfileID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PaymentProfileID { get; set; }
            [XmlElement(ElementName = "PaymentProfileName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PaymentProfileName { get; set; }
        }

        [XmlRoot(ElementName = "SellerProfiles", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class SellerProfiles
        {
            [XmlElement(ElementName = "SellerShippingProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SellerShippingProfile SellerShippingProfile { get; set; }
            [XmlElement(ElementName = "SellerReturnProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SellerReturnProfile SellerReturnProfile { get; set; }
            [XmlElement(ElementName = "SellerPaymentProfile", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SellerPaymentProfile SellerPaymentProfile { get; set; }
        }

        [XmlRoot(ElementName = "ShippingPackageDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class ShippingPackageDetails
        {
            [XmlElement(ElementName = "PackageDepth", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public PackageDepth PackageDepth { get; set; }
            [XmlElement(ElementName = "PackageLength", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public PackageLength PackageLength { get; set; }
            [XmlElement(ElementName = "PackageWidth", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public PackageWidth PackageWidth { get; set; }
            [XmlElement(ElementName = "ShippingIrregular", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingIrregular { get; set; }
            [XmlElement(ElementName = "ShippingPackage", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ShippingPackage { get; set; }
            [XmlElement(ElementName = "WeightMajor", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public WeightMajor WeightMajor { get; set; }
            [XmlElement(ElementName = "WeightMinor", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public WeightMinor WeightMinor { get; set; }
        }

        [XmlRoot(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class Item
        {
            [XmlElement(ElementName = "AutoPay", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string AutoPay { get; set; }
            [XmlElement(ElementName = "BuyerProtection", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string BuyerProtection { get; set; }
            [XmlElement(ElementName = "BuyItNowPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public BuyItNowPrice BuyItNowPrice { get; set; }
            [XmlElement(ElementName = "Country", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Country { get; set; }
            [XmlElement(ElementName = "Currency", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Currency { get; set; }
            [XmlElement(ElementName = "GiftIcon", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string GiftIcon { get; set; }
            [XmlElement(ElementName = "HitCounter", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string HitCounter { get; set; }
            [XmlElement(ElementName = "ItemID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ItemID { get; set; }
            [XmlElement(ElementName = "ListingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ListingDetails ListingDetails { get; set; }
            [XmlElement(ElementName = "ListingDuration", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ListingDuration { get; set; }
            [XmlElement(ElementName = "ListingType", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ListingType { get; set; }
            [XmlElement(ElementName = "Location", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Location { get; set; }
            [XmlElement(ElementName = "PrimaryCategory", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public PrimaryCategory PrimaryCategory { get; set; }
            [XmlElement(ElementName = "PrivateListing", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PrivateListing { get; set; }
            [XmlElement(ElementName = "Quantity", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Quantity { get; set; }
            [XmlElement(ElementName = "ReservePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ReservePrice ReservePrice { get; set; }
            [XmlElement(ElementName = "ReviseStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ReviseStatus ReviseStatus { get; set; }
            [XmlElement(ElementName = "Seller", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public Seller Seller { get; set; }
            [XmlElement(ElementName = "SellingStatus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SellingStatus SellingStatus { get; set; }
            [XmlElement(ElementName = "ShippingDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ShippingDetails ShippingDetails { get; set; }
            [XmlElement(ElementName = "ShipToLocations", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public List<string> ShipToLocations { get; set; }
            [XmlElement(ElementName = "Site", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Site { get; set; }
            [XmlElement(ElementName = "StartPrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public StartPrice StartPrice { get; set; }
            [XmlElement(ElementName = "Storefront", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public Storefront Storefront { get; set; }
            [XmlElement(ElementName = "TimeLeft", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TimeLeft { get; set; }
            [XmlElement(ElementName = "Title", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Title { get; set; }
            [XmlElement(ElementName = "UUID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string UUID { get; set; }
            [XmlElement(ElementName = "HitCount", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string HitCount { get; set; }
            [XmlElement(ElementName = "LocationDefaulted", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string LocationDefaulted { get; set; }
            [XmlElement(ElementName = "GetItFast", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string GetItFast { get; set; }
            [XmlElement(ElementName = "BuyerResponsibleForShipping", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string BuyerResponsibleForShipping { get; set; }
            [XmlElement(ElementName = "SKU", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string SKU { get; set; }
            [XmlElement(ElementName = "PostalCode", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PostalCode { get; set; }
            [XmlElement(ElementName = "PictureDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public PictureDetails PictureDetails { get; set; }
            [XmlElement(ElementName = "DispatchTimeMax", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string DispatchTimeMax { get; set; }
            [XmlElement(ElementName = "ProxyItem", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ProxyItem { get; set; }
            [XmlElement(ElementName = "BuyerGuaranteePrice", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public BuyerGuaranteePrice BuyerGuaranteePrice { get; set; }
            [XmlElement(ElementName = "IntangibleItem", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string IntangibleItem { get; set; }
            [XmlElement(ElementName = "ReturnPolicy", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ReturnPolicy ReturnPolicy { get; set; }
            [XmlElement(ElementName = "ConditionID", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ConditionID { get; set; }
            [XmlElement(ElementName = "ConditionDisplayName", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string ConditionDisplayName { get; set; }
            [XmlElement(ElementName = "PostCheckoutExperienceEnabled", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string PostCheckoutExperienceEnabled { get; set; }
            [XmlElement(ElementName = "SellerProfiles", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public SellerProfiles SellerProfiles { get; set; }
            [XmlElement(ElementName = "ShippingPackageDetails", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public ShippingPackageDetails ShippingPackageDetails { get; set; }
            [XmlElement(ElementName = "TopRatedListing", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string TopRatedListing { get; set; }
            [XmlElement(ElementName = "HideFromSearch", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string HideFromSearch { get; set; }
            [XmlElement(ElementName = "OutOfStockControl", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string OutOfStockControl { get; set; }
            [XmlElement(ElementName = "eBayPlus", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string EBayPlus { get; set; }
            [XmlElement(ElementName = "eBayPlusEligible", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string EBayPlusEligible { get; set; }
            [XmlElement(ElementName = "IsSecureDescription", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string IsSecureDescription { get; set; }
        }

        [XmlRoot(ElementName = "GetItemResponse", Namespace = "urn:ebay:apis:eBLBaseComponents")]
        public class GetItemResponse
        {
            [XmlElement(ElementName = "Timestamp", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Timestamp { get; set; }
            [XmlElement(ElementName = "Ack", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Ack { get; set; }
            [XmlElement(ElementName = "Version", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Version { get; set; }
            [XmlElement(ElementName = "Build", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public string Build { get; set; }
            [XmlElement(ElementName = "Item", Namespace = "urn:ebay:apis:eBLBaseComponents")]
            public Item Item { get; set; }
            [XmlAttribute(AttributeName = "xmlns")]
            public string Xmlns { get; set; }
        } 
    }
}
