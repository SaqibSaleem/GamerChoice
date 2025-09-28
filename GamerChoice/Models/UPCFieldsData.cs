using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class UPCFieldsData
    {
        [Key]
        public long Id { get; set; }
        public string UPC { get; set; }
        public int UniqueId { get; set; }
        public int? CategoryId { get; set; }
        public string FieldValues { get; set; }
        public bool? IsScraped { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.Now;
    }
}
