using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestIterationFooterData
    {
        public decimal AverageMSRPPercentage { get; set; }
        public string SumOfProductTotal { get; set; }
        public string SumOfTotalCost { get; set; }
        public string SumOfTotalMsrp { get; set; }
        public string TotalOfShipmentTotal { get; set; }
        public decimal ShipmentPercentage { get; set; }
        public string SumOfQuantity { get; set; }
        
    }
}
