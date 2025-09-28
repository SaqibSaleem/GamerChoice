using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sku_scanning_app.Models.DAL
{
    public class EBayStoresDAL
    {
        public List<EbayStores> GeteBayStores(ApplicationDbContext dbContext)
        {
            try
            {
                return dbContext.EbayStores.Where(x=> x.IsActive == true).ToList();
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("EBayStoresDAL/GeteBayStores", ex.Message, false);
                return new List<EbayStores>();
            }
        }
    }
}
