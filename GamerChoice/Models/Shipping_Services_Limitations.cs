using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Shipping_Services_Limitations
    {
        [Key]
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string LengthGirth { get; set; }
        public string MaxWeight { get; set; }
        public string ServiceCode { get; set; }
        public string TransitTime { get; set; }
    }
}
