using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestDBFiltersData
    {
        public string Title { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public string Model { get; set; }
        public string Functionality { get; set; }
        public string Condition { get; set; }
        //public int Quantity  { get; set; }
        public string UPC { get; set; }
       
        public decimal? AveragePerUPCPrice { get; set; }
        public int? SumofQuantity { get; set; }
        public decimal? RetailPriceAverage { get; set; }     
    //    public decimal? Cost { get; set; }
      //  public decimal ExtendedCost { get; set; }
        public decimal? SumOfExtendedCost { get; set; }
        public decimal? AverageCost { get; set; } 
    }


}
