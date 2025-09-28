using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class PackageCategories
    {
        [Key]
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public int? CategoryPosition { get; set; }
    }
}
