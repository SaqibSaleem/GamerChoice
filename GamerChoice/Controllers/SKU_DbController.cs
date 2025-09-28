using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.Helpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/SKU_Db")]
    [ApiController]
    public class SKU_DbController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;

        public static IHostingEnvironment _environment;
        public SKU_DbController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/SKU_Db/";
        string LogMessage = "";

        [Route("GetMaxSKU")]
        [HttpGet]
        public object GetMaxSKU()
        {
            try
            {
                APIName = APIName + "GetMaxSKU";
                LogMessage = ConstantHelpers.GetData;

                var SKU = dbContext.SKUDb.Select(x => x.SKU).Max();
                int sku_number = Int32.Parse(SKU);

                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return sku_number;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetAllSKUs")]
        [HttpGet]
        public object GetAllSKUs()
        {
            try
            {
                APIName = APIName + "GetAllSKUs";
                LogMessage = ConstantHelpers.GetData;

                var SKUs = dbContext.SKUDb.ToList(); 

                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return SKUs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("AddOrUpdateSKU")]
        [HttpPost]
        public object AddOrUpdateSKU(SKUDb sKU_DbObj)
        {
            try
            {
                APIName = APIName + "AddSKU";
                LogMessage = ConstantHelpers.AddData;
                var SKU = dbContext.SKUDb.Where(x => x.SKU == sKU_DbObj.SKU).FirstOrDefault();
                var tempSKU = Int32.Parse(sKU_DbObj.SKU); // to left side remove zeros and get as an int
                if (SKU == null)
                {
                    var sku = new SKUDb
                    {
                        SKU = sKU_DbObj.SKU,
                        //SKU_Value = tempSKU.ToString(),
                        UniqueId = sKU_DbObj.UniqueId,
                        Condition = sKU_DbObj.Condition,
                        COMP = sKU_DbObj.UniqueId.ToString() + " " + sKU_DbObj.Condition
                    };
                    dbContext.SKUDb.Add(sku);                 
                }
                else
                {
                    SKU.SKU = sKU_DbObj.SKU;
                    //SKU.SKU_Value = tempSKU.ToString();
                    SKU.Condition = sKU_DbObj.Condition;
                    sKU_DbObj.UniqueId = sKU_DbObj.UniqueId;
                    sKU_DbObj.COMP = sKU_DbObj.UniqueId.ToString() +" "+ sKU_DbObj.Condition;
                }
                dbContext.SaveChanges();
                var NewSKU = dbContext.SKUDb.Where(x => x.SKU == sKU_DbObj.SKU).FirstOrDefault();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return NewSKU;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateSKU")]
        [HttpPost]
        public object UpdateSKU(SKUDb sKU_DbObj)
        {
            try
            {
                APIName = APIName + "UpdateSKU";
                LogMessage = ConstantHelpers.UpdateData;

                var SKU = dbContext.SKUDb.Where(x => x.SKU == sKU_DbObj.SKU).FirstOrDefault();

                var tempSKU = Int32.Parse(sKU_DbObj.SKU); // to left side remove zeros and get as an int

                if (SKU != null)
                {
                    SKU.SKU = sKU_DbObj.SKU;
                    //SKU.SKU_Value = tempSKU.ToString();
                    SKU.Condition = sKU_DbObj.Condition;
                    sKU_DbObj.UniqueId = sKU_DbObj.UniqueId;
                    sKU_DbObj.COMP = sKU_DbObj.UniqueId.ToString() + sKU_DbObj.Condition;
                }

                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return SKU;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("DeleteSKU")]
        [HttpPost]
        public object DeleteSKU(SKUDb sKU_DbObj)
        {
            try
            {
                APIName = APIName + "DeleteSKU";
                LogMessage = ConstantHelpers.UpdateData;

                var SKU = dbContext.SKUDb.Where(x => x.SKU == sKU_DbObj.SKU).FirstOrDefault();
                if (SKU != null)
                {
                    dbContext.Remove(SKU);
                    dbContext.SaveChanges();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
