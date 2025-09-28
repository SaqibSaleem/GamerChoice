using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class PackageTypes
    {
        [Key]
        public int Id { get; set; }
        public string PackageTypeTitle { get; set; }
        public string PackageTypeTitleEnum { get; set; }
    }
}
