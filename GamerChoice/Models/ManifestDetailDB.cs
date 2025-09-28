using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class ManifestDetailDB
    {
        [Key]
        public int Id { get; set; }
        public string ItemID { get; set; }
        public string LocationID { get; set; }
        public string ProductInvoiceId { get; set; }
        public string UPC { get; set; }


    }
}
