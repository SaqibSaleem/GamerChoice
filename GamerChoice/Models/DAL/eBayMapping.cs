using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class eBayMapping1
    {
        //public object GetEbayMapping(string condition, string category,string APIName,string LogMessage,ApplicationDbContext dbContext)
        //{
        //    try
        //    { 
        //        var ebayMapping = dbContext.eBayMapping.Where(x => x.Condition == condition && x.Category == category).FirstOrDefault();
        //        if (ebayMapping == null)
        //        {
        //            ebayMapping = dbContext.eBayMapping.Where(x => x.Condition == condition && x.Category == "Default").FirstOrDefault();
        //        }
        //        ConstantHelpers.ApiLogs(APIName, LogMessage, true);
        //        return ebayMapping;
        //    }
        //    catch (Exception ex)
        //    {
        //        ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
        //        return ex.ToString();
        //    }
        //}
    }
}
