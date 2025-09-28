using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Controllers_Db
    {
        [Key]
        public int Id { get; set; }
        public string UniqueID { get; set; }
        public string Scraped { get; set; }
        public string UPC { get; set; }
        public string Product_Name { get; set; }
        public string Brand { get; set; }
        public string Compatible_Product { get; set; }
        public string Type { get; set; }
        public string Connectivity { get; set; }
        public string Compatible_Model { get; set; }
        public string Color { get; set; }
        public string Material { get; set; }
        public string Cable_Length { get; set; }
        public string MPN { get; set; }
        public string Model { get; set; }
        public string Features { get; set; }
        public string Manufacturer_Color { get; set; }
        public string Wireless_Range { get; set; }
        public string Year_Manufactured { get; set; }
        public string Custom_Bundle { get; set; }
        public string Bundle_Description { get; set; }
        public string Expiration_Date { get; set; }
        public string Item_Weight { get; set; }
        public string Unit_Quantity { get; set; }
        public string Unit_Type { get; set; }
        //        public DateTime? UpdatedDateTime { get; set; }
        //public DateTime? AddedDateTime { get; set; } = DateTime.Now;
    }
}
