using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class VoidingLabel
    {
        [Key]
        public int Id { get; set; }
        public string OrderId { get; set; }
        public DateTime VoidLabelDate { get; set; }
        public string SKU { get; set; }
        public string TrackingId { get; set; }
        public string ShippingService { get; set; }
        public string LabelUrl { get; set; }
        public string BuyerFullName { get; set; }
        public string Address { get; set; }
        public string ItemTitle { get; set; }

    }
    public class VoidingLabelHelper
    {
        public int Id { get; set; }
        public string OrderId { get; set; }
        public DateTime VoidLabelDate { get; set; }
        public string SKU { get; set; }
        public string TrackingId { get; set; }
        public string ShippingService { get; set; }
        public string LabelURL { get; set; }
        
        public string BuyerFullName { get; set; }
        public string Address { get; set; }
        

    }
    public class SalesDataForLabelPrintingVoid
    {
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string VoidLabelDate { get; set; }
        public string TrackingId { get; set; }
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
        public List<ItemDataa> ItemDataList { get; set; }
        public string AddressResultCode { get; set; }
        public string AddressResultCodeDescription { get; set; }
        public bool IsShipped { get; set; }
        public bool isMultipleOrder { get; set; } = false;
        public bool isDimensionsSorted { get; set; } = false;
    }
    public class ItemDataa
    {
        public string Images { get; set; }
        public string SalePrice { get; set; }
        public string SKU { get; set; }
        public string Quantity { get; set; }
        public string ProductTitle { get; set; }
        public long Id { get; set; }
        public string salesRecordNo { get; set; }
    }


}
