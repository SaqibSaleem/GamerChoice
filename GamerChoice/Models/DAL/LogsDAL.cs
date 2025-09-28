using Sku_scanning_app.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using Sku_scanning_app.Models.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Sku_scanning_app.Models.DAL
{
    public class LogsDAL
    {
        ConstantHelpers constantHelpers = new ConstantHelpers();
        UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
        ReturnMessage returnMessage = new ReturnMessage();
        public ReturnMessage CheckLogsUPCandUniqueIdDuplication(ApplicationDbContext dbContext,string UPC, double? UniqueId)
        {
            var UPCs = dbContext.Logs.Where(x => x.UniqueID == UniqueId && x.UPC != UPC).Select(x => x.UPC).Distinct().ToList();
            if (UPCs != null && UPCs.Count > 0)
            {
                uPCScrapedDataDAL.AddUpcDuplicationData(UPC, (int)UniqueId, "", "Unique Id already exist for another  UPC in logs Table", dbContext);
                returnMessage.code = 400;
                returnMessage.Message = "Unique Id already exist for another  UPC in logs Table"; 
            }
            var UniqueIds = dbContext.Logs.Where(x => x.UPC == UPC && x.UniqueID != UniqueId).Select(x => x.UniqueID).Distinct().ToList();
            if (UniqueIds != null && UniqueIds.Count > 1)
            {
                uPCScrapedDataDAL.AddUpcDuplicationData(UPC, (int)UniqueId, null, "UPC has already a Unique Id in logs Table", dbContext);

                returnMessage.code = 400;
                returnMessage.Message = "UPC has already a Unique Id in logs Table"; 
            }
            return returnMessage;
        }
        public long AddLog_Helper(ApplicationDbContext dbContext, Helper_Logs logs)
        {
            try
            {
                var log = new Logs
                {
                    LogId = logs.LogId,
                    Print = logs.Print,
                    ProductName = logs.ProductName,
                    UPC = logs.UPC,
                    Platform = logs.Platform,
                    UniqueID = logs.UniqueID,
                    SKU = logs.SKU.ToString(),
                    SalePrice = logs.SalePrice,
                    Quantity = logs.Quantity,
                    Category = logs.Category,
                    Condition = logs.Condition,
                    Location = logs.Location,
                    dateTime = logs.dateTime,
                    TransactionType = logs.TransactionType,
                    Status = logs.Status,
                    Note = logs.Note,
                    AddedByUserEmail = logs.AddedByUserEmail,
                    //StandardId = logs.StandardId,
                    //EditionId = logs.EditionId,
                    //IsVerified = logs.IsVerified
                };
                dbContext.Logs.Add(log);
                dbContext.SaveChanges();
                long Id = log.Id;
                return Id;
            }
            catch(Exception ex)
            {
                return 0;
            }
        }

        public long AddLog(ApplicationDbContext dbContext, Logs logs)
        {
            try
            {
                var log = new Logs
                {
                    LogId = logs.LogId,
                    Print = logs.Print,
                    ProductName = logs.ProductName,
                    UPC = logs.UPC,
                    Platform = logs.Platform,
                    UniqueID = logs.UniqueID,
                    SKU = logs.SKU,
                    SalePrice = logs.SalePrice,
                    Quantity = logs.Quantity,
                    Category = logs.Category,
                    Condition = logs.Condition,
                    Location = logs.Location,
                    dateTime = DateTime.UtcNow,
                    TransactionType = logs.TransactionType,
                    Status = logs.Status,
                    Note = logs.Note,
                    Price = logs.Price,
                    AddedByUserEmail = logs.AddedByUserEmail
                };
                dbContext.Logs.Add(log);
                dbContext.SaveChanges();
                long Id = log.Id;
                return Id;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public long AddDataInDeletedLog(ApplicationDbContext dbContext, Logs logs)
        {
            try
            {
                var log = new Models.DeletedLogs
                {
                    LogId = logs.LogId,
                    Print = logs.Print,
                    ProductName = logs.ProductName,
                    UPC = logs.UPC,
                    Platform = logs.Platform,
                    UniqueID = logs.UniqueID,
                    SKU = logs.SKU.ToString(),
                    SalePrice = logs.SalePrice,
                    Quantity = logs.Quantity,
                    Category = logs.Category,
                    Condition = logs.Condition,
                    Location = logs.Location,
                    dateTime = DateTime.UtcNow,
                    TransactionType = logs.TransactionType,
                    Status = logs.Status,
                    Note = logs.Note,
                    Price = logs.Price,
                    AddedByUserEmail = logs.AddedByUserEmail
                };
                dbContext.DeletedLogs.Add(log);
                dbContext.SaveChanges();
                long Id = log.Id;
                return Id;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public bool DeleteLogById(ApplicationDbContext dbContext, long? Id)
        {
            try
            {
                var log = dbContext.Logs.Where(x => x.Id == Id).FirstOrDefault();


                dbContext.Logs.Remove(log);
                dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        
        public bool AddNewLocation(ApplicationDbContext dbContext, string location)
        {
            try
            {
                var log = new Logs
                {
                    Location = location,
                    AddedDateTime = DateTime.UtcNow,
                    TransactionType = "New Location Added",
                    Status = false,
                    Quantity = 0
                };
                dbContext.Logs.Add(log);
                dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<LogDetailResult> GetLogsDetailsByFilters(LogDetailFilters LogDetailFiltersObj, ApplicationDbContext dbContext)
        {
            try
            {
                string Sku_string = LogDetailFiltersObj.SKU?.ToString();
                if (Sku_string != null)
                {
                    Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                    LogDetailFiltersObj.SKU = Sku_string;
                }
                List<LogDetailResult> logDetailResult = new List<LogDetailResult>();
                var logs = new List<LogDetailFiltersResult>();
                if (LogDetailFiltersObj.IsScan == true)
                {
                    logs = dbContext.LogDetailFiltersResult.FromSqlRaw("SP_GET_LOGS_DETAILS_BY_FILTERS_FOR_CONDITION_CHANGE @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,@p15,@p16,@p17,@p18,@p19", parameters: new object[] { LogDetailFiltersObj.Price, LogDetailFiltersObj.SKU, LogDetailFiltersObj.ProductName, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.UPC, LogDetailFiltersObj.Location, LogDetailFiltersObj.WareHouseQuantity, LogDetailFiltersObj.PageNumber, LogDetailFiltersObj.PageSize, LogDetailFiltersObj.sortByPlatform, LogDetailFiltersObj.sortByName, LogDetailFiltersObj.sortByQuantity, LogDetailFiltersObj.sortByCondition, LogDetailFiltersObj.sortBySKU, LogDetailFiltersObj.sortByPlatformOrder, LogDetailFiltersObj.sortByNameOrder, LogDetailFiltersObj.sortByQuantityOrder, LogDetailFiltersObj.sortByConditionOrder, LogDetailFiltersObj.sortBySKUOrder }).ToList();
                }
                else
                {
                    logs = dbContext.LogDetailFiltersResult.FromSqlRaw("SP_GET_LOGS_DETAILS_BY_FILTERS @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,@p15,@p16,@p17,@p18,@p19", parameters: new object[] { LogDetailFiltersObj.Price, LogDetailFiltersObj.SKU, LogDetailFiltersObj.ProductName, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.UPC, LogDetailFiltersObj.Location, LogDetailFiltersObj.WareHouseQuantity, LogDetailFiltersObj.PageNumber, LogDetailFiltersObj.PageSize, LogDetailFiltersObj.sortByPlatform, LogDetailFiltersObj.sortByName, LogDetailFiltersObj.sortByQuantity, LogDetailFiltersObj.sortByCondition, LogDetailFiltersObj.sortBySKU, LogDetailFiltersObj.sortByPlatformOrder, LogDetailFiltersObj.sortByNameOrder, LogDetailFiltersObj.sortByQuantityOrder, LogDetailFiltersObj.sortByConditionOrder, LogDetailFiltersObj.sortBySKUOrder }).ToList();
                }
                var logsQuantity = dbContext.logs_ByLocation.FromSqlRaw("GET_LOGS_TOTAL_QUANTITY_BY_FILTERS @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7", parameters: new object[] { LogDetailFiltersObj.Price, LogDetailFiltersObj.SKU, LogDetailFiltersObj.ProductName, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.UPC, LogDetailFiltersObj.Location, LogDetailFiltersObj.WareHouseQuantity }).ToList();
                if (logs != null && logs.Count > 0)
                {
                    foreach (var log in logs)
                    {
                        LogDetailResult logDetailResultObj = new LogDetailResult();

                        if (log.UPC.Contains("|") == false)
                        {
                            try
                            {
                                if ((log.UPC.Contains("E") || log.UPC.Contains("e")))
                                {
                                    log.UPC = Decimal.Parse(log.UPC, NumberStyles.AllowExponent | NumberStyles.AllowDecimalPoint).ToString();
                                    var xx = log.UPC;
                                }
                            }
                            catch (Exception ex)
                            {
                                var err = ex;
                            }
                        }
                        var WareHouseQuantity = dbContext.Logs.Where(x => x.SKU == log.SKU && /*x.Location.ToLower() != "temp" &&*/ x.Location.ToLower() != "rfrb" && x.Location.ToLower() != "shrk"
                                                      && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C" || x.Condition == "Missing" || x.Condition == "Defective")).ToList();
                        logDetailResultObj.WareHouseQuantity = null;
                        if (WareHouseQuantity != null && WareHouseQuantity.Count > 0)
                        {
                            logDetailResultObj.WareHouseQuantity = WareHouseQuantity.Sum(x => x.Quantity);
                        }
                        if (logsQuantity != null)
                        {
                            logDetailResultObj.TotalResults = logsQuantity.Count;
                            if (logsQuantity.Count > 0)
                            {
                                logDetailResultObj.TotalQuantity = logsQuantity.Sum(x => x.Quantity);
                            }
                        }
                        logDetailResultObj.UPC = log.UPC;
                        logDetailResultObj.Location = log.Location;
                        logDetailResultObj.IdCount = log.IdCount;
                        logDetailResultObj.LogsQuantity = log.LogsQuantity;
                        logDetailResultObj.ProductName = log.ProductName;
                        logDetailResultObj.UniqueID = log.UniqueID;
                        logDetailResultObj.Condition = log.Condition;
                        logDetailResultObj.Platform = log.Platform;
                        logDetailResultObj.Category = log.Category;
                        logDetailResultObj.SkuTitle = log.SkuTitle;
                        logDetailResultObj.SKU = log.SKU;
                        logDetailResultObj.Images = log.Images;
                        logDetailResultObj.CoverPicture = log.Images;
                        logDetailResultObj.ebayCategoryID = log.ebayCategoryID;
                        logDetailResultObj.eBayUrl = log.eBayUrl;
                        logDetailResultObj.listingPrice = log.listingPrice;
                        logDetailResultObj.UnlistPrice = log.UnlistPrice;
                        logDetailResultObj.ItemId = log.ItemId;
                        logDetailResultObj.QuantityAvailable = log.QuantityAvailable;
                        logDetailResult.Add(logDetailResultObj);
                    }

                    var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                    string negativeWordsList = "";
                    foreach (var negativeWord in negativeWords)
                    {
                        negativeWordsList += "+-" + negativeWord;
                    }

                    foreach (var item in logDetailResult)
                    {
                        if (LogDetailFiltersObj.IsExludedNegativeWords == true)
                        {
                            //item.eBaySalesUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebaySalesRemainderUrl;
                            item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                            //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                            item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                        }
                        else
                        {
                            item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                            item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                        }
                    }
                }                
                return logDetailResult;
            }
            catch (Exception ex)
            {                
                return new List<LogDetailResult>();
            }
        }
        public List<LogDetailResult> GetLogsDetailsByFilters1(LogDetailFilters LogDetailFiltersObj, ApplicationDbContext dbContext)
        {
            try
            {
                string Sku_string = LogDetailFiltersObj.SKU?.ToString();
                if (Sku_string != null)
                {
                    Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                    LogDetailFiltersObj.SKU = Sku_string;
                }
                List<LogDetailResult> logDetailResult = new List<LogDetailResult>();
                var logs = new List<LogDetailFiltersResultwebapp>();
                int requiredspecificscount = LogDetailFiltersObj.requiredbit;
                logs = dbContext.LogDetailFiltersResultwebapp.FromSqlRaw("SP_GET_LOGS_DETAILS_BY_FILTERS1 @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,@p15,@p16,@p17,@p18,@p19,@p20,@p21,@p22,@p23,@p24,@p25,@p26,@p27,@p28,@p29,@p30,@p31", parameters: new object[] { LogDetailFiltersObj.Price, LogDetailFiltersObj.SKU, LogDetailFiltersObj.ProductName, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.UPC, LogDetailFiltersObj.Location, LogDetailFiltersObj.WareHouseQuantity, LogDetailFiltersObj.PageNumber, LogDetailFiltersObj.PageSize, LogDetailFiltersObj.sortByPlatform, LogDetailFiltersObj.sortByName, LogDetailFiltersObj.sortByQuantity, LogDetailFiltersObj.sortByCondition, LogDetailFiltersObj.sortBySKU, LogDetailFiltersObj.sortByPlatformOrder, LogDetailFiltersObj.sortByNameOrder, LogDetailFiltersObj.sortByQuantityOrder, LogDetailFiltersObj.sortByConditionOrder, LogDetailFiltersObj.sortBySKUOrder, LogDetailFiltersObj.plateform , LogDetailFiltersObj.islistedSearch, LogDetailFiltersObj.requiredspecifics ,LogDetailFiltersObj.requiredbit, LogDetailFiltersObj.orderno, LogDetailFiltersObj.sortby, LogDetailFiltersObj.locationtype, LogDetailFiltersObj.ExcludeWarehouseQuantity, LogDetailFiltersObj.misingprice, LogDetailFiltersObj.missingimages, LogDetailFiltersObj.missingpackinginfo, LogDetailFiltersObj.missingitemspecifics }).ToList();
                //var logsQuantity = dbContext.logsByLocationwebapp.FromSqlRaw("GET_LOGS_TOTAL_QUANTITY_BY_FILTERS1 @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,@p15,@p16,@p17", parameters: new object[] { LogDetailFiltersObj.Price, LogDetailFiltersObj.SKU, LogDetailFiltersObj.ProductName, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.UPC, LogDetailFiltersObj.Location, LogDetailFiltersObj.WareHouseQuantity, LogDetailFiltersObj.plateform, LogDetailFiltersObj.islistedSearch, LogDetailFiltersObj.requiredspecifics, LogDetailFiltersObj.locationtype, LogDetailFiltersObj.requiredbit, LogDetailFiltersObj.ExcludeWarehouseQuantity, LogDetailFiltersObj.misingprice, LogDetailFiltersObj.missingimages, LogDetailFiltersObj.missingpackinginfo, LogDetailFiltersObj.missingitemspecifics }).ToList();
                if (logs != null && logs.Count > 0)
                {
                    foreach (var log in logs)
                    {
                        LogDetailResult logDetailResultObj = new LogDetailResult();
                        
                        if (log.UPC.Contains("|") == false)
                        {
                            try
                            {
                                if ((log.UPC.Contains("E") || log.UPC.Contains("e")))
                                {
                                    log.UPC = Decimal.Parse(log.UPC, NumberStyles.AllowExponent | NumberStyles.AllowDecimalPoint).ToString();
                                    var xx = log.UPC;
                                }
                            }
                            catch (Exception ex)
                            {
                                var err = ex;
                            }
                        }
                        var WareHouseQuantity = dbContext.Logs.Where(x => x.SKU == log.SKU &&  x.Location.ToLower() != "rfrb" && x.Location.ToLower() != "shrk"
                                                      && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C" || x.Condition == "Missing" || x.Condition == "Defective")).ToList();
                        logDetailResultObj.WareHouseQuantity = null;
                        if (WareHouseQuantity != null && WareHouseQuantity.Count > 0)
                        {
                            logDetailResultObj.WareHouseQuantity = WareHouseQuantity.Sum(x => x.Quantity);
                        }
                        logDetailResultObj.tquantity = log.Sumofquantity;
                        logDetailResultObj.TotalQuantity = log.Sumofquantity;
                        logDetailResultObj.TotalResults = log.rownumber;
                        //logDetailResultObj.tquantity = ;
                        //if (logsQuantity != null)
                        //{
                        //    logDetailResultObj.TotalResults = logsQuantity.Count;
                        //    if (logsQuantity.Count > 0)
                        //    {
                        //        logDetailResultObj.TotalQuantity = logsQuantity.Sum(x => x.Quantity);
                        //        logDetailResultObj.tquantity = logsQuantity.Sum(x => x.tquantity);
                        //    }
                        //}                        
                        logDetailResultObj.UPC = log.UPC;
                        logDetailResultObj.Location = log.Location;
                        logDetailResultObj.IdCount = log.IdCount;
                        logDetailResultObj.LogsQuantity = log.LogsQuantity;
                        logDetailResultObj.ProductName = log.ProductName;
                        logDetailResultObj.UniqueID = log.UniqueID;
                        logDetailResultObj.Condition = log.Condition;
                        logDetailResultObj.Platform = log.Platform;
                        logDetailResultObj.Category = log.Category;
                        logDetailResultObj.SkuTitle = log.SkuTitle;
                        logDetailResultObj.SKU = log.SKU;
                        logDetailResultObj.Images = log.Images;
                        logDetailResultObj.CoverPicture = log.Images;
                        logDetailResultObj.ebayCategoryID = log.ebayCategoryID;
                        logDetailResultObj.eBayUrl = log.eBayUrl;
                        logDetailResultObj.listingPrice = log.listingPrice;
                        logDetailResultObj.UnlistPrice = log.UnlistPrice;
                        logDetailResultObj.ItemId = log.ItemId;
                        logDetailResultObj.QuantityAvailable = log.QuantityAvailable;
                        logDetailResult.Add(logDetailResultObj);
                    }

                    var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                    string negativeWordsList = "";
                    foreach (var negativeWord in negativeWords)
                    {
                        negativeWordsList += "+-" + negativeWord;
                    }

                    foreach (var item in logDetailResult)
                    {
                        if (LogDetailFiltersObj.IsExludedNegativeWords == true)
                        {
                            //item.eBaySalesUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebaySalesRemainderUrl;
                            item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                            //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                            item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                        }
                        else
                        {
                            item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                            item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                        }
                    }
                }
                
                
                return logDetailResult;
            }
            catch (Exception ex)
            {
                return new List<LogDetailResult>();
            }
        }

    }
}
