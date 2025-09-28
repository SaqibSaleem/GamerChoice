using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ScrappedProductDetail
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string TitleLink { get; set; }
        public string ImageLink { get; set; }
        public string Upc { get; set; }
        public string Price { get; set; }
        public string ShippingPrice { get; set; }
        public string TotalPrice { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public string ProductReviewsCount { get; set; }
        public string SoldDate { get; set; }
        public string UpdatedDateTime { get; set; }
        public string ScrapppedDateTime { get; set; }
        public string SellerStatus { get; set; }
        public string ScheduleInterval { get; set; }
        [NotMapped]
        public string LowerPrice_New { get; set; }
        [NotMapped]
        public string HigherPrice_New { get; set; }
        [NotMapped]
        public string PriceAverage_New { get; set; }
        [NotMapped]
        public string LowerPrice_OpenBox { get; set; }
        [NotMapped]
        public string HigherPrice_OpenBox { get; set; }
        [NotMapped]
        public string PriceAverage_OpenBox { get; set; }
        [NotMapped]
        public string LowerPrice_Refurbished { get; set; }
        [NotMapped]
        public string HigherPrice_Refurbished { get; set; }
        [NotMapped]
        public string PriceAverage_Refurbished { get; set; }
        [NotMapped]
        public string LowerPrice_Used { get; set; }
        [NotMapped]
        public string HigherPrice_Used { get; set; }
        [NotMapped]
        public string PriceAverage_Used{ get; set; }
        [NotMapped]
        public string LowerPrice_Parts { get; set; }
        [NotMapped]
        public string HigherPrice_Parts { get; set; }
        [NotMapped]
        public string PriceAverage_Parts { get; set; }
        [NotMapped]
        public string LastSoldDate { get; set; }

    }
}
