using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using static Sku_scanning_app.Models.GetAllMissingLocationsAndItemCount;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;

namespace Sku_scanning_app.Controllers
{
    [Route("api/Logs")]
    [ApiController]
    [Obsolete]
    public class LogsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public LogsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/Logs/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();
        ConstantHelpers constantHelpers = new ConstantHelpers();
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        LogsDAL logsDAL = new LogsDAL();

        [Route("AddLog")]
        [HttpPost]
        public object AddLog(Helper_Logs logs)
        {
            try
            {
                string Sku_string = logs.SKU == null ? null : logs.SKU.ToString();
                if (Sku_string != null)
                {
                    Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                }

                APIName = APIName + "AddLog";
                LogMessage = AddData;
                var Id = dbContext.Logs
                          .Where(x => x.LogId == logs.LogId &&
                           x.Print == logs.Print &&
                           x.ProductName == logs.ProductName &&
                           x.UPC == logs.UPC &&
                           x.Platform == logs.Platform &&
                           x.UniqueID == logs.UniqueID &&
                           x.SKU == Sku_string &&
                           x.SalePrice == logs.SalePrice &&
                           x.Quantity == logs.Quantity &&
                           x.Category == logs.Category &&
                           x.Condition == logs.Condition &&
                           x.Location == logs.Location &&
                           x.dateTime == logs.dateTime &&
                           x.TransactionType == logs.TransactionType &&
                           x.Status == logs.Status &&
                           x.Note == logs.Note
                           )
                           .Select(x => x.Id).FirstOrDefault();
                if (Id == 0)
                {
                    var returnData = logsDAL.CheckLogsUPCandUniqueIdDuplication(dbContext, logs.UPC, logs.UniqueID);
                    if (returnData != null && returnData.code != null && returnData.code != 200)
                    {
                        return returnData.Message;
                    }
                    logs.SKU = Sku_string;
                    Id = logsDAL.AddLog_Helper(dbContext, logs);
                    //var log = new Models.Logs
                    //{
                    //    LogId = logs.LogId,
                    //    Print = logs.Print,
                    //    ProductName = logs.ProductName,
                    //    UPC = logs.UPC,
                    //    Platform = logs.Platform,
                    //    UniqueID = logs.UniqueID,
                    //    SKU = Sku_string,
                    //    SalePrice = logs.SalePrice,
                    //    Quantity = logs.Quantity,
                    //    Category = logs.Category,
                    //    Condition = logs.Condition,
                    //    Location = logs.Location,
                    //    dateTime = logs.dateTime,
                    //    TransactionType = logs.TransactionType,
                    //    Status = logs.Status,
                    //    Note = logs.Note
                    //};
                    //dbContext.Logs.Add(log);
                    //dbContext.SaveChanges();
                    //Id = log.Id;
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return dbContext.Logs.Where(x => x.Id == Id).FirstOrDefault();
                //return logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateLog")]
        [HttpPost]
        public object UpdateLog(Helper_Logs logs)
        {
            try
            {
                string Sku_string = logs.SKU == null ? null : logs.SKU.ToString();
                if (Sku_string != null)
                {
                    Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                }
                APIName = APIName + "UpdateLog";
                LogMessage = ConstantHelpers.UpdateData;
                var Log = dbContext.Logs.Where(x => x.Id == logs.Id).FirstOrDefault();
                if (Log != null)
                {
                    Log.Price = logs.Price ?? Log.Price;
                    Log.LogId = logs.LogId ?? Log.LogId;
                    Log.Print = logs.Print ?? Log.Print;
                    Log.ProductName = logs.ProductName ?? Log.Print;
                    Log.UPC = logs.UPC ?? Log.UPC;
                    Log.Platform = logs.Platform ?? Log.Platform;
                    Log.UniqueID = logs.UniqueID ?? Log.UniqueID;
                    Log.SKU = Sku_string ?? Log.SKU;
                    Log.SalePrice = logs.SalePrice ?? Log.SalePrice;
                    Log.Quantity = logs.Quantity ?? Log.Quantity;
                    Log.Category = logs.Category ?? Log.Category;
                    Log.Condition = logs.Condition ?? Log.Condition;
                    Log.Location = logs.Location ?? Log.Location;
                    Log.dateTime = logs.dateTime ?? Log.dateTime;
                    Log.TransactionType = logs.TransactionType ?? Log.TransactionType;
                    Log.Status = logs.Status != true ? Log.Status : logs.Status; // initial value is false only change when true
                    Log.Note = logs.Note ?? Log.Note;
                }
                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return dbContext.Logs.Where(x => x.Id == logs.Id).FirstOrDefault();

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogs")]
        [HttpGet]
        public object GetLogs(int PageNumber, int PageSize)
        {
            try
            {
                APIName = APIName + "GetLogs";
                LogMessage = ConstantHelpers.GetData;
                var logs = dbContext.Logs.Where(x => x.IsDeleted != true).Skip(PageSize * (PageNumber - 1)).Take(PageSize).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteAllLogs")]
        [HttpPost]
        public bool DeleteAllLogs()
        {
            try
            {
                APIName = APIName + "DeleteAllLogs";
                LogMessage = ConstantHelpers.DeleteData;
                // context.Database.ExecuteSqlCommand("TRUNCATE TABLE [TableName]");
                var Logs = dbContext.Logs.ToList();
                foreach (var Log in Logs)
                {
                    dbContext.Logs.Remove(Log);
                    dbContext.SaveChanges();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [Route("DeleteLogById")]
        [HttpPost]
        public bool DeleteLogById(Models.Logs log)
        {
            try
            {
                APIName = APIName + "DeleteLogById";
                LogMessage = ConstantHelpers.DeleteData;
                var Log = dbContext.Logs.Where(x => x.Id == log.Id).FirstOrDefault();
                if (Log != null)
                {
                    Log.AddedByUserEmail = log.AddedByUserEmail;
                    logsDAL.AddDataInDeletedLog(dbContext, Log);
                    dbContext.Logs.Remove(Log);
                    dbContext.SaveChanges();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [Route("DeleteLogByIdList")]
        [HttpPost]
        public bool DeleteLogByIdList(Models.LogsIdList idList)
        {
            try
            {
                APIName = APIName + "DeleteLogByIdList";
                LogMessage = ConstantHelpers.DeleteData;
                foreach (var id in idList.IdList)
                {
                    var Log = dbContext.Logs.Where(x => x.Id == id).FirstOrDefault();
                    if (Log != null)
                    {
                        Log.AddedByUserEmail = idList.AddedByUserEmail;
                        logsDAL.AddDataInDeletedLog(dbContext, Log);
                        dbContext.Logs.Remove(Log);
                        dbContext.SaveChanges();
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [Route("DeleteScannedProductsLocally")]
        [HttpPost]
        public bool DeleteScannedProductsLocally(Models.LocallyScannedProductList locallyScannedProductList)
        {
            try
            {
                APIName = APIName + "DeleteScannedProductsLocally";
                LogMessage = ConstantHelpers.DeleteData;
                foreach (var log in locallyScannedProductList.locallyScannedProductList)
                {
                    log.TransactionType = "Scanned Product";
                    logsDAL.AddDataInDeletedLog(dbContext, log);
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }


        [Route("DeleteRestockingAndLogByLogId")]
        [HttpPost]
        public bool DeleteRestockingAndLogByLogId(Models.Logs log)
        {
            try
            {
                APIName = APIName + "DeleteRestockingAndLogByLogId";
                LogMessage = ConstantHelpers.DeleteData;
                var Log = dbContext.Logs.Where(x => x.Id == log.Id).FirstOrDefault();
                if (Log != null)
                {
                    Log.AddedByUserEmail = log.AddedByUserEmail;
                    logsDAL.AddDataInDeletedLog(dbContext, Log);
                    dbContext.Logs.Remove(Log);
                    dbContext.SaveChanges();
                }
                var ReStockings = dbContext.ReStockings.Where(x => x.LogsKey == log.Id).FirstOrDefault();
                if (ReStockings != null)
                {
                    dbContext.ReStockings.Remove(ReStockings);
                    dbContext.SaveChanges();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [Route("GetLogsBySKU")]
        [HttpPost]
        public object GetLogsBySKU(List<object> Skus)
        {
            try
            {
                List<string> Sku_stringList = new List<string>();
                foreach (var sku in Skus)
                {
                    string Sku_string = sku == null ? null : sku.ToString();
                    if (Sku_string != null)
                    {
                        Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                        Sku_stringList.Add(Sku_string);
                    }
                }
                APIName = APIName + "GetLogsBySKU";
                LogMessage = ConstantHelpers.GetData;
                var Logs = dbContext.Logs.Where(x => Sku_stringList.Contains(x.SKU)).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("GetLogsBySKUwithConditions")]
        [HttpGet]
        public object GetLogsBySKUwithConditions(string sku)
        {
            try
            {
                string Sku_string = sku == null ? null : sku.ToString();
                Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);

                APIName = APIName + "GetLogsBySKUwithConditions";
                LogMessage = ConstantHelpers.GetData;
                var Logs = dbContext.Logs.Where(x => x.SKU == Sku_string && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C")).FirstOrDefault();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsByLocation")]
        [HttpGet]
        public object GetLogsByLocation(string Location)
        {
            try
            {
                APIName = APIName + "GetLogsByLocation";
                LogMessage = ConstantHelpers.GetData;
                var Logs = dbContext.logs_ByLocation.FromSqlRaw("SP_GET_LOGS_BY_LOCATION @p0", parameters: new[] { Location }).ToList();
                Logs = Logs.OrderBy(x => PadNumbers(x.Location)).ToList();
                List<inventoryCorrection> tempLogsList = new List<inventoryCorrection>();

                if (Logs.Count > 0)
                {
                    inventoryCorrection tempLogsObj = new inventoryCorrection();
                    //var x = Logs.Where(x => x.Location == Logs[0].Location).Count();
                    tempLogsObj.Location = Logs[0].Location;
                    tempLogsObj.SKUs = new List<TempLog>();
                    foreach (var log in Logs)
                    {
                        if (tempLogsObj.Location != log.Location)
                        {
                            tempLogsList.Add(tempLogsObj);
                            tempLogsObj = new inventoryCorrection();
                            tempLogsObj.Location = log.Location;
                            tempLogsObj.SKUs = new List<TempLog>();
                        }
                        var l = new TempLog();
                        l.Quantity = log.Quantity;
                        l.SKU = log.SKU;
                        tempLogsObj.SKUs.Add(l);
                    }
                    tempLogsList.Add(tempLogsObj);
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return tempLogsList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsAfterIdOrLogID")]
        [HttpGet]
        public object GetLogsAfterIdOrLogID(long Id, string ColumnName)
        {
            try
            {
                APIName = APIName + "GetLogsAfterIdOrLogID";
                LogMessage = ConstantHelpers.GetData;
                List<Models.Logs> Logs = new List<Models.Logs>();
                if (ColumnName == "PrimaryId")
                {
                    Logs = dbContext.Logs.Where(x => x.Id > Id).ToList();
                }
                if (ColumnName == "LogId")
                {
                    Logs = dbContext.Logs.Where(x => x.LogId > Id).ToList();
                }
                if (Logs == null || Logs.Count == 0)
                {
                    returnMessage.Message = "No Record Exists for this Id.";
                    ConstantHelpers.ApiLogs(APIName, "No Record Exists for this Id.", true);
                    return returnMessage;
                }
                else
                {
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return Logs;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsByIdOrLogID")]
        [HttpGet]
        public object GetLogsByIdOrLogID(long Id, string ColumnName)
        {
            try
            {
                APIName = APIName + "GetLogsByIdOrLogID";
                LogMessage = ConstantHelpers.GetData;
                //List<Models.Logs> Logs = new List<Models.Logs>();
                Models.Logs Logs = new Models.Logs();
                if (ColumnName == "PrimaryId")
                {
                    Logs = dbContext.Logs.Where(x => x.Id == Id).FirstOrDefault();
                }
                if (ColumnName == "LogId")
                {
                    Logs = dbContext.Logs.Where(x => x.LogId == Id).FirstOrDefault();
                }

                if (Logs == null)
                {
                    returnMessage.Message = "No Record Exists";
                    ConstantHelpers.ApiLogs(APIName, returnMessage.Message, true);
                    return returnMessage;
                }
                else
                {
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return Logs;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("GetLatestLogID")]
        [HttpGet]
        public object GetLatestLogID()
        {
            try
            {
                APIName = APIName + "GetLatestLogID";
                LogMessage = ConstantHelpers.GetData;
                var LogID = dbContext.Logs.OrderByDescending(x => x.Id).Select(x => x.LogId).FirstOrDefault();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return LogID;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("GetLocations")]
        [HttpGet]
        public object GetLocations()
        {
            try
            {
                List<string> locationExclude = new List<string>
                {
                    "RFRB",
                    "SHRK",
                    "WHLS"
                };
                APIName = APIName + "GetLocations";
                LogMessage = ConstantHelpers.GetData;
                var Locations = dbContext.Logs.Where(x => x.Location != null && !locationExclude.Contains(x.Location)).Select(x => x.Location).Distinct().ToList();

                Locations = Locations.OrderBy(x => PadNumbers(x)).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Locations;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLocationsAndQuantities")]
        [HttpGet]
        public object GetLocationsAndQuantities()
        {
            try
            {
                APIName = APIName + "GetLocationsAndQuantities";
                LogMessage = ConstantHelpers.GetData;
                var Locations = dbContext.GET_LOGS_lOCATION_AND_QUANTITY_Result.FromSqlRaw("GET_LOGS_lOCATION_AND_QUANTITY").ToList();

                Locations = Locations.Where(x => x.location != null).OrderBy(x => PadNumbers(x.location)).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Locations;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetPrintedLogs")]
        [HttpGet]
        public object GetPrintedLogs()
        {
            try
            {
                APIName = APIName + "GetPrintedLogs";
                LogMessage = ConstantHelpers.GetData;
                var logs = dbContext.Logs.Where(x => x.Print != null && x.Print != "").OrderByDescending(x => x.Id).ToList();

                //Locations = Locations.OrderBy(x => PadNumbers(x)).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return logs;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsBySKUAndLocation")]
        [HttpGet]
        public object GetLogsBySKUAndLocation(string sku, string location)
        {
            try
            {
                string Sku_string = sku == null ? null : sku.ToString();
                Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);

                LogsDetailAndPackingInfo logsDetailAndPackingInfo = new LogsDetailAndPackingInfo();

                APIName = APIName + "GetLogsBySKUAndLocation";
                LogMessage = ConstantHelpers.GetData;
                List<Logs> logs = new List<Logs>();
                if (location == null)
                {
                    logs = dbContext.Logs.Where(x => x.SKU == Sku_string && x.Location.ToLower() != "temp" && x.Location.ToLower() != "rfrb" && x.Location.ToLower() != "shrk"
                                                   && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C")).ToList();

                }
                else
                {
                    logs = dbContext.Logs.Where(x => x.SKU == (Sku_string ?? x.SKU) && x.Location == location).ToList();

                }
                if (logs != null && logs.Count > 0)
                {
                    logs[0].Quantity = logs.Sum(x => x.Quantity);
                    logsDetailAndPackingInfo.log = logs[0];
                }
                var SkuPackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == Sku_string).FirstOrDefault();
                logsDetailAndPackingInfo.packingInfo = SkuPackingInfo;
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return logsDetailAndPackingInfo;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsDetailsByFilters")]
        [HttpPost]
        public List<LogDetailResult> GetLogsDetailsByFilters(LogDetailFilters LogDetailFiltersObj)
        {
            try
            {
                APIName = APIName + "GetLogsDetailsByFilters";
                LogMessage = ConstantHelpers.GetData;
                return logsDAL.GetLogsDetailsByFilters(LogDetailFiltersObj,dbContext);                 
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return new List<LogDetailResult>();
            }
        }

        [Route("GetLogsUPCsBySKU")]
        [HttpGet]
        public object GetLogsUPCsBySKU(string SKU)
        {
            try
            {
                APIName = APIName + "GetLogsUPCsBySKU";
                LogMessage = ConstantHelpers.GetData;

                if (SKU != null)
                {
                    SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                }

                var UPCs = dbContext.Logs.Where(x => x.SKU == SKU && x.Location.ToLower() != "temp" && x.Location.ToLower() != "rfrb"
                                                    && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C")).Select(x => x.UPC).Distinct().ToList();
                for (int i = 0; i < UPCs.Count; i++)
                {
                    if (UPCs[i].Contains("|") == false)
                    {
                        if ((UPCs[i].Contains("E") || UPCs[i].Contains("e")))
                        {
                            UPCs[i] = Decimal.Parse(UPCs[i], NumberStyles.AllowExponent | NumberStyles.AllowDecimalPoint).ToString();
                        }
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return UPCs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsLocationBySKU")]
        [HttpGet]
        public object GetLogsLocationBySKU(string SKU)
        {
            try
            {
                APIName = APIName + "GetLogsLocationBySKU";
                LogMessage = ConstantHelpers.GetData;
                if (SKU != null)
                {
                    SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                }
                var Logs = dbContext.logs_ByLocation.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU_HAVING_SUM_OF_QUANTITY_GREATER_THAN_ZERO @p0", parameters: new[] { SKU }).ToList();
                //var Locations = Logs.Select(x => x.Location).ToList();
                Logs = Logs.OrderBy(x => PadNumbers(x.Location)).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsDetailsBySKU")]
        [HttpGet]
        public object GetLogsDetailsBySKU(string SKU)
        {
            try
            {
                ConstantHelpers constantHelpers = new ConstantHelpers();
                APIName = APIName + "GetLogsDetailsBySKU";
                LogMessage = ConstantHelpers.GetData;
                if (SKU != null)
                {
                    SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                }
                var LogDetailSBySkuResult = dbContext.LogDetailSBySkuResult.FromSqlRaw("GET_LOGS_DETAILS_BY_SKU @p0", parameters: new[] { SKU }).ToList();
                if (LogDetailSBySkuResult != null && LogDetailSBySkuResult.Count > 0 && LogDetailSBySkuResult[0] != null)
                {
                    var SalesPrice = (double)(LogDetailSBySkuResult[0].SalePrice / LogDetailSBySkuResult[0].Quantity);
                    SalesPrice = Math.Round(SalesPrice, 2);
                    LogDetailSBySkuResult[0].SalePrice = SalesPrice;

                    //var token = constantHelpers.getEbayToken("code");

                    //var ItemId = dbContext.SalesOrderDetails.Where(x => x.SKU == SKU).Select(x => x.ItemNumber).FirstOrDefault();
                    //var ebayAccessToken = constantHelpers.GetEbayAccessToken(dbContext); 
                    //if (ItemId != null && ebayAccessToken != null)
                    //{
                    //    var resultingMessage = constantHelpers.getItemById(ebayAccessToken, ItemId);
                    //    try
                    //    {
                    //        var StartPrice = resultingMessage.Item.StartPrice.Text;
                    //        var CurrentPrice = resultingMessage.Item.SellingStatus.CurrentPrice.Text;
                    //        LogDetailSBySkuResult[0].SalePrice = Convert.ToDouble(StartPrice);
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        LogDetailSBySkuResult[0].SalePrice = null;
                    //    }
                    //}
                    //else
                    //{
                    //    LogDetailSBySkuResult[0].SalePrice = null;
                    //}
                }
                ApiLogs(APIName, LogMessage, true);
                return LogDetailSBySkuResult;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateLogsCategoriesByUPC")]
        [HttpPost]
        public object UpdateLogsCategoriesByUPC(Logs logs)
        {
            try
            {
                APIName = APIName + "UpdateLogsCategoriesByUPC";
                LogMessage = UpdateData;
                if (logs.UPC.Contains("|"))
                {
                    // split upc by pipe sign and update logs for all the UPCs
                    List<string> UPClist = logs.UPC.Split("|").ToList();
                    if (UPClist != null && UPClist.Count > 0)
                    {
                        foreach (var upc in UPClist)
                        {
                            dbContext.Logs.FromSqlRaw("update_logs_categories_by_upc @p0,@p1", parameters: new[] { upc, logs.Category });
                        }
                    }
                }
                var log = dbContext.Logs.FromSqlRaw("UPDATE_LOG_CATEGORY_BY_UPC @p0,@p1", parameters: new[] { logs.UPC, logs.Category });
                return log;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateLogsUPCBySKU")]
        [HttpPost]
        public object UpdateLogsUPCBySKU(Logs logsObj)
        {
            try
            {
                APIName = APIName + "UpdateLogsUPCBySKU";
                LogMessage = UpdateData;

                var Logs = dbContext.Logs.FromSqlRaw("UPDATE_LOGS_UPC_BY_SKU @p0,@p1", parameters: new[] { logsObj.SKU, logsObj.UPC }).ToList();

                ApiLogs(APIName, LogMessage, true);
                return Logs;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsForScanningProduct")]
        [HttpPost]
        public object GetLogsForScanningProduct(GetLogsForScanningProductHelper Obj)
        {
            try
            {
                APIName = APIName + "GetLogsForScanningProduct";
                LogMessage = UpdateData;
                LogsandImageAndPackingInfo logsandImageAndPackingInfoObj = new LogsandImageAndPackingInfo();
                var Logs = dbContext.Logs.FromSqlRaw("GET_LOGS_FOR_SCAN_PRODUCT @p0,@p1,@p2,@p3", parameters: new[] { Obj.UPC, Obj.ProductName, Obj.Brand, Obj.Category }).ToList();
                var log = Logs.FirstOrDefault();
                if (log != null)
                {
                    logsandImageAndPackingInfoObj.Id = log.Id;
                    logsandImageAndPackingInfoObj.LogId = log.LogId;
                    logsandImageAndPackingInfoObj.Print = log.Print;
                    logsandImageAndPackingInfoObj.ProductName = log.ProductName;
                    logsandImageAndPackingInfoObj.UPC = log.UPC;
                    logsandImageAndPackingInfoObj.Platform = log.Platform;
                    logsandImageAndPackingInfoObj.UniqueID = log.UniqueID;
                    logsandImageAndPackingInfoObj.SKU = log.SKU;
                    logsandImageAndPackingInfoObj.SalePrice = log.SalePrice;
                    logsandImageAndPackingInfoObj.Quantity = log.Quantity;
                    logsandImageAndPackingInfoObj.Category = log.Category;
                    logsandImageAndPackingInfoObj.Condition = log.Condition;
                    logsandImageAndPackingInfoObj.Location = log.Location;
                    logsandImageAndPackingInfoObj.dateTime = log.dateTime;
                    logsandImageAndPackingInfoObj.TransactionType = log.TransactionType;
                    logsandImageAndPackingInfoObj.Status = log.Status;
                    logsandImageAndPackingInfoObj.Note = log.Note;
                    logsandImageAndPackingInfoObj.AddedDateTime = log.AddedDateTime;
                    logsandImageAndPackingInfoObj.UpdateDateTime = log.UpdateDateTime;
                    logsandImageAndPackingInfoObj.SkuPackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == log.SKU).FirstOrDefault();
                    logsandImageAndPackingInfoObj.Images = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == log.SKU).FirstOrDefault();
                }
                //if (log == null)
                //{
                //    eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                //    var item = eBayAPIsHelperObj.FindItemByKeywords(Obj.UPC);
                //    if (item.Ack == "Success")
                //    {
                //        var log2 = new Logs();
                //        log2.ProductName = item.SearchResult.Item[0].Title;
                //        log2.UPC = item.SearchResult.Item[0].ProductId.Text;

                //        log2.UPC = Obj.UPC;
                //        log2.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;

                //        var token = eBayAPIsHelperObj.getEbayToken("code");

                //        var ItemId = item.SearchResult.Item[0].ProductId.Text;
                //        var ebayAccessToken = eBayAPIsHelperObj.GetEbayAccessToken(dbContext);
                //        if (ItemId != null && ebayAccessToken != null)
                //        {
                //            var resultingMessage = eBayAPIsHelperObj.getItemById(ebayAccessToken, ItemId);
                //            if (resultingMessage.Ack == "Success")
                //            {
                //                try
                //                {
                //                    log2.SKU = resultingMessage.Item.SKU;
                //                    log2.Condition = resultingMessage.Item.ConditionDisplayName;
                //                    //log2.UniqueID = Convert.ToDouble(resultingMessage.Item.UUID);
                //                }
                //                catch (Exception ex)
                //                {

                //                }
                //            }
                //        }
                //    }
                ApiLogs(APIName, LogMessage, true);
                return logsandImageAndPackingInfoObj;
            }

            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("AddLogForBulkScannedProduct")]
        [HttpPost]
        public object AddLogForBulkScannedProduct(Helper_LogsList Helper_LogsList)
        {
            try
            {
                List<Logs> logs_List = new List<Logs>();
                List<ItemsRelations> ItemsRelationsList = new List<ItemsRelations>();
                if (Helper_LogsList != null && Helper_LogsList.LogsList != null && Helper_LogsList.LogsList.Count > 0)
                {
                    APIName += "AddLogForBulkScannedProduct";
                    LogMessage = AddData;
                    foreach (var logs in Helper_LogsList.LogsList)
                    {
                        bool IsVerified = false;
                        if (logs.SKU == null)
                        {
                            UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                            
                            //if(logs.Category == "Video Games" && logs.Condition.ToLower() != "new")
                            //{
                            //    logs.SKU = uPCScrapedDataDAL.GetLogsSku(logs.UPC, (int?)logs.UniqueID, logs.Condition, dbContext, APIName);
                            //    if (logs.IsStandard == true)
                            //    {
                            //        ItemsRelations itemsRelations = new ItemsRelations
                            //        {
                            //            SKU = logs.SKU,
                            //            UPC = logs.UPC,
                            //            ProductName = logs.ProductName,
                            //            Platform = logs.Platform,
                            //            IsVerified = true,
                            //        };
                            //        ItemsRelationsList.Add(itemsRelations);
                            //    }
                            //    else if(logs.IsEdition == true)
                            //    {
                            //        int ParentId = 0;
                                    
                            //        if(logs.ParentId != null && logs.ParentId != 0)
                            //        {
                            //            ParentId = (int)logs.ParentId;
                            //            IsVerified = true;
                            //        }
                            //        ItemsRelations itemsRelations = new ItemsRelations
                            //        {
                            //            SKU = logs.SKU,
                            //            UPC = logs.UPC,
                            //            ProductName = logs.ProductName,
                            //            Platform = logs.Platform,
                            //            ParentId = ParentId,
                            //            IsVerified = IsVerified
                            //        };
                            //        ItemsRelationsList.Add(itemsRelations);
                            //    }
                            //}
                            //else
                            {
                                logs.SKU = uPCScrapedDataDAL.GetLogsSku(logs.UPC, (int?)logs.UniqueID, logs.Condition, dbContext, APIName);
                            }
                        }
                        string Sku_string = logs.SKU?.ToString();
                        if (Sku_string != null)
                        {
                            Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                        }
                        var MaxLogId = dbContext.Logs.Select(x => x.LogId).Max();
                        var returnData = logsDAL.CheckLogsUPCandUniqueIdDuplication(dbContext, logs.UPC, logs.UniqueID);
                        if (returnData != null && returnData.code != null && returnData.code != 200)
                        {
                            return returnData.Message;
                        }
                        if (Helper_LogsList.PrintOnly == true)
                        {
                            var GetData = dbContext.Logs.Where(x => x.SKU == logs.SKU).FirstOrDefault();
                            if (GetData == null)
                            {
                                Logs ObjLogs = new Logs
                                {
                                    Id = 0,
                                    LogId = null,
                                    Print = null,
                                    ProductName = GetData.ProductName,
                                    UPC = logs.UPC,
                                    Platform = logs.Platform,
                                    UniqueID = logs.UniqueID,
                                    SKU = GetData.SKU,
                                    SalePrice = GetData.SalePrice,
                                    Quantity = logs.Quantity,
                                    Category = logs.Category,
                                    Condition = logs.Condition,
                                    Location = logs.Location,
                                    dateTime = logs.dateTime,
                                    TransactionType = logs.TransactionType,
                                    Status = logs.Status,
                                    Note = logs.Note,
                                    AddedDateTime = logs.AddedDateTime,
                                    UpdateDateTime = logs.UpdateDateTime,
                                    Price = logs.Price,
                                    AddedByUserEmail = logs.AddedByUserEmail
                                };
                                logs_List.Add(ObjLogs);
                            }
                            else
                            {
                                Logs ObjLogs = new Logs
                                {
                                    Id = 0,
                                    LogId = null,
                                    Print = null,
                                    ProductName = logs.ProductName,
                                    UPC = logs.UPC,
                                    Platform = logs.Platform,
                                    UniqueID = logs.UniqueID,
                                    SKU = Convert.ToString(logs.SKU),
                                    SalePrice = logs.SalePrice,
                                    Quantity = logs.Quantity,
                                    Category = logs.Category,
                                    Condition = logs.Condition,
                                    Location = logs.Location,
                                    dateTime = logs.dateTime,
                                    TransactionType = logs.TransactionType,
                                    Status = logs.Status,
                                    Note = logs.Note,
                                    AddedDateTime = logs.AddedDateTime,
                                    UpdateDateTime = logs.UpdateDateTime,
                                    Price = logs.Price,
                                    AddedByUserEmail = logs.AddedByUserEmail
                                };
                                logs_List.Add(ObjLogs);
                            }
                        }
                        else
                        {
                            //if (logs.Category != "Video Games" || (logs.Category == "Video Games" && (logs.IsStandard == true || (logs.IsEdition == true && IsVerified == true))))
                            {
                                logs.Quantity = 1;
                                logs.LogId = MaxLogId + 1;
                                logs.SKU = Sku_string;
                                if (logs.Condition == "Defective")
                                {
                                    logs.Location = "DEFE";
                                }
                                else if (logs.Condition == "Missing")
                                {
                                    logs.Location = "MISS";
                                }
                                else
                                {
                                    logs.Location = "TEMP";
                                }
                                //logs.Location = "TEMP";
                                logs.TransactionType = "Scanned Product";//logs.TransactionType,
                                logs.dateTime = DateTime.Now;
                                var Id = logsDAL.AddLog_Helper(dbContext, logs);

                                ReStockings reStockingObj = new ReStockings
                                {
                                    SKU = Sku_string,
                                    UPC = logs.UPC,
                                    ProductName = logs.ProductName,
                                    Condition = logs.Condition,
                                    UniqueID = (long?)logs.UniqueID,
                                    LogsKey = (int?)Id
                                };

                                RestockingDAL restockingDAL = new RestockingDAL();
                                restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                                ApiLogs(APIName, LogMessage, true);
                                var NewLog = dbContext.Logs.Where(x => x.Id == Id).FirstOrDefault();
                                logs_List.Add(NewLog);
                                //return logs;

                                // add preset SKU Packing info 

                                if (logs.Category != null)
                                {
                                    var categoryPackingPresets = dbContext.PackingPresets.FromSqlRaw("GET_CATEGORY_PRESET_PACKING_INFO @p0", parameters: new string[] { logs.Category }).ToList();
                                    if (categoryPackingPresets != null && categoryPackingPresets.Count > 0)
                                    {
                                        string SkuPackageTypeEnum = null;
                                        if (categoryPackingPresets[0].SkuPackingType == "PackageThickEnvelope")
                                        {
                                            SkuPackageTypeEnum = "PACKAGE_THICK_ENVELOPE";
                                        }
                                        var SkuPackingInfo = new SkuPackingInfo
                                        {
                                            SkuPackageDepth = categoryPackingPresets[0].SkuPackageDepth,
                                            SkuPackageLength = categoryPackingPresets[0].SkuPackageLength,
                                            SkuPackageWidth = categoryPackingPresets[0].SkuPackagewidth,
                                            SkuPackageType = categoryPackingPresets[0].SkuPackingType,
                                            SkuShippingProfile = categoryPackingPresets[0].SkuShippingProfile,
                                            SkuWeightMajor = categoryPackingPresets[0].SkuWeightMajor,
                                            SkuWeightMinor = categoryPackingPresets[0].SkuWeightMinor,
                                            SkuWeightUnit = categoryPackingPresets[0].SkuWeightunit,
                                            SkuTitle = Sku_string,
                                            UserEmail = logs.AddedByUserEmail,
                                            SkuPackageTypeEnum = SkuPackageTypeEnum,
                                            DateCreated = DateTime.Now
                                        };
                                        dbContext.SkuPackingInfo.Add(SkuPackingInfo);
                                        dbContext.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                }
                if(ItemsRelationsList.Count>0)
                {
                    dbContext.ItemsRelations.AddRange(ItemsRelationsList);
                    dbContext.SaveChanges();
                }
                return logs_List;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsConditions")]
        [HttpGet]
        public object GetLogsConditions()
        {
            try
            {
                APIName = APIName + "GetLogsConditions";
                LogMessage = UpdateData;

                var Conditions = dbContext.Logs.Select(x => x.Condition).Distinct().OrderBy(x => x).ToList();
                ApiLogs(APIName, LogMessage, true);
                return Conditions;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("AddScannedProductLabels")]
        [HttpPost]
        public object AddScannedProductLabels(ScannedProductsLabels ScannedProductsLabelsObj)
        {
            try
            {
                APIName = APIName + "AddScannedProductLabels";
                LogMessage = AddData;

                var ScannedProductsLabel = new ScannedProductsLabels
                {
                    ImagePath = ScannedProductsLabelsObj.ImagePath,
                    UPC = ScannedProductsLabelsObj.UPC
                };
                dbContext.ScannedProductsLabels.Add(ScannedProductsLabel);
                dbContext.SaveChanges();
                ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsBySKU")]
        [HttpGet]
        public object GetLogsBySKU(string SKU)
        {
            try
            {
                APIName = APIName + "GetLogsBySKU";
                LogMessage = GetData;

                var Log = dbContext.Logs.Where(x => x.SKU == SKU).FirstOrDefault();
                Log.Quantity = dbContext.Logs.Where(x => x.SKU == SKU).Sum(x => x.Quantity);
                Log.Price = dbContext.Pricing_DB.Where(x => x.SKU == SKU).OrderByDescending(x => x.DatePriced).Select(x => x.FinalPrice).FirstOrDefault();
                dbContext.SaveChanges();
                ApiLogs(APIName, LogMessage, true);
                return Log;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateLogsPriceBySKU")]
        [HttpPost]
        public object UpdateLogsPriceBySKU(Logs logsObj)
        {
            try
            {
                ReturnMessage returnMessage = new ReturnMessage();
                APIName = APIName + "UpdateLogsPriceBySKU";
                LogMessage = UpdateData;

                var Logs = dbContext.Logs.FromSqlRaw("SP_UPDATE_PRICE_BY_SKU @p0,@p1", parameters: new object[] { logsObj.SKU, logsObj.Price }).ToList();

                ApiLogs(APIName, LogMessage, true);
                returnMessage.Message = "Price updated successfully";
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("ChangeLogSkuLocation")]
        [HttpPost]
        public object ChangeLogSkuLocation(BulkInventoryChange changeSkuLocationObj)
        {
            try
            {
                APIName = APIName + "ChangeLogSkuLocation";
                LogMessage = UpdateData;
                returnMessage.Message = "";
                string FoundSKUs = "";
                string NotFoundSKUs = "";
                if (changeSkuLocationObj.SKUsList != null && changeSkuLocationObj.SKUsList.Count > 0)
                {
                    foreach (var sku in changeSkuLocationObj.SKUsList)
                    {
                        var SKU = constantHelpers.GetSevenDigitSkuString(sku);

                        // pick item from old location and place it on new location and update data accordingly.
                        var logsList = dbContext.Logs.Where(x => x.SKU == SKU && x.Location == changeSkuLocationObj.oldLocation).ToList();
                        if (logsList != null && logsList.Count > 0 && logsList.Sum(x => x.Quantity) > 0)
                        {
                            var logs = logsList[0];
                            var MaxLogID = dbContext.Logs.Select(x => x.LogId).Max();

                            logs.LogId = MaxLogID + 1;
                            logs.Quantity = -1;
                            logs.SKU = SKU;
                            logs.dateTime = DateTime.Now;
                            logs.TransactionType = "Location change";
                            logsDAL.AddLog(dbContext, logs);

                            logs.LogId = MaxLogID + 2;
                            logs.Quantity = 1;
                            logs.SKU = SKU;
                            logs.dateTime = DateTime.Now;
                            logs.Location = changeSkuLocationObj.newLocation;
                            logs.TransactionType = "Location change";
                            logsDAL.AddLog(dbContext, logs);

                            //returnMessage.Message += "\n Location changed successfully for SKU(" + SKU + ").";
                            FoundSKUs += " " + SKU + " ";
                        }
                        else
                        {
                            NotFoundSKUs += " " + SKU + " ";
                        }
                    }
                    returnMessage.Message += "Location changed successfully.";
                }
                ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("BulkInventoryChange")]
        [HttpPost]
        public object BulkInventoryChange(BulkInventoryChanges BulkInventoryChange)
        {
            try
            {
                APIName = APIName + "BulkInventoryChange";
                LogMessage = UpdateData;
                returnMessage.Message = "";
                UndoBulkInventoryChange UndoBulkInventoryChange = new UndoBulkInventoryChange();
                RestockingDAL restockingDAL = new RestockingDAL();
                if (BulkInventoryChange != null && BulkInventoryChange.BulkInventoryChangeList != null && BulkInventoryChange.BulkInventoryChangeList.Count > 0)
                {
                    foreach (var BulkInventoryChangeObj in BulkInventoryChange.BulkInventoryChangeList)
                    {
                        foreach (var SKU in BulkInventoryChangeObj.SKUsList)
                        {
                            var MaxLogId = dbContext.Logs.Max(x => x.LogId);
                            bool IsPendingExist = false;
                            var Pictures = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                            var Packing = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                            if (dbContext.Logs.Where(x => x.SKU == SKU && x.Location == "PEND").Sum(x => x.Quantity) > 0)
                            {
                                IsPendingExist = true;
                            }
                            if (BulkInventoryChangeObj.Action.ToLower() == "added")
                            {
                                var logs = dbContext.Logs.Where(x => x.SKU == SKU).FirstOrDefault();
                                if ((Pictures == null || Packing == null) && IsPendingExist == true)
                                {
                                    var logNew = new Logs
                                    {
                                        LogId = MaxLogId + 1,
                                        Print = logs.Print,
                                        ProductName = logs.ProductName,
                                        UPC = logs.UPC,
                                        Platform = logs.Platform,
                                        UniqueID = logs.UniqueID,
                                        SKU = logs.SKU.ToString(),
                                        SalePrice = null,
                                        Quantity = 1,
                                        Category = logs.Category,
                                        Condition = logs.Condition,
                                        Location = BulkInventoryChangeObj.oldLocation,
                                        dateTime = DateTime.Now,
                                        TransactionType = "New Added",
                                        Status = logs.Status,
                                        Note = logs.Note,
                                        AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                    };

                                    var id = logsDAL.AddLog(dbContext, logNew);
                                    var GetId = dbContext.Logs.Select(x => x.Id).Max();
                                    ReStockings reStockingObj = new ReStockings
                                    {
                                        SKU = logs.SKU,
                                        UPC = logs.UPC,
                                        ProductName = logs.ProductName,
                                        Condition = logs.Condition,
                                        UniqueID = (long?)logs.UniqueID,
                                        LogsKey = (int?)GetId
                                    };

                                    restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                                    UndoBulkInventoryChange.PositiveQuantityId = id;
                                    UndoBulkInventoryChange.SKU = SKU;
                                    return UndoBulkInventoryChange;
                                }
                                else
                                {
                                var setLocation = "PEND";

                                    if (Pictures != null && Packing != null){
                                    setLocation = BulkInventoryChangeObj.oldLocation;
                                    }

                                    var logNew = new Logs
                                    {
                                        LogId = MaxLogId + 1,
                                        Print = logs.Print,
                                        ProductName = logs.ProductName,
                                        UPC = logs.UPC,
                                        Platform = logs.Platform,
                                        UniqueID = logs.UniqueID,
                                        SKU = logs.SKU.ToString(),
                                        SalePrice = null,
                                        Quantity = 1,
                                        Category = logs.Category,
                                        Condition = logs.Condition,
                                        Location = setLocation,
                                        dateTime = DateTime.Now,
                                        TransactionType = "New Added",
                                        Status = logs.Status,
                                        Note = logs.Note,
                                        AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                    };

                                    var id = logsDAL.AddLog(dbContext, logNew);
                                    var GetId = dbContext.Logs.Select(x => x.Id).Max();
                                    ReStockings reStockingObj = new ReStockings
                                    {
                                        SKU = logs.SKU,
                                        UPC = logs.UPC,
                                        ProductName = logs.ProductName,
                                        Condition = logs.Condition,
                                        UniqueID = (long?)logs.UniqueID,
                                        LogsKey = (int?)GetId
                                    };

                                    restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                                    UndoBulkInventoryChange.PositiveQuantityId = id;
                                    UndoBulkInventoryChange.SKU = SKU;
                                    return UndoBulkInventoryChange;
                                }
                            }
                            else if (BulkInventoryChangeObj.Action.ToLower() == "removed")
                            {
                                var logsList = dbContext.Logs.Where(x => x.SKU == SKU && x.Location == BulkInventoryChangeObj.oldLocation).ToList();
                                if (logsList != null && logsList.Count > 0 && logsList.Sum(x => x.Quantity) > 0)
                                {
                                    double? QuantityToRemove = -1;
                                    if (BulkInventoryChangeObj.IsBulkSKURemove == true)
                                    {
                                        QuantityToRemove = (logsList.Sum(x => x.Quantity) * -1);
                                    }
                                    var logs = logsList[0];
                                    var logNew = new Models.Logs
                                    {
                                        LogId = MaxLogId + 1,
                                        Print = logs.Print,
                                        ProductName = logs.ProductName,
                                        UPC = logs.UPC,
                                        Platform = logs.Platform,
                                        UniqueID = logs.UniqueID,
                                        SKU = logs.SKU.ToString(),
                                        SalePrice = null,
                                        Quantity = QuantityToRemove,
                                        Category = logs.Category,
                                        Condition = logs.Condition,
                                        Location = BulkInventoryChangeObj.oldLocation,
                                        dateTime = DateTime.Now,
                                        TransactionType = TansactionType_BulkInventoryRemove,
                                        Status = logs.Status,
                                        Note = logs.Note,
                                        AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                    };

                                    var id = logsDAL.AddLog(dbContext, logNew);
                                    UndoBulkInventoryChange.PositiveQuantityId = id;
                                    UndoBulkInventoryChange.SKU = SKU;

                                    return UndoBulkInventoryChange;
                                }
                            }
                            else if (BulkInventoryChangeObj.Action.ToLower() == "condition")
                            {
                                var logsList = new List<GetLogsforConditionChange>();
                                var logs = new Logs();

                                if (BulkInventoryChange.IsScan == true)
                                {
                                    logsList = dbContext.GetLogsforConditionChange.FromSqlRaw("GET_ITEMS_FOR_CONDITION_CHANGE @p0", parameters: new object[] { SKU }).ToList();
                                    if (logsList != null)
                                    {
                                        logs.Print = logsList[0].Print;
                                        logs.ProductName = logsList[0].ProductName;
                                        logs.UPC = logsList[0].UPC;
                                        logs.Platform = logsList[0].Platform;
                                        logs.UniqueID = logsList[0].UniqueID;
                                        logs.SKU = logsList[0].SKU.ToString();
                                        logs.SalePrice = null;
                                        //logs.Quantity = logsList[0].Quantity;
                                        logs.Category = logsList[0].Category;
                                        logs.Condition = logsList[0].Condition;
                                        logs.Location = logsList[0].Location;
                                        logs.dateTime = DateTime.Now;
                                        logs.TransactionType = "condition change";
                                        logs.Status = true;
                                        logs.Note = logsList[0].Note;
                                        logs.AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail;
                                    }
                                }
                                else
                                {
                                    logs = dbContext.Logs.Where(x => x.SKU == SKU && x.Location == BulkInventoryChangeObj.oldLocation).FirstOrDefault();
                                }

                                var logNew = new Logs
                                {
                                    LogId = MaxLogId + 1,
                                    Print = logs.Print,
                                    ProductName = logs.ProductName,
                                    UPC = logs.UPC,
                                    Platform = logs.Platform,
                                    UniqueID = logs.UniqueID,
                                    SKU = logs.SKU.ToString(),
                                    SalePrice = null,
                                    Quantity = -1,
                                    Category = logs.Category,
                                    Condition = logs.Condition,
                                    Location = logs.Location,
                                    dateTime = DateTime.Now,
                                    TransactionType = "condition change",
                                    Status = logs.Status,
                                    Note = logs.Note,
                                    AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                };
                                dbContext.Logs.Add(logNew);
                                dbContext.SaveChanges();
                                var id = logNew.Id;
                                //var id = logsDAL.AddLog(dbContext, logNew);
                                UndoBulkInventoryChange.MinusQuantityId = id;
                                if (BulkInventoryChangeObj.Condition == "Defective")
                                {
                                    logs.Location = "DEFE";
                                }
                                else if (BulkInventoryChangeObj.Condition == "Missing")
                                {
                                    logs.Location = "MISS";
                                }
                                else
                                {
                                    logs.Location = "TEMP";
                                }
                                var logNew2 = new Logs
                                {
                                    LogId = MaxLogId + 2,
                                    Print = logs.Print,
                                    ProductName = logs.ProductName,
                                    UPC = logs.UPC,
                                    Platform = logs.Platform,
                                    UniqueID = logs.UniqueID,
                                    SKU = logs.SKU.ToString(),
                                    SalePrice = null,
                                    Quantity = 1,
                                    Category = logs.Category,
                                    Condition = BulkInventoryChangeObj.Condition,
                                    Location = logs.Location,
                                    dateTime = DateTime.Now,
                                    TransactionType = "condition change",
                                    Status = logs.Status,
                                    Note = logs.Note,
                                    AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                };

                                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                                logNew2.SKU = uPCScrapedDataDAL.GetLogsSku(logNew.UPC, (int?)logNew.UniqueID, BulkInventoryChangeObj.Condition, dbContext, APIName);

                                dbContext.Logs.Add(logNew2);
                                dbContext.SaveChanges();
                                id = logNew2.Id;
                                ReStockings reStockingObj = new ReStockings
                                {
                                    SKU = logNew2.SKU.ToString(),
                                    UPC = logs.UPC,
                                    ProductName = logs.ProductName,
                                    Condition = BulkInventoryChangeObj.Condition,
                                    UniqueID = (long?)logs.UniqueID,
                                    LogsKey = (int?)id
                                };

                                restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                                if (BulkInventoryChangeObj.IsMigrate == true)
                                {
                                    var OldSkuImages = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == logs.SKU).FirstOrDefault();
                                    if (OldSkuImages != null)
                                    {
                                        var NewSkuImages = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == logNew2.SKU).FirstOrDefault();
                                        if (NewSkuImages == null)
                                        {
                                            NewSkuImages = new CapturePictureSKUs
                                            {
                                                SkuTitle = logNew2.SKU,
                                                Images = OldSkuImages.Images,
                                                UserEmail = BulkInventoryChangeObj.AddedByUserEmail,
                                                DateCreated = DateTime.Now
                                            };
                                            dbContext.CapturePictureSKUs.Add(NewSkuImages);
                                            dbContext.SaveChanges();
                                        }
                                    }

                                    var OldSkuPackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == logs.SKU).FirstOrDefault();
                                    if (OldSkuPackingInfo != null)
                                    {
                                        var NewSkuPackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == logNew2.SKU).FirstOrDefault();
                                        if (NewSkuPackingInfo == null)
                                        {
                                            if (OldSkuPackingInfo.SkuPackageType == "PackageThickEnvelope")
                                            {
                                                OldSkuPackingInfo.SkuPackageTypeEnum = "PACKAGE_THICK_ENVELOPE";
                                            }
                                            NewSkuPackingInfo = new SkuPackingInfo
                                            {
                                                SkuTitle = logNew2.SKU,
                                                SkuPackageDepth = OldSkuPackingInfo.SkuPackageDepth,
                                                SkuPackageLength = OldSkuPackingInfo.SkuPackageLength,
                                                SkuPackageWidth = OldSkuPackingInfo.SkuPackageWidth,
                                                SkuPackageType = OldSkuPackingInfo.SkuPackageType,
                                                SkuShippingProfile = OldSkuPackingInfo.SkuShippingProfile,
                                                SkuWeightMajor = OldSkuPackingInfo.SkuWeightMajor,
                                                SkuWeightMinor = OldSkuPackingInfo.SkuWeightMinor,
                                                SkuWeightUnit = OldSkuPackingInfo.SkuWeightUnit,
                                                UserEmail = BulkInventoryChangeObj.AddedByUserEmail,
                                                SkuPackageTypeEnum = OldSkuPackingInfo.SkuPackageTypeEnum,
                                                DateCreated = DateTime.Now
                                            };
                                            dbContext.SkuPackingInfo.Add(NewSkuPackingInfo);
                                            dbContext.SaveChanges();
                                        }
                                    }

                                    var OldSkuPrice = dbContext.Pricing_DB.Where(x => x.SKU == logs.SKU).OrderByDescending(x => x.Id).FirstOrDefault();
                                    if (OldSkuPrice != null)
                                    {
                                        var NewSkuPrice = dbContext.Pricing_DB.Where(x => x.SKU == logNew2.SKU).FirstOrDefault();
                                        if (NewSkuPrice == null)
                                        {
                                            NewSkuPrice = new Pricing_DB
                                            {
                                                SKU = logNew2.SKU,
                                                UniqueID = OldSkuPrice.UniqueID,
                                                ProductName = OldSkuPrice.ProductName,
                                                UPC = OldSkuPrice.UPC,
                                                Condition = OldSkuPrice.Condition,
                                                FinalPrice = OldSkuPrice.FinalPrice,
                                                DatePriced = DateTime.Now
                                            };
                                            dbContext.Pricing_DB.Add(NewSkuPrice);
                                            dbContext.SaveChanges();
                                        }
                                    }
                                }
                                var temp = dbContext.Logs.Where(x => x.Id == id).FirstOrDefault();
                                //id = logsDAL.AddLog(dbContext, logNew2);
                                UndoBulkInventoryChange.PositiveQuantityId = id;
                                UndoBulkInventoryChange.SKU = logNew2.SKU;
                                return UndoBulkInventoryChange;
                            }
                            else if (BulkInventoryChangeObj.Action.ToLower() == "location")
                            {
                                var logsList = dbContext.Logs.Where(x => x.SKU == SKU && x.Location == BulkInventoryChangeObj.oldLocation).ToList();
                                if (logsList != null && logsList.Count > 0 && logsList.Sum(x => x.Quantity) > 0)
                                {
                                    var logs = logsList[0];
                                    var logNew = new Models.Logs
                                    {
                                        LogId = MaxLogId + 1,
                                        Print = logs.Print,
                                        ProductName = logs.ProductName,
                                        UPC = logs.UPC,
                                        Platform = logs.Platform,
                                        UniqueID = logs.UniqueID,
                                        SKU = logs.SKU.ToString(),
                                        SalePrice = null,
                                        Quantity = -1,
                                        Category = logs.Category,
                                        Condition = logs.Condition,
                                        Location = BulkInventoryChangeObj.oldLocation,
                                        dateTime = DateTime.Now,
                                        TransactionType = "Location change",
                                        Status = logs.Status,
                                        Note = logs.Note,
                                        AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                    };

                                    //var id = logsDAL.AddLog(dbContext, logNew);
                                    dbContext.Logs.Add(logNew);
                                    dbContext.SaveChanges();
                                    var id = logNew.Id;
                                    UndoBulkInventoryChange.MinusQuantityId = id;
                                    if ((Pictures == null || Packing == null) && IsPendingExist == true)
                                    {
                                        var logNew2 = new Logs
                                        {
                                            LogId = MaxLogId + 2,
                                            Print = logs.Print,
                                            ProductName = logs.ProductName,
                                            UPC = logs.UPC,
                                            Platform = logs.Platform,
                                            UniqueID = logs.UniqueID,
                                            SKU = logs.SKU.ToString(),
                                            SalePrice = null,
                                            Quantity = 1,
                                            Category = logs.Category,
                                            Condition = logs.Condition,
                                            Location = BulkInventoryChangeObj.newLocation,
                                            dateTime = DateTime.Now,
                                            TransactionType = "Location change",
                                            Status = logs.Status,
                                            Note = logs.Note,
                                            AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                        };
                                        dbContext.Logs.Add(logNew2);
                                        dbContext.SaveChanges();
                                        id = logNew2.Id;
                                        var GetId = dbContext.Logs.Select(x => x.Id).Max();
                                        ReStockings reStockingObj = new ReStockings
                                        {
                                            SKU = logs.SKU,
                                            UPC = logs.UPC,
                                            ProductName = logs.ProductName,
                                            Condition = logs.Condition,
                                            UniqueID = (long?)logs.UniqueID,
                                            LogsKey = (int?)GetId
                                        };
                                        restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                                        var temp = dbContext.Logs.Where(x => x.Id == id).FirstOrDefault();
                                        UndoBulkInventoryChange.PositiveQuantityId = id;
                                        UndoBulkInventoryChange.SKU = logNew2.SKU;
                                        return UndoBulkInventoryChange;
                                    }
                                    else
                                    {
                                        var setLocation = "PEND";

                                        if (Pictures != null && Packing != null)
                                        {
                                            setLocation = BulkInventoryChangeObj.newLocation;
                                        }
                                        var logNew2 = new Models.Logs
                                        {
                                            LogId = MaxLogId + 2,
                                            Print = logs.Print,
                                            ProductName = logs.ProductName,
                                            UPC = logs.UPC,
                                            Platform = logs.Platform,
                                            UniqueID = logs.UniqueID,
                                            SKU = logs.SKU.ToString(),
                                            SalePrice = null,
                                            Quantity = 1,
                                            Category = logs.Category,
                                            Condition = logs.Condition,
                                            Location = setLocation,
                                            dateTime = DateTime.Now,
                                            TransactionType = "Location change",
                                            Status = logs.Status,
                                            Note = logs.Note,
                                            AddedByUserEmail = BulkInventoryChangeObj.AddedByUserEmail
                                        };
                                        dbContext.Logs.Add(logNew2);
                                        dbContext.SaveChanges();
                                        id = logNew2.Id;
                                        var GetId = dbContext.Logs.Select(x => x.Id).Max();
                                        ReStockings reStockingObj = new ReStockings
                                        {
                                            SKU = logs.SKU,
                                            UPC = logs.UPC,
                                            ProductName = logs.ProductName,
                                            Condition = logs.Condition,
                                            UniqueID = (long?)logs.UniqueID,
                                            LogsKey = (int?)GetId
                                        };
                                        restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                                        var temp = dbContext.Logs.Where(x => x.Id == id).FirstOrDefault();
                                        UndoBulkInventoryChange.PositiveQuantityId = id;
                                        UndoBulkInventoryChange.SKU = logNew2.SKU;
                                        return UndoBulkInventoryChange;
                                    }
                                }
                            }
                        }
                    }
                    returnMessage.Message = "No Data Found.";
                }
                else
                {
                    returnMessage.Message = "Input list is Empty.";
                }
                _eBayAPIsHelper.UpdateExcessQuantityListedOneBay(dbContext);
                ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UndoBulkInventoryChange")]
        [HttpPost]
        public object UndoBulkInventoryChange(UndoBulkInventoryChangeList UndoBulkInventoryChangelist)
        {
            try
            {
                APIName = APIName + "UndoBulkInventoryChange";
                LogMessage = UpdateData;
                returnMessage.Message = "";
                foreach (var UndoBulkInventoryChange in UndoBulkInventoryChangelist.UndoBulkInventoryChange_list)
                {
                    if (UndoBulkInventoryChange.MinusQuantityId != null)
                    {
                        logsDAL.DeleteLogById(dbContext, UndoBulkInventoryChange.MinusQuantityId);
                    }
                    if (UndoBulkInventoryChange.PositiveQuantityId != null)
                    {
                        logsDAL.DeleteLogById(dbContext, UndoBulkInventoryChange.PositiveQuantityId);
                    }
                }

                ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLogsDetailsByLocation")]
        [HttpGet]
        public object GetLogsDetailsByLocation(string Location, int pageNumber, int pageSize)
        {
            try
            {
                APIName = APIName + "GetLogsDetailsByLocation";
                LogMessage = ConstantHelpers.GetData;

                var Logs = dbContext.logsDetails_ByLocation.FromSqlRaw("GET_LOGS_DETAILS_BY_LOCATION @p0", parameters: new[] { Location }).ToList();
                Logs = Logs.OrderBy(x => PadNumbers(x.Location)).Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();
                //List<inventoryCorrection> tempLogsList = new List<inventoryCorrection>();

                //if (Logs.Count > 0)
                //{
                //    inventoryCorrection tempLogsObj = new inventoryCorrection();
                //    //var x = Logs.Where(x => x.Location == Logs[0].Location).Count();
                //    tempLogsObj.Location = Logs[0].Location;
                //    tempLogsObj.SKUs = new List<TempLog>();
                //    foreach (var log in Logs)
                //    {
                //        if (tempLogsObj.Location != log.Location)
                //        {
                //            tempLogsList.Add(tempLogsObj);
                //            tempLogsObj = new inventoryCorrection();
                //            tempLogsObj.Location = log.Location;
                //            tempLogsObj.SKUs = new List<TempLog>();
                //        }
                //        var l = new TempLog();
                //        l.Quantity = log.Quantity;
                //        l.SKU = log.SKU;
                //        tempLogsObj.SKUs.Add(l);
                //    }
                //    tempLogsList.Add(tempLogsObj);
                //}
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("LocationCRUD")]
        [HttpPost]
        public object LocationCRUD(LocationCRUD LocationCRUDObj)
        {
            try
            {
                APIName += "LocationCRUD";
                LogMessage = UpdateData;
                returnMessage.Message = "";

                var MaxLogId = dbContext.Logs.Select(x => x.LogId).Max();
                if (LocationCRUDObj.location != null && LocationCRUDObj.location.Count > 0)
                {
                    if (LocationCRUDObj.action.ToLower() == "added")
                    {
                        foreach (var location in LocationCRUDObj.location)
                        {
                            var logs = dbContext.Logs.Where(x => x.Location == location).FirstOrDefault();
                            if (logs == null)
                            {
                                logsDAL.AddNewLocation(dbContext, location);
                                returnMessage.Message = "Locations added successfully.";
                            }
                            else
                            {
                                returnMessage.Message = "Locations already exist.";
                            }
                        }
                        returnMessage.code = 200;

                        return returnMessage;
                    }
                    else if (LocationCRUDObj.action.ToLower() == "removed")
                    {
                        string removedLocationMessage = "Removed Location(s): ";
                        string NotRemovedLocationMessage = "Item(s) already exist in the location(s): ";
                        bool notRemovedLocation = false;
                        bool RemovedLocation = false;
                        foreach (var location in LocationCRUDObj.location)
                        {
                            var logs = dbContext.Logs.Where(x => x.Location == location).ToList();
                            if (logs != null && logs.Sum(x => x.Quantity) == 0)
                            {
                                foreach (var log in logs)
                                {
                                    log.AddedByUserEmail = LocationCRUDObj.AddedByUserEmail;
                                    log.TransactionType = "Location Removed";
                                    logsDAL.AddDataInDeletedLog(dbContext, log);
                                    dbContext.Logs.Remove(log);
                                    dbContext.SaveChanges();
                                }
                                RemovedLocation = true;
                                removedLocationMessage += location + " ";
                            }
                            else
                            {
                                notRemovedLocation = true;
                                NotRemovedLocationMessage += location + " ";
                            }
                            returnMessage.code = 200;
                            returnMessage.Message = (notRemovedLocation == false ? "" : NotRemovedLocationMessage) + (RemovedLocation == false ? "" : removedLocationMessage);
                        }
                        return returnMessage;
                    }
                    else if (LocationCRUDObj.action.ToLower() == "merge")
                    {
                        foreach (var location in LocationCRUDObj.location)
                        {
                            var logs = dbContext.Logs.Where(x => x.Location == location).ToList();
                            if (logs != null)
                            {
                                foreach (var log in logs)
                                {
                                    log.Location = LocationCRUDObj.NewLocation;
                                    log.UpdateDateTime = DateTime.Now;
                                    dbContext.SaveChanges();
                                }
                            }
                        }
                        returnMessage.code = 200;
                        returnMessage.Message = "Location merged successfully.";
                        return returnMessage;
                    }
                }
                ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetUserPerformance")]
        [HttpPost]
        public object GetUserPerformance(string UserEmail, DateTime? startDate, DateTime? endDate, string ProductName, int pageNumber, int pageSize)
        {
            try
            {
                APIName = APIName + "GetUserPerformance";
                LogMessage = GetData;
                returnMessage.Message = "";
                var resultList = new List<GET_USER_PERFORMANCE_Result>();
                //var UserLogs = dbContext.GET_USER_PERFORMANCE_Result.FromSqlRaw("GET_USER_PERFORMANCE @p0,@p1,@p2,@p3,@p4", parameters: new object[] { UserEmail, date, ProductName, pageNumber, pageSize }).ToList();
                var AddedDeletedData = dbContext.GET_USER_PERFORMANCE_Result.FromSqlRaw("Get_User_Performace_Added_Deleted_Data @p0,@p1,@p2,@p3,@p4,@p5", parameters: new object[] { UserEmail, startDate, endDate, ProductName, pageNumber, pageSize }).ToList();
                //var AddedData = dbContext.GET_USER_PERFORMANCE_Result.FromSqlRaw("GET_USER_PERFORMANCE_ADD_DATA @p0,@p1,@p2,@p3,@p4,@p5", parameters: new object[] { UserEmail, startDate, endDate, ProductName, pageNumber, pageSize }).ToList();
                //var DeletedData = dbContext.GET_USER_PERFORMANCE_Result.FromSqlRaw("GET_USER_PERFORMANCE_DELETED_DATA @p0,@p1,@p2,@p3,@p4,@p5", parameters: new object[] { UserEmail, startDate, endDate, ProductName, pageNumber, pageSize }).ToList();

                //Commentted  by Talha 07-01-2022
                //var DeletedCount = DeletedData.Where(x => x.deletedLogId != null).Select(x => x.deletedLogId).Distinct().Count();
                //var AddedCount = AddedData.Where(x => x.logId != null && x.TransactionType.ToLower() == "scanned product").Select(x => x.logId).Distinct().Count();

                //var totalConditionChange = AddedData.Where(x => x.logId != null && x.TransactionType.ToLower() == "condition change").Select(x => x.logId).Distinct().Count();

                if (AddedDeletedData != null && AddedDeletedData.Count > 0)
                {
                    resultList.AddRange(AddedDeletedData);
                }
                //if (DeletedData != null && DeletedData.Count > 0)
                //{
                //    resultList.AddRange(DeletedData);
                //}
                //resultList.ForEach(x => x.AddedCount = AddedData.Select(x=> x.AddedCount).FirstOrDefault());
                //resultList.ForEach(x => x.totalConditionChange = totalConditionChange);
                //resultList.ForEach(x => x.DeletedCount = DeletedData.Select(x => x.DeletedCount).FirstOrDefault());
                ApiLogs(APIName, LogMessage, true);
                return resultList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetAddedDeletedCountLogs")]
        [HttpPost]
        public object GetAddedDeletedCountLogs(string UserEmail, DateTime? startDate, DateTime? endDate, string SKU)
        {
            try
            {
                APIName += "GetAddedDeletedCountLogs";
                LogMessage = GetData;

                var result = dbContext.GET_AddedDeletedCount_Logs.FromSqlRaw("GET_AddedDeletedCount_Logs @p0,@p1,@p2,@p3", parameters: new object[] { UserEmail, startDate, endDate, SKU }).ToList();

                ApiLogs(APIName, LogMessage, true);
                return result;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("GetUserPerformanceCounts")]
        [HttpPost]
        public object GetUserPerformanceCounts(string UserEmail, DateTime? startDate, DateTime? endDate, string ProductName)
        {
            try
            {
                APIName += "GetUserPerformanceCounts";
                LogMessage = GetData;

                var result = dbContext.GET_USER_PERFORMANCE_COUNTS_Result.FromSqlRaw("GET_USER_PERFORMANCE_COUNTS @p0,@p1,@p2,@p3", parameters: new object[] { UserEmail, startDate, endDate, ProductName }).ToList();

                ApiLogs(APIName, LogMessage, true);
                return result;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("GetAllMissingImagesDimensionLocations")]
        [HttpGet]
        public List<MissingImagesDimensionLocation> GetAllMissingImagesDimensionLocations()
        {
            return dbContext.MissingImagesDimensionSKUByLocation.FromSql("GetAllMissingImagesDimensionSKUByLocation").Select(x => new MissingImagesDimensionLocation
            {
                Location = x.Location
            }).ToList();
        }
        [Route("GetLogsByLocationAndSKU")]
        [HttpGet]
        public object GetLogsByLocationAndSKU(string location, string sku)
        {
            try
            {
                //string tempLocation = location;
                //if (tempLocation == null)
                //{
                //    location = "TEMP";
                //}
                string Sku_string = sku == null ? null : sku.ToString();
                if (Sku_string != null)
                {
                    Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                }
                APIName = APIName + "GetLogsByLocationAndSKU";
                LogMessage = ConstantHelpers.GetData;
                var Logs = dbContext.Logs.Where(x => x.SKU == Sku_string && x.Location == location).ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                //var Quantity = Logs.Sum(x => x.Quantity);
                //if (tempLocation != null) // generic
                //{
                //    return Logs;
                //}
                //if (tempLocation == null && Logs != null && Quantity > 0)
                //{
                //    return Logs[0]; // api requirements
                //}
                //else
                //{
                //    return null;
                //}
                return Logs;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetAllInventoryRemovedItems")]
        [HttpGet]
        public object GetAllInventoryRemovedItems(string location)
        {
            try
            {
                APIName = APIName + "GetAllInventoryRemovedItems";
                LogMessage = GetData;
                var Logs = dbContext.Logs.Where(x => x.TransactionType == TansactionType_BulkInventoryRemove && x.Location == location).ToList();
                ApiLogs(APIName, LogMessage, true);
                return Logs;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetAllMissingImagesDimensionSKUByLocation")]
        [HttpGet]
        public List<MissingImagesDimensionSKUByLocation> GetAllMissingImagesDimensionSKUByLocation(string Location)
        {
            return dbContext.MissingImagesDimensionSKUByLocation.FromSql("GetAllMissingImagesDimensionSKUByLocation @p0", parameters: new object[] { Location }).ToList();
        }

        [Route("MissingImagesDimensionSKUMoveToPend")]
        [HttpPost]
        public string MissingImagesDimensionSKUMoveToPend(string Location, string SKU, string AddedByUserEmail)
        {
            try
            {
                SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                var Pictures = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                var Packing = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                if (dbContext.Logs.Where(x => x.SKU == SKU && x.Location == "PEND").Sum(x => x.Quantity) > 0)
                {
                    return "SKU (" + SKU + ") Already in PEND Location.";
                }

                var log = dbContext.Logs.Where(x => x.SKU == SKU && x.Location == Location).FirstOrDefault();
                int? MaxLogId = dbContext.Logs.Max(x => x.LogId);
                if (log != null && (Pictures == null || Packing == null))
                {
                    var logNew = new Logs
                    {
                        LogId = MaxLogId + 1,
                        Print = log.Print,
                        ProductName = log.ProductName,
                        UPC = log.UPC,
                        Platform = log.Platform,
                        UniqueID = log.UniqueID,
                        SKU = log.SKU,
                        SalePrice = null,
                        Quantity = -1,
                        Category = log.Category,
                        Condition = log.Condition,
                        Location = log.Location,
                        dateTime = DateTime.Now,
                        TransactionType = "Scanned Product",
                        Status = log.Status,
                        Note = log.Note,
                        AddedByUserEmail = AddedByUserEmail
                    };
                    logsDAL.AddLog(dbContext, logNew);

                    logNew = new Logs
                    {
                        LogId = MaxLogId + 2,
                        Print = log.Print,
                        ProductName = log.ProductName,
                        UPC = log.UPC,
                        Platform = log.Platform,
                        UniqueID = log.UniqueID,
                        SKU = log.SKU,
                        SalePrice = null,
                        Quantity = 1,
                        Category = log.Category,
                        Condition = log.Condition,
                        Location = "PEND",
                        dateTime = DateTime.Now,
                        TransactionType = "Scanned Product",
                        Status = log.Status,
                        Note = log.Note,
                        AddedByUserEmail = AddedByUserEmail
                    };
                    logsDAL.AddLog(dbContext, logNew);
                    return "SKU (" + SKU + ") Moved To PEND Location.";
                }
                else if (Pictures != null && Packing != null)
                {
                    return "SKU (" + SKU + ") has no Missing Info";
                }
                else
                {
                    return "SKU (" + SKU + ") Not found in Location (" + Location + ")";
                }
            }
            catch (Exception ex)
            {
                ApiLogs(APIName + "MissingImagesDimensionSKUMoveToPend", ex.Message, false);
                return ex.Message;
            }
        }

        [Route("GetParentList")]
        [HttpGet]
        public List<ItemsRelations> GetParentList(string Platform, string ProductName)
        {
            var WordsArray = ProductName.Split();
            string Items = "";
            for (int i = 0; i < 3; i++)
            {
                if (WordsArray[i] != null)
                {
                    Items += WordsArray[i] + " ";
                }
            }
            var ItemsRelations = dbContext.ItemsRelations.Where(x => x.Platform == Platform && x.ProductName.Contains(Items.TrimEnd())).ToList();

            return ItemsRelations;
        }

        [Route("UpdateMultipleUPCs")]
        [HttpGet]
        public string UpdateMultipleUPCs()
        {
            APIName += "UpdateMultipleUPCs";
            UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
            LogMessage = GetData;
            int SuccessCount = 0;
            var UpcList = dbContext.UPCScrapedData.Where(x => x.UPC.Contains("|")).ToList();
            foreach (var upc in UpcList)
            {
                try
                {
                    string OldUPC = upc.UPC;
                    string NewUPC = "";
                    var upcs = upc.UPC.Split("|");
                    bool IsLogUpdated = false;
                    foreach (var splittedupc in upcs)
                    {
                        try
                        {
                            if (splittedupc != null && IsLogUpdated == false)
                            {
                                GetLogsForScanningProductHelper objhelper = new GetLogsForScanningProductHelper
                                {
                                    Category = null,
                                    isForScrap = true,
                                    ScrapPartialData = null,
                                    UPC = splittedupc,
                                    ProductName = null,
                                    Condition = null
                                };
                                var result = uPCScrapedDataDAL.ScrapUPCData(objhelper, dbContext, "UpdateMultipleUPCs", LogMessage);
                                if (result != null && result.uPCFieldsData != null)
                                {
                                    SuccessCount++;
                                    NewUPC = splittedupc;
                                    List<TempMultipleUPCData> tempMultipleUPCDatas = new List<TempMultipleUPCData>();
                                    var logs = dbContext.Logs.Where(x => x.UPC == OldUPC || x.UPC.Contains(OldUPC) || x.UPC.Contains(NewUPC)).ToList();
                                    if (logs.Count > 0)
                                    {
                                        IsLogUpdated = true;
                                        var logsGroupByLocation = logs.GroupBy(x => x.Location).ToList();
                                        foreach (var Location in logsGroupByLocation)
                                        {
                                            var logsGroupBySKU = Location.GroupBy(x => x.SKU).ToList();
                                            foreach (var SKU in logsGroupBySKU)
                                            {
                                                var logsSum = logs.Where(x => x.SKU == SKU.Key && x.Location == Location.Key).Sum(x => x.Quantity);
                                                var log = SKU.FirstOrDefault();
                                                TempMultipleUPCData tempMultipleUPCData = new TempMultipleUPCData
                                                {
                                                    OldUPC = OldUPC,
                                                    NewUPC = NewUPC,
                                                    SKU = log.SKU,
                                                    ProductName = log.ProductName,
                                                    Location = Location.Key,
                                                    Quantity = (int)logsSum
                                                };
                                                tempMultipleUPCDatas.Add(tempMultipleUPCData);
                                            }
                                        }

                                        foreach (var item in logs)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var appNotifications = dbContext.AppNotifications.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (appNotifications != null)
                                    {
                                        foreach (var item in appNotifications)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var uPCScrapedData = dbContext.UPCScrapedData.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (uPCScrapedData.Count > 0)
                                    {
                                        foreach (var item in uPCScrapedData)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var uPCs = dbContext.UPCs.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (uPCs.Count > 0)
                                    {
                                        foreach (var item in uPCs)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var uPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (uPCFieldsData.Count > 0)
                                    {
                                        foreach (var item in uPCFieldsData)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var upcDuplicationData = dbContext.UpcDuplicationData.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (upcDuplicationData.Count > 0)
                                    {
                                        foreach (var item in upcDuplicationData)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var sKUs = dbContext.SKUs.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (sKUs.Count > 0)
                                    {
                                        foreach (var item in sKUs)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var scrappedProductDetail = dbContext.ScrappedProductDetail.Where(x => x.Upc.Contains(splittedupc)).ToList();
                                    if (scrappedProductDetail.Count > 0)
                                    {
                                        foreach (var item in scrappedProductDetail)
                                        {
                                            item.Upc = splittedupc;
                                        }
                                    }
                                    var scannedProductsLabels = dbContext.ScannedProductsLabels.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (scannedProductsLabels.Count > 0)
                                    {
                                        foreach (var item in scannedProductsLabels)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var salesOrderDetails = dbContext.SalesOrderDetails.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (salesOrderDetails.Count > 0)
                                    {
                                        foreach (var item in salesOrderDetails)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var reStockings = dbContext.ReStockings.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (reStockings.Count > 0)
                                    {
                                        foreach (var item in reStockings)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var products = dbContext.Products.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (products.Count > 0)
                                    {
                                        foreach (var item in products)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var pricing_DB = dbContext.Pricing_DB.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (pricing_DB.Count > 0)
                                    {
                                        foreach (var item in pricing_DB)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var manifestDB = dbContext.ManifestDB.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (manifestDB.Count > 0)
                                    {
                                        foreach (var item in manifestDB)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var ebaySales = dbContext.EbaySales.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (ebaySales.Count > 0)
                                    {
                                        foreach (var item in ebaySales)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var deletedLogs = dbContext.DeletedLogs.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (deletedLogs.Count > 0)
                                    {
                                        foreach (var item in deletedLogs)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    var controllers_Db = dbContext.Controllers_Db.Where(x => x.UPC.Contains(splittedupc)).ToList();
                                    if (controllers_Db.Count > 0)
                                    {
                                        foreach (var item in controllers_Db)
                                        {
                                            item.UPC = splittedupc;
                                        }
                                    }
                                    dbContext.TempMultipleUPCData.AddRange(tempMultipleUPCDatas);
                                    dbContext.SaveChanges();
                                    //if (IsLogUpdated)
                                    //{
                                    //    break;
                                    //}
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ApiLogs(APIName+ "/splittedupc", "UPC Not Updated: " + splittedupc + " " + ex.Message, false);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ApiLogs(APIName+ "/upc", "UPC Not Updated: " + upc + " " + ex.Message, false);
                }
            }
            UpcList = dbContext.UPCScrapedData.Where(x => x.UPC.Contains("|")).ToList();
            
            return "Data Updated of (" + SuccessCount + ") UPCs";
        }

        [Route("GetAllMissingImagesDimensionLocationsAndItemCount")]
        [HttpGet]
        public MissingLocationAndItem GetAllMissingImagesDimensionLocationsAndItemCount()
        {
            MissingLocationAndItem model = new MissingLocationAndItem();
            //var ItemDetailsList = dbContext.MissingImagesDimensionSKUByLocation.FromSql("GetAllMissingImagesDimensionSKUByLocation").ToList().GroupBy(x => x.Location).Count();
            var ItemDetailsList = dbContext.MissingImagesDimensionSKUByLocation.FromSql("GetAllMissingImagesDimensionItem").ToList();
            var LocationCount = ItemDetailsList.GroupBy(x=>x.Location).Count();
            var ItemCount= (int)ItemDetailsList.Sum(x => x.Quantity);
            model.LocationCount = LocationCount;
            model.ItemCount = ItemCount;
            return model;
        }

        [Route("MissingImagesDimensionSKUMoveToPendAndSkip")]
        [HttpPost]
        public string MissingImagesDimensionSKUMoveToPendAndSkip(string Location, string SKU, string AddedByUserEmail, bool SkipValue=false)
        {
            try
            {
                SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                var Pictures = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                var Packing = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                if (dbContext.Logs.Where(x => x.SKU == SKU && x.Location == "PEND").Sum(x => x.Quantity) > 0)
                {
                    return "SKU (" + SKU + ") Already in PEND Location.";
                }

                int? MaxLogId = dbContext.Logs.Max(x => x.LogId);
                var log = dbContext.Logs.Where(x => x.SKU == SKU && x.Location == Location).FirstOrDefault();

                if (SkipValue)
                {
                    var logNew = new Logs
                    {
                        LogId = MaxLogId + 1,
                        Print = log.Print,
                        ProductName = log.ProductName,
                        UPC = log.UPC,
                        Platform = log.Platform,
                        UniqueID = log.UniqueID,
                        SKU = log.SKU,
                        SalePrice = null,
                        Quantity = -1,
                        Category = log.Category,
                        Condition = log.Condition,
                        Location = log.Location,
                        dateTime = DateTime.Now,
                        TransactionType = "Missing Product",
                        Status = log.Status,
                        Note = log.Note,
                        AddedByUserEmail = AddedByUserEmail
                    };
                    logsDAL.AddLog(dbContext, logNew);

                    return "SKU (" + SKU + ") removed from Location.";
                }
                
                if (log != null && (Pictures == null || Packing == null))
                {
                    var logNew = new Logs
                    {
                        LogId = MaxLogId + 1,
                        Print = log.Print,
                        ProductName = log.ProductName,
                        UPC = log.UPC,
                        Platform = log.Platform,
                        UniqueID = log.UniqueID,
                        SKU = log.SKU,
                        SalePrice = null,
                        Quantity = -1,
                        Category = log.Category,
                        Condition = log.Condition,
                        Location = log.Location,
                        dateTime = DateTime.Now,
                        TransactionType = "Scanned Product",
                        Status = log.Status,
                        Note = log.Note,
                        AddedByUserEmail = AddedByUserEmail
                    };
                    logsDAL.AddLog(dbContext, logNew);

                    logNew = new Logs
                    {
                        LogId = MaxLogId + 2,
                        Print = log.Print,
                        ProductName = log.ProductName,
                        UPC = log.UPC,
                        Platform = log.Platform,
                        UniqueID = log.UniqueID,
                        SKU = log.SKU,
                        SalePrice = null,
                        Quantity = 1,
                        Category = log.Category,
                        Condition = log.Condition,
                        Location = "PEND",
                        dateTime = DateTime.Now,
                        TransactionType = "Scanned Product",
                        Status = log.Status,
                        Note = log.Note,
                        AddedByUserEmail = AddedByUserEmail
                    };
                    logsDAL.AddLog(dbContext, logNew);
                    return "SKU (" + SKU + ") Moved To PEND Location.";
                }
                else if (Pictures != null && Packing != null)
                {
                    return "SKU (" + SKU + ") has no Missing Info";
                }
                else
                {
                    return "SKU (" + SKU + ") Not found in Location (" + Location + ")";
                }
            }
            catch (Exception ex)
            {
                ApiLogs(APIName + "MissingImagesDimensionSKUMoveToPendAndSkip", ex.Message, false);
                return ex.Message;
            }
        }
    }
}
