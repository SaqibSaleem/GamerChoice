using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class RestockingDAL
    { 

        public long AddRestocking(ReStockings reStockingObj,ApplicationDbContext dbContext,string APIName, string LogMessage)
        {
            try
            {
                var stocking = new Models.ReStockings
                {
                    SKU = reStockingObj.SKU,
                    UPC = reStockingObj.UPC,
                    ProductName = reStockingObj.ProductName,
                    Condition = reStockingObj.Condition,
                    UniqueID = reStockingObj.UniqueID,
                    LogsKey = reStockingObj.LogsKey
                };
                dbContext.ReStockings.Add(stocking);
                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return stocking.Id;
            }
            catch(Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false); 
                return 0;
            }
        }


        public class UpdateLogsAndRestockingsBySKU
        {
            public string SKU { get; set; }
            public string Location { get; set; }
            public bool ForceUpdate { get; set; }
            public string Username { get; set; }
            public string UserEmail { get; set; }

        } 
        public class SkuImages
        {
            public string imageUrl { get; set; }
            public string EditedImageUrl { get; set; }
        }



    }
}
