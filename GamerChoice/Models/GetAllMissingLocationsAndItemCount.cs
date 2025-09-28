using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models
{
    public class GetAllMissingLocationsAndItemCount
    {
        public class MissingLocationAndItem
        {
            public int LocationCount { get; set; }
            public int ItemCount { get; set; }
        }
    }
}
