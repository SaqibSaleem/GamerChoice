using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class UserSettingsForPicking
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public string PickingOrder { get; set; }
        public int PickingType { get; set; }
        public DateTime AddedDateTime { get; set; }
        public DateTime UpdatedDateTime { get; set; }
    }
}
