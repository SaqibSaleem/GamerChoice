using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class LogsHelper
    {
        public class LogsAndTempLogs
        {
            public List<Logs> logs { get; set; }
            public List<InventoryCorrection> InventoryCorrections { get; set; }
        }

        public class InventoryCorrections
        {
            public string Location { get; set; }
            public List<InventoryCorrection> InventoryCorrectionsList { get; set; }
        }

        public class LocationStatus
        {
            public string Location { get; set; }
            public bool? IsDone { get; set; }
        }

        public class Helper_LogsList
        {
            public List<Helper_Logs> LogsList { get; set; }
            public bool? PrintOnly { get; set; }
        }
        public class LogResponseForBulkScraped
        {
            public int categoryId { get; set; }
            public string coverPhoto { get; set; }
            public object LogsData { get; set; }
        }

        public class Helper_Logs
        {
            public long Id { get; set; }
            public int? LogId { get; set; }
            public string Print { get; set; }
            public string ProductName { get; set; }
            public string UPC { get; set; }
            public string Platform { get; set; }
            public double? UniqueID { get; set; }
            public string SKU { get; set; }
            public double? SalePrice { get; set; }
            public double? Quantity { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string Location { get; set; }
            public DateTime? dateTime { get; set; }
            public string TransactionType { get; set; }
            public bool Status { get; set; } = true;
            public string Note { get; set; }
            public string AddedByUserEmail { get; set; }
            public DateTime AddedDateTime { get; set; } = DateTime.Now;
            public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
            public double? Price { get; set; }
            public int? dpi { get; set; }
            public bool? IsStandard { get; set; }
            public bool? IsEdition { get; set; }
            public int? ParentId { get; set; }
        }
        public class LocationAndUsers
        {
            public List<string> Locations { get; set; }
            public List<string> Users { get; set; }
        }

        public class InventoryCorrectionStatsAndData
        {
            public int locationsCount { get; set; }
            public int MissingItemsCount { get; set; }
            public int NewItemsCount { get; set; }
            public int TotalItemsCount { get; set; }
            public List<InventoryCorrections> InventoryCorrectionsList { get; set; }
            //public List<InventoryCorrection> inventoryCorrections { get; set; }

        }

        public class LogDetailFilters
        {
            public double? Price { get; set; }
            public int? StoreQuantity { get; set; }
            public int? WareHouseQuantity { get; set; }
            public string SKU { get; set; }
            public int requiredbit { get; set; }
            public string ExcludeWarehouseQuantity { get; set; }
            public string missingimages { get; set; }
            
            public string missingitemspecifics { get; set; }
            public string missingpackinginfo { get; set; }
            public string misingprice { get; set; }
            public string requiredspecifics { get; set; }
            public string ProductName { get; set; }
            public string SearchQuery { get; set; }
            public string Condition { get; set; }
            public string Category { get; set; }
            public string UPC { get; set; }
            public string Location { get; set; }
            public string Store { get; set; }
            public string ItemStatus { get; set; }
            public bool? sortByPlatform { get; set; }
            public string islistedSearch { get; set; }
            public bool? sortByPlatformOrder { get; set; }
            public bool? sortByName { get; set; }
            public bool? sortByNameOrder { get; set; }
            public bool? sortByQuantity { get; set; }
            public bool? sortByQuantityOrder { get; set; }
            public bool? sortByCondition { get; set; }
            public bool? sortByConditionOrder { get; set; }
            public bool? sortBySKU { get; set; }
            public bool? sortBySKUOrder { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
            public string plateform { get; set; }
            public bool? IsExcludeWarehouseQuantity { get; set; }
            public bool? IsDimensionsMissing { get; set; }
            public bool? IsImageMissing { get; set; }
            public bool? IsItemSpecificMissing { get; set; }
            public bool? IsExludedTemp { get; set; }
            public bool? IsExludedNegativeWords { get; set; }
            public string AddedByUserEmail { get; set; }
            public bool? IsScan { get; set; }
            public string StoreName { get; set; }
            public string orderno { get; set; }
            public string sortby { get; set; }
            public string locationtype { get; set; }
        }
        
        public class LogDetailFiltersResultwebapp
        {
            // public int tquantity { get; set; }
            public string UPC { get; set; }
            public string SKU { get; set; }
            public string Location { get; set; }
            public int IdCount { get; set; }
            public int rownumber { get; set; }
            public int? LogsQuantity { get; set; }
            public string ProductName { get; set; }
            public string UniqueID { get; set; }
            public string Condition { get; set; }
            public string Platform { get; set; }
            public string Category { get; set; }
            public string SkuTitle { get; set; }
            public string Images { get; set; }
            public string CoverPicture { get; set; }
            public int? ebayCategoryID { get; set; }
            public float? UnlistPrice { get; set; }
            public int? Sumofquantity { get; set; }
            public double? listingPrice { get; set; }
            public string ItemId { get; set; }
            public string eBayMarketUrl { get; set; }
            public string eBaySalesUrl { get; set; }
            public string eBayUrl { get; set; }
            public string listingSKU { get; set; }
            public double? QuantityAvailable { get; set; }
        }

        public class LogDetailFiltersResult
        {
           // public int tquantity { get; set; }
            public string UPC { get; set; }
            public string SKU { get; set; }
            public string Location { get; set; }
            public int IdCount { get; set; }
            public int? LogsQuantity { get; set; }
            public string ProductName { get; set; }
            public string UniqueID { get; set; }
            public string Condition { get; set; }
            public string Platform { get; set; }
            public string Category { get; set; }
            public string SkuTitle { get; set; }
            public string Images { get; set; }
            public string CoverPicture { get; set; }
            public int? ebayCategoryID { get; set; }
            public float? UnlistPrice { get; set; }
            public double? listingPrice { get; set; }
            public string ItemId { get; set; }
            public string eBayMarketUrl { get; set; }
            public string eBaySalesUrl { get; set; }
            public string eBayUrl { get; set; }
            public string listingSKU { get; set; }
            public double? QuantityAvailable { get; set; }
        }

        public class LogDetailSBySkuResult
        {
            public string UPC { get; set; }
            public string SKU { get; set; }
            public string Location { get; set; }
            public double? SalePrice { get; set; }
            public int? Quantity { get; set; }
        }

        public class LogsDetailAndPackingInfo
        {
            public Logs log { get; set; }
            public SkuPackingInfo packingInfo { get; set; }
        }

        public class BulkInventoryChange
        {
            public List<string> SKUsList { get; set; }
            public string oldLocation { get; set; }
            public string newLocation { get; set; }
            public string Condition { get; set; }
            public string Action { get; set; }
            public string AddedByUserEmail { get; set; }
            public bool? IsBulkSKURemove { get; set; }
            public bool? IsMigrate { get; set; }
            
        }
        public class UndoBulkInventoryChangeList
        {
            public List<UndoBulkInventoryChange> UndoBulkInventoryChange_list { get; set; }
        }
        public class UndoBulkInventoryChange
        {
            public string SKU { get; set; }
            public long? MinusQuantityId { get; set; }
            public long? PositiveQuantityId { get; set; }
        }

        public class BulkInventoryChanges
        {
            public List<BulkInventoryChange> BulkInventoryChangeList { get; set; }
            public bool? IsScan { get; set; }
        }

        public class LocationCRUD
        {
            public List<string> location { get; set; }
            public string NewLocation { get; set; }
            public string action { get; set; }
            public string AddedByUserEmail { get; set; }
        }

        public class LogDetailResult
        {
            public string UPC { get; set; }
            public string SKU { get; set; }
            public string Location { get; set; }
            public int IdCount { get; set; }
            public int? LogsQuantity { get; set; }
            public string ProductName { get; set; }
            public string UniqueID { get; set; }
            public string Condition { get; set; }
            public string Platform { get; set; }
            public string Category { get; set; }
            public string SkuTitle { get; set; }
            public string Images { get; set; }
            public string CoverPicture { get; set; }
            public double? WareHouseQuantity { get; set; }
            public double? TotalQuantity { get; set; }
            public int? tquantity { get; set; }
            public double? TotalResults { get; set; }
            public int? ebayCategoryID { get; set; }
            public float? UnlistPrice { get; set; }
            public double? listingPrice { get; set; }
            public string ItemId { get; set; }
            public string eBayMarketUrl { get; set; }
            public string eBaySalesUrl { get; set; }
            public string eBayUrl { get; set; }
            public double? QuantityAvailable { get; set; }
            public bool islised { get; set; }
            public string weightmajor { get; set; }
            public string weightminor { get; set; }
            public string shippingprofile { get; set; }

            public string skuPackageDepth { get; set; }
            public string skuPackageLength { get; set; }
            public string SkuPackageType { get; set; }
            public string SkuPackageWidth { get; set; }
            public string SkuWeightUnit { get; set; }
        }

        public class logAndImages
        {
            public long Id { get; set; }
            public int? LogId { get; set; }
            public string Print { get; set; }
            public string ProductName { get; set; }
            public string UPC { get; set; }
            public string Platform { get; set; }
            public double? UniqueID { get; set; }
            public string SKU { get; set; }
            public double? SalePrice { get; set; }
            public double? Quantity { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string Location { get; set; }
            public DateTime? dateTime { get; set; }
            public string TransactionType { get; set; }
            public bool Status { get; set; } = true;
            public string Note { get; set; }
            public DateTime AddedDateTime { get; set; } = DateTime.Now;
            public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
            public string Images { get; set; }
            public int? SkuPackingInfo { get; set; }
        }
        public class GetLogsForScanningProductHelperV2
        {
            public string UPC { get; set; }
            public bool? isForScrap { get; set; }
            public bool? isForPartialScrap { get; set; }
            public bool? IsBulkMode { get; set; }
            public bool? IsExludedNegativeWords { get; set; }
            public string BulkModeCondition { get; set; }
            public string? addedByUserEmail { get; set; }
        }

        public class GetLogsForScanningProductHelper
        {
            public string UPC { get; set; }
            public string ProductName { get; set; }
            public string Brand { get; set; }
            public string Category { get; set; }
            public bool? isForScrap { get; set; }
            public bool? ScrapPartialData { get; set; }
            public string Condition { get; set; }
            public int dpi { get; set; }
            public int pageNumber { get; set; }
            public int pageSize { get; set; }
            public bool? IsExludedNegativeWords { get; set; }
            public bool? IsBulkMood { get; set; }
            public string? addedByUserEmail { get; set; }

        }

        public class ListGetLogsForScanningProductHelper
        {
            public List<GetLogsForScanningProductHelper> getLogsForScanningProductHelper { get; set;}
        }
        public class LogsandImageAndPackingInfo
        {
            public long Id { get; set; }
            public int? LogId { get; set; }
            public string Print { get; set; }
            public string ProductName { get; set; }
            public string UPC { get; set; }
            public string Platform { get; set; }
            public double? UniqueID { get; set; }
            public string SKU { get; set; }
            public double? SalePrice { get; set; }
            public double? Quantity { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string Location { get; set; }
            public DateTime? dateTime { get; set; }
            public string TransactionType { get; set; }
            public bool Status { get; set; } = true;
            public string Note { get; set; }
            public DateTime AddedDateTime { get; set; } = DateTime.Now;
            public DateTime? UpdateDateTime { get; set; } = DateTime.Now;

            public SkuPackingInfo SkuPackingInfo { get; set; }
            public CapturePictureSKUs Images { get; set; }
        }

        public class LogIdAndSku
        {
            public long? Id { get; set; }
            public string SKU { get; set; }
        }

        public class LocationConfigurations
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public int RowCount { get; set; }
            public string RowStartPosition { get; set; }
            public string RowEndPosition { get; set; }
            public int FixtureCount { get; set; }
            public string FixtureStartPosition { get; set; }
            public string FixtureEndPosition { get; set; }
            public int ShelfCount { get; set; }
            public string ShelfStartPosition { get; set; }
            public string ShelfEndPosition { get; set; }
            public int BinCount { get; set; }
            public string BinStartPosition { get; set; }
            public string BinEndPosition { get; set; }
            public DateTime AddedDateTime { get; set; } = DateTime.Now;
            public DateTime UpdatedDateTime { get; set; }
            public bool IsDeleted { get; set; } = false;
        }

        public class BulkRestockingQuantityUpdate
        {
            public string productName { get; set; }
            public string upc { get; set; }
            public string sku { get; set; }
            public string category { get; set; }
            public string condition { get; set; }
            public int? oldQuantity { get; set; }
            public int? quantity { get; set; }
            public double Price { get; set; }
            public string OfferId { get; set; }
            public string StoreName { get; set; }
        }

        public class GetUnlistItemFilters
        {
            public string SearchQuery { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
            public bool? IsExcludeWarehouseQuantity { get; set; }
            public bool? IsTemp { get; set; }
            public bool? IsExludedNegativeWords { get; set; }
            public string searchSKU { get; set; }
            public string StoreName { get; set; }
        }
        public class GetLogsforConditionChange
        {
            public long Id { get; set; }
            public int? LogId { get; set; }
            public string Print { get; set; }
            public string ProductName { get; set; }
            public string UPC { get; set; }
            public string Platform { get; set; }
            public double? UniqueID { get; set; }
            public string SKU { get; set; }
            public double? SalePrice { get; set; }
            public double? Quantity { get; set; }
            public string Category { get; set; }
            public string Condition { get; set; }
            public string Location { get; set; }
            public DateTime? dateTime { get; set; }
            public string TransactionType { get; set; }
            //public bool Status { get; set; } = true;
            public string Note { get; set; }
            public DateTime AddedDateTime { get; set; } = DateTime.Now;
            public DateTime? UpdateDateTime { get; set; } = DateTime.Now;
            public double? Price { get; set; }
            public string AddedByUserEmail { get; set; }
            //public bool? IsDeleted { get; set; } = false;
            public long? EbaySalesId { get; set; }
        }
        public class LogsForLocationRestocking
        {
            public double? Quantity { get; set; }
            public string SKU { get; set; }
            public string Location { get; set; }
        }
    }
}
