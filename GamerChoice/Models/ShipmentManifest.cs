using System;
using System.ComponentModel.DataAnnotations;
namespace Sku_scanning_app.Models
{
    public class ShipmentManifest
    {
        [Key]
        public int Id { get; set; }
        public string OrderId { get; set; }
        public string ManifestUrl { get; set; }
        public DateTime? ManifestDate { get; set; }
    }
}
