using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        public string Link { get; set; }
        public string ProductName { get; set; }
        public string UPC { get; set; }
        public string ASIN { get; set; }
        public string ePID { get; set; }
        public double? PriceChartingID { get; set; }
        public string Platform { get; set; }
        public string Genre { get; set; }
        public double? UniqueID { get; set; }
        public string PlatformShort { get; set; }
        public string DiscCount { get; set; }
        public string ProductNameShort { get; set; }
        public string CoverPicture { get; set; }
        public double? ReleaseYear { get; set; }
        public string ESRBRating  { get; set; }
        public string Publisher { get; set; }
        public string Verified { get; set; }
        public string GameName { get; set; }
        public string Category { get; set; }
        public string Scraped { get; set; } 
    }
}
