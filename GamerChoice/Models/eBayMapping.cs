using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class eBayMapping
    {
        [Key]
        public int Id { get; set; }
        public string Category { get; set; }
        public int CategoryId { get; set; }
        public string Condition { get; set; }
        public string eBayCondition { get; set; }
        public string eBayConditionEnum { get; set; }
        public double? ConditionIdListing { get; set; }
        public double? ConditionIdPricing { get; set; }
        public string ConditionDescription { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string Description3 { get; set; }
    }
}
