using SkuScanningApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sku_scanning_app.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;
using System.Text.RegularExpressions;
using System.Data;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Models.Helpers;
using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Models.Shipping;
using Newtonsoft.Json;
using RestSharp;

namespace Sku_scanning_app.Controllers
{
    [Route("api/SalesOrderDetails")]
    [ApiController]
    [Obsolete]
    public class SalesOrderDetailsController
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public SalesOrderDetailsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/SalesOrderDetails/";
        string LogMessage = "";
        ConstantHelpers constantHelpers = new ConstantHelpers();

        [Route("AddSalesOrderDetail")]
        [HttpPost]
        public object AddSalesOrderDetail(Models.SalesOrderDetails SalesOrderObj)
        {
            try
            {
                SalesOrderObj.SKU = constantHelpers.GetSevenDigitSkuString(SalesOrderObj.SKU);

                APIName = APIName + "AddSalesOrderDetail";
                LogMessage = "Data Added Successfully.";
                var Result = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == SalesOrderObj.SalesRecordNumber &&
                                   x.SalesRecordNumber == SalesOrderObj.SalesRecordNumber &&
                                   x.UserId == SalesOrderObj.UserId &&
                                   x.BuyerFullName == SalesOrderObj.BuyerFullName &&
                                   x.ItemNumber == SalesOrderObj.ItemNumber &&
                                   x.ItemTitle == SalesOrderObj.ItemTitle &&
                                   x.SKU == SalesOrderObj.SKU &&
                                   x.UPC == SalesOrderObj.UPC &&
                                   x.Quantity == SalesOrderObj.Quantity &&
                                   x.SalePrice == SalesOrderObj.SalePrice &&
                                   x.ShippingAndHandling == SalesOrderObj.ShippingAndHandling &&
                                   x.US_TaX == SalesOrderObj.US_TaX &&
                                   x.TotalPrice == SalesOrderObj.TotalPrice &&
                                   x.PaymentMethod == SalesOrderObj.PaymentMethod &&
                                   //x.PaidOnDate == SalesOrderObj.PaidOnDate &&
                                   //x.SaleDate == SalesOrderObj.SaleDate &&
                                   //x.ShippedOnDate == SalesOrderObj.ShippedOnDate &&
                                   //x.SaleDateConverted == SalesOrderObj.SaleDateConverted &&
                                   x.Condition == SalesOrderObj.Condition &&
                                   x.Location == SalesOrderObj.Location &&
                                   x.IsProcessed == SalesOrderObj.IsProcessed
                                   ).Select(x => new { x.Id, x.AddedDateTime }).OrderByDescending(x => x.Id).FirstOrDefault();

                long? Id = null;
                DateTime? AddedDateTime = null;
                if (Result != null)
                {
                    Id = Result.Id;
                    AddedDateTime = Result.AddedDateTime;
                }
                if (Id == null || AddedDateTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    if (dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == SalesOrderObj.SalesRecordNumber && x.ItemNumber == SalesOrderObj.ItemNumber).ToList().Count == 0)
                    {
                        var salesOrder = new Models.SalesOrderDetails
                        {
                            SalesRecordNumber = SalesOrderObj.SalesRecordNumber,
                            UserId = SalesOrderObj.UserId,
                            BuyerFullName = SalesOrderObj.BuyerFullName,
                            ItemNumber = SalesOrderObj.ItemNumber,
                            ItemTitle = SalesOrderObj.ItemTitle,
                            SKU = SalesOrderObj.SKU,
                            UPC = SalesOrderObj.UPC,
                            Quantity = SalesOrderObj.Quantity,
                            SalePrice = SalesOrderObj.SalePrice,
                            ShippingAndHandling = SalesOrderObj.ShippingAndHandling,
                            US_TaX = SalesOrderObj.US_TaX,
                            TotalPrice = SalesOrderObj.TotalPrice,
                            PaymentMethod = SalesOrderObj.PaymentMethod,
                            PaidOnDate = SalesOrderObj.PaidOnDate,
                            SaleDate = SalesOrderObj.SaleDate,
                            ShippedOnDate = SalesOrderObj.ShippedOnDate,
                            SaleDateConverted = SalesOrderObj.SaleDateConverted,
                            Condition = SalesOrderObj.Condition,
                            Location = SalesOrderObj.Location
                        };
                        dbContext.SalesOrderDetails.Add(salesOrder);
                        dbContext.SaveChanges();
                        Id = salesOrder.Id;
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                return dbContext.SalesOrderDetails.Where(x => x.Id == Id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateSalesOrderDetail")]
        [HttpPost]
        public object UpdateSalesOrderDetail(Models.SalesOrderDetailsHelper SalesOrderObj)
        {            
            try
            {

                if (SalesOrderObj.SKU != null)
                {
                    SalesOrderObj.SKU = constantHelpers.GetSevenDigitSkuString(SalesOrderObj.SKU);
                }
                APIName = APIName + "UpdateSalesOrderDetail";
                LogMessage = "Data Updated Successfully.";
                var SalesOrderDetail = dbContext.SalesOrderDetails.Where(x => x.Id == SalesOrderObj.Id).FirstOrDefault();
                if (SalesOrderDetail != null)
                {
                    SalesOrderDetail.SalesRecordNumber = SalesOrderObj.SalesRecordNumber ?? SalesOrderDetail.SalesRecordNumber;
                    SalesOrderDetail.UserId = SalesOrderObj.UserId ?? SalesOrderDetail.UserId;
                    SalesOrderDetail.BuyerFullName = SalesOrderObj.BuyerFullName ?? SalesOrderDetail.BuyerFullName;
                    SalesOrderDetail.ItemNumber = SalesOrderObj.ItemNumber ?? SalesOrderDetail.ItemNumber;
                    SalesOrderDetail.ItemTitle = SalesOrderObj.ItemTitle ?? SalesOrderDetail.ItemTitle;
                    SalesOrderDetail.SKU = SalesOrderObj.SKU ?? SalesOrderDetail.SKU;
                    SalesOrderDetail.UPC = SalesOrderObj.UPC ?? SalesOrderDetail.UPC;
                    SalesOrderDetail.Quantity = SalesOrderObj.Quantity ?? SalesOrderDetail.Quantity;
                    SalesOrderDetail.SalePrice = SalesOrderObj.SalePrice ?? SalesOrderDetail.SalePrice;
                    SalesOrderDetail.ShippingAndHandling = SalesOrderObj.ShippingAndHandling ?? SalesOrderDetail.ShippingAndHandling;
                    SalesOrderDetail.US_TaX = SalesOrderObj.US_TaX ?? SalesOrderDetail.US_TaX;
                    SalesOrderDetail.TotalPrice = SalesOrderObj.TotalPrice ?? SalesOrderDetail.TotalPrice;
                    SalesOrderDetail.PaymentMethod = SalesOrderObj.PaymentMethod ?? SalesOrderDetail.PaymentMethod;
                    SalesOrderDetail.PaidOnDate = SalesOrderObj.PaidOnDate ?? SalesOrderDetail.PaidOnDate;
                    SalesOrderDetail.SaleDate = SalesOrderObj.SaleDate ?? SalesOrderDetail.SaleDate;
                    SalesOrderDetail.SaleDateConverted = SalesOrderObj.SaleDateConverted ?? SalesOrderDetail.SaleDateConverted;
                    SalesOrderDetail.Condition = SalesOrderObj.Condition ?? SalesOrderDetail.Condition;
                    SalesOrderDetail.Location = SalesOrderObj.Location ?? SalesOrderDetail.Location;
                    SalesOrderDetail.IsProcessed = SalesOrderObj.IsProcessed;
                    SalesOrderDetail.IsMissing = SalesOrderObj.IsMissing;
                    //if (SalesOrderObj.IsProcessed == true)
                    //{
                    //    SalesOrderDetail.ShippedOnDate = DateTime.Now;
                    //}
                    //if (SalesOrderObj.IsMissing == true)
                    //{
                    //    SalesOrderDetail.ShippedOnDate = DateTime.Now;
                    //}

                    if (SalesOrderObj.IsProcessed == true) // if item is sold then it should be removed from inventory correction 
                    {
                        var invCorrection = dbContext.InventoryCorrection.Where(x => x.Location == SalesOrderDetail.Location && x.SKU == SalesOrderDetail.SKU).FirstOrDefault();
                        if (invCorrection != null)
                        {
                            dbContext.InventoryCorrection.Remove(invCorrection);
                        }

                        var logs = dbContext.Logs.Where(x => x.Id == SalesOrderObj.LogId).FirstOrDefault();
                        if (logs != null)
                        {
                            var log = new Models.Logs
                            {
                                LogId = logs.LogId,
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
                                TransactionType = "Sold",
                                Status = logs.Status,
                                Note = logs.Note
                            };
                            dbContext.Logs.Add(log);
                            dbContext.SaveChanges();
                        }
                    }
                }
                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                var Result = dbContext.SalesOrderDetails.Where(x => x.Id == SalesOrderObj.Id).FirstOrDefault();
                if (Result != null)
                {
                    GetRatesforOrders(Result.SalesRecordNumber.ToString());
                }
                return Result;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
        [Route("MarkSalesOrderDetailAsProcessedBySkuAndLocation")]
        [HttpPost]
        public object MarkSalesOrderDetailAsProcessedBySkuAndLocation(Models.MarkAsMissinghelper SalesOrderObj)
        {
            try
            {
                if (SalesOrderObj.SKU != null)
                {
                    SalesOrderObj.SKU = constantHelpers.GetSevenDigitSkuString(SalesOrderObj.SKU);
                }
                APIName = APIName + "MarkSalesOrderDetailAsProcessedBySkuAndLocation";
                LogMessage = "Data Updated Successfully.";
                var SalesOrderDetail = dbContext.SalesOrderDetails.Where(x => x.Location == SalesOrderObj.Location && x.SKU == SalesOrderObj.SKU && x.IsProcessed == false && x.IsMissing == false).FirstOrDefault();
                if (SalesOrderDetail != null)
                {
                    SalesOrderDetail.IsProcessed = SalesOrderObj.IsProcessed;
                    if (SalesOrderObj.IsProcessed == true)
                    {
                        SalesOrderDetail.ShippedOnDate = DateTime.Now;
                    }
                    if (SalesOrderObj.IsProcessed == true) // if item is sold then it should be removed from inventory correction 
                    {
                        var invCorrection = dbContext.InventoryCorrection.Where(x => x.Location == SalesOrderDetail.Location && x.SKU == SalesOrderDetail.SKU).FirstOrDefault();
                        if (invCorrection != null)
                        {
                            dbContext.InventoryCorrection.Remove(invCorrection);
                        }
                    }
                }
                dbContext.SaveChanges();

                if (SalesOrderObj.LogId != null)
                {
                    var logs = dbContext.Logs.Where(x => x.Id == SalesOrderObj.LogId).FirstOrDefault();
                    if (logs != null)
                    {
                        var MaxLogID = dbContext.Logs.Select(x => x.LogId).Max();
                        var Newlog = new Models.Logs
                        {
                            LogId = MaxLogID + 1,
                            Print = logs.Print,
                            ProductName = logs.ProductName,
                            UPC = logs.UPC,
                            Platform = logs.Platform,
                            UniqueID = logs.UniqueID,
                            SKU = logs.SKU,
                            SalePrice = null, // null
                            Quantity = -1, //-1
                            Category = logs.Category,
                            Condition = logs.Condition,
                            Location = logs.Location,
                            dateTime = DateTime.UtcNow,
                            TransactionType = "Sold",
                            Status = logs.Status,
                            Note = logs.Note
                        };
                        dbContext.Logs.Add(Newlog);
                        dbContext.SaveChanges();
                    }
                }

                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return dbContext.SalesOrderDetails.Where(x => x.Id == SalesOrderDetail.Id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
        // New Code
        [Route("GetSalesOrderDetail")]
        [HttpGet]
        public object GetSalesOrderDetail(string ItemTitle, string Location, string UserId)
        {
            try
            {
                APIName = APIName + "GetSalesOrderDetail";
                LogMessage = "Data Retrieved Successfully.";
                var PrvCount = 100;
                var SODList = new List<SalesOrderDetails>();
                List<SalesOrderPicking> salesOrdersList = new List<SalesOrderPicking>();
                var PickingOrder = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserId).Select(x => new { x.PickingOrder, x.PickingType }).FirstOrDefault();
                
                var SalesOrderDetails = dbContext.SaleOrderDetailsHelperPicking.FromSqlRaw("SP_GET_SALES_ORDER_DETAILS @p0,@p1,@p2", parameters: new object[] { ItemTitle, Location, PickingOrder.PickingType }).ToList();
                
                if (PickingOrder.PickingOrder == null || PickingOrder.PickingOrder.ToLower() == "asc")
                {
                    SalesOrderDetails = SalesOrderDetails.OrderBy(x => PadNumbers(x.Location)).ToList();
                }
                else
                {
                    SalesOrderDetails = SalesOrderDetails.OrderByDescending(x => PadNumbers(x.Location)).ToList();
                }
                if (SalesOrderDetails.Count > 0)
                {
                    var location = SalesOrderDetails[0].Location;
                    //salesOrdersObj.salesOrder = new List<SalesOrder>();
                    SalesOrderPicking salesOrderObj = new SalesOrderPicking();
                    salesOrderObj.locationId = location;
                    salesOrderObj.AddedDateTime = SalesOrderDetails[0].AddedDateTime;
                    salesOrderObj.data = new List<Models.SaleOrderDetailsHelperPicking>();
                    foreach (var SalesOrderDetail in SalesOrderDetails)
                    {
                        var UnProcessedOrMissingOrder = SalesOrderDetails.Where(x => x.Location == SalesOrderDetail.Location && x.IsProcessed == false && x.IsMissing == false).FirstOrDefault();
                        if (UnProcessedOrMissingOrder == null)
                        {
                            continue;
                        }
                        if (salesOrderObj.locationId != SalesOrderDetail.Location)
                        {
                            if (salesOrderObj.data.Count > 0)
                            {
                                salesOrdersList.Add(salesOrderObj);
                            }
                            salesOrderObj = new SalesOrderPicking();
                            salesOrderObj.locationId = SalesOrderDetail.Location;
                            salesOrderObj.AddedDateTime = SalesOrderDetail.AddedDateTime;
                            salesOrderObj.data = new List<Models.SaleOrderDetailsHelperPicking>();
                        }

                        Models.SaleOrderDetailsHelperPicking orderDetails = new Models.SaleOrderDetailsHelperPicking();
                        //orderDetails.Id = SalesOrderDetail.Id;
                        SaleOrderDetailsHelperPicking ObjSalesOrderDetails = new SaleOrderDetailsHelperPicking();
                        ObjSalesOrderDetails.AddedDateTime = SalesOrderDetail.AddedDateTime;
                        ObjSalesOrderDetails.BuyerFullName = SalesOrderDetail.BuyerFullName;
                        ObjSalesOrderDetails.Condition = SalesOrderDetail.Condition;
                        ObjSalesOrderDetails.EbaySalesId = SalesOrderDetail.EbaySalesId;
                        ObjSalesOrderDetails.Id = SalesOrderDetail.Id;
                        ObjSalesOrderDetails.IsMissing = SalesOrderDetail.IsMissing;
                        ObjSalesOrderDetails.IsProcessed = SalesOrderDetail.IsProcessed;
                        ObjSalesOrderDetails.ItemNumber = SalesOrderDetail.ItemNumber;
                        ObjSalesOrderDetails.ItemTitle = SalesOrderDetail.ItemTitle;
                        ObjSalesOrderDetails.Location = SalesOrderDetail.Location;
                        ObjSalesOrderDetails.PaidOnDate = SalesOrderDetail.PaidOnDate;
                        ObjSalesOrderDetails.NotFoundInInventory = SalesOrderDetail.NotFoundInInventory;
                        ObjSalesOrderDetails.PaymentMethod = SalesOrderDetail.PaymentMethod;
                        ObjSalesOrderDetails.Quantity = SalesOrderDetail.Quantity;
                        ObjSalesOrderDetails.SKU = SalesOrderDetail.SKU;
                        ObjSalesOrderDetails.SaleDate = SalesOrderDetail.SaleDate;
                        ObjSalesOrderDetails.SaleDateConverted = SalesOrderDetail.SaleDateConverted;
                        ObjSalesOrderDetails.SalePrice = SalesOrderDetail.SalePrice;
                        ObjSalesOrderDetails.SalesRecordNumber = SalesOrderDetail.SalesRecordNumber;
                        ObjSalesOrderDetails.ShippedOnDate = SalesOrderDetail.ShippedOnDate;
                        ObjSalesOrderDetails.ShippingAndHandling = SalesOrderDetail.ShippingAndHandling;
                        ObjSalesOrderDetails.TotalPrice = SalesOrderDetail.TotalPrice;
                        ObjSalesOrderDetails.UPC = SalesOrderDetail.UPC;
                        ObjSalesOrderDetails.US_TaX = SalesOrderDetail.US_TaX;
                        ObjSalesOrderDetails.UserId = SalesOrderDetail.UserId;
                        ObjSalesOrderDetails.Images = SalesOrderDetail.Images;
                        
                        var count = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == SalesOrderDetail.SalesRecordNumber).Count();
                        //var count = dbContext.SalesOrderDetails.AsQueryable().Where(x => x.SalesRecordNumber == SalesOrderDetail.SalesRecordNumber).ToList().Count();
                        if (count > 1)
                        {
                            PrvCount = count;
                            ObjSalesOrderDetails.IsMultiple = true;
                        }
                        else
                        {
                            ObjSalesOrderDetails.IsMultiple = false;
                        }
                        orderDetails = ObjSalesOrderDetails;
                        salesOrderObj.data.Add(ObjSalesOrderDetails);
                    }
                    if (salesOrderObj.data.Count > 0)
                    {
                        salesOrdersList.Add(salesOrderObj);
                    }
                }
                //ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                //eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                //var env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
                //if (env == ConstantHelpers.prodEnvironment)
                //{
                //    eBayAPIsHelper.RefreshEbayListingAndOrders(dbContext);
                //}
                return salesOrdersList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        //[Route("GetSalesOrderDetailx")]
        //[HttpGet]
        //public object GetSalesOrderDetailx(string ItemTitle, string Location, string UserId)
        //{
        //    try
        //    {
        //        APIName += "GetSalesOrderDetail";
        //        LogMessage = "Data Retrieved Successfully.";
        //        List<SalesOrderHelper.SalesOrderDetailForPicking> salesOrdersList = new List<SalesOrderHelper.SalesOrderDetailForPicking>();
        //        var PickingOrder = dbContext.UserPrinterSettings.Where(x => x.UserId == UserId).Select(x => x.PickingOrder).FirstOrDefault();

        //        var SalesOrderDetails = dbContext.GetSalesOrderDetails.FromSqlRaw("SP_GET_SALES_ORDER_DETAILS @p0, @p1", parameters: new[] { ItemTitle, Location }).ToList();
        //        if (PickingOrder == null || PickingOrder.ToLower() == "asc")
        //        {
        //            SalesOrderDetails = SalesOrderDetails.OrderBy(x => PadNumbers(x.Location)).ToList();
        //        }
        //        else
        //        {
        //            SalesOrderDetails = SalesOrderDetails.OrderByDescending(x => PadNumbers(x.Location)).ToList();
        //        }
        //        if (SalesOrderDetails.Count > 0)
        //        {
        //            var location = SalesOrderDetails[0].Location;
        //            //salesOrdersObj.salesOrder = new List<SalesOrder>();
        //            SalesOrderHelper.SalesOrderDetailForPicking salesOrderObj = new SalesOrderHelper.SalesOrderDetailForPicking
        //            {
        //                locationId = location,
        //                AddedDateTime = SalesOrderDetails[0].AddedDateTime,
        //                data = new List<GetSalesOrderDetails>()
        //            };
        //            foreach (var SalesOrderDetail in SalesOrderDetails)
        //            {
        //                var UnProcessedOrMissingOrder = SalesOrderDetails.Where(x => x.Location == SalesOrderDetail.Location && x.IsProcessed == false && x.IsMissing == false).FirstOrDefault();
        //                if (UnProcessedOrMissingOrder == null)
        //                {
        //                    continue;
        //                }
        //                if (salesOrderObj.locationId != SalesOrderDetail.Location)
        //                {
        //                    if (salesOrderObj.data.Count > 0)
        //                    {
        //                        salesOrdersList.Add(salesOrderObj);
        //                    }
        //                    salesOrderObj = new SalesOrderHelper.SalesOrderDetailForPicking
        //                    {
        //                        locationId = SalesOrderDetail.Location,
        //                        AddedDateTime = SalesOrderDetail.AddedDateTime,
        //                        data = new List<GetSalesOrderDetails>()
        //                    };
        //                }

        //                //SalesOrderDetailsPickingHelper orderDetails = new SalesOrderDetailsPickingHelper();
        //                ////orderDetails.Id = SalesOrderDetail.Id;
        //                //orderDetails = SalesOrderDetail;
        //                salesOrderObj.data.Add(SalesOrderDetail);
        //            }
        //            if (salesOrderObj.data.Count > 0)
        //            {
        //                salesOrdersList.Add(salesOrderObj);
        //            }
        //        }
        //        ApiLogs(APIName, LogMessage, true);
        //        //eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        //        //var env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
        //        //if (env == prodEnvironment)
        //        //{
        //        //    eBayAPIsHelper.RefreshEbayListingAndOrders(dbContext);
        //        //}
        //        return salesOrdersList;
        //    }
        //    catch (Exception ex)
        //    {
        //        ApiLogs(APIName, ex.ToString(), false);
        //        var err = ex;
        //        return ex.ToString();
        //    }
        //}



        [Route("GetMissingSalesOrders")]
        [HttpGet]
        public object GetMissingSalesOrders()
        {
            try
            {
                APIName += "GetMissingSalesOrders";
                LogMessage = "Data Retrieved Successfully.";
                List<SalesOrder> salesOrdersList = new List<SalesOrder>();
                //var SalesOrderDetails = dbContext.SalesOrderDetailsPickingHelper.Where(x => x.IsMissing == true).ToList();
                var SalesOrderDetails = dbContext.SalesOrderDetailsPickingHelper.FromSqlRaw("GetMissingSalesOrders").ToList();
                SalesOrderDetails = SalesOrderDetails.OrderBy(x => PadNumbers(x.Location)).ToList();
                if (SalesOrderDetails.Count > 0)
                {
                    var location = SalesOrderDetails[0].Location;
                    //salesOrdersObj.salesOrder = new List<SalesOrder>();
                    SalesOrder salesOrderObj = new SalesOrder
                    {
                        locationId = location,
                        AddedDateTime = SalesOrderDetails[0].AddedDateTime,
                        data = new List<SalesOrderDetailsPickingHelper>()
                    };
                    foreach (var SalesOrderDetail in SalesOrderDetails)
                    {
                        if (salesOrderObj.locationId != SalesOrderDetail.Location)
                        {
                            if (salesOrderObj.data.Count > 0)
                            {
                                salesOrdersList.Add(salesOrderObj);
                            }
                            salesOrderObj = new SalesOrder
                            {
                                locationId = SalesOrderDetail.Location,
                                AddedDateTime = SalesOrderDetail.AddedDateTime,
                                data = new List<SalesOrderDetailsPickingHelper>()
                            };
                        }

                        //SalesOrderDetailsPickingHelper orderDetails = new SalesOrderDetailsPickingHelper();
                        ////orderDetails.Id = SalesOrderDetail.Id;
                        //orderDetails = SalesOrderDetail;
                        salesOrderObj.data.Add(SalesOrderDetail);
                    }
                    if (salesOrderObj.data.Count > 0)
                    {
                        salesOrdersList.Add(salesOrderObj);
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                return salesOrdersList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateProductsProcessedAndMissingStaus")]
        [HttpPost]
        public bool UpdateProductsProcessedAndMissingStaus()
        {
            try
            {
                APIName = APIName + "UpdateProductsProcessedAndMissingStaus";
                LogMessage = "Data Updated Successfully.";
                dbContext.Database.ExecuteSqlRaw("SP_UPDATE_PRODUCTS_PROCESSED_AND_MISSING_STATUS");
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


        [Route("MarkMissingProductsAsProcessed")]
        [HttpPost]
        public bool MarkMissingProductsAsProcessed()
        {
            try
            {
                APIName = APIName + "MarkMissingProductsAsProcessed";
                LogMessage = "Data Updated Successfully.";
                dbContext.Database.ExecuteSqlRaw("SP_MARK_MISSING_PRODUCTS_AS_PROCESSED");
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

        [Route("DeleteSalesOrderRecords")]
        [HttpPost]
        public bool DeleteSalesOrderRecords()
        {
            try
            {
                APIName = APIName + "DeleteSalesOrderRecords";
                LogMessage = "Data Deleted Successfully.";
                //context.Database.ExecuteSqlCommand("TRUNCATE TABLE [TableName]");
                var SalesOrderDetails = dbContext.SalesOrderDetails.ToList();
                foreach (var SalesOrderDetail in SalesOrderDetails)
                {
                    dbContext.SalesOrderDetails.Remove(SalesOrderDetail);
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

        [Route("DeleteSalesOrderRecordById")]
        [HttpPost]
        public bool DeleteSalesOrderRecordById(Models.SalesOrderDetails salesOrders)
        {
            try
            {
                APIName = APIName + "DeleteSalesOrderRecordById";
                LogMessage = "Data Delted Successfully.";
                var SalesOrderDetail = dbContext.SalesOrderDetails.Where(x => x.Id == salesOrders.Id).FirstOrDefault();
                if (SalesOrderDetail != null)
                {
                    dbContext.SalesOrderDetails.Remove(SalesOrderDetail);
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

        [Route("GetOrders")]
        [HttpGet]
        public object GetOrders(string UserId=null)
        {
            try
            {
                
                APIName = APIName + "GetOrders";
                LogMessage = "Data Retrieved Successfully.";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                
                if (UserId != null)
                {
                    var UserDetail = dbContext.UserSettingsForPicking.Where(x=>x.UserId==UserId).FirstOrDefault();
                    if (UserDetail != null)
                    {
                        if (UserDetail.PickingType == 1)
                        {
                            var Result = dbContext.Orders.FromSqlRaw("SP_GET_ORDERS_Today_shipped");
                            return Result;
                        }
                        else
                        {
                            var Result = dbContext.Orders.FromSqlRaw("SP_GET_ORDERS");
                            return Result;
                        }
                    }
                }
                
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        [Route("GetUnprocessedOrdersSummary")]
        [HttpGet]
        public object GetUnprocessedOrdersSummary()
        {
            try
            {
                APIName += "GetUnprocessedOrdersSummary";
                LogMessage = "Data Retrieved Successfully.";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                //var SalesOrderDetails = dbContext.SalesOrderDetails.Where(x => x.IsProcessed == false).ToList();
                var SalesOrderDetails = dbContext.SalesOrderDetailsPickingHelper.FromSqlRaw("GetUnprocessedOrdersSummary").ToList();

                SalesOrderDetails = SalesOrderDetails.OrderBy(x => x.Location == null).ThenBy(x => PadNumbers(x.Location)).ToList();
                //SalesOrderDetails = SalesOrderDetails.OrderBy(x => PadNumbers(x.Location)).ToList();

                List<SalesOrder> salesOrdersList = new List<SalesOrder>();
                if (SalesOrderDetails.Count > 0)
                {
                    var location = SalesOrderDetails[0].Location;
                    SalesOrder salesOrderObj = new SalesOrder();
                    salesOrderObj.locationId = location;
                    salesOrderObj.AddedDateTime = SalesOrderDetails[0].AddedDateTime;
                    salesOrderObj.data = new List<SalesOrderDetailsPickingHelper>();
                    foreach (var SalesOrderDetail in SalesOrderDetails)
                    {
                        if (salesOrderObj.locationId != SalesOrderDetail.Location)
                        {
                            if (salesOrderObj.data.Count > 0)
                            {
                                salesOrdersList.Add(salesOrderObj);
                            }
                            salesOrderObj = new SalesOrder();
                            salesOrderObj.locationId = SalesOrderDetail.Location;
                            salesOrderObj.AddedDateTime = SalesOrderDetail.AddedDateTime;
                            salesOrderObj.data = new List<SalesOrderDetailsPickingHelper>();
                        }

                        //Models.SalesOrderDetails orderDetails = new Models.SalesOrderDetails();
                        ////orderDetails.Id = SalesOrderDetail.Id;
                        //orderDetails = SalesOrderDetail;
                        salesOrderObj.data.Add(SalesOrderDetail);
                    }
                    if (salesOrderObj.data.Count > 0)
                    {
                        salesOrdersList.Add(salesOrderObj);
                    }
                }
                return salesOrdersList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        [Route("GetNewLocationForMissingitems")]
        [HttpGet]
        public object GetNewLocationForMissingitems(bool? LocationOrderByDescending, string UserId, string Location)
        {
            try
            {
                APIName = APIName + "GetNewLocationForMissingitems";
                LogMessage = "Data Retrieved Successfully.";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                var PickingOrder = dbContext.UserPrinterSettings.Where(x => x.UserId == UserId).Select(x => x.PickingOrder).FirstOrDefault();

                //var SalesOrderDetails = dbContext.SalesOrderDetails.Where(x => x.IsProcessed == false && x.IsMissing == true).OrderBy(x => x.SKU).ToList();
                var SalesOrderDetails = dbContext.SalesOrderDetailsPickingHelper.FromSqlRaw("GetNewLocationForMissingitems").ToList();
                if (SalesOrderDetails.Count > 0)
                {
                    var tempSku = "";
                    //var tempCount = 0;
                    var UniquelogsLocations = new List<UniquelogsLocations>();
                    var UniquelogsLocationsObj = new UniquelogsLocations();
                    foreach (var SalesOrderDetail in SalesOrderDetails)
                    {
                        if (SalesOrderDetail.SKU == tempSku)
                        {
                            UniquelogsLocationsObj = UniquelogsLocations.Where(x => x.Location != SalesOrderDetail.Location && x.Quantity > 0).FirstOrDefault();
                            if (UniquelogsLocationsObj != null)
                            {
                                SalesOrderDetail.Location = UniquelogsLocationsObj.Location;
                                UniquelogsLocationsObj.Quantity -= 1;
                            }
                            else
                            {
                                SalesOrderDetail.Location = null;
                            }
                        }
                        else
                        {
                            tempSku = SalesOrderDetail.SKU;
                            UniquelogsLocations = dbContext.UniquelogsLocations.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU @p0", parameters: new[] { SalesOrderDetail.SKU }).ToList();
                            if (UniquelogsLocations.Count > 0)
                            {
                                if (LocationOrderByDescending == true)
                                {
                                    UniquelogsLocations = UniquelogsLocations.Where(x => x.Location != null).OrderByDescending(x => PadNumbers(x.Location)).ToList();
                                }
                                else
                                {
                                    UniquelogsLocations = UniquelogsLocations.Where(x => x.Location != null).OrderBy(x => PadNumbers(x.Location)).ToList();
                                }
                            }
                            if (Location == null)
                            {
                                UniquelogsLocationsObj = UniquelogsLocations.Where(x => x.Location != SalesOrderDetail.Location).FirstOrDefault();
                            }
                            else
                            {
                                UniquelogsLocationsObj = UniquelogsLocations.Where(x => x.Location == Location).FirstOrDefault();
                            }
                            if (UniquelogsLocationsObj != null)
                            {
                                SalesOrderDetail.Location = UniquelogsLocationsObj.Location;
                                SalesOrderDetail.UserId = UniquelogsLocationsObj.LogId.ToString();
                                UniquelogsLocationsObj.Quantity -= 1;
                            }
                            else
                            {
                                SalesOrderDetail.Location = null;
                            }
                        }
                    }
                }
                if (PickingOrder == null || PickingOrder.ToLower() == "asc")
                {
                    SalesOrderDetails = SalesOrderDetails.Where(x => x.Location != null).OrderBy(x => PadNumbers(x.Location)).ToList();
                }
                else
                {
                    SalesOrderDetails = SalesOrderDetails.Where(x => x.Location != null).OrderByDescending(x => PadNumbers(x.Location)).ToList();
                }
                List<SalesOrder> salesOrdersList = new List<SalesOrder>();
                if (SalesOrderDetails.Count > 0)
                {
                    var location = SalesOrderDetails[0].Location;
                    SalesOrder salesOrderObj = new SalesOrder();
                    salesOrderObj.locationId = location;
                    salesOrderObj.AddedDateTime = SalesOrderDetails[0].AddedDateTime;
                    try
                    {
                        salesOrderObj.LogId = Convert.ToInt64(SalesOrderDetails[0].UserId);
                    }
                    catch (Exception ex)
                    {
                        salesOrderObj.LogId = null;
                    }
                    salesOrderObj.data = new List<Models.SalesOrderDetailsPickingHelper>();
                    foreach (var SalesOrderDetail in SalesOrderDetails)
                    {
                        if (salesOrderObj.locationId != SalesOrderDetail.Location)
                        {
                            if (Location != null && salesOrderObj.data.Count > 0)
                            {
                                salesOrdersList.Add(salesOrderObj);
                            }
                            else
                            {
                                salesOrdersList.Add(salesOrderObj);
                            }
                            salesOrderObj = new SalesOrder();
                            salesOrderObj.locationId = SalesOrderDetail.Location;
                            salesOrderObj.AddedDateTime = SalesOrderDetail.AddedDateTime;
                            try
                            {
                                salesOrderObj.LogId = Convert.ToInt64(SalesOrderDetail.UserId);
                            }
                            catch (Exception ex)
                            {
                                salesOrderObj.LogId = null;
                            }
                            salesOrderObj.data = new List<Models.SalesOrderDetailsPickingHelper>();
                        }

                        //Models.SalesOrderDetails orderDetails = new Models.SalesOrderDetails();
                        ////orderDetails.Id = SalesOrderDetail.Id;
                        //orderDetails = SalesOrderDetail;
                        if (Location != null)
                        {
                            salesOrderObj.data.Add(SalesOrderDetail);
                        }
                    }
                    if (Location != null && salesOrderObj.data.Count > 0)
                    {
                        salesOrdersList.Add(salesOrderObj);
                    }
                    else
                    {
                        salesOrdersList.Add(salesOrderObj);
                    }
                }
                return salesOrdersList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        [Route("GetLatestSalesOrderDetailID")]
        [HttpGet]
        public object GetLatestSalesOrderDetailID()
        {
            try
            {
                APIName = APIName + "GetLatestSalesOrderDetailID";
                LogMessage = "Data Retrieved Successfully.";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                var SalesOrderDetails = dbContext.SalesOrderDetails.OrderByDescending(x => x.Id).Select(x => new { x.SalesRecordNumber, x.Id }).FirstOrDefault();
                return SalesOrderDetails;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        [Route("GetSalesOrderDetailsProcessedData")]
        [HttpGet]
        public object GetSalesOrderDetailsProcessedData(string location, DateTime? date, int pageNumber, int pageSize, string searchQuery = null)
        {
            try
            {
                APIName = APIName + "GetSalesOrderDetailsProcessedData";
                LogMessage = "Data Retrieved Successfully.";
                ApiLogs(APIName, LogMessage, true);
                var SalesOrderDetails = dbContext.SalesOrderDetailsProcessedDataResult.FromSqlRaw("GET_SALES_ORDER_DETAILS_PROCESSED_DATA_BY_FILTERS @p0,@p1,@p2,@p3,@p4", parameters: new object[] { location, date, pageNumber, pageSize, searchQuery }).ToList();
                //SalesOrderDetails = SalesOrderDetails.OrderBy(x => PadNumbers(x.Location)).ToList();

                //List<SalesOrderDetailsProcessedData> salesOrdersList = new List<SalesOrderDetailsProcessedData>();
                //if (SalesOrderDetails.Count > 0)
                //{
                //    string location_ = SalesOrderDetails[0].Location;
                //    SalesOrderDetailsProcessedData salesOrderObj = new SalesOrderDetailsProcessedData();
                //    salesOrderObj.locationId = location_; 
                //    salesOrderObj.data = new List<SalesOrderDetailsProcessedDataResult>();
                //    foreach (var SalesOrderDetail in SalesOrderDetails)
                //    {
                //        if (salesOrderObj.locationId != SalesOrderDetail.Location)
                //        {
                //            if (salesOrderObj.data.Count > 0)
                //            {
                //                salesOrdersList.Add(salesOrderObj);
                //            }
                //            salesOrderObj = new SalesOrderDetailsProcessedData();
                //            salesOrderObj.locationId = SalesOrderDetail.Location; 
                //            salesOrderObj.data = new List<Models.SalesOrderDetailsProcessedDataResult>();
                //        }

                //        SalesOrderDetailsProcessedDataResult orderDetails = new SalesOrderDetailsProcessedDataResult();
                //        //orderDetails.Id = SalesOrderDetail.Id;
                //        orderDetails = SalesOrderDetail;
                //        salesOrderObj.data.Add(orderDetails);
                //    }
                //    if (salesOrderObj.data.Count > 0)
                //    {
                //        salesOrdersList.Add(salesOrderObj);
                //    }
                //}
                //return salesOrdersList; 
                return SalesOrderDetails;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        [Route("GetAllSalesRecordNumbersFromSalesOrderDetails")]
        [HttpGet]
        public object GetAllSalesRecordNumbersFromSalesOrderDetails()
        {
            try
            {
                APIName = APIName + "GetAllSalesRecordNumbersFromSalesOrderDetails";
                LogMessage = "Data Retrieved Successfully.";
                ApiLogs(APIName, LogMessage, true);
                var SalesOrderDetail = dbContext.SalesOrderDetails.Select(x => x.SalesRecordNumber).OrderByDescending(x => x).ToList();

                return SalesOrderDetail;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        [Route("GetSalesOrderDetailsHistoryBySKU")]
        [HttpGet]
        public List<GET_EBAY_SALES_TABLE_HISTORY_BY_SKU> GetSalesOrderDetailsHistoryBySKU(string SKU, string StoreName)
        {
            try
            {
                if (SKU != null)
                {
                    SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                }
                APIName += "GetSalesOrderDetailsBySKU";
                LogMessage = "Data Retrieved Successfully.";
                var SalesOrderDetail = dbContext.GET_EBAY_SALES_TABLE_HISTORY_BY_SKU.FromSqlRaw("GET_EBAY_SALES_TABLE_HISTORY_BY_SKU @p0,@p1", parameters: new object[] { SKU, StoreName }).ToList();
                return SalesOrderDetail;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return new List<GET_EBAY_SALES_TABLE_HISTORY_BY_SKU>();
            }
        }

        [Route("GetSalesOrderDetailsLocations")]
        [HttpGet]
        public object GetSalesOrderDetailsLocations(string UserId)
        {
            try
            {
                APIName = APIName + "GetSalesOrderDetailsLocations";
                LogMessage = "Data Retrieved Successfully.";
                ApiLogs(APIName, LogMessage, true);
                var Loc = new List<string>();
                var PickingOrder = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserId).Select(x => new { x.PickingOrder, x.PickingType }).FirstOrDefault();
                if (PickingOrder != null)
                {
                    var locations = dbContext.ItemLocations.FromSqlRaw("SP_GET_ORDERS_ITEM_LOCATIONS @p0", parameters: new object[] { Convert.ToInt32(PickingOrder.PickingType) }).ToList();

                    if (locations != null)
                    {
                        if (PickingOrder == null || PickingOrder.PickingOrder.ToLower() == "asc")
                        {
                            locations = locations.OrderBy(x => PadNumbers(x.Location)).ToList();
                        }
                        else
                        {
                            locations = locations.OrderByDescending(x => PadNumbers(x.Location)).ToList();
                        }
                    }
                    foreach (var item in locations)
                    {
                        Loc.Add(item.Location);
                    }
                    return Loc;
                }
                return false;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
                
            }
                //try
                //{
                //    APIName = APIName + "GetSalesOrderDetailsLocations";
                //    LogMessage = "Data Retrieved Successfully.";
                //    ApiLogs(APIName, LogMessage, true);
                //    var PickingOrder = dbContext.UserSettingsForPicking.Where(x => x.UserId == UserId).Select(x => x.PickingOrder).FirstOrDefault();

                //    var locations = dbContext.SalesOrderDetails.Where(x => x.IsProcessed == false && x.IsMissing == false && x.Location != null && x.Location != "TEMP").Select(x => x.Location).Distinct().ToList();

                //    if (locations != null)
                //    {
                //        if (PickingOrder == null || PickingOrder.ToLower() == "asc")
                //        {
                //            locations = locations.OrderBy(x => PadNumbers(x)).ToList();
                //        }
                //        else
                //        {
                //            locations = locations.OrderByDescending(x => PadNumbers(x)).ToList();
                //        }
                //    }
                //    return locations;
                //}
                //catch (Exception ex)
                //{
                //    ApiLogs(APIName, ex.ToString(), false);
                //    var err = ex;
                //    return null;
                //}
            }
        
        public async Task GetRatesforOrders(string SalesRecordNumber)
        {
            Task.Run(() =>
            {
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext _context = new ApplicationDbContext(Conn);
                ShipmentHelper Obj = new ShipmentHelper();

                Obj.GetRatesWhilePicking(SalesRecordNumber, _context, false);
            });
           
        }

        [Route("LoopForPicking")]
        [HttpGet]
        public object LoopForPicking(int start,int end)
        {
            int id = start;
            for (int i = id; i <= end; i++)
            {
                var client = new RestClient("http://209.145.48.135:8098/api/SalesOrderDetails/UpdateSalesOrderDetail");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                var body = @"{
            " + "\n" +
                @"  ""id"": " + id + "," + "\n" +

                @"  ""IsProcessed"" : true,
            " + "\n" +
                @"  ""IsMissing"" : false
            " + "\n" +
                @"}
            " + "\n" +
                @"";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                id++;
            }
            return true;
        }


    }

}
