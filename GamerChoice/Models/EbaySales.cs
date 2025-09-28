using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class EbaySales
    {
        [Key]
        public long Id { get; set; }
        public int? SalesRecordNumber { get; set; }
        public string UserId { get; set; }
        public string BuyerFullName { get; set; }
        public string BuyerEmail { get; set; }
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
        public string legacyOrderId { get; set; }
        public string OrderId { get; set; }
        public string lineItemId { get; set; }
        public bool IsCancelled { get; set; } = false;
        public bool IsFulFilled { get; set; } = false;
        public string StoreName { get; set; }
        public string Address { get; set; }
        public double? ShippingCost { get; set; }
        public string ShippingService { get; set; }
    }
}
