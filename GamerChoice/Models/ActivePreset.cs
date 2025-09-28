using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Filters
    {
        [Key]
        public int Id { get; set; }
        public double? Brightness { get; set; }
        public double? Contrast { get; set; }
        public string Filter { get; set; }
        public string FilterTitle { get; set; }
        public double? WaterMark { get; set; }
        public double? WaterMarkAlpha { get; set; }
        public string WaterMarkType { get; set; }
        public string PresetType { get; set; }
        public string Sku { get; set; }
        public string Image { get; set; }
    }
}
