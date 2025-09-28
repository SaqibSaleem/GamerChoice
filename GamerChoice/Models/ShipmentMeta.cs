using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ShipmentMeta
    {
        [Key]
        public int Id { get; set; }
        public string OrderId { get; set; }
        public string ShipmentRates { get; set; }
        public string CarrierId { get; set; }
        public string OrderDimensions { get; set; }
    }
}
