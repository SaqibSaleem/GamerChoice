using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class XPOLogistic
    {
        public string InvoiceNO { get; set; }
        public string TotalAmount { get; set; }
        public string  SpreadSheetID { get; set; }

        List<XPOLogistic> SPreadList = new List<XPOLogistic>();
    }
}
