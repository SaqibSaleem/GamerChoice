using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using static Sku_scanning_app.Models.DAL.RestockingDAL;
using static Sku_scanning_app.Models.Helpers.AppNotificationHelpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;

namespace Sku_scanning_app.Controllers
{
    [Route("api/Restockings")]
    [ApiController]
    [Obsolete]
    public class RestockingsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        private IHubContext<chathub> _HubContext;
        public static IHostingEnvironment _environment;
        public RestockingsController(ApplicationDbContext context, IHostingEnvironment environment, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _environment = environment;
            BaseUrl = _environment.WebRootPath;
            _HubContext = HubContext;
        }

        string APIName = "api/Restockings/";
        string LogMessage = "";
        readonly ReturnMessage returnMessage = new ReturnMessage();
        readonly ConstantHelpers constantHelpers = new ConstantHelpers();
        readonly RestockingDAL restockingDAL = new RestockingDAL();
        readonly AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
        readonly ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
        readonly NotificationDal notificationDal = new NotificationDal();
        eBaySalesOrdersDAL _eBaySalesOrdersDAL = new eBaySalesOrdersDAL();
        [Route("AddRestockings")]
        [HttpPost]
        public object AddRestockings(ReStockings reStockingObj)
        {
            try
            {
                if (reStockingObj.SKU != null)
                {
                    string sku_string = reStockingObj.SKU == null ? null : reStockingObj.SKU.ToString();
                    sku_string = constantHelpers.GetSevenDigitSkuString(sku_string);
                    reStockingObj.SKU = sku_string;
                }
                APIName = APIName + "AddRestockings";
                LogMessage = "Data Added Successfully.";

                var Id = restockingDAL.AddRestocking(reStockingObj, dbContext, APIName, LogMessage);
                //ApiLogs(APIName, LogMessage, true);
                return dbContext.ReStockings.Where(x => x.Id == Id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateRestockingById")]
        [HttpPost]
        public object UpdateRestockingById(ReStockings reStockingObj)
        {
            try
            {
                if (reStockingObj.SKU != null)
                {
                    string sku_string = reStockingObj.SKU == null ? null : reStockingObj.SKU.ToString();
                    sku_string = constantHelpers.GetSevenDigitSkuString(sku_string);
                    reStockingObj.SKU = sku_string;
                }

                APIName = APIName + "UpdateRestockingById";
                LogMessage = "Data Updated Successfully.";
                var reStocking = dbContext.ReStockings.Where(x => x.Id == reStockingObj.Id).FirstOrDefault();
                long Id = 0;
                if (reStocking != null)
                {
                    reStocking.SKU = reStockingObj.SKU ?? reStocking.SKU;
                    reStocking.UPC = reStockingObj.UPC ?? reStocking.UPC;
                    reStocking.ProductName = reStockingObj.ProductName ?? reStocking.ProductName;
                    reStocking.Condition = reStockingObj.Condition ?? reStocking.Condition;
                    reStocking.UniqueID = reStockingObj.UniqueID ?? reStocking.UniqueID;
                    reStocking.LogsKey = reStockingObj.LogsKey ?? reStocking.LogsKey;
                    reStocking.SkuImagesPending = reStockingObj.SkuImagesPending ?? reStocking.SkuImagesPending;
                    reStocking.DimensionPending = reStockingObj.DimensionPending ?? reStocking.DimensionPending;

                    dbContext.SaveChanges();
                    Id = reStockingObj.Id;
                }
                ApiLogs(APIName, LogMessage, true);
                return dbContext.ReStockings.Where(x => x.Id == Id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteRestockingById")]
        [HttpPost]
        public object DeleteRestockingById(ReStockings reStockingObj)
        {
            try
            {
                APIName = APIName + "DeleteRestockingById";
                LogMessage = "Data Deleted Successfully.";
                var reStocking = dbContext.ReStockings.Where(x => x.Id == reStockingObj.Id).OrderByDescending(x => x.AddedDateTime).FirstOrDefault();
                if (reStocking != null)
                {
                    var LogsData = dbContext.Logs.FromSqlRaw("Delete_Data_For_Restocking @p0", parameters: new object[] { reStocking.LogsKey }).ToList();



                    //var Log = dbContext.Logs.Where(x => x.LogId == reStocking.LogsKey && x.IsDeleted != true).FirstOrDefault();


                    //Logs LogLoc = new Logs();
                    //LogLoc.LogId = MaxLogID + 1;
                    //LogLoc.ProductName = Log.ProductName;
                    //dbContext.Logs.Add(Log);
                    //dbContext.SaveChanges();

                    //Log = dbContext.Logs.Where(x => x.LogId == reStocking.LogsKey && x.IsDeleted != true).FirstOrDefault();
                    //Log.Quantity = 1;
                    //Log.Location = "TEMP";
                    //Log.LogId = MaxLogID + 2;

                    //dbContext.Logs.Add(Log);
                    //dbContext.SaveChanges();


                    reStocking.IsProcessed = false;
                    reStocking.LogsKey = LogsData[0].LogId;
                    dbContext.SaveChanges();

                    returnMessage.Message = "Restocking and logs data reverted successfully";
                }
                else
                {
                    returnMessage.Message = "No record found";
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

        [Route("GetRestockings")]
        [HttpGet]
        public object GetRestockings()
        {
            try
            {
                APIName += "GetRestockings";
                LogMessage = "Data Retrieved Successfully.";
                ApiLogs(APIName, LogMessage, true);
                return dbContext.ReStockings.Where(x => x.SoftDelete == false).ToList();
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetRestockingsById")]
        [HttpGet]
        public object GetRestockingsById(long Id)
        {
            try
            {
                APIName = APIName + "GetRestockingsById";
                LogMessage = "Data Rerieved Successfully.";
                var Restocking = dbContext.ReStockings.Where(x => x.SoftDelete == false && x.Id == Id).FirstOrDefault();
                if (Restocking == null)
                {
                    returnMessage.Message = "No Record Exists for this Id.";
                    ApiLogs(APIName, returnMessage.Message, true);
                    return returnMessage;
                }
                else
                {
                    ApiLogs(APIName, LogMessage, true);
                    return Restocking;
                }
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetLocationWiseRestockingStats")]
        [HttpGet]
        public object GetLocationWiseRestockingStats(/*string Location*/)
        {
            try
            {
                APIName = APIName + "GetRestockingsById";
                LogMessage = "Data Rerieved Successfully.";
                var RestockingStats = dbContext.logs_ByLocation.FromSqlRaw("GET_RESTOCKING_LOG_SUMMARY").ToList();
                List<RestockingStatsHelper> RestockingStatsHelperList = new List<RestockingStatsHelper>();
                if (RestockingStats != null && RestockingStats.Count > 0)
                {
                    RestockingStats = RestockingStats.OrderBy(x => PadNumbers(x.Location)).ToList();
                    var location = RestockingStats[0].Location;
                    RestockingStatsHelper RestockingStatsHelperObj = new RestockingStatsHelper();
                    RestockingStatsHelperObj.Location = location;
                    RestockingStatsHelperObj.SKUs = new List<TempLog>();
                    foreach (var Restocking in RestockingStats)
                    {
                        if (RestockingStatsHelperObj.Location.Trim() != Restocking.Location.Trim())
                        {
                            RestockingStatsHelperList.Add(RestockingStatsHelperObj);
                            RestockingStatsHelperObj = new RestockingStatsHelper();
                            RestockingStatsHelperObj.Location = Restocking.Location;
                            RestockingStatsHelperObj.SKUs = new List<TempLog>();
                        }
                        var l = new TempLog();
                        l.Quantity = Restocking.Quantity;
                        l.SKU = Restocking.SKU;
                        RestockingStatsHelperObj.SKUs.Add(l);
                    }
                    RestockingStatsHelperList.Add(RestockingStatsHelperObj);
                }
                return RestockingStatsHelperList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateLogsAndRestockingsBySKU")]
        [HttpPost]
        public object UpdateLogsAndRestockingsBySKU(UpdateLogsAndRestockingsBySKU UpdateLogsAndRestockingsBySKUobj)
        {
            try
            {
                APIName += "UpdateLogsAndRestockingsBySKU";
                LogMessage = "Data Updated Successfully.";
                ResponseData responseData = new ResponseData();
                var GetCurrentLocation = "";
                if (UpdateLogsAndRestockingsBySKUobj.SKU != null)
                {
                    //string sku_string = UpdateLogsAndRestockingsBySKUobj.SKU?.ToString();
                    //sku_string = constantHelpers.GetSevenDigitSkuString(sku_string);
                    UpdateLogsAndRestockingsBySKUobj.SKU = constantHelpers.GetSevenDigitSkuString(UpdateLogsAndRestockingsBySKUobj.SKU);
                }

                // get first restocking entry where isProcessed is false, if exist then insert new entry in logs and update isprocessed to true 
                var restockingList = dbContext.ReStockings.Where(x => x.SKU == UpdateLogsAndRestockingsBySKUobj.SKU && x.SoftDelete == false).ToList();
                var restocking = restockingList.Where(x => x.IsProcessed == false && x.DimensionPending != true && x.SkuImagesPending != true).FirstOrDefault();
                if (restocking != null)
                {
                    var LocationData = dbContext.LogsForLocationRestocking.FromSqlRaw("Get_Location_For_Restocking @p0", parameters: new object[] { restocking.SKU }).ToList();
                    if (LocationData.Count > 0)
                    {
                        if (restocking == null)
                        {
                            restocking = restockingList.Where(x => x.IsProcessed == false && (x.DimensionPending == true || x.SkuImagesPending == true)).FirstOrDefault();
                        }

                        //if (restocking != null)
                        {
                            if (UpdateLogsAndRestockingsBySKUobj.ForceUpdate == true)
                            {
                                goto UpdateNormal;
                            }
                            else
                            {
                                var GetPendingLocationData = dbContext.LogsForLocationRestocking.FromSqlRaw("Sp_Get_Total_Quantity_For_Restocking_In_Pending @p0", parameters: new object[] { restocking.SKU }).ToList();
                                if (GetPendingLocationData.Count > 0)
                                {
                                    if (GetPendingLocationData[0].Quantity > 0)
                                    {
                                        goto UpdateNormal;
                                    }
                                }
                            }

                            var Pictures = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == UpdateLogsAndRestockingsBySKUobj.SKU).FirstOrDefault();
                            var Dimensions = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == UpdateLogsAndRestockingsBySKUobj.SKU).FirstOrDefault();

                            if (Dimensions == null)
                            {

                                var PackingPresets = dbContext.PackingPresets.FromSqlRaw("GET_PACKING_PRESETS_BY_SKU  @p0", parameters: new[] { UpdateLogsAndRestockingsBySKUobj.SKU }).ToList();
                                if (PackingPresets != null && PackingPresets.Count > 0)
                                {
                                    // Added by Talha
                                    string SkuPackageTypeEnum = null;
                                    if (PackingPresets[0].SkuPackingType == "PackageThickEnvelope")
                                    {
                                        SkuPackageTypeEnum = "PACKAGE_THICK_ENVELOPE";
                                    }
                                    var SkuPackingInfo = new Models.SkuPackingInfo
                                    {
                                        DateCreated = DateTime.Now,
                                        SkuPackageDepth = PackingPresets[0].SkuPackageDepth,
                                        SkuPackageLength = PackingPresets[0].SkuPackageLength,
                                        SkuPackageWidth = PackingPresets[0].SkuPackagewidth,
                                        SkuPackageType = PackingPresets[0].SkuPackingType,
                                        SkuShippingProfile = PackingPresets[0].SkuShippingProfile,
                                        SkuWeightMajor = PackingPresets[0].SkuWeightMajor,
                                        SkuWeightMinor = PackingPresets[0].SkuWeightMinor,
                                        SkuWeightUnit = PackingPresets[0].SkuWeightunit,
                                        SkuTitle = UpdateLogsAndRestockingsBySKUobj.SKU,
                                        Username = UpdateLogsAndRestockingsBySKUobj.Username,
                                        UserEmail = UpdateLogsAndRestockingsBySKUobj.UserEmail,
                                        SkuPackageTypeEnum = SkuPackageTypeEnum
                                    };
                                    dbContext.SkuPackingInfo.Add(SkuPackingInfo);
                                    dbContext.SaveChanges();
                                    Dimensions = SkuPackingInfo;

                                    // Comment by Talha
                                    #region Comment
                                    //if (PackingPresets.Count == 0)
                                    //{
                                    //    responseData.Code = 215;
                                    //    responseData.message = "No Dimension Found. \n" +
                                    //                           "No Preset Found for the category of this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")";
                                    //    responseData.data = null;
                                    //    goto ReturnResponseData;
                                    //}
                                    //else if (PackingPresets.Count == 1)
                                    //{
                                    //    string SkuPackageTypeEnum = null;
                                    //    if (PackingPresets[0].SkuPackingType == "PackageThickEnvelope")
                                    //    {
                                    //        SkuPackageTypeEnum = "PACKAGE_THICK_ENVELOPE";
                                    //    }
                                    //    var SkuPackingInfo = new Models.SkuPackingInfo
                                    //    {
                                    //        DateCreated = DateTime.Now,
                                    //        SkuPackageDepth = PackingPresets[0].SkuPackageDepth,
                                    //        SkuPackageLength = PackingPresets[0].SkuPackageLength,
                                    //        SkuPackageWidth = PackingPresets[0].SkuPackagewidth,
                                    //        SkuPackageType = PackingPresets[0].SkuPackingType,
                                    //        SkuShippingProfile = PackingPresets[0].SkuShippingProfile,
                                    //        SkuWeightMajor = PackingPresets[0].SkuWeightMajor,
                                    //        SkuWeightMinor = PackingPresets[0].SkuWeightMinor,
                                    //        SkuWeightUnit = PackingPresets[0].SkuWeightunit,
                                    //        SkuTitle = UpdateLogsAndRestockingsBySKUobj.SKU,
                                    //        Username = UpdateLogsAndRestockingsBySKUobj.Username,
                                    //        UserEmail = UpdateLogsAndRestockingsBySKUobj.UserEmail,
                                    //        SkuPackageTypeEnum = SkuPackageTypeEnum
                                    //    };
                                    //    dbContext.SkuPackingInfo.Add(SkuPackingInfo);
                                    //    dbContext.SaveChanges();
                                    //    Dimension = SkuPackingInfo;
                                    //}
                                    //else
                                    //{
                                    //    responseData.Code = 214;
                                    //    responseData.message = "No Dimension Found. \n" +
                                    //                           "Please Select a preset to add dimensions for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")";
                                    //    responseData.data = PackingPresets;
                                    //    goto ReturnResponseData;
                                    //}
                                    #endregion
                                }
                                else
                                {
                                    responseData.Code = 215;
                                    responseData.message = "No Dimension Found. \n" +
                                                           "No Preset Found for the category of this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")";
                                    responseData.data = null;
                                    goto ReturnResponseData;
                                }
                            }

                            if (restocking.SkuImagesPending == true || restocking.DimensionPending == true)
                            {
                                if (restocking.SkuImagesPending == true && Pictures == null && restocking.DimensionPending == true && Dimensions == null)
                                {
                                    responseData.Code = 404;
                                    responseData.message = "Images and dimensions are still pending for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")";
                                    responseData.data = null;
                                    goto ReturnResponseData;
                                }
                                if (restocking.SkuImagesPending == true && Pictures == null)
                                {
                                    responseData.Code = 404;
                                    responseData.message = "Images are still pending for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")";
                                    responseData.data = null;
                                    goto ReturnResponseData;
                                }
                                if (restocking.DimensionPending == true && Dimensions == null)
                                {
                                    responseData.Code = 404;
                                    responseData.message = "Dimensions are still pending for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")";
                                    responseData.data = null;
                                    goto ReturnResponseData;
                                }
                            }

                            var SkuImagesPending = restockingList.Any(x => x.SkuImagesPending == true);
                            var DimensionPending = restockingList.Any(x => x.DimensionPending == true);

                            if (Pictures == null && Dimensions == null)
                            {
                                if (DimensionPending == false && SkuImagesPending == false)
                                {
                                    responseData.Code = 213;
                                    responseData.message = "No images found. \n" +
                                                           "No dimensions found. \n" +
                                                           "Do you want to add pictures and dimensions for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")?";
                                    responseData.data = restocking.Id;
                                    goto ReturnResponseData;
                                }
                            }
                            if (Dimensions == null && DimensionPending == false)
                            {
                                responseData.Code = 212;
                                responseData.message = "No dimensions found \n" +
                                                       "Do you want to add dimensions for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")?";
                                responseData.data = restocking.Id;
                                goto ReturnResponseData;
                            }
                            if (Pictures == null && SkuImagesPending == false)
                            {
                                responseData.Code = 211;
                                responseData.message = "No images found. \n" +
                                                       "Do you want to add pictures for this SKU(" + UpdateLogsAndRestockingsBySKUobj.SKU + ")?";
                                responseData.data = restocking.Id;
                                goto ReturnResponseData;
                            }

                        UpdateNormal:
                            //var logs = dbContext.Logs.Where(x => x.Id == restocking.LogsKey && x.IsDeleted != true).FirstOrDefault();
                            var logs = dbContext.Logs.Where(x => x.SKU == UpdateLogsAndRestockingsBySKUobj.SKU && x.IsDeleted != true).FirstOrDefault();
                            var MaxLogID = dbContext.Logs.Select(x => x.LogId).Max();

                            var NewLogIDList = dbContext.ReStockings.Where(x => x.SKU == UpdateLogsAndRestockingsBySKUobj.SKU && x.IsProcessed == true && x.SoftDelete == false).Select(x => x.NewLogId).Distinct().ToList();
                            long? NewLogID = null;
                            if (NewLogIDList != null && NewLogIDList.Count > 0)
                            {
                                foreach (var id in NewLogIDList)
                                {
                                    var ID = dbContext.Logs.Where(x => x.Id == id && x.IsDeleted != true && x.Location == UpdateLogsAndRestockingsBySKUobj.Location).Select(x => x.Id).FirstOrDefault();
                                    if (ID != 0)
                                    {
                                        NewLogID = ID;
                                        goto AfterLoop;
                                    }
                                }
                            }
                        AfterLoop:
                            if (NewLogID == null) // add new entry
                            {
                                var UPCScrapedData = dbContext.UPCScrapedData.Where(x => x.UPC == restocking.UPC).FirstOrDefault();

                                var GetLocation = "";
                                if (LocationData.Count > 0)
                                {
                                    GetLocation = LocationData[0].Location;
                                }
                                GetCurrentLocation = GetLocation;
                                if (GetLocation == "TEMP")
                                {
                                    var CurrentLocation = "";
                                    if (CurrentLocation != null)
                                    {
                                        CurrentLocation = GetLocation;
                                    }
                                    else
                                    {
                                        CurrentLocation = "PEND";
                                    }
                                    var Templog = new Logs
                                    {
                                        LogId = MaxLogID + 1,
                                        //Print = restocking.Print,
                                        ProductName = restocking.ProductName,
                                        UPC = restocking.UPC,
                                        Platform = logs.Platform,
                                        UniqueID = restocking.UniqueID,
                                        SKU = restocking.SKU,
                                        //SalePrice = restocking.SalePrice,
                                        Quantity = -1,
                                        Category = UPCScrapedData.Category,
                                        Condition = restocking.Condition,
                                        Location = CurrentLocation,
                                        dateTime = DateTime.Now,
                                        TransactionType = "Scanned Product",
                                        Status = true,
                                        //Note = restocking.Note
                                    };
                                    dbContext.Logs.Add(Templog);
                                    dbContext.SaveChanges();

                                    MaxLogID = dbContext.Logs.Select(x => x.LogId).Max();
                                    var log = new Logs
                                    {
                                        LogId = MaxLogID + 1,
                                        Print = Templog.Print,
                                        ProductName = Templog.ProductName,
                                        UPC = Templog.UPC,
                                        Platform = Templog.Platform,
                                        UniqueID = Templog.UniqueID,
                                        SKU = Templog.SKU,
                                        SalePrice = Templog.SalePrice,
                                        Quantity = 1,
                                        Category = Templog.Category,
                                        Condition = Templog.Condition,
                                        Location = UpdateLogsAndRestockingsBySKUobj.Location.ToString(),
                                        dateTime = Templog.dateTime,
                                        TransactionType = Templog.TransactionType,
                                        Status = Templog.Status,
                                        Note = Templog.Note
                                    };
                                    dbContext.Logs.Add(log);
                                    dbContext.SaveChanges();
                                    NewLogID = log.Id;
                                }
                                else
                                {
                                    responseData.Code = 400;
                                    responseData.message = "Failed This Item does not exist in TEMP Location";
                                    responseData.data = null;
                                    ApiLogs(APIName, responseData.message, true);
                                    return responseData;
                                }

                                restocking.NewLogId = null;
                                restocking.LogsKey = MaxLogID + 1;
                                restocking.IsProcessed = true;
                                dbContext.SaveChanges();
                                responseData.Code = 200;
                                responseData.message = "Success";
                                responseData.data = restocking;
                                ApiLogs(APIName, responseData.message, true);
                                return responseData;
                            }
                            else
                            {
                                logs = dbContext.Logs.Where(x => x.Id == NewLogID && x.IsDeleted != true).FirstOrDefault();
                                if (logs != null)
                                {
                                    logs.Quantity += 1;
                                }
                                dbContext.SaveChanges();
                            }
                        }
                    //else
                    //{
                    //    responseData.Code = 404;
                    //    responseData.message = "All restockings are processed against this product.";
                    //    responseData.data = null;
                    //    returnMessage.Message = "All restockings are processed against this product.";
                    //    ApiLogs(APIName, returnMessage.Message, true);
                    //    return responseData;
                    //}

                    ReturnResponseData:
                        var PENDlogs = dbContext.Logs.Where(x => x.SKU == UpdateLogsAndRestockingsBySKUobj.SKU && x.IsDeleted != true).FirstOrDefault();
                        var PENDMaxLogID = dbContext.Logs.Select(x => x.LogId).Max();

                        var PENDNewLogIDList = dbContext.ReStockings.Where(x => x.SKU == UpdateLogsAndRestockingsBySKUobj.SKU && x.IsProcessed == true && x.SoftDelete == false).Select(x => x.NewLogId).Distinct().ToList();
                        long? PENDNewLogID = null;
                        if (PENDNewLogIDList != null && PENDNewLogIDList.Count > 0)
                        {
                            foreach (var id in PENDNewLogIDList)
                            {
                                var ID = dbContext.Logs.Where(x => x.Id == id && x.IsDeleted != true && x.Location == UpdateLogsAndRestockingsBySKUobj.Location).Select(x => x.Id).FirstOrDefault();
                                if (ID != 0)
                                {
                                    PENDNewLogID = ID;
                                    goto AfterLoopPEND;
                                }
                            }
                        }
                    AfterLoopPEND:
                        if (PENDNewLogID == null) // add new entry
                        {
                            var GetTotalQuantity = dbContext.LogsForLocationRestocking.FromSqlRaw("Sp_Get_Total_Quantity_For_Restocking @p0", parameters: new object[] { restocking.SKU }).ToList();
                            if (GetTotalQuantity[0].Quantity > 0)
                            {

                                var UPCScrapedData = dbContext.UPCScrapedData.Where(x => x.UPC == restocking.UPC).FirstOrDefault();
                                var Templog = new Logs
                                {
                                    LogId = PENDMaxLogID + 1,
                                    //Print = restocking.Print,
                                    ProductName = restocking.ProductName,
                                    UPC = restocking.UPC,
                                    Platform = PENDlogs.Platform,
                                    UniqueID = restocking.UniqueID,
                                    SKU = restocking.SKU,
                                    //SalePrice = restocking.SalePrice,
                                    Quantity = -1,
                                    Category = UPCScrapedData.Category,
                                    Condition = restocking.Condition,
                                    Location = "TEMP",
                                    dateTime = DateTime.Now,
                                    TransactionType = "Scanned Product",
                                    Status = true,
                                    //Note = restocking.Note
                                };
                                dbContext.Logs.Add(Templog);
                                dbContext.SaveChanges();

                                PENDMaxLogID = dbContext.Logs.Select(x => x.LogId).Max();
                                var log = new Logs
                                {
                                    LogId = PENDMaxLogID + 1,
                                    Print = Templog.Print,
                                    ProductName = Templog.ProductName,
                                    UPC = Templog.UPC,
                                    Platform = Templog.Platform,
                                    UniqueID = Templog.UniqueID,
                                    SKU = Templog.SKU,
                                    SalePrice = Templog.SalePrice,
                                    Quantity = 1,
                                    Category = Templog.Category,
                                    Condition = Templog.Condition,
                                    Location = "PEND",
                                    dateTime = Templog.dateTime,
                                    TransactionType = Templog.TransactionType,
                                    Status = Templog.Status,
                                    Note = Templog.Note
                                };
                                dbContext.Logs.Add(log);
                                dbContext.SaveChanges();
                                PENDNewLogID = log.Id;
                            }
                            else
                            {
                                responseData.Code = 400;
                                responseData.message = "Failed This Item does not exist in TEMP Location";
                                responseData.data = null;
                                ApiLogs(APIName, responseData.message, true);
                                return responseData;
                            }
                        }
                        else
                        {
                            PENDlogs = dbContext.Logs.Where(x => x.Id == PENDNewLogID && x.IsDeleted != true).FirstOrDefault();
                            if (PENDlogs != null)
                            {
                                PENDlogs.Quantity += 1;
                            }
                            dbContext.SaveChanges();
                        }
                        ApiLogs(APIName, responseData.message, true);
                        return responseData;
                    }
                    else
                    {
                        responseData.Code = 400;
                        responseData.message = "Failed This Item does not exist in TEMP Location";
                        responseData.data = null;
                        ApiLogs(APIName, responseData.message, true);
                        return responseData;
                    }
                }
                else
                {
                    responseData.Code = 400;
                    responseData.message = "Failed This Item does not exist in TEMP Location";
                    responseData.data = null;
                    return responseData;
                }
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [HttpGet]
        [Route("CheckSkuImagesAndDimensionsBySKU")]
        public object CheckSkuImagesAndDimensionsBySKU(string Sku)
        {
            try
            {
                APIName = APIName + "CheckSkuImagesAndDimensionsBySKU";
                LogMessage = "Data Retrieved Successfully";

                var CapturePictureSKUsList = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == Sku).FirstOrDefault();
                var SkuPackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == Sku).FirstOrDefault();
                if (CapturePictureSKUsList == null && SkuPackingInfo == null)
                {
                    returnMessage.code = 212;
                    returnMessage.Message = "Images and dimension are missing for SKU(" + Sku + ").";
                }
                else if (CapturePictureSKUsList == null && SkuPackingInfo != null)
                {
                    returnMessage.code = 213;
                    returnMessage.Message = "Images are missing for SKU(" + Sku + ").";
                }
                else if (CapturePictureSKUsList != null && SkuPackingInfo == null)
                {
                    returnMessage.code = 214;
                    returnMessage.Message = "Dimensions are missing for SKU(" + Sku + ").";
                }
                else if (CapturePictureSKUsList != null && SkuPackingInfo != null)
                {
                    returnMessage.code = 200;
                    returnMessage.Message = "";
                }
                ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        /// <summary>
        /// Get Data for eBay Restocking
        /// </summary>
        /// <param name="logDetailFilters"></param>
        /// <returns>List GET_EBAY_RESTOCKINGS_DATA_Result</returns>
        [HttpPost]
        [Route("GetDataForEbayRestocking")]
        public List<GET_EBAY_RESTOCKINGS_DATA_Result> GetDataForEbayRestocking(LogDetailFilters logDetailFilters)
        {
            try
            {
                APIName += "GetDataForEbayRestocking";
                List<GET_EBAY_RESTOCKINGS_DATA_Result> UniqueSKUList = new List<GET_EBAY_RESTOCKINGS_DATA_Result>();
                var GET_EBAY_RESTOCKINGS_DATA_Result = dbContext.GET_EBAY_RESTOCKINGS_DATA_Result.FromSqlRaw("GET_EBAY_RESTOCKINGS_DATA @p0,@p1,@p2,@p3,@p4,@p5,@p6", parameters: new object[] { logDetailFilters.SearchQuery, logDetailFilters.Condition, logDetailFilters.Category, logDetailFilters.IsExcludeWarehouseQuantity, logDetailFilters.PageNumber, logDetailFilters.PageSize, null }).ToList();
                var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();

                string negativeWordsList = "";
                foreach (var negativeWord in negativeWords)
                {
                    negativeWordsList += "+-" + negativeWord;
                }
                var eBayStores = constantHelpers.GetAllEbayStores();
                foreach (var Store in eBayStores)
                {
                    var DataByStore = GET_EBAY_RESTOCKINGS_DATA_Result.Where(x => x.Store == Store.StoreName).ToList();
                    foreach (var item in DataByStore)
                    {
                        if (!UniqueSKUList.Where(x => x.SKU == item.SKU).Any())
                        {
                            item.MaximumEbayQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, item.WareHouseQuantity, dbContext);
                            if (logDetailFilters.IsExludedNegativeWords == true)
                            {
                                item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                                item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                            }
                            else
                            {
                                item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, null);
                                item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                            }
                            UniqueSKUList.Add(item);
                        }
                    }
                }
                int Count = UniqueSKUList.Count;
                foreach (var item in UniqueSKUList)
                {
                    item.TotalCount = Count;
                }
                return UniqueSKUList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return new List<GET_EBAY_RESTOCKINGS_DATA_Result>();
            }
        }

        /// <summary>
        /// Restocking from Warehouse on all eBay Stores
        /// </summary>
        /// <param name="logDetailFilters"></param>
        /// <returns>List BulkRestockingQuantityUpdate</returns>
        [HttpPost]
        [Route("BulkReviseEbayActiveListingItemOld")]
        public List<BulkRestockingQuantityUpdate> BulkReviseEbayActiveListingItemOld(LogDetailFilters logDetailFilters)
        {
            try
            {
                APIName += "BulkReviseEbayActiveListingItem";
                LogMessage = "Data Retrieved Successfully";
                int FailureCount = 0;
                string FailureLogId = "";
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                List<FixedPriceItemObj> fixedPriceItemObjList = new List<FixedPriceItemObj>();

                List<BulkRestockingQuantityUpdate> list = new List<BulkRestockingQuantityUpdate>();
                var EbayStores = constantHelpers.GetAllEbayStores();
                var GET_EBAY_RESTOCKINGS_DATA_ResultForAllStores = dbContext.GET_EBAY_RESTOCKINGS_DATA_Result.FromSqlRaw("GET_EBAY_RESTOCKINGS_DATA @p0,@p1,@p2,@p3,@p4,@p5", parameters: new object[] { logDetailFilters.SearchQuery, logDetailFilters.Condition, logDetailFilters.Category, logDetailFilters.IsExcludeWarehouseQuantity, logDetailFilters.PageNumber, 500 }).ToList();
                Guid TransactionId = Guid.NewGuid();
                foreach (var store in EbayStores)
                {
                    try
                    {
                        var GET_EBAY_RESTOCKINGS_DATA_Result = GET_EBAY_RESTOCKINGS_DATA_ResultForAllStores.Where(x => x.Store == store.StoreName).ToList();
                        Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                        List<float?> NewPrice_List = new List<float?>();
                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
                        {
                            requests = new List<UpdatePriceQuantityRequest>()
                        };

                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequestZero = new BulkUpdatePriceQuantityRequest
                        {
                            requests = new List<UpdatePriceQuantityRequest>()
                        };
                        List<ActiveListingLogs> ListactiveListingLogs = new List<ActiveListingLogs>();
                        foreach (var item in GET_EBAY_RESTOCKINGS_DATA_Result)
                        {
                            try
                            {
                                //if (item.SKU == "0013749")
                                {
                                    var ReadyItem = readyItemsListingDAL.ListedItemsList(dbContext, item.SKU).Where(x => x.StoreName == store.StoreName).FirstOrDefault();
                                    if (ReadyItem != null)
                                    {
                                        FixedPriceItemObj fixedPriceItemObj = new FixedPriceItemObj
                                        {
                                            SKU = item.SKU,
                                            Quantity = (int)ReadyItem.WareHouseQuantity,
                                            SkuWeightMinor = Convert.ToDouble(ReadyItem.SkuWeightMinor),
                                            SkuWeightMajor = Convert.ToDouble(ReadyItem.SkuWeightMajor),
                                            Title = ReadyItem.ProductName,
                                            UPC = ReadyItem.UPC,
                                            Condition = ReadyItem.Condition,
                                            CategoryID = (int)ReadyItem.CategoryId,
                                            Category = ReadyItem.Category,
                                            StoreName = store.StoreName,
                                            Start_Price = (double)item.CurrentPrice
                                        };
                                        var createInventoryItemRequest = _eBayAPIsHelper.CreateInventoryObj(fixedPriceItemObj, dbContext, store.StoreName);
                                        if (createInventoryItemRequest != null)
                                        {
                                            BulkCreateInventoryItemRequest bulkCreateInventoryItemRequest = new BulkCreateInventoryItemRequest
                                            {
                                                createInventoryItemRequests = new List<CreateInventoryItemRequest>
                                                {
                                                    createInventoryItemRequest
                                                }
                                            };
                                            int QuantityToUpdate = Convert.ToInt32(bulkCreateInventoryItemRequest.createInventoryItemRequests[0].availability.shipToLocationAvailability.quantity);
                                            bulkCreateInventoryItemRequest.createInventoryItemRequests[0].availability.shipToLocationAvailability.quantity = "0";
                                            var bulkCreateOrUpdateInventoryItemZero = _eBayAPIsHelper.BulkCreateOrUpdateInventoryItem(bulkCreateInventoryItemRequest, dbContext, store.AccessToken);

                                            bulkCreateInventoryItemRequest.createInventoryItemRequests[0].availability.shipToLocationAvailability.quantity = QuantityToUpdate.ToString();

                                            var bulkCreateOrUpdateInventoryItem = _eBayAPIsHelper.BulkCreateOrUpdateInventoryItem(bulkCreateInventoryItemRequest, dbContext, store.AccessToken);

                                            if (bulkCreateOrUpdateInventoryItem.responses != null)
                                            {
                                                BulkCreateOfferRequest bulkCreateOfferRequest = new BulkCreateOfferRequest
                                                {
                                                    createOfferRequests = new List<CreateOfferRequest>()
                                                };
                                                if (bulkCreateOrUpdateInventoryItem.responses[0].statusCode == 200)
                                                {
                                                    item.MaximumEbayQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, item.WareHouseQuantity, dbContext);

                                                    UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
                                                    {
                                                        sku = item.SKU,
                                                        offers = new Offer
                                                        {
                                                            ProductName = item.ProductName,
                                                            UPC = item.UPC,
                                                            Category = item.Category,
                                                            Condition = item.Condition,
                                                            offerId = item.OfferId,
                                                            ItemId = item.ItemId,
                                                            OldQuantityAvailable = (int?)item.QuantityAvailable,
                                                            availableQuantity = item.MaximumEbayQuantity.ToString(),
                                                            price = new Price
                                                            {
                                                                currency = Currency,
                                                                value = item.CurrentPrice.ToString(),
                                                            }
                                                        }
                                                    };
                                                    bulkUpdatePriceQuantityRequest.requests.Add(updatePriceQuantityRequests);

                                                    UpdatePriceQuantityRequest updatePriceQuantityRequestsZero = new UpdatePriceQuantityRequest
                                                    {
                                                        sku = item.SKU,
                                                        offers = new Offer
                                                        {
                                                            ProductName = item.ProductName,
                                                            UPC = item.UPC,
                                                            Category = item.Category,
                                                            Condition = item.Condition,
                                                            offerId = item.OfferId,
                                                            ItemId = item.ItemId,
                                                            OldQuantityAvailable = 0,
                                                            availableQuantity = "0",
                                                            price = new Price
                                                            {
                                                                currency = Currency,
                                                                value = item.CurrentPrice.ToString(),
                                                            }
                                                        }
                                                    };
                                                    bulkUpdatePriceQuantityRequestZero.requests.Add(updatePriceQuantityRequestsZero);

                                                    //CreateOfferRequest createOfferRequest = new CreateOfferRequest
                                                    //{
                                                    //    pricingSummary = new Pricingsummary
                                                    //    {
                                                    //        price = new Price
                                                    //        {
                                                    //            value = fixedPriceItemObj.Start_Price.ToString()
                                                    //        }
                                                    //    },
                                                    //    sku = fixedPriceItemObj.SKU,
                                                    //    availableQuantity = bulkCreateInventoryItemRequest.createInventoryItemRequests[0].availability.shipToLocationAvailability.quantity,
                                                    //    categoryId = fixedPriceItemObj.CategoryID.ToString(),
                                                    //    Condition = fixedPriceItemObj.Condition,
                                                    //    Category = fixedPriceItemObj.Category,
                                                    //    ProductName = fixedPriceItemObj.Title,
                                                    //    listingPolicies = new Listingpolicies
                                                    //    {
                                                    //        fulfillmentPolicyId = _eBayAPIsHelper.GetFulfillmentPolicyByName(ReadyItem.SkuShippingProfile, store.AccessToken).fulfillmentPolicyId
                                                    //    },
                                                    //    listingDescription = readyItemsListingDAL.ListingHtml(fixedPriceItemObj.CategoryID, fixedPriceItemObj.Condition, fixedPriceItemObj.Category, fixedPriceItemObj.Title, fixedPriceItemObj.SKU, dbContext, store.StoreName)
                                                    //};
                                                    //var ActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == fixedPriceItemObj.SKU).FirstOrDefault();
                                                    //var res = _eBayAPIsHelper.UpdateOffer(createOfferRequest, store.AccessToken, ActiveListing.OfferId);

                                                }
                                                else
                                                {
                                                    FailureCount++;
                                                    if (bulkCreateOrUpdateInventoryItem.responses[0].errors != null)
                                                    {
                                                        if (bulkCreateOrUpdateInventoryItem.responses[0].errors.Any(x => x.errorId == 25019 && x.message.Contains("ending in 12 hours")))
                                                        {
                                                            _eBayAPIsHelper.DeleteInventoryItem(bulkCreateInventoryItemRequest.createInventoryItemRequests[0].sku, store.AccessToken);
                                                            RestockingRelistedItems restockingRelistedItems = new RestockingRelistedItems
                                                            {
                                                                SKU = fixedPriceItemObj.SKU,
                                                                Quantity = fixedPriceItemObj.Quantity,
                                                                Price = fixedPriceItemObj.Start_Price,
                                                                ErrorCode = bulkCreateOrUpdateInventoryItem.responses[0].errors[0].errorId.ToString(),
                                                                ErrorMessage = bulkCreateOrUpdateInventoryItem.responses[0].errors[0].message,
                                                                AddedDateTime = DateTime.Now
                                                            };

                                                            var eF_Active_ListingDate = dbContext.EF_Active_ListingDate.Where(x => x.SKU == fixedPriceItemObj.SKU && x.Store == store.StoreName).FirstOrDefault();
                                                            var eF_Active_Listings = dbContext.EF_Active_Listings.Where(x => x.SKU == fixedPriceItemObj.SKU && x.Store == store.StoreName).FirstOrDefault();
                                                            dbContext.Remove(eF_Active_ListingDate);
                                                            dbContext.Remove(eF_Active_Listings);
                                                            dbContext.RestockingRelistedItems.Add(restockingRelistedItems);
                                                            dbContext.SaveChanges();
                                                            fixedPriceItemObjList.Add(fixedPriceItemObj);

                                                            ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                            {
                                                                SKU = item.SKU,
                                                                ShortError = "Item Removed and Added for Relisting.",
                                                                LongError = bulkCreateOrUpdateInventoryItem.responses[0].errors.Where(x => x.errorId == 25019).Select(x => x.message).FirstOrDefault(),
                                                                ErrorCode = "25019",
                                                                AddedDateTime = DateTime.Now,
                                                                Quantity = 0,
                                                                StoreName = store.StoreName
                                                            };
                                                            dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                            dbContext.SaveChanges();
                                                            FailureLogId += ActiveListingLogsObj.Id + ",";
                                                            ListactiveListingLogs.Add(ActiveListingLogsObj);
                                                        }
                                                        else
                                                        {
                                                            foreach (var e in bulkCreateOrUpdateInventoryItem.responses[0].errors)
                                                            {
                                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                                {
                                                                    SKU = item.SKU,
                                                                    ShortError = e.message,
                                                                    LongError = e.message,
                                                                    ErrorCode = e.errorId.ToString(),
                                                                    AddedDateTime = DateTime.Now,
                                                                    Quantity = 0,
                                                                    StoreName = store.StoreName
                                                                };
                                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                                dbContext.SaveChanges();
                                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            ApiLogs("eBayAPIsHelper.CreateInventoryObj", "SKU: " + item.SKU, false);
                                        }
                                    }
                                    else
                                    {
                                        FailureCount++;
                                        var CheckMissingDataResult = dbContext.CheckMissingDataResult.FromSqlRaw("sp_CheckMissingDataBySKU @p0", parameters: new object[] { item.SKU }).ToList();
                                        if (CheckMissingDataResult.Count > 0)
                                        {
                                            string ProductName = dbContext.Logs.Where(x => x.SKU == item.SKU).OrderByDescending(x => x.Id).Select(x => x.ProductName).FirstOrDefault();
                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].LogId))
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = item.SKU,
                                                    ProductName = ProductName,
                                                    ShortError = "Missing Quantity",
                                                    LongError = "Missing Quantity",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                dbContext.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                            }
                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].FinalPrice) || CheckMissingDataResult[0].FinalPrice == "0")
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = item.SKU,
                                                    ProductName = ProductName,
                                                    ShortError = "Missing Price",
                                                    LongError = "Missing Price",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                dbContext.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                            }
                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].FieldValues))
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = item.SKU,
                                                    ProductName = ProductName,
                                                    ShortError = "Missing Specs",
                                                    LongError = "Missing Specs",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                dbContext.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                            }
                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].Images))
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = item.SKU,
                                                    ProductName = ProductName,
                                                    ShortError = "Missing Images",
                                                    LongError = "Missing Images",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                dbContext.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                            }
                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].SkuTitle))
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = item.SKU,
                                                    ProductName = ProductName,
                                                    ShortError = "Missing Packing Info",
                                                    LongError = "Missing Packing Info",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                dbContext.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                            }
                                        }
                                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { item.UPC }).ToList();
                                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                        {
                                            if (UPCScraped_Data[0].CategorySpecifics == null)
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = item.SKU,
                                                    ProductName = item.ProductName,
                                                    ShortError = "Missing Category Specifics",
                                                    LongError = "Missing Category Specifics",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                dbContext.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ApiLogs(APIName + "/GET_EBAY_RESTOCKINGS_DATA_Result Loop", ex.ToString(), false);
                            }
                        }

                        if (bulkUpdatePriceQuantityRequest.requests.Count > 0)
                        {
                            var responseZero = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequestZero, store.AccessToken);
                            var response = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequest, store.AccessToken);
                            foreach (var a in response)
                            {
                                if (a.responses.Count > 0)
                                {
                                    foreach (var respons in a.responses)
                                    {
                                        if (respons.statusCode == 200)
                                        {
                                            BulkRestockingQuantityUpdate obj = new BulkRestockingQuantityUpdate();
                                            var item = bulkUpdatePriceQuantityRequest.requests.Where(x => x.offers.offerId == respons.offerId).FirstOrDefault();
                                            pricing_Db_DAL.UpdateActiveListingItems(item.offers.ItemId, Convert.ToDouble(item.offers.price.value), Convert.ToInt32(item.offers.availableQuantity), dbContext, APIName, logDetailFilters.AddedByUserEmail, store.StoreName);
                                            obj.category = item.offers.Category;
                                            obj.productName = item.offers.ProductName;
                                            obj.upc = item.offers.UPC;
                                            obj.sku = item.sku;
                                            obj.condition = item.offers.Condition;
                                            obj.quantity = Convert.ToInt32(item.offers.availableQuantity);
                                            obj.oldQuantity = item.offers.OldQuantityAvailable;
                                            obj.StoreName = store.StoreName;
                                            list.Add(obj);
                                            NewPrice_List.Add((float)Convert.ToDouble(item.offers.price.value));
                                            ApiLogs("bulkreviseebayactivelistingitem", item.sku, true);
                                        }
                                        else
                                        {
                                            FailureCount++;
                                            if (respons.errors != null)
                                            {
                                                foreach (var e in respons.errors)
                                                {
                                                    if (e.errorId == "25604" && e.message.Contains("Offer not found"))
                                                    {
                                                        var ActiveItem = dbContext.EF_Active_Listings.Where(x => x.OfferId == respons.offerId).FirstOrDefault();
                                                        _eBayAPIsHelper.DeleteInventoryItem(ActiveItem.SKU, store.AccessToken);
                                                        var ActiveItemDate = dbContext.EF_Active_ListingDate.Where(x => x.SKU == ActiveItem.SKU && x.Store == ActiveItem.Store).FirstOrDefault();
                                                        dbContext.EF_Active_Listings.Remove(ActiveItem);
                                                        dbContext.EF_Active_ListingDate.Remove(ActiveItemDate);
                                                        dbContext.SaveChanges();
                                                    }
                                                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                    {
                                                        SKU = respons.sku,
                                                        ShortError = e.message,
                                                        LongError = e.message,
                                                        ErrorCode = e.errorId.ToString(),
                                                        AddedDateTime = DateTime.Now,
                                                        Quantity = 0,
                                                        StoreName = store.StoreName
                                                    };
                                                    dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                    dbContext.SaveChanges();
                                                    FailureLogId += ActiveListingLogsObj.Id + ",";
                                                    ListactiveListingLogs.Add(ActiveListingLogsObj);
                                                }
                                            }
                                            ApiLogs("bulkreviseebayactivelistingitem", respons.sku, false);
                                        }
                                    }
                                }
                            }
                        }
                        if (fixedPriceItemObjList.Count > 0)
                        {
                            ReadyItemsListingController readyItemsListingController = new ReadyItemsListingController(dbContext, _environment, _HubContext);
                            readyItemsListingController.AddItemEbayListingInv(fixedPriceItemObjList, true);
                        }
                        if (list.Count > 0)
                        {
                            for (int i = 0; i < list.Count; i++)
                            {
                                float? OldPrice = null;
                                var pricing_DB = dbContext.Pricing_DB.Where(x => x.SKU == list[i].sku).ToList();
                                if (pricing_DB.Count > 0)
                                {
                                    if (pricing_DB.Count > 1)
                                    {
                                        OldPrice = pricing_DB.OrderByDescending(x => x.Id).Skip(1).Take(1).Select(x => x.FinalPrice).FirstOrDefault();
                                    }
                                    else
                                    {
                                        OldPrice = pricing_DB.Select(x => x.FinalPrice).FirstOrDefault();
                                    }
                                }
                                NotificationHelper notificationHelper = new NotificationHelper
                                {
                                    NewPrice = NewPrice_List[i],
                                    OldPrice = OldPrice,
                                    OldQuantity = list[i].oldQuantity,
                                    NewQuantity = list[i].quantity,
                                    SKU = list[i].sku,
                                    UPC = list[i].upc,
                                    ProductName = list[i].productName,
                                    Condition = list[i].condition,
                                    TransactionId = TransactionId,
                                    Description = "Quantity has been updated from " + list[i].oldQuantity + " to " + list[i].quantity,
                                    Action = "Quantity Update on ebay",
                                    Date = DateTime.Now.ToString(),
                                    AddedByUserEmail = logDetailFilters.AddedByUserEmail,
                                    IsSuccess = true,
                                    StoreName = store.StoreName
                                };
                                notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                            }
                        }
                        if (FailureCount > 0)
                        {
                            Notifications notifications = new Notifications
                            {
                                Detail = FailureCount + " item(s) could not Retocked.",
                                IsSeen = false,
                                status = "Failed",
                                IterationId = 0,
                                ActiveListingLogId = FailureLogId,
                                NotificationDate = DateTime.Now,
                                StoreName = store.StoreName
                            };
                            dbContext.Notifications.Add(notifications);
                            dbContext.SaveChanges();
                            foreach (var n in ListactiveListingLogs)
                            {
                                NotificationHelper notificationHelper = new NotificationHelper
                                {
                                    SKU = n.SKU,
                                    ProductName = n.ProductName,
                                    TransactionId = TransactionId,
                                    Description = n.LongError,
                                    Action = "Quantity Update on ebay Failed",
                                    Date = DateTime.Now.ToString(),
                                    AddedByUserEmail = logDetailFilters.AddedByUserEmail,
                                    IsSuccess = false,
                                    StoreName = store.StoreName
                                };
                                notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApiLogs(APIName, ex.ToString(), false);
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var ListBulkRestockingQuantityUpdate = new List<BulkRestockingQuantityUpdate>();
                return ListBulkRestockingQuantityUpdate;
            }
        }

        [HttpPost]
        [Route("BulkReviseEbayActiveListingItem")]
        public List<BulkRestockingQuantityUpdate> BulkReviseEbayActiveListingItem(LogDetailFilters logDetailFilters)
        {
            try
            {
                APIName += "BulkReviseEbayActiveListingItem";
                LogMessage = "Data Retrieved Successfully";
                int FailureCount = 0;
                string FailureLogId = "";
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                List<FixedPriceItemObj> fixedPriceItemObjList = new List<FixedPriceItemObj>();

                List<BulkRestockingQuantityUpdate> list = new List<BulkRestockingQuantityUpdate>();
                var EbayStores = constantHelpers.GetAllEbayStores();
                var GET_EBAY_RESTOCKINGS_DATA_ResultForAllStores = dbContext.GET_EBAY_RESTOCKINGS_DATA_Result.FromSqlRaw("GET_EBAY_RESTOCKINGS_DATA @p0,@p1,@p2,@p3,@p4,@p5", parameters: new object[] { logDetailFilters.SearchQuery, logDetailFilters.Condition, logDetailFilters.Category, logDetailFilters.IsExcludeWarehouseQuantity, logDetailFilters.PageNumber, 500 }).ToList();
                Guid TransactionId = Guid.NewGuid();
                foreach (var store in EbayStores)
                {
                    try
                    {
                        var GET_EBAY_RESTOCKINGS_DATA_Result = GET_EBAY_RESTOCKINGS_DATA_ResultForAllStores.Where(x => x.Store == store.StoreName).ToList();
                        Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                        List<float?> NewPrice_List = new List<float?>();
                        List<ActiveListingLogs> ListactiveListingLogs = new List<ActiveListingLogs>();
                        foreach (var Item in GET_EBAY_RESTOCKINGS_DATA_Result)
                        {
                            try
                            {
                                //if (Item.SKU == "0008757")
                                {
                                    Item.MaximumEbayQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, Item.WareHouseQuantity, dbContext);
                                    BulkRestockingQuantityUpdate obj = new BulkRestockingQuantityUpdate();
                                    var response = _eBayAPIsHelper.ReviseEbayActiveListingItem(Item.ItemId, null, Item.MaximumEbayQuantity, store.AccessToken);
                                    if (response.Contains("Success") == true || response.Contains("Warning"))
                                    {
                                        pricing_Db_DAL.UpdateActiveListingItems(Item.ItemId, Convert.ToDouble(Item.BuyItNowPrice), Convert.ToInt32(Item.MaximumEbayQuantity), dbContext, APIName, logDetailFilters.AddedByUserEmail, store.StoreName);
                                        obj.category = Item.Category;
                                        obj.productName = Item.ProductName;
                                        obj.upc = Item.UPC;
                                        obj.sku = Item.SKU;
                                        obj.condition = Item.Condition;
                                        obj.quantity = Item.MaximumEbayQuantity;
                                        obj.oldQuantity = (int)Item.QuantityAvailable;
                                        obj.StoreName = store.StoreName;
                                        list.Add(obj);
                                        NewPrice_List.Add((float)Convert.ToDouble(Item.BuyItNowPrice));
                                        ApiLogs("bulkreviseebayactivelistingitem", Item.SKU, true);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ApiLogs(APIName + "/GET_EBAY_RESTOCKINGS_DATA_Result Loop", ex.ToString(), false);
                            }
                        }

                        if (list.Count > 0)
                        {
                            for (int i = 0; i < list.Count; i++)
                            {
                                float? OldPrice = null;
                                var pricing_DB = dbContext.Pricing_DB.Where(x => x.SKU == list[i].sku).ToList();
                                if (pricing_DB.Count > 0)
                                {
                                    if (pricing_DB.Count > 1)
                                    {
                                        OldPrice = pricing_DB.OrderByDescending(x => x.Id).Skip(1).Take(1).Select(x => x.FinalPrice).FirstOrDefault();
                                    }
                                    else
                                    {
                                        OldPrice = pricing_DB.Select(x => x.FinalPrice).FirstOrDefault();
                                    }
                                }
                                NotificationHelper notificationHelper = new NotificationHelper
                                {
                                    NewPrice = NewPrice_List[i],
                                    OldPrice = OldPrice,
                                    OldQuantity = list[i].oldQuantity,
                                    NewQuantity = list[i].quantity,
                                    SKU = list[i].sku,
                                    UPC = list[i].upc,
                                    ProductName = list[i].productName,
                                    Condition = list[i].condition,
                                    TransactionId = TransactionId,
                                    Description = "Quantity has been updated from " + list[i].oldQuantity + " to " + list[i].quantity,
                                    Action = "Quantity Update on ebay",
                                    Date = DateTime.Now.ToString(),
                                    AddedByUserEmail = logDetailFilters.AddedByUserEmail,
                                    IsSuccess = true,
                                    StoreName = store.StoreName
                                };
                                notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                            }
                        }
                        if (FailureCount > 0)
                        {
                            Notifications notifications = new Notifications
                            {
                                Detail = FailureCount + " item(s) could not Retocked.",
                                IsSeen = false,
                                status = "Failed",
                                IterationId = 0,
                                ActiveListingLogId = FailureLogId,
                                NotificationDate = DateTime.Now
                            };
                            dbContext.Notifications.Add(notifications);
                            dbContext.SaveChanges();
                            foreach (var n in ListactiveListingLogs)
                            {
                                NotificationHelper notificationHelper = new NotificationHelper
                                {
                                    SKU = n.SKU,
                                    ProductName = n.ProductName,
                                    TransactionId = TransactionId,
                                    Description = n.LongError,
                                    Action = "Quantity Update on ebay Failed",
                                    Date = DateTime.Now.ToString(),
                                    AddedByUserEmail = logDetailFilters.AddedByUserEmail,
                                    IsSuccess = false,
                                };
                                notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApiLogs(APIName, ex.ToString(), false);
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var ListBulkRestockingQuantityUpdate = new List<BulkRestockingQuantityUpdate>();
                return ListBulkRestockingQuantityUpdate;
            }
        }

        [HttpGet]
        [Route("ListAllItemsOneBay")]
        public string ListAllItemsOneBay()
        {
            var Result = readyItemsListingDAL.ReadyItemsList(dbContext, null, false, "GamerChoice", true, false).Select(x => new FixedPriceItemObj
            {
                SKU = x.SKU
            }).ToList();
            ReadyItemsListingController readyItemsListingController = new ReadyItemsListingController(dbContext, _environment, _HubContext);
            readyItemsListingController.AddItemEbayListing(Result, "GamerChoice");
            return "Listing of (" + Result.Count() + ") Items on eBay has been started!";
        }

        #region Temp Functions for Restocking
        [Route("BulkReviseScrapedDataForScanningProduct")]
        [HttpPost]
        public object BulkReviseScrapedDataForScanningProduct()
        {
            try
            {
                List<string> UpcList = new List<string>
                {
                     "014633367058"
                };
                APIName += "GetLogsForScanningProduct";
                LogMessage = GetData;
                var Result = new List<UPCScrapedDataInfo>();
                foreach (var o in UpcList)
                {
                    try
                    {
                        GetLogsForScanningProductHelper Obj = new GetLogsForScanningProductHelper
                        {
                            Category = null,
                            isForScrap = false,
                            ScrapPartialData = true,
                            UPC = o,
                            ProductName = null,
                            Condition = null
                        };
                        UPCScrapedDataDAL dal = new UPCScrapedDataDAL();
                        var Result1 = dal.ScrapUPCData(Obj, dbContext, APIName, LogMessage);
                        UPCScrapedDataDAL objdal = new UPCScrapedDataDAL();
                        GetLogsForScanningProductHelper objhelper = new GetLogsForScanningProductHelper
                        {
                            Category = null,
                            isForScrap = true,
                            ScrapPartialData = false,
                            UPC = Result1.UPC,
                            ProductName = null,
                            Condition = null
                        };

                        if (Result1.uPCFieldsData == null)
                        {
                            var a = objdal.ScrapUPCData(objhelper, dbContext, APIName, LogMessage);
                            var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UniqueId == Result1.UniqueID && x.CategoryId == Result1.CategoryID).FirstOrDefault();
                            if (UPCFieldsData == null)
                            {
                                var FieldVal = "";
                                if (string.IsNullOrEmpty(a.uPCFieldsData.FieldValues))
                                {
                                    FieldVal = a.uPCFieldsData.FieldValues;
                                }
                                else
                                {
                                    FieldVal = null;
                                    ApiLogs(APIName, "Null_FieldValues against " + objhelper.UPC + " UPC", true);
                                }
                                UPCFieldsData objUPCFieldsData = new UPCFieldsData
                                {
                                    CategoryId = Convert.ToInt32(Result1.CategoryID),
                                    UPC = objhelper.UPC,
                                    FieldValues = FieldVal,
                                    IsScraped = true,
                                    UniqueId = Convert.ToInt32(Result1.UniqueID)
                                };
                                dbContext.UPCFieldsData.Add(objUPCFieldsData);
                                dbContext.SaveChanges();
                            }

                        }
                        else
                        {
                            var FieldVal = "";
                            if (!string.IsNullOrEmpty(Result1.uPCFieldsData.FieldValues))
                            {
                                FieldVal = Result1.uPCFieldsData.FieldValues;
                            }
                            else
                            {
                                FieldVal = null;
                                ApiLogs(APIName, "Null_FieldValues against " + objhelper.UPC + " UPC", true);
                            }
                            UPCFieldsData objUPCFieldsData = new UPCFieldsData
                            {
                                CategoryId = Convert.ToInt32(Result1.CategoryID),
                                UPC = objhelper.UPC,
                                FieldValues = FieldVal,
                                IsScraped = true,
                                UniqueId = Convert.ToInt32(Result1.UniqueID)
                            };
                            dbContext.UPCFieldsData.Add(objUPCFieldsData);
                            dbContext.SaveChanges();
                        }
                        ApiLogs(APIName, Result.ToString(), true);
                        Result.Add(Result1);
                    }
                    catch (Exception ex)
                    {
                        ApiLogs(APIName + "Failed", o, true);
                    }
                }

                return Result;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateExcessQuantityListedOnEbayInv")]
        [HttpGet]
        public bool UpdateExcessQuantityListedOnEbayInv()
        {
            try
            {
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                var token = _eBayAPIsHelper.RefreshEbayToken(RefreshToken);
                var ExcessQuantityListedOnEbayTotal = dbContext.ExcessQuantityListedOnEbay_Result.FromSqlRaw("GetExcessQuantityListedOnEbay").ToList();
                decimal NoOFCalls = Math.Ceiling(Convert.ToDecimal(ExcessQuantityListedOnEbayTotal.Count) / 25);
                int Skip = 0;
                for (int j = 0; j < NoOFCalls; j++)
                {
                    try
                    {
                        token = _eBayAPIsHelper.RefreshEbayToken(RefreshToken);
                        var ExcessQuantityListedOnEbay = new List<ExcessQuantityListedOnEbay_Result>();
                        BulkCreateInventoryItemRequest bulkCreateInventoryItemRequest = new BulkCreateInventoryItemRequest
                        {
                            createInventoryItemRequests = new List<CreateInventoryItemRequest>()
                        };
                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
                        {
                            requests = new List<UpdatePriceQuantityRequest>()
                        };
                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequestZero = new BulkUpdatePriceQuantityRequest
                        {
                            requests = new List<UpdatePriceQuantityRequest>()
                        };
                        ExcessQuantityListedOnEbay = ExcessQuantityListedOnEbayTotal.Skip(Skip).Take(25).ToList();
                        for (int i = 0; i < ExcessQuantityListedOnEbay.Count; i++)
                        {
                            try
                            {
                                if (ExcessQuantityListedOnEbay[i].Quantity > 0)
                                {
                                    ExcessQuantityListedOnEbay[i].Quantity = (int)automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, ExcessQuantityListedOnEbay[i].Quantity, dbContext);
                                }
                                var ReadyItem = readyItemsListingDAL.ListedItemsList(dbContext, ExcessQuantityListedOnEbay[i].SKU).FirstOrDefault();
                                if (ReadyItem != null)
                                {
                                    FixedPriceItemObj fixedPriceItemObj = new FixedPriceItemObj
                                    {
                                        SKU = ReadyItem.SKU,
                                        Quantity = (int)ReadyItem.WareHouseQuantity,
                                        SkuWeightMinor = Convert.ToDouble(ReadyItem.SkuWeightMinor),
                                        SkuWeightMajor = Convert.ToDouble(ReadyItem.SkuWeightMajor),
                                        Title = ReadyItem.ProductName,
                                        UPC = ReadyItem.UPC,
                                        Condition = ReadyItem.Condition,
                                        CategoryID = (int)ReadyItem.CategoryId,
                                        Category = ReadyItem.Category,
                                        Start_Price = (double)ReadyItem.FinalPrice
                                    };
                                    var createInventoryItemRequest = _eBayAPIsHelper.CreateInventoryObj(fixedPriceItemObj, dbContext, "");
                                    if (createInventoryItemRequest != null)
                                    {
                                        bulkCreateInventoryItemRequest.createInventoryItemRequests.Add(createInventoryItemRequest);
                                    }
                                    else
                                    {
                                        ApiLogs("eBayAPIsHelper.CreateInventoryObj", "SKU: " + ExcessQuantityListedOnEbay[i].SKU, false);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ApiLogs(APIName, "ExcessQuantityListedOnEbay: " + i + "--" + ex.ToString(), false);
                            }
                        }
                        if (bulkCreateInventoryItemRequest.createInventoryItemRequests.Count > 0)
                        {
                            var bulkCreateOrUpdateInventoryItem = _eBayAPIsHelper.BulkCreateOrUpdateInventoryItem(bulkCreateInventoryItemRequest, dbContext, token.access_token);

                            if (bulkCreateOrUpdateInventoryItem.responses != null)
                            {
                                int InventorySuccess = bulkCreateOrUpdateInventoryItem.responses.Where(x => x.statusCode == 200).Count();
                                BulkCreateOfferRequest bulkCreateOfferRequest = new BulkCreateOfferRequest
                                {
                                    createOfferRequests = new List<CreateOfferRequest>()
                                };
                                foreach (var response in bulkCreateOrUpdateInventoryItem.responses)
                                {
                                    try
                                    {
                                        if (response.statusCode == 200)
                                        {
                                            var excessQuantityListedOnEbay = ExcessQuantityListedOnEbay.Where(x => x.SKU == response.sku).FirstOrDefault();
                                            var inv = bulkCreateInventoryItemRequest.createInventoryItemRequests.Where(x => x.sku == response.sku).FirstOrDefault();
                                            UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
                                            {
                                                sku = excessQuantityListedOnEbay.SKU,
                                                offers = new Offer
                                                {
                                                    ProductName = inv.product.title,
                                                    UPC = inv.product.upc[0],
                                                    offerId = excessQuantityListedOnEbay.OfferId,
                                                    ItemId = excessQuantityListedOnEbay.ItemId,
                                                    availableQuantity = excessQuantityListedOnEbay.Quantity.ToString(),
                                                    price = new Price
                                                    {
                                                        currency = Currency,
                                                        value = null,
                                                    }
                                                }
                                            };
                                            bulkUpdatePriceQuantityRequest.requests.Add(updatePriceQuantityRequests);
                                            UpdatePriceQuantityRequest updatePriceQuantityRequestsZero = new UpdatePriceQuantityRequest
                                            {
                                                sku = excessQuantityListedOnEbay.SKU,
                                                offers = new Offer
                                                {
                                                    ProductName = inv.product.title,
                                                    UPC = inv.product.upc[0],
                                                    //Category = ReadyItemsList[0].Category,
                                                    //Condition = ReadyItemsList[0].Condition,
                                                    offerId = excessQuantityListedOnEbay.OfferId,
                                                    ItemId = excessQuantityListedOnEbay.ItemId,
                                                    availableQuantity = "0",
                                                    price = new Price
                                                    {
                                                        currency = Currency,
                                                        value = null,
                                                    }
                                                }
                                            };
                                            bulkUpdatePriceQuantityRequestZero.requests.Add(updatePriceQuantityRequestsZero);
                                        }
                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                }
                            }
                            if (bulkUpdatePriceQuantityRequest.requests.Count > 0)
                            {
                                var responseZero = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequestZero, token.access_token);
                                var response = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequest, token.access_token);
                                foreach (var a in response)
                                {
                                    if (a.responses.Count > 0)
                                    {
                                        foreach (var respons in a.responses)
                                        {
                                            if (respons.statusCode == 200)
                                            {
                                                ApiLogs("bulkreviseebayactivelistingitem", "SKU: " + respons.sku + " Weight & Quantity Updated Successfully", true);
                                                var efActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == respons.sku).FirstOrDefault();
                                                var createInventoryItemRequest = bulkCreateInventoryItemRequest.createInventoryItemRequests.Where(x => x.sku == respons.sku).FirstOrDefault();
                                                efActiveListing.Quantity = Convert.ToDouble(createInventoryItemRequest.availability.shipToLocationAvailability.quantity);
                                                efActiveListing.QuantityAvailable = Convert.ToDouble(createInventoryItemRequest.availability.shipToLocationAvailability.quantity);
                                                dbContext.SaveChanges();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApiLogs(APIName, "NoOFCalls: " + NoOFCalls + "--" + ex.ToString(), false);
                    }
                    Skip += 25;
                }


                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [Route("UpdateExcessQuantityListedOnEbay")]
        [HttpGet]
        public bool UpdateExcessQuantityListedOnEbay()
        {
            try
            {
                var Store = constantHelpers.GetAllEbayStores().FirstOrDefault();
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                var ExcessQuantityListedOnEbayTotal = dbContext.ExcessQuantityListedOnEbay_Result.FromSqlRaw("GetExcessQuantityListedOnEbay").ToList();
                decimal NoOFCalls = Math.Ceiling(Convert.ToDecimal(ExcessQuantityListedOnEbayTotal.Count) / 25);
                int Skip = 0;
                for (int j = 0; j < NoOFCalls; j++)
                {
                    try
                    {
                        var ExcessQuantityListedOnEbay = new List<ExcessQuantityListedOnEbay_Result>();

                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
                        {
                            requests = new List<UpdatePriceQuantityRequest>()
                        };

                        ExcessQuantityListedOnEbay = ExcessQuantityListedOnEbayTotal.Skip(Skip).Take(25).ToList();
                        for (int i = 0; i < ExcessQuantityListedOnEbay.Count; i++)
                        {
                            try
                            {
                                if (ExcessQuantityListedOnEbay[i].Quantity > 0)
                                {
                                    ExcessQuantityListedOnEbay[i].Quantity = (int)automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, ExcessQuantityListedOnEbay[i].Quantity, dbContext);
                                }
                                UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
                                {
                                    offers = new Offer
                                    {
                                        offerId = ExcessQuantityListedOnEbay[i].OfferId,
                                        ItemId = ExcessQuantityListedOnEbay[i].ItemId,
                                        availableQuantity = ExcessQuantityListedOnEbay[i].Quantity.ToString(),
                                        price = new Price
                                        {
                                            currency = Currency,
                                            value = null,
                                        }
                                    }
                                };
                                bulkUpdatePriceQuantityRequest.requests.Add(updatePriceQuantityRequests);
                            }
                            catch (Exception ex)
                            {
                                ApiLogs(APIName, "ExcessQuantityListedOnEbay: " + i + "--" + ex.ToString(), false);
                            }
                        }

                        if (bulkUpdatePriceQuantityRequest.requests.Count > 0)
                        {
                            var response = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequest, Store.AccessToken);
                            foreach (var a in response)
                            {
                                if (a.responses.Count > 0)
                                {
                                    foreach (var respons in a.responses)
                                    {
                                        if (respons.statusCode == 200)
                                        {
                                            ApiLogs("bulkreviseebayactivelistingitem", "SKU: " + respons.sku + " Weight & Quantity Updated Successfully", true);
                                            var efActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == respons.sku).FirstOrDefault();
                                            var UpdatePriceQuantityRequest = bulkUpdatePriceQuantityRequest.requests.Where(x => x.offers.offerId == respons.offerId).FirstOrDefault();
                                            efActiveListing.Quantity = Convert.ToDouble(UpdatePriceQuantityRequest.offers.availableQuantity);
                                            efActiveListing.QuantityAvailable = Convert.ToDouble(UpdatePriceQuantityRequest.offers.availableQuantity);
                                            dbContext.SaveChanges();
                                        }
                                        else
                                        {
                                            if (respons.errors != null)
                                            {
                                                foreach (var e in respons.errors)
                                                {
                                                    ApiLogs("bulkreviseebayactivelistingitem", "SKU: " + respons.sku + " Error: " + e.message, false);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApiLogs(APIName, "NoOFCalls: " + NoOFCalls + "--" + ex.ToString(), false);
                    }
                    Skip += 25;
                }
                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [HttpPost]
        [Route("UpdateNullPrices")]
        public string UpdateNullPrices()
        {
            var NullPrices = dbContext.Pricing_DB.Where(x => x.FinalPrice == null).ToList();
            var ActiveLsiting = dbContext.EF_Active_Listings.Where(x => NullPrices.Select(x => x.SKU).Contains(x.SKU)).ToList();
            foreach (var p in NullPrices)
            {
                if (ActiveLsiting.Where(x => x.SKU == p.SKU).Any())
                {
                    p.FinalPrice = (float?)ActiveLsiting.Where(x => x.SKU == p.SKU).Select(x => x.BuyItNowPrice).FirstOrDefault();
                }
            }
            dbContext.SaveChanges();
            return "Prices Updated";
        }
        #endregion

        [Route("DeleteWrongEntries")]
        [HttpGet]
        public void DeleteWrongEntries()
        {
            var GetWrongEntries = dbContext.GetWrongEntries.FromSqlRaw("GetWrongEntries").ToList();
            foreach (var item in GetWrongEntries)
            {
                var salesorder = dbContext.SalesOrderDetails.Where(x => x.EbaySalesId == item.Id).OrderBy(x => x.Id).ToList();
                var logs = dbContext.Logs.Where(x => x.EbaySalesId == item.Id).OrderBy(x => x.Id).ToList();

                var salesorderToDel = salesorder.Skip(item.eQuantity).ToList();
                var logsToDel = logs.Skip(item.eQuantity).ToList();
                foreach (var s in salesorderToDel)
                {
                    dbContext.SalesOrderDetails.Remove(s);
                    dbContext.SaveChanges();
                }
                foreach (var l in logsToDel)
                {
                    dbContext.Logs.Remove(l);
                    dbContext.SaveChanges();
                }
            }
        }

        [Route("DeleteLogsQuantityByLocationLessThanOne")]
        [HttpGet]
        public void DeleteLogsQuantityByLocationLessThanOne()
        {
            var logs = dbContext.GetLogsQuantityByLocationLessThanOne.FromSqlRaw("GetLogsQuantityByLocationLessThanOne").ToList();
            foreach (var item in logs)
            {
                var logsByLocation = dbContext.Logs.Where(x => x.SKU == item.SKU && x.Location == item.Location).OrderBy(x => x.Id).ToList();
                var Plogs = logsByLocation.Where(x => x.Quantity > 0).OrderBy(x => x.Id).ToList();
                var Nlogs = logsByLocation.Where(x => x.Quantity < 0).OrderByDescending(x => x.Id).ToList();
                int PQuantity = (int)Plogs.Sum(x => x.Quantity);
                int NQuantity = item.Quantity;

                foreach (var l in Nlogs)
                {
                    if ((int)l.Quantity >= NQuantity && NQuantity < 0)
                    {
                        NQuantity -= (int)l.Quantity;
                        dbContext.Logs.Remove(l);
                        dbContext.SaveChanges();
                    }
                    else if (NQuantity == 0)
                    {
                        break;
                    }
                }
            }
        }

        [Route("UpdatePickingLocations")]
        [HttpGet]
        public void UpdatePickingLocations()
        {
            eBaySalesOrdersDAL _eBaySalesOrdersDAL = new eBaySalesOrdersDAL();
            _eBaySalesOrdersDAL.UpdatePickingLocations(dbContext);
        }
    }
}