using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class UserPrinterSettings
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Port { get; set; }
        public string IP { get; set; }
        public string PrintWith { get; set; }
        public int? DPI { get; set; }
        public int? Printer { get; set; }
        public string PrinterType { get; set; }
        public string PickingOrder { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;
    }
    public class UserSettingsForPickingHelper
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string PickingOrder { get; set; }
        public int PickingType { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;
    }
    public class ItemLocations
    {
        public string Location { get; set; }
    }
    public class UserPrinterSettingsPickingHelper
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Port { get; set; }
        public string IP { get; set; }
        public string PrintWith { get; set; }
        public int? DPI { get; set; }
        public int? Printer { get; set; }
        public string PrinterType { get; set; }
        public string PickingOrder { get; set; }
        public DateTime? AddedDateTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateTime { get; set; } = DateTime.UtcNow;
        public string PickingOrderBy { get; set; }
        public int PickingOrderType { get; set; }
    }

}
