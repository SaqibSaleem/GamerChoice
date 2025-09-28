using System;
using System.Collections.Generic;

namespace Sku_scanning_app.Models.Helpers.ShippingHelper
{
    public class SalesDataForLabelPrinting_Result
    {
        public long Id { get; set; }
        public int SalesRecordNumber { get; set; }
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
        public string ShippedOnDateString { get; set; }
        public string SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? IsMissing { get; set; } = false;
        public bool? NotFoundInInventory { get; set; } = false;
        public long? EbaySalesId { get; set; }
        public string Address { get; set; }
        public bool IslabelPrint { get; set; }
        public string ShippingService { get; set; }
        public string LabelURL { get; set; }
        public string PackingInfo { get; set; }
        public string TrackingId { get; set; }
        public string LabelId { get; set; }
        public double? ShippingCost { get; set; }
        public double? LabelAmount { get; set; }
        public string EstimatedDeliveryDate { get; set; }
        public string ShipmentID { get; set; }
        public string CarrierID { get; set; }
        public bool? IsScanLabel { get; set; } = false;
        public bool IsCombined { get; set; }
        public string IsManifestPrint { get; set; }
        public string StoreName { get; set; }
        public string SkuPackageDepth { get; set; }
        public string SkuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuTitle { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string Images { get; set; }
        public string OrderId { get; set; }
        public bool IsShipped { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public bool IsAddressVerified { get; set; } = false;
        public DateTime? TrackingUploadDate { get; set; }
        public string PhoneNo { get; set; }
    }
    
    public class DataForLabelPrinting
    {
        public List<SalesDataForLabelPrinting> SalesDataForLabelPrintingList { get; set; }
        public int CombineCount { get; set; }
    }
    public class SalesDataForLabelPrinting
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
        public string ShippedOnDateString { get; set; }
        public string SaleDateConverted { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public bool? IsProcessed { get; set; } = false;
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
        public bool? IsMissing { get; set; } = false;
        public bool? NotFoundInInventory { get; set; } = false;
        public long? EbaySalesId { get; set; }
        public string Address { get; set; }
        public bool IslabelPrint { get; set; }
        public string ShippingService { get; set; }
        public string LabelURL { get; set; }
        public string PackingInfo { get; set; }
        public string TrackingId { get; set; }
        public string LabelId { get; set; }
        public double? ShippingCost { get; set; }
        public double? LabelAmount { get; set; }
        public string EstimatedDeliveryDate { get; set; }
        public string ShipmentID { get; set; }
        public string CarrierID { get; set; }
        public bool? IsScanLabel { get; set; } = false;
        public bool? IsCombined { get; set; }
        public string IsManifestPrint { get; set; }
        public string StoreName { get; set; }
        public string SkuPackageDepth { get; set; }
        public string SkuPackageLength { get; set; }
        public string SkuPackageType { get; set; }
        public string SkuPackageWidth { get; set; }
        public string SkuShippingProfile { get; set; }
        public string SkuTitle { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string Images { get; set; }
        public string OrderId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string StateOrProvince { get; set; }
        public string CountryCode { get; set; }
        public string postalCode { get; set; }
        public int? TotalRecord { get; set; }
        public double? Girth { get; set; }
        public bool? ErrorStatus { get; set; } = false;
        public string LimitMessage { get; set; }
        public string OrderIdToView { get; set; }
        public bool RecordCombined { get; set; } = false;
        public List<ItemData> ItemDataList { get; set; }
        public string AddressResultCode { get; set; }
        public string AddressResultCodeDescription { get; set; }
        public bool IsShipped { get; set; }
        public bool isMultipleOrder { get; set; } = false;
        public bool isDimensionsSorted { get; set; } = false;
        public double? AllItemsTotalPrice { get; set; }
    }

    public class SalesDataForLabelPrinting1
    {
        public List<SalesOrderDetails> list_subProducts { get; set; }
        public string BuyerName { get; set; }
        public  int SalesRecordNumber { get; set; }
        public string ShipmentCost { get; set; }
        public string AddressResultCode { get; set; }
        public string AddressResultCodeDescription { get; set; }
        public string OrderId { get; set; }
        public string SalePrice { get; set; }
        public string TotalPrice { get; set; }
        public string SKU { get; set; }
        public string Quantity { get; set; }
        public string addressLine1 { get; set; }
        public string ProductTitle { get; set; }
        public string city { get; set; }
        public string stateOrProvince { get; set; }
        public string postalCode { get; set; }
        public string countryCode { get; set; }
        public string addressLine2 { get; set; }
        public string AddedDateTime { get; set; }
        public string Images { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string PckageDimensions_Length { get; set; }
        public string PckageDimensions_Width { get; set; }
        public string PckageDimensions_Height { get; set; }
        public string ShippingService { get; set; }
        public List<ItemData> ItemDatalst { get; set; }
        public string Address { get; set; }
        public string  ShippingOn { get; set; }
        public string  ExpectedDate { get; set; }
        public double? LabelAmount { get; set; }
        public string EstimatedDeliveryDate { get; set; }
        public double? Girth { get; set; }
        public double? MaxWeight { get; set; }
        public string LimitMessage { get; set; }
        public bool errorStatus { get; set; } = false;
        public string LabelURL { get; set; }
        public int? TotalRecord { get; set; }
        public int? IsCombined { get; set; }
        public string SaleRecordNoList { get; set; }
        public int CombineCount { get; set; }
        public bool IsMultiItems { get; set; }
    }
    public class ShippingOrderLabelSKUDTO
    {
        public List<SalesOrderDetails> list_subProducts { get; set; }
        public string BuyerName { get; set; }
        public int SalesRecordNumber { get; set; }
        public string ShipmentCost { get; set; }
        public string AddressResultCode { get; set; }
        public string AddressResultCodeDescription { get; set; }
        public string OrderId { get; set; }
        //public string SaleRecordNumber { get; set; }
        public string SalePrice { get; set; }
        public string TotalPrice { get; set; }
        public string SKU { get; set; }
        public string Quantity { get; set; }
        public string addressLine1 { get; set; }
        public string ProductTitle { get; set; }
        public string city { get; set; }
        public string stateOrProvince { get; set; }
        public string postalCode { get; set; }
        public string countryCode { get; set; }
        public string addressLine2 { get; set; }
        public string AddedDateTime { get; set; }
        public string Images { get; set; }
        public string SkuWeightMajor { get; set; }
        public string SkuWeightMinor { get; set; }
        public string SkuWeightUnit { get; set; }
        public string PckageDimensions_Length { get; set; }
        public string PckageDimensions_Width { get; set; }
        public string PckageDimensions_Height { get; set; }
        public string ShippingService { get; set; }
        public List<ItemData> ItemDatalst { get; set; }
        public string Address { get; set; }
        public string ShippingOn { get; set; }
        public string ExpectedDate { get; set; }
        public string LabelURL { get; set; }
        public double? LabelAmount { get; set; }

        public bool IsMultiItems { get; set; }

        public string EstimatedDeliveryDate { get; set; }
        public string LabelId { get; set; }

    }
    public class ItemData
    {
        public string Images { get; set; }
        public string SalePrice { get; set; }
        public string SKU { get; set; }
        public string Quantity { get; set; }
        public string ProductTitle { get; set; }
        public long Id { get; set; }
        public string salesRecordNo { get; set; }
    }
    public class ItemReteAndDate
    {
        public double ShippingRate { get; set; }
        public string ShippingExpectedDate { get; set; }
    }
    public class SalesRecordNumberAddress
    {
        public int? SalesRecordNumber { get; set; }
    }
    public class VoidLabels_Result
    {
        public string SKU { get; set; }
        public int EbaySalesId { get; set; }
        public string OrderId { get; set; }
    }
    public class BuyLabelError
    {
        public string OrderId { get; set; }
        public string ErrorMessage { get; set; }
        public bool ErrorStatus { get; set; } = false;
    }
}
