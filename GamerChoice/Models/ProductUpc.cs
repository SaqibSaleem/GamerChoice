using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ProductUpc
    {
        public int Id { get; set; }
        public string Upc { get; set; }
        public string ProductTitle { get; set; }
        public string Url { get; set; }
    }
}
