using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class CapturePictureSKUs
    {
        [Key]
        public long Id { get; set; }
        public DateTime? DateCreated { get; set; }
        public string SkuTitle { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        //public long? UserID { get; set; }
        public string Images { get; set; }
    }
}
