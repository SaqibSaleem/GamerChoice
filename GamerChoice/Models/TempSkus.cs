using System.ComponentModel.DataAnnotations;

namespace Sku_scanning_app.Models
{
    public class TempSkus
    {
        [Key]
        public int Id { get; set; }
        public string SKU { get; set; }
    }
}
