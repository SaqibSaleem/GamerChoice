using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ManifestIterationList
    {
        [Key]
        public int Id { get; set; }
        public string CreatedTime { get; set; }
        public string  InvoiceDate { get; set; }
        public string IterationName { get; set; }
        public string SpreadType { get; set; }
        public string ShipmentInvoice { get; set; }
        public string ProductInvoices { get; set; }
        public decimal ShipmentTotal { get; set; }
        public decimal ProductTotal { get; set; }
        public decimal TotalCost { get; set; }
        public decimal MSRPPercentage { get; set; }
        public decimal TotalMSRP { get; set; }
        public string IterationStatus { get; set; }
        public int Quantity { get; set; }
        public List<ManifestDB> ManifestDBs { get; set; }
    }

}
