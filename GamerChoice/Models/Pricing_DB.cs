using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Pricing_DB
    {
        [Key]
        public long Id { get; set; }
        public int? RowNumber { get; set; }
        public int? UniqueID { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string SKU { get; set; }
        public string Condition { get; set; }
        public int? eBayVolume { get; set; }
        public float? FinalPrice { get; set; }
        public float? Profit { get; set; }
        public DateTime? DatePriced { get; set; }
        public int? QuantityUPC { get; set; }
        public float? eBayPriceUPC { get; set; }
        public float? PercentageOfRed { get; set; }
        public float? MarketLow { get; set; }
        public float? MarketHigh { get; set; }
        public string StoreName { get; set; }
    }
}
