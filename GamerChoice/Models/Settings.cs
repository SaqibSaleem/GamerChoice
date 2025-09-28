using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Settings
    {
        [Key]
        public int Id { get; set; }
        public bool? ApplyDefaultFilter { get; set; } = false;
        public string Input { get; set; }
        public string Liberary { get; set; }
        public string  QuantityRelax { get; set; }
        public int ScheduleTime { get; set; }
        public int Notify { get; set; }
        public bool? MenifestDbSwitch { get; set; }
        public bool? UPSCheck { get; set; } = false;

    }
}
