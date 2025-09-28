using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class ConfigurationData
    {
        [Key]
        public int Id { get; set; }
        public string DefaultPackageTypes { get; set; }
        public string DefaultShippingClass { get; set; }
        public string DefaultWeightUnits { get; set; }
    }
}
