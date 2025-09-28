using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;

namespace Sku_scanning_app.Controllers.UPCScrapedDataV2
{
    [Route("api/UPCScrapedData")]
    [ApiController]
    [Obsolete]
    public class UPCScrapedDataV2Controller : Controller
    {
        protected readonly ApplicationDbContext dbContext;
        private readonly LogsController _logsController;
        public static IHostingEnvironment _environment;
        public UPCScrapedDataV2Controller(ApplicationDbContext context, IHostingEnvironment environment, LogsController logsController)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
            _logsController = logsController;
        }
        string APIName = "api/UPCScrapedData/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();
        ConstantHelpers constantHelpers = new ConstantHelpers();

        LogsDAL logsDAL = new LogsDAL();


        [Route("GetScrapedDataForScanningProductv2")]
        [HttpPost]
        public object GetScrapedDataForScanningProductv2(GetLogsForScanningProductHelperV2 Obj)
        {
            try
            {
                APIName += "GetLogsForScanningProductv2";
            LogMessage = GetData;
            UPCScrapedDataDALv2 uPCScrapedDataDAL = new UPCScrapedDataDALv2();
            var Result = uPCScrapedDataDAL.ScrapUPCData(Obj, dbContext, APIName, LogMessage);
            if (Result != null && Obj.IsBulkMode != null && Obj.IsBulkMode == true)
            {
                Helper_LogsList helper_LogsList = new Helper_LogsList();
                helper_LogsList.PrintOnly = false;
                helper_LogsList.LogsList = new List<Helper_Logs>();
                Helper_Logs helper_Logs = new Helper_Logs();
                helper_Logs.ProductName = Result.ProductName;
                helper_Logs.SKU = Result.SKU;
                helper_Logs.Condition = Obj.BulkModeCondition;
                helper_Logs.UniqueID = Result.UniqueID;
                helper_Logs.Platform = Result.Platform;
                helper_Logs.UPC = Result.UPC;
                helper_Logs.Category = Result.Category;
                helper_Logs.AddedByUserEmail = Obj.addedByUserEmail;
                helper_LogsList.LogsList.Add(helper_Logs);
                var res = _logsController.AddLogForBulkScannedProduct(helper_LogsList);

                if (!string.IsNullOrEmpty(res.ToString()))
                {
                    LogResponseForBulkScraped response = new LogResponseForBulkScraped();
                    response.coverPhoto = Result.CoverPicture;
                    response.categoryId = (int)Result.CategoryID;
                    response.LogsData = res;
                    return response;
                }
            }
            return Result;
        }
            catch (Exception ex)
            {

                ApiLogs(APIName, ex.ToString(), false);
        var err = ex;
        returnMessage.code = 404;
                returnMessage.Message = ex.Message.ToString();
                return returnMessage;
            }

}

    }
}
