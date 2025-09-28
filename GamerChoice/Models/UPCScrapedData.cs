using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sku_scanning_app.Models
{
    public class UPCScrapedData
    {
        [Key]
        public long Id { get; set; }
        public string Link { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public int? CategoryID { get; set; }
        public string GameName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public string ASIN { get; set; }
        public string ePID { get; set; }
        public string PriceChartingID { get; set; }
        public string ESRB_Rating { get; set; }
        public string Publisher { get; set; }
        public int? ReleaseYear { get; set; }
        public string DiscCount { get; set; }
        public string CoverPicture { get; set; }
        public bool? IsCoverPictureShow { get; set; }
        public string Isverified { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? overrideCoverPicture { get; set; } = true;

        public string eggApiResult { get; set; }

        public string walMartApiResult { get; set; }
    }

    public class MissingItemDetails
    {
        public Logs LogsData { get; set; }
        public int? CategoryID { get; set; }
        public bool? IsInTempLocation { get; set; }
        public bool? IsPriceAdded { get; set; }
        public bool? IsSkuPictureAdded { get; set; }
        public bool? IsDimensionsAdded { get; set; }
        public bool? IsItemSpecificAdded { get; set; }
        public bool? IsCategorySpecificAdded { get; set; }
    }

    public class ItemSpecifics
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public bool? IsVisible { get; set; } = true;
    }

    public class UPCScrapedDataInfo
    {
        public long Id { get; set; }

        public string Link { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public int? CategoryID { get; set; }
        public string GameName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public string ASIN { get; set; }
        public string ePID { get; set; }
        public string PriceChartingID { get; set; }
        public string ESRB_Rating { get; set; }
        public string Publisher { get; set; }
        public int? ReleaseYear { get; set; }
        public string DiscCount { get; set; }
        public string CoverPicture { get; set; }
        public bool? IsCoverPictureShow { get; set; }
        public string Isverified { get; set; }
        public bool? IsScraped { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; }
        public string ItemSpecifics { get; set; }
        public string SKU { get; set; }
        public UPCFieldsData uPCFieldsData { get; set; }
        public string eBaySalesUrl { get; set; }
        public string eBayMarketUrl { get; set; }
        public string eBaySalesUrlUsed { get; set; }
        public string eBayMarketUrlUsed { get; set; }

    }

    public class UpdateUpcFieldsDataAndScrapedData
    {
        public int? CategoryId { get; set; }
        public int? UniqueId { get; set; }
        public int? dpi { get; set; }
        public string Category { get; set; }
        public string UPC { get; set; }
        public string ProductName { get; set; }
        public string FieldValues { get; set; }
        public string Condition { get; set; }
        public bool? UpdateOnlyFieldsData { get; set; }
        public bool? overrideCoverPicture { get; set; }
        public string CoverPicture { get; set; }
        public string SKU { get; set; }
        public string Platform { get; set; }
    }

    public class GET_USER_PERFORMANCE_Result
    {
        public long? logId { get; set; }
        public long? deletedLogId { get; set; }
        public int TotalCount { get; set; }
        public string LogsProductName { get; set; }
        public string LogsUPC { get; set; }
        public string LogsSKU { get; set; }
        public string DeletedLogsProductName { get; set; }
        public string DeletedLogsUPC { get; set; }
        public string DeletedLogsSKU { get; set; }
        public string UserUniqueId { get; set; }
        public string User_name { get; set; }
        public string Email { get; set; }
        public string TransactionType { get; set; }
        public int AddedCount { get; set; }
        public int DeletedCount { get; set; }
        public int totalConditionChange { get; set; }
        public double? Quantity { get; set; }
        public DateTime? AddedDateTime { get; set; }

    }

    public class GET_LOGS_lOCATION_AND_QUANTITY_Result
    {
        public string location { get; set; }
        public double? Quantity { get; set; }

    }
    public class GET_AddedDeletedCount_Logs
    {
        public int? AddedCount { get; set; }
        public int? DeletedCount { get; set; }

    }

    public class GET_USER_PERFORMANCE_COUNTS
    {
        public int? TotalCount { get; set; }
        public int? TotalItems { get; set; }
        public int? TotalConditionChange { get; set; }
        public int? AddedCount { get; set; }
        public int? DeletedCount { get; set; }
        public int? DefectiveCount { get; set; }
        public int? MissingCount { get; set; }

    }
    public class ResultNotFound
    {
        public string Message { get; set; }
    }
    public class UPCScrapedDataHelper
    {

        public long Id { get; set; }
        public string Link { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public int? CategoryID { get; set; }
        public string GameName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public string ASIN { get; set; }
        public string ePID { get; set; }
        public string PriceChartingID { get; set; }
        public string ESRB_Rating { get; set; }
        public string Publisher { get; set; }
        public int? ReleaseYear { get; set; }
        public string DiscCount { get; set; }
        public string CoverPicture { get; set; }
        public bool? IsCoverPictureShow { get; set; }
        public string Isverified { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? overrideCoverPicture { get; set; } = true;
        public int Total { get; set; }
    }

    public class UPCScrapedDataHelperClass
    {

        public long Id { get; set; }
        public string Link { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public int? CategoryID { get; set; }
        public string GameName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public string ASIN { get; set; }
        public string ePID { get; set; }
        public string PriceChartingID { get; set; }
        public string ESRB_Rating { get; set; }
        public string Publisher { get; set; }
        public int? ReleaseYear { get; set; }
        public string DiscCount { get; set; }
        public string CoverPicture { get; set; }
        public bool? IsCoverPictureShow { get; set; }
        public string Isverified { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? overrideCoverPicture { get; set; } = true;
        public int Total { get; set; }
    }
    public class UPCScrapedDataHelperForData
    {

        public long Id { get; set; }
        public string Link { get; set; }
        public string ProductName { get; set; }
        public double? UniqueID { get; set; }
        public string Category { get; set; }
        public int? CategoryID { get; set; }
        public string GameName { get; set; }
        public string UPC { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public string ASIN { get; set; }
        public string ePID { get; set; }
        public string PriceChartingID { get; set; }
        public string ESRB_Rating { get; set; }
        public string Publisher { get; set; }
        public int? ReleaseYear { get; set; }
        public string DiscCount { get; set; }
        public string CoverPicture { get; set; }


        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;

    }

    public class EggApi
    {
        public ProductEgg[] products { get; set; }
    }

    public class ProductEgg
    {
        public int id { get; set; }
        public string title { get; set; }
        public string price { get; set; }
        public string shipping { get; set; }
        public string image { get; set; }
        public string link { get; set; }
    }


    public class WalMartResult
    {
        public Item[] items { get; set; }
    }

    public class Item
    {
        public string itemId { get; set; }
        public bool isMarketPlaceItem { get; set; }
        public Image[] images { get; set; }
        public string customerRating { get; set; }
        public bool freeShipping { get; set; }
        public int offerCount { get; set; }
        public PriceWal price { get; set; }
        public string title { get; set; }
        public string brand { get; set; }
        public string productType { get; set; }
        public Properties properties { get; set; }
    }

    public class PriceWal
    {
        public string amount { get; set; }
        public string currency { get; set; }
    }

    public class Properties
    {
        public string num_reviews { get; set; }
        public string[] categories { get; set; }
    }

    public class Image
    {
        public string url { get; set; }
    }



    public class WalmartToken
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
    }




}
