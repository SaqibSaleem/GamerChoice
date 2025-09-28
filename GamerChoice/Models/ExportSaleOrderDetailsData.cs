using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ExportSaleOrderDetailsData
    {
        public int? SalesRecordNumber { get; set; }
        public string BuyerFullName { get; set; }
        public string ItemNumber { get; set; }
        public string ItemTitle { get; set; }
        public string SKU { get; set; }
        public string UPC { get; set; }
        public int? Quantity { get; set; }
        public double? SalePrice { get; set; }
        public double? US_TaX { get; set; }
        public double? TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime? PaidOnDate { get; set; }
        public DateTime? ShippedOnDate { get; set; }
        public string Condition { get; set; }
        public bool IsProcessed { get; set; } = false;
        public bool IsMissing { get; set; } = false;
        public string UserId { get; set; }
    }
}
