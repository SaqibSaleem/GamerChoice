using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class SalesOrderDetails
    {
        [Key]
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool? IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? IsMissing { get; set; } = false;
        public bool? NotFoundInInventory { get; set; } = false;
        public long? EbaySalesId { get; set; }
        public string StoreName { get; set; }
        public bool? IsCombined { get; set; }
        public string PackingInfo { get; set; }
        public string TrackingId { get; set; }
        public string LabelId { get; set; }
        public string LabelURL { get; set; }
        public string ShipmentID { get; set; }
        public string CarrierID { get; set; }
        public string EstimatedDeliveryDate { get; set; }
        public double? LabelAmount { get; set; }
        public double? ShippingCost { get; set; }
        public string ShippingService { get; set; }
        public bool? IslabelPrint { get; set; }
        public string Address { get; set; }
        public bool? IsScanLabel { get; set; }
        public bool? IsShipped { get; set; } = false;
        public bool? IsComplete { get; set; }
        public bool? IsCancel { get; set; } = false;
        public bool? BuyFromEbay { get; set; } = false;
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public bool? IsAddressVerified { get; set; } = false;
        public DateTime? TrackingUploadDate { get; set; }
        public string PhoneNo { get; set; }
    }
    public class SaleOrderDetailsHelperPicking
    {
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }

        public bool IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? IsMissing { get; set; } = false;
        public bool? NotFoundInInventory { get; set; } = false;
        public long? EbaySalesId { get; set; }
        //public string Address { get; set; }
        //public string IslabelPrint { get; set; }
        //public string ShippingService { get; set; }
        //public string LabelURL { get; set; }
        //public string MetaData { get; set; }
        //public string TrackingId { get; set; }
        //public string LabelId { get; set; }
        //public double? ShippingCost { get; set; }
        //public double? LabelAmount { get; set; }
        //public string EstimatedDeliveryDate { get; set; }
        //public string ShipmentID { get; set; }
        //public string CarrierID { get; set; }
        //public bool? IsScanLabel { get; set; } = false;
        public bool? IsMultiple { get; set; } = false;
        public string Images { get; set; }
    }
    public class SalesOrderDetailsHelper
    {
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime? AddedDateTime { get; set; }
        public bool IsMissing { get; set; }
        public long? LogId { get; set; }

    }

    public class Orders
    {
        public int TotalOrders { get; set; }
        public int ProcessedOrders { get; set; }
        public int UnprocessedOrders { get; set; }
        public int Missing { get; set; }
        public int ShippingToday { get; set; }
    }
    public class LogsPricingStats
    {
        public int Total { get; set; }
        public int UnPriced { get; set; }
        public int Priced { get; set; }
    }
    public class logsByLocation
    {
        public string Location { get; set; }
        public string SKU { get; set; }
        public double? Quantity { get; set; }
    }
    
    public class logsByLocationwebapp
    {
        public string Location { get; set; }
        public string SKU { get; set; }
        public double? Quantity { get; set; }
        public int? tquantity { get; set; }
        public decimal? UnlistPrice { get; set; }
    }

    public class logsDetails_ByLocation
    {
        public string Location { get; set; }
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public string Condition { get; set; }
        public double? Quantity { get; set; }
    }

    public class UniquelogsLocations
    {
        public string Location { get; set; }
        public string Condition { get; set; }
        public string SKU { get; set; }
        public long? LogId { get; set; }
        public int? Quantity { get; set; }
    }
    public class GetLogsLocationBySKU
    {
        public string SKU { get; set; }
        public string Location { get; set; }
        public string UPC { get; set; }
        public string Condition { get; set; }
        public int Quantity { get; set; }
    }

    public class TotalLogsQuantiyByFilters
    {
        public string Location { get; set; }
        public string SKU { get; set; }
        public double? Quantity { get; set; }
        public int? TotalResults { get; set; }
    }

    public class MarkAsMissinghelper
    {
        public string Location { get; set; }
        public string SKU { get; set; }
        public bool IsProcessed { get; set; }
        public long? LogId { get; set; }
    }

    public class SalesOrderDetailsProcessedDataResult
    {
        public int LocationsCount { get; set; }
        public int RecordsCount { get; set; }
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
    }

    public class GET_EBAY_SALES_TABLE_HISTORY_BY_SKU_Result
    {
        public int SalesRecordNumber { get; set; }
        public string SKU { get; set; }
        public double? SalePrice { get; set; }
        public int? Quantity { get; set; }
        public DateTime? SaleDate { get; set; }
    }
    public class SaleOrderHelperClass
    {
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        //public bool? Status { get; set; } = false;
        //public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        //public bool? mark_status { get; set; } = false;

        public bool IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool IsMissing { get; set; } = false;
        public int? limit { get; set; }
        public int? offsets { get; set; }
        public int? TotalRecords { get; set; }
        public string legacyOrderId { get; set; }
        public string orderFulfillmentStatus { get; set; }
    }
    public class OrderCancelHelper
    {
        public long cancelId { get; set; }
        public string legacyOrderId { get; set; }
        public string itemId { get; set; }

    }
    public class GET_EBAY_SALES_TABLE_HISTORY_BY_SKU
    {
        public int SalesRecordNumber { get; set; }
        public string SKU { get; set; }
        public double? SalePrice { get; set; }
        public int? Quantity { get; set; }
        public string SaleDate { get; set; }
        public string StoreName { get; set; }
    }

    public class GetSalesOrderDetails
    {
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool IsMissing { get; set; } = false;
        public bool NotFoundInInventory { get; set; } = false;
        public long? EbaySalesId { get; set; }
        public string StoreName { get; set; }
        public string CoverPicture { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public int UniqueId { get; set; }
        public string Platform { get; set; }
        public string Images { get; set; }
    }

    public class SalesOrderDetailsPickingHelper
    {
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? ShippingAndHandling { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public DateTime? SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool IsMissing { get; set; } = false;
        public bool NotFoundInInventory { get; set; } = false;
        public long? EbaySalesId { get; set; }
        public string StoreName { get; set; }
        public string CoverPicture { get; set; }
        public int? CategoryId { get; set; }
        public string Category { get; set; }
        public int? UniqueId { get; set; }
        public string Platform { get; set; }

        public string Images { get; set; }
    }

    public class QuantityBySku
    {
        public string SKU { get; set; }
        public double? WareHouseQty { get; set; }
        public double? EbayQty { get; set; }

    }
}
