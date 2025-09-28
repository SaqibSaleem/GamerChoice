using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.EbayMappingHelper;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/eBayMapping")]
    [ApiController]
    [Obsolete]
    public class eBayMapping : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public eBayMapping(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/eBayMapping/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();


        [Route("AddEbayMapping")]
        [HttpPost]
        public object AddEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            try
            {
                APIName = APIName + "AddEbayMapping";
                LogMessage = AddData;
                EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext);
                var Result = EMap.AddEbayMapping(eBayMappingObj);
                ApiLogs(APIName, LogMessage, true);
                return Result;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("UpdateEbayMapping")]
        [HttpPost]
        public object UpdateEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            try
            {
                APIName += "UpdateEbayMapping";
                LogMessage = UpdateData;
                EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext);
                var Result = EMap.UpdateEbayMapping(eBayMappingObj);
                ApiLogs(APIName, LogMessage, true);
                return Result;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("DeleteEbayMapping")]
        [HttpPost]
        public object DeleteEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            try
            {
                APIName = APIName + "DeleteEbayMapping";
                LogMessage = DeleteData;
                EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext );
                var Result = EMap.DeleteEbayMapping(eBayMappingObj);
                ApiLogs(APIName, LogMessage, true);
                return returnMessage.Message = "Data deleted successfully";
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("GetEbayMapping")]
        [HttpGet]
        public object GetEbayMapping()
        {
            try
            {
                APIName = APIName + "GetEbayMapping";
                LogMessage = GetData;
                EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext );
                var ebayMapping = EMap.GetEbayMapping(); 
                ApiLogs(APIName, LogMessage, true);
                return ebayMapping;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        } 
        
        [Route("GetEbayListingQuantityByQuantityRule")]
        [HttpGet]
        public object GetEbayListingQuantityByQuantityRule(string sku)
        {
            try
            {
                APIName = APIName + "GetEbayMapping";
                LogMessage = GetData;
                EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext);
                var Quantity = EMap.GetEbayListingQuantityByQuantityRule(sku); 
                ApiLogs(APIName, LogMessage, true);
                return Quantity;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }          
    }
}
