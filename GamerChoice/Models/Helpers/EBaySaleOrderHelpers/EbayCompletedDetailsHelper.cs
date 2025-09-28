using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers.EBaySaleOrderHelpers
{
    public class EbayCompletedDetailsHelper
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
    }

    public class OrdersList
    {
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string BuyerEmail { get; set; }
        public string ItemNumber { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public string PaymentMethod { get; set; }
        public double? TotalPrice { get; set; }
        public bool IsProcessed { get; set; }
        public double? US_TaX { get; set; }
        public DateTime AddedDateTime { get; set; }
        public DateTime? SaleDate { get; set; }
        public string lineItemId { get; set; }
        public bool IsFulFilled { get; set; }
        public bool IsCancelled { get; set; }
        public string OrderId { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public string StoreName { get; set; }
        public string Address { get; set; }
        public string ShippingService { get; set; }
        public double? ShippingCost { get; set; }
        public string PhoneNo { get; set; }
    }
}
