using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestDBStoreProcedureResponse
    {

        public int IterationID { get; set; }
        public float ExtendedPC { get; set; }
        //public string CoverPicture { get; set; }
        public string Title { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public string Functionality { get; set; }
        public string Condition { get; set; }

        public string UPC { get; set; }
        public int Quantity { get; set; }
        public float RetailPrice { get; set; }
        public float ExtendedRetailPrice { get; set; }
        public float ProductCost { get; set; }
        
        public float PerUPCPrice { get; set; }

       
      
        public string ShipmentOnvoiceId { get; set; }
        public string ProductInvoiceId { get; set; }
        

    }
}
