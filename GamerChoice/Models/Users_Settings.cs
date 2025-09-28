using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class Users_Settings
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public double OutlierLow { get; set; }
        public double OutlierHign { get; set; }
        public DateTime AddedUpdatedDateTime { get; set; }

    }
}
