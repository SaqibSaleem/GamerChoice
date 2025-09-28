using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class EF_Active_Listings
    {
        [Key]
        public int Id { get; set; }
        public string ItemId { get; set; }
        public string OfferId { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public double? BuyItNowPrice { get; set; }
        public double? Quantity { get; set; }
        public double? CurrentPrice { get; set; }
        public double? QuantityAvailable { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? AddedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string eBayUrl { get; set; }
        public string Store { get; set; }
        public int? CategoryId { get; set; }
        public int? UpdateOnEbayCheck { get; set; }

    }

    public class ActiveListingAndLogs
    {
        public int? Id { get; set; }
        public string ItemId { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public double? BuyItNowPrice { get; set; }
        public double? Quantity { get; set; }
        public double? CurrentPrice { get; set; }
        public double? QuantityAvailable { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? AddedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string eBayUrl { get; set; }
        public string logsSKU { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Platform { get; set; }
        public int? LogId { get; set; }
        public double? UniqueID { get; set; }
        public string SkuTitle { get; set; }
        public string SkuPackingInfoSku { get; set; }
        public string Images { get; set; }
        public string eBaySalesUrl { get; set; }

        public string eBayMarketUrl { get; set; }
        public int? EbayCategoryID { get; set; }
        public double? WareHouseQuantity { get; set; }
        public string InternalCategory { get; set; }
        public int UnListedCount { get; set; }
        public int ActiveListingCount { get; set; }
        public string location { get; set; }
        public decimal? UnlistPrice { get; set; }
        public string StoreName { get; set; }

    }
    public class GET_EBAY_RESTOCKINGS_DATA_Result
    {
        public int Id { get; set; }
        public string ItemId { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public double? BuyItNowPrice { get; set; }
        public double? Quantity { get; set; }
        public double? CurrentPrice { get; set; }
        public double? QuantityAvailable { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? AddedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string eBayUrl { get; set; }
        public string logsSKU { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
        public int? UniqueID { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Platform { get; set; }
        public long? LogId { get; set; }
        public int TotalCount { get; set; }
        public string SkuTitle { get; set; }
        public string Images { get; set; }
        public string SkuPackingInfoSku { get; set; }
        public string internalCategory { get; set; }
        public int? ebayCategoryID { get; set; }
        public string eBayMarketUrl { get; set; }
        public string eBaySalesUrl { get; set; }
        public int? WareHouseQuantity { get; set; }
        public int? MaximumEbayQuantity { get; set; }
        public string OfferId { get; set; }
        public string Store { get; set; }
    }

    public class GET_READY_LOGS_FOR_LISTING_Result
    {
        public long LogId { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public string Images { get; set; }
        public float? FinalPrice { get; set; }
        public double? WareHouseQuantity { get; set; }
        public string skuPackageDepth { get; set; }
        public string skuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string Store { get; set; }
        //public string Platform { get; set; }
    }

    public class GET_READY_LOGS_FOR_LISTING_Helper
    {
        public long LogId { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public string Images { get; set; }
        public float? FinalPrice { get; set; }
        public double? WareHouseQuantity { get; set; }
        public double? ActualWareHouseQuantity { get; set; }
        public int? TotalItems { get; set; }
        public int? CategoryId { get; set; }
        public string Specifics { get; set; }
        public string SpecificsJson { get; set; }
        public ItemSpecifics itemSpecifics { get; set; }
        public string skuPackageDepth { get; set; }
        public string skuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string ListingHtml { get; set; }
        public List<string> ImagesList { get; set; }
        public string Platform { get; set; }
        public string StoreName { get; set; }
        public int? ConditionID { get; set; }
        public string ItemId { get; set; }
    }
    
    public class GetReadyLogsForListingHelperWithErrors
    {
        public long LogId { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public string Images { get; set; }
        public float? FinalPrice { get; set; }
        public double? WareHouseQuantity { get; set; }
        public double? ActualWareHouseQuantity { get; set; }
        public int? TotalItems { get; set; }
        public int? CategoryId { get; set; }
        public string Specifics { get; set; }
        public string SpecificsJson { get; set; }
        public ItemSpecifics itemSpecifics { get; set; }
        public string skuPackageDepth { get; set; }
        public string skuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string ListingHtml { get; set; }
        public List<string> ImagesList { get; set; }
        public string Platform { get; set; }
        public string StoreName { get; set; }
        public int ErrorId { get; set; }
        public int ErrorCount { get; set; }
        public string ErrorDescription { get; set; }
        public string eBayMarketUrl { get; set; }
        public string eBaySalesUrl { get; set; }
    }

    public class NameValueList
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
    public class ItemSpecs
    {
        public List<NameValueList> ItemSpecifics { get; set; }
    }

    public class MissingItemListing
    {
        public string SKU { get; set; }
        public int ebayCategoryId { get; set; }
        public string location { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Platform { get; set; }
        public int? LogId { get; set; }
        public double? WareHouseQuantity { get; set; }
        public int? ListingId { get; set; }
        public string ItemId { get; set; }
        public string ListingSKU { get; set; }
        public string SkuTitle { get; set; }
        public string Images { get; set; }
        public string FieldValues { get; set; }
        public string ItemSpecUPC { get; set; }
        public float? FinalPrice { get; set; }
        public string PricingSKU { get; set; }
        public string Category { get; set; }
        public string ScrappedUPC { get; set; }
        public string eBaySalesUrl { get; set; }
        public string eBayMarketUrl { get; set; }
        public int ActiveListingCount { get; set; }
        public int UnListedCounter { get; set; }

        public decimal? UnlistPrice { get; set; }
        public string StoreName { get; set; }
    }

    public class GET_ITEM_SPECIFICS_MISSING_UNLISTED_ITEMS_Result
    {
        public string SKU { get; set; }
        public string location { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Platform { get; set; }
        public int? LogId { get; set; }
        public double? WareHouseQuantity { get; set; }
        public int? ListingId { get; set; }
        public string ItemId { get; set; }
        public string ListingSKU { get; set; }

        public string FieldValues { get; set; }
        public string ItemSpecUPC { get; set; }
    }

    public class MissingItemListingAppend
    {
        public string SKU { get; set; }
        public string LogsSKU { get; set; }
        public int ebayCategoryID { get; set; }
        public string location { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Platform { get; set; }
        public int? LogId { get; set; }
        public double? WareHouseQuantity { get; set; }
        public int? ListingId { get; set; }
        public string ItemId { get; set; }
        public string ListingSKU { get; set; }
        public string SkuTitle { get; set; }
        public string Images { get; set; }
        public string FieldValues { get; set; }
        public string ItemSpecUPC { get; set; }
        public float? FinalPrice { get; set; }
        public string PricingSKU { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public string ScrapperUPC { get; set; }
        //public string logsSKU { get; set; }
        public string eBaySalesUrl { get; set; }
        public string eBayMarketUrl { get; set; }
        public int ActiveListingCount { get; set; }
        //public int UnlistedCount { get; set; }
        public int UnListedCounter { get; set; }
        public int TotalCount { get; set; }
        public decimal? UnlistPrice { get; set; }
        public string StoreName { get; set; }
    }


    public class MissingItemListingCount
    {
        public int UnListedCount { get; set; }
    }

    public class GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Result
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public double CurrentPrice { get; set; }
        public int QuantityAvailable { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? SoldDate { get; set; }
        public int WareHouseQuantity { get; set; }
        public string UPC { get; set; }
        public string Location { get; set; }
        public double UniqueID { get; set; }
        public string Category { get; set; }
        public string Platform { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string LOGSSKU { get; set; }
        public string SKUTitle { get; set; }
        public string Images { get; set; }
        public string PricingSku { get; set; }
        public double? FinalPrice { get; set; }
        public DateTime? DatePriced { get; set; }
        public Int64? rk { get; set; }
        public string ItemId { get; set; }
        public string LastPricingSku { get; set; }
        public double? LastFinalPrice { get; set; }
        public DateTime? LastPriceChangeDate { get; set; }
        public Int64? Lastrk { get; set; }
        public string LastSaleSKU { get; set; }
        public DateTime? LastSoldDAte { get; set; }
        public string eBayUrl { get; set; }
        public double PriceDifference { get; set; }
        public double EstimatedPrice { get; set; }
        public string OfferId { get; set; }
        public string ListingDateSKU { get; set; }
    }
    public class UpdatePriceList
    {
        public string ItemId { get; set; }
        public double StartPrice { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public double OldPrice { get; set; }
        public string OfferId { get; set; }
        public string UserEmail { get; set; }

    }
    public class UpdatePriceList_List
    {
        public List<UpdatePriceList> ItemsList { get; set; }
    }
    public class GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public double CurrentPrice { get; set; }
        public int QuantityAvailable { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? SoldDate { get; set; }
        public int WareHouseQuantity { get; set; }
        public string UPC { get; set; }
        public string Location { get; set; }
        public double UniqueID { get; set; }
        public string Category { get; set; }
        public string Platform { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public string LOGSSKU { get; set; }
        public string SKUTitle { get; set; }
        public string Images { get; set; }
        public string PricingSku { get; set; }
        public double? FinalPrice { get; set; }
        public DateTime? DatePriced { get; set; }
        public List<string> ImagesList { get; set; }
        public int ActualWareHouseQuantity { get; set; }
        public double EstimatedPrice { get; set; }
        public string ItemId { get; set; }

        public string LastPricingSku { get; set; }
        public double? LastFinalPrice { get; set; }
        public DateTime? LastPriceChangeDate { get; set; }
        public Int64? Lastrk { get; set; }
        public string LastSaleSKU { get; set; }
        public DateTime? LastSoldDAte { get; set; }
        public string eBayUrl { get; set; }
        public double? PriceDifference { get; set; }
        public int PerPageRecord { get; set; }
        public int TotalRecord { get; set; }
        public int CurrentRecords { get; set; }
        public double TotalPages { get; set; }
        public string OfferId { get; set; }
        public string ListingDateSKU { get; set; }
        public int? CategoryId { get; set; }
        public string StoreName { get; set; }
    }
    public class PriceDecreaseAPIClassHelper
    {
        public int? Id { get; set; }
        public string ItemId { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public double? BuyItNowPrice { get; set; }
        public double? Quantity { get; set; }
        public double? CurrentPrice { get; set; }
        public double? QuantityAvailable { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? AddedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string eBayUrl { get; set; }
        public string logsSKU { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public string Platform { get; set; }
        public int? LogId { get; set; }
        public double? UniqueID { get; set; }
        public string SkuTitle { get; set; }
        public string SkuPackingInfoSku { get; set; }
        public string Images { get; set; }
        public string eBaySalesUrl { get; set; }

        public string eBayMarketUrl { get; set; }
        public int? EbayCategoryID { get; set; }
        public double? WareHouseQuantity { get; set; }
        public string InternalCategory { get; set; }
        public int UnListedCount { get; set; }
        public int ActiveListingCount { get; set; }
        public string location { get; set; }
        public decimal? UnlistPrice { get; set; }
        public double EstimatedPrice { get; set; }
        public double PriceDifference { get; set; }
        public string OfferId { get; set; }
    }
    public class RelistItems
    {
        public string SKU { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }

        public string Condition { get; set; }
        public int Quantity { get; set; }
        public int ActualWareHouseQuantity { get; set; }
        public double Start_Price { get; set; }

    }
    public class ExcessQuantityListedOnEbay_Result
    {
        public string SKU { get; set; }
        public string ItemId { get; set; }
        public string OfferId { get; set; }
        public int Quantity { get; set; }
        public int EbayQuantity { get; set; }
    }

    public class ActiveListingQuantities
    {
        public string Store { get; set; }
        public string SKU { get; set; }
        public double? Quantity { get; set; }
    }
    public class ActiveListingPrices
    {
        public string Store { get; set; }
        public string SKU { get; set; }
        public float? Price { get; set; }
    }
    public class ActiveListingLinks
    {
        public string Store { get; set; }
        public string SKU { get; set; }
        public string eBayUrl { get; set; }
    }
    public class GetWrongEntries
    {
        public Int64 Id { get; set; }
        public int eQuantity { get; set; }
        public Int64 EbaySalesId { get; set; }
        public int sQuantity { get; set; }
        public string SKU { get; set; }
        public string Location { get; set; }
    }

    public class GetLogsQuantityByLocationLessThanOne
    {
        public string SKU { get; set; }
        public string Location { get; set; }
        public int Quantity { get; set; }
    }
}