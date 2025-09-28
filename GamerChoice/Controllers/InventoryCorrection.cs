using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;

namespace Sku_scanning_app.Controllers
{
    [Route("api/InventoryCorrection")]
    [ApiController]
    [Obsolete]
    public class InventoryCorrection : ControllerBase
    {

        protected readonly ApplicationDbContext dbContext;

        public static IHostingEnvironment _environment;
        public InventoryCorrection(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/InventoryCorrection/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();
        ConstantHelpers constantHelpers = new ConstantHelpers();
        InventoryCorrectionDAL inventoryCorrectionDAL = new InventoryCorrectionDAL();
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();

        [Route("AddInventoryCorrection")]
        [HttpPost]
        public object AddInventoryCorrection(Models.Helper_InventoryCorrection obj)
        {
            try
            {
                APIName = APIName + "AddInventoryCorrection";
                LogMessage = AddData;


                //var Sku_string = obj.SKU == null ? null : obj.SKU.ToString();
                var Sku_string = obj.SKU?.ToString();
                Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);

                var logs = dbContext.Logs.Where(x => x.SKU == Sku_string && x.IsDeleted != true && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C")).FirstOrDefault();
                if (logs != null)
                {
                    obj.ProductName = logs.ProductName;
                    obj.Condition = logs.Condition;
                    long inventoryCorrectionID = 0;

                    var Newlog = new Logs
                    {
                        LogId = dbContext.Logs.Select(x => x.LogId).Max() + 1, // max log id + 1
                        Print = logs.Print,
                        ProductName = logs.ProductName,
                        UPC = logs.UPC,
                        Platform = logs.Platform,
                        UniqueID = logs.UniqueID,
                        SKU = logs.SKU,
                        SalePrice = logs.SalePrice,
                        Quantity = 1, // quantity 1
                        Category = logs.Category,
                        Condition = logs.Condition,
                        Location = obj.Location, // current location
                        dateTime = DateTime.Now,
                        TransactionType = "Inventory Add",
                        Status = logs.Status,
                        Note = logs.Note
                    };
                    dbContext.Logs.Add(Newlog);
                    dbContext.SaveChanges();
                    obj.LogId = (int)Newlog.Id; // setting log id to insert data in inventory correction

                    var inventoryCorrection = new Models.InventoryCorrection
                    {
                        SKU = Sku_string,
                        LogId = obj.LogId,
                        Location = obj.Location,
                        Condition = obj.Condition,
                        ProductName = obj.ProductName,
                        IsAdded = obj.IsAdded,
                        UserEmail = obj.UserEmail,
                        Username = obj.Username,
                        IsMissing = obj.IsMissing
                    };
                    dbContext.InventoryCorrection.Add(inventoryCorrection);
                    dbContext.SaveChanges();
                    inventoryCorrectionID = inventoryCorrection.Id;

                    return dbContext.InventoryCorrection.Where(x => x.Id == inventoryCorrectionID).FirstOrDefault();
                }
                else
                {
                    ReturnMessage returnMessage = new ReturnMessage();
                    ApiLogs(APIName, "Invalid SKU.", true);
                    return returnMessage;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("ProcessInventoryCorrection")]
        [HttpPost]
        public object ProcessInventoryCorrection(List<Helper_InventoryCorrection> InventoryCorrectionList)
        {
            try
            {
                APIName += "ProcessInventoryCorrection";
                LogMessage = ConstantHelpers.AddData;
                if (InventoryCorrectionList != null && InventoryCorrectionList.Count > 0)
                {
                    foreach (var obj in InventoryCorrectionList)
                    {
                        var Sku_string = obj.SKU == null ? null : obj.SKU.ToString();
                        if (Sku_string != null)
                        {
                            Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                        }
                        inventoryCorrectionDAL.AddInventoryCorrection(obj, dbContext, Sku_string, APIName, LogMessage);
                    }
                }
                _eBayAPIsHelper.UpdateExcessQuantityListedOneBay(dbContext);
                ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("UpdateInventoryCorrection")]
        [HttpPost]
        public object UpdateInventoryCorrection(List<Models.Helper_InventoryCorrection> inventoryCorrectionList)
        {
            try
            {
                APIName = APIName + "UpdateInventoryCorrection";
                LogMessage = ConstantHelpers.UpdateData;
                if (inventoryCorrectionList != null && inventoryCorrectionList.Count > 0)
                {
                    foreach (var inventoryCorrectionObj in inventoryCorrectionList)
                    {
                        if (inventoryCorrectionObj.Id == null && inventoryCorrectionObj.IsAdded == true)
                        {
                            var Sku_string = inventoryCorrectionObj.SKU == null ? null : inventoryCorrectionObj.SKU.ToString();
                            Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                            return inventoryCorrectionDAL.AddInventoryCorrection(inventoryCorrectionObj, dbContext, Sku_string, APIName, LogMessage, true);
                        }
                        else
                        {
                            var inventoryCorrection = dbContext.InventoryCorrection.Where(x => x.Id == inventoryCorrectionObj.Id).FirstOrDefault();
                            if (inventoryCorrection != null)
                            {
                                inventoryCorrection.IsAdded = inventoryCorrectionObj.IsAdded;
                                inventoryCorrection.IsMissing = inventoryCorrectionObj.IsMissing;
                                inventoryCorrection.UserEmail = inventoryCorrectionObj.UserEmail;
                                inventoryCorrection.Username = inventoryCorrectionObj.Username;
                            }
                        }
                    }
                    dbContext.SaveChanges();
                }
                returnMessage.Message = "Data updated successfully.";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetInventoryCorrection")]
        [HttpGet]
        public object GetInventoryCorrection(string location, bool? isProcessed, bool? forAdjustment)
        {
            try
            {
                APIName = APIName + "GetInventoryCorrection";
                LogMessage = ConstantHelpers.GetData;
                var invCorrectionResult = new List<Models.InventoryCorrection>();
                if (location == null)
                {
                    if (isProcessed == true)
                    {
                        invCorrectionResult = dbContext.InventoryCorrection.Where(x => x.IsProcessed == true).ToList();
                    }
                    else // IsProcessed = False
                    {
                        if (forAdjustment == true)
                        {
                            invCorrectionResult = dbContext.InventoryCorrection.Where(x => x.IsProcessed == false && x.IsDone == true && (x.IsMissing == true || x.IsAdded == true)).ToList();
                        }
                        else
                        {
                            invCorrectionResult = dbContext.InventoryCorrection.Where(x => x.IsProcessed == false && x.IsDone == true /*&& x.IsMissing == true*/).ToList();
                        }
                    }
                }
                else // location is not null
                {
                    if (forAdjustment == true)
                    {
                        invCorrectionResult = dbContext.InventoryCorrection.Where(x => x.IsProcessed == false && x.Location == location && x.IsDone == true && (x.IsMissing == true || x.IsAdded == true)).ToList();
                    }
                    else
                    {
                        invCorrectionResult = dbContext.InventoryCorrection.Where(x => x.IsProcessed == false && x.Location == location && x.IsDone == true /*&& x.IsMissing == true*/).ToList();
                    }
                }
                invCorrectionResult = invCorrectionResult.Where(x => x.Location != null).OrderBy(x => PadNumbers(x.Location)).ToList();
                List<InventoryCorrections> inventoryCorrectionsList = new List<InventoryCorrections>();
                if (invCorrectionResult.Count > 0)
                {
                    var Location = invCorrectionResult[0].Location;
                    InventoryCorrections inventoryCorrectionsObj = new InventoryCorrections();
                    inventoryCorrectionsObj.Location = Location;
                    inventoryCorrectionsObj.InventoryCorrectionsList = new List<Models.InventoryCorrection>();
                    foreach (var inv in invCorrectionResult)
                    {
                        if (inv.Location != inventoryCorrectionsObj.Location)
                        {
                            inventoryCorrectionsList.Add(inventoryCorrectionsObj);
                            inventoryCorrectionsObj = new InventoryCorrections();
                            inventoryCorrectionsObj.Location = inv.Location;
                            inventoryCorrectionsObj.InventoryCorrectionsList = new List<Models.InventoryCorrection>();
                        }
                        inventoryCorrectionsObj.InventoryCorrectionsList.Add(inv);
                    }
                    inventoryCorrectionsList.Add(inventoryCorrectionsObj);
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return inventoryCorrectionsList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("MarkInventoryCorrectionAsProcessedById")]
        [HttpPost]
        public object MarkInventoryCorrectionAsProcessedById(Models.InventoryCorrection obj)
        {
            try
            {
                APIName = APIName + "MarkInventoryCorrectionAsProcessedById";
                LogMessage = ConstantHelpers.UpdateData;
                var inventoryCorrection = dbContext.InventoryCorrection.Where(x => x.Id == obj.Id).FirstOrDefault();
                if (inventoryCorrection != null)
                {
                    var Logs = dbContext.Logs.Where(x => x.Id == inventoryCorrection.LogId).FirstOrDefault();
                    if (Logs != null)
                    {
                        if (inventoryCorrection.IsAdded == true)
                        {
                            Logs.Quantity++;
                        }
                        if (inventoryCorrection.IsMissing == true)
                        {
                            Logs.Quantity--;
                        }
                    }
                    inventoryCorrection.IsProcessed = true;
                    inventoryCorrection.UserEmail = obj.UserEmail;
                    inventoryCorrection.Username = obj.Username;
                    dbContext.SaveChanges();
                    returnMessage.Message = "Inventory correction data is processed successfully.";
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return returnMessage;
                }
                else
                {
                    returnMessage.Message = "Invalid Id.";
                    ConstantHelpers.ApiLogs(APIName, "Invalid Id.", true);
                    return returnMessage;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }


        [Route("MarkBulkInventoryCorrectionAsProcessed")]
        [HttpPost]
        public object MarkBulkInventoryCorrectionAsProcessed(inventoryCorrection temp)
        {
            try
            {
                APIName = APIName + "MarkBulkInventoryCorrectionAsProcessed";
                LogMessage = ConstantHelpers.UpdateData;
                var Logs = dbContext.InventoryCorrection.FromSqlRaw("SP_UPDATE_LOGS_AND_MARK_INVENTORY_CORRECTION_DATA_AS_PROCESSED_BY_LOCATION  @p0,@p1,@p2", parameters: new[] { temp.Location, temp.UserEmail, temp.Username }).ToList();

                returnMessage.Message = "Data Processed Successfully";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateInventoryCorrectionLocationStatus")]
        [HttpPost]
        public object UpdateInventoryCorrectionLocationStatus(Models.InventoryCorrection log)
        {
            try
            {
                APIName = APIName + "UpdateInventoryCorrectionLocationStatus";
                LogMessage = ConstantHelpers.UpdateData;
                var inventoryCorrection = dbContext.InventoryCorrection.Where(x => x.Location == log.Location).ToList();
                if (inventoryCorrection != null && inventoryCorrection.Count > 0)
                {
                    foreach (var inv in inventoryCorrection)
                    {
                        inv.IsDone = log.IsDone;
                    }
                    dbContext.SaveChanges();
                    returnMessage.Message = "Data updated successfully.";
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return returnMessage;
                }
                else
                {
                    returnMessage.Message = "Invalid location.";
                    ConstantHelpers.ApiLogs(APIName, "Invalid location", true);
                    return returnMessage;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return false;
            }
        }

        [Route("GetLogsAndInsertInventoryCorrectionByLocation")]
        [HttpGet]
        public object GetLogsAndInsertInventoryCorrectionByLocation(string Location)
        {
            try
            {
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                APIName += "GetLogsAndInsertInventoryCorrectionByLocation";
                LogMessage = GetData;
                var NewInvCorrections = dbContext.InventoryCorrectionResult.FromSqlRaw("SP_INSERT_INVENTORY_CORRECTION_BULK_DATA_BY_LOCATION @p0", parameters: new[] { Location }).ToList();
                if (NewInvCorrections != null && NewInvCorrections.Count > 0)
                {
                    var tempSKU = "";
                    int tempCount = 0;
                    int UnprocessedSalesOrdersCount = 0;
                    foreach (var InvCorrection in NewInvCorrections)
                    {
                        if (InvCorrection.SKU != tempSKU)
                        {
                            tempCount = 0;
                            tempSKU = InvCorrection.SKU;
                            UnprocessedSalesOrdersCount = dbContext.SalesOrderDetails.Where(x => x.Location == InvCorrection.Location && x.SKU == InvCorrection.SKU && x.IsProcessed == false).Count();
                        }
                        if (tempCount < UnprocessedSalesOrdersCount)
                        {
                            InvCorrection.IsPending = 1;
                            tempCount++;
                        }
                    }
                }
                ApiLogs("UpdateExcessQuantityListedOneBay", "GetLogsAndInsertInventoryCorrectionByLocation", true);
                _eBayAPIsHelper.UpdateExcessQuantityListedOneBay(dbContext);
                ApiLogs(APIName, LogMessage, true);
                return NewInvCorrections;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [Route("GetLogsAndInventoryCorrectionByLocation")]
        [HttpGet]
        public List<Models.InventoryCorrection> GetLogsAndInventoryCorrectionByLocation(string Location)
        {
            try
            {
                APIName += "GetLogsAndInventoryCorrectionByLocation";
                var temp = dbContext.InventoryCorrection.Where(x => x.Location == Location).ToList();
                ApiLogs(APIName, GetData, true);
                return temp;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return new List<Models.InventoryCorrection>();
            }
        }

        [Route("GetLocationStatus")]
        [HttpGet]
        public object GetLocationStatus(string location)
        {
            try
            {
                APIName = APIName + "GetLocationStatus";
                LogMessage = ConstantHelpers.GetData;
                bool? IsDone = dbContext.InventoryCorrection.Where(x => x.Location == location).OrderByDescending(x => x.Id).Select(x => x.IsDone).FirstOrDefault();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return IsDone;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteInventoryCorrection")]
        [HttpPost]
        public object DeleteInventoryCorrection(Models.InventoryCorrection obj)
        {
            try
            {
                APIName += "DeleteInventoryCorrection";
                LogMessage = ConstantHelpers.DeleteData;
                var invCorrection = dbContext.InventoryCorrection.Where(x => x.Id == obj.Id).FirstOrDefault();
                if (invCorrection != null)
                {
                    dbContext.InventoryCorrection.Remove(invCorrection);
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

        [Route("DeleteInventoryCorrectionAndUpdateLogs")]
        [HttpPost]
        public object DeleteInventoryCorrectionAndUpdateLogs(Models.InventoryCorrection obj)
        {
            try
            {
                APIName += "DeleteInventoryCorrectionAndUpdateLogs";
                LogMessage = DeleteData;
                var invCorrection = dbContext.InventoryCorrection.Where(x => x.Id == obj.Id).FirstOrDefault();
                if (invCorrection != null)
                {
                    var logs = dbContext.Logs.Where(x => x.Id == invCorrection.LogId).FirstOrDefault();
                    if (logs != null)
                    {
                        var Newlog = new Models.Logs
                        {
                            LogId = dbContext.Logs.Select(x => x.LogId).Max() + 1, // max log id + 1
                            Print = logs.Print,
                            ProductName = logs.ProductName,
                            UPC = logs.UPC,
                            Platform = logs.Platform,
                            UniqueID = logs.UniqueID,
                            SKU = logs.SKU,
                            SalePrice = logs.SalePrice,
                            Quantity = -1,
                            Category = logs.Category,
                            Condition = logs.Condition,
                            Location = logs.Location,
                            dateTime = DateTime.UtcNow,
                            TransactionType = "Inventory Delete",
                            Status = logs.Status,
                            Note = logs.Note
                        };
                        dbContext.Logs.Add(Newlog);
                        dbContext.SaveChanges();
                    }
                    dbContext.InventoryCorrection.Remove(invCorrection);
                    dbContext.SaveChanges();
                }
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

        [Route("GetInventoryCorrectionLocationsAndUsers")]
        [HttpGet]
        public object GetInventoryCorrectionLocationsAndUsers()
        {
            try
            {
                APIName += "GetInventoryCorrectionLocationsAndUsers";
                LogMessage = GetData;

                var Locations = dbContext.InventoryCorrection.Where(x => x.Location != null).Select(x => x.Location).Distinct().ToList();
                Locations = Locations.OrderBy(q => PadNumbers(q)).ToList();
                var Users = dbContext.InventoryCorrection.Where(x => x.Username != null).Select(x => x.Username).Distinct().ToList();
                LocationAndUsers locationAndUsers = new LocationAndUsers();
                locationAndUsers.Users = Users;
                locationAndUsers.Locations = Locations;
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return locationAndUsers;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetInventoryCorrectionDataAndStats")]
        [HttpGet]
        public object GetInventoryCorrectionDataAndStats(string location, string username, DateTime? dateTime, int pageNumber, int pageSize)
        {
            try
            {
                APIName = APIName + "GetInventoryCorrectionDataAndStats";
                LogMessage = GetData;

                var inventoryCorrections = dbContext.InventoryCorrection.FromSqlRaw("sp_GetInventoryCorrectionDataAndStats @p0,@p1,@p2", parameters: new object[] { location, username, dateTime }).ToList();
                inventoryCorrections = inventoryCorrections.OrderBy(x => (PadNumbers(x.Location))).ToList();
                InventoryCorrectionStatsAndData inventoryCorrectionStatsAndData = new InventoryCorrectionStatsAndData();
                var inventoryCorrectionList = inventoryCorrections.Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();
                
                inventoryCorrectionStatsAndData.MissingItemsCount = inventoryCorrections.Where(x => x.IsMissing == true && x.IsProcessed == true).Count();
                inventoryCorrectionStatsAndData.NewItemsCount = inventoryCorrections.Where(x => x.IsAdded == true && x.IsProcessed == true).Count();
                inventoryCorrectionStatsAndData.locationsCount = inventoryCorrections.Select(x => x.Location).Distinct().Count();
                inventoryCorrectionStatsAndData.TotalItemsCount = inventoryCorrections.Count();
               
                List<InventoryCorrections> inventoryCorrectionsList = new List<InventoryCorrections>();
                if (inventoryCorrectionList.Count > 0)
                {
                    var Location = inventoryCorrectionList[0].Location;
                    InventoryCorrections inventoryCorrectionsObj = new InventoryCorrections();
                    inventoryCorrectionsObj.Location = Location;
                    inventoryCorrectionsObj.InventoryCorrectionsList = new List<Models.InventoryCorrection>();
                    foreach (var inv in inventoryCorrectionList)
                    {
                        if (inv.Location != inventoryCorrectionsObj.Location)
                        {
                            inventoryCorrectionsList.Add(inventoryCorrectionsObj);
                            inventoryCorrectionsObj = new InventoryCorrections();
                            inventoryCorrectionsObj.Location = inv.Location;
                            inventoryCorrectionsObj.InventoryCorrectionsList = new List<Models.InventoryCorrection>();
                        }
                        inventoryCorrectionsObj.InventoryCorrectionsList.Add(inv);
                    }
                    inventoryCorrectionsList.Add(inventoryCorrectionsObj);
                }
                inventoryCorrectionStatsAndData.InventoryCorrectionsList = inventoryCorrectionsList;
                return inventoryCorrectionStatsAndData;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

    }
}
