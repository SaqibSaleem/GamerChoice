using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class SPInventorySearch
    {
        public string ProductName { get; set; }
        public string sku { get; set; }
        public string Price { get; set; }
        public string UniqueID { get; set; }
        public string Condition { get; set; }
        public string Quantity { get; set; }
        //public int Quantity  { get; set; }
        public string ebay { get; set; }        
        public string UPC { get; set; }        
        public string images { get; set; }        
    }
}
