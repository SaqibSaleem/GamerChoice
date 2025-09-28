using System.Collections.Generic;

namespace Sku_scanning_app.Models.ViewModel
{
    public class BuyingToolVM
    {
        public double PageCount { get; set; }
        public int CurrentPageIndex { get; set; }
        public int recordCountToShow { get; set; }
        public List<BuyingToolMsrp> BuyingToolMsrps { get; set; }
    }
}
