using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestDBList
    {
        public int IterationID { get; set; }
        public decimal ExtendedPC { get; set; }
        //public string CoverPicture { get; set; }
        public string Title { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public string Functionality { get; set; }
        public string Condition { get; set; }

        public string UPC { get; set; }
        public int Quantity { get; set; }
        public decimal RetailPrice { get; set; }
        public decimal ExtendedRetailPrice { get; set; }
        public decimal ProductCost { get; set; }
        public decimal ShipmentCost { get; set; }
        public decimal PerUPCPrice { get; set; }

        public decimal productTotal { get; set; }
        public decimal shipmentTotal { get; set; }
        public string ShipmentOnvoiceId { get; set; }
        public string ProductInvoiceId { get; set; }   
        public decimal TotalCostt { get; set; }
       
       
        
     

    }
}
