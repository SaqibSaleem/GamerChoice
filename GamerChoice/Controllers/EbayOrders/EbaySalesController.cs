using SkuScanningApp.Controllers;
using Quartz;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sku_scanning_app.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;
using System.Text.RegularExpressions;
using System.Data;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
//using Sku_scanning_app.Models.JobSchedular;
using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Models.Helpers.EBaySaleOrderHelpers;
using ClosedXML.Excel;
using System.Data.OleDb;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Net;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
//using Excel = Microsoft.Office.Interop.Excel;

namespace Sku_scanning_app.Controllers.EbayOrders
{
    public class EbaySalesController : Controller
    {
        public ApplicationDbContext dbContext;
        public readonly IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;

        public EbaySalesController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext; 
        }

        //public EbaySalesController(ApplicationDbContext context)
        //{


        //    dbContext = context;

        //}
        [Authorize(Policy = "AdminPolicy")]
        public IActionResult Index()
        {
            ViewBag.PerPageLength = GetRecordSetting("EbaySales");
            return View();
        }
        public static string GetRecordSetting(string tableName)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext Context = new ApplicationDbContext(Conn);
            var record = Context.ManifestTableSettings.Where(p => p.TableName == "EbaySales").FirstOrDefault();
            return record.RecordPerPage;
        }
        public static List<EbayExcelExport> GetSortedDataEbaySales(string orderNo, string orderType, string offset, string limit, string GetStatus, string StartDate, string EndDate)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext Context = new ApplicationDbContext(Conn);
            int start = Convert.ToInt32(offset);
            int length = Convert.ToInt32(limit);
            List<EbayExcelExport> list1 = new List<EbayExcelExport>();
            var ebayData = Context.EbayExcelExport.FromSqlRaw("GET_DATA_FOR_EBAY_SALES @p0,@p1,@p2,@p3,@p4,@p5,@p6", parameters: new object[] { orderNo, orderType, start, length, GetStatus, StartDate, EndDate }).ToList();
            foreach (var inc in ebayData)
            {
                list1.Add(inc);
            }

            return list1;
        }
        public static List<EbayExcelExport> GetSortedDataEbaySalesBySearch(string orderNo, string orderType, string offset, string limit, string GetStatus, string StartDate, string EndDate, string SearchQuery, string NumValue)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext Context = new ApplicationDbContext(Conn);
            int start = Convert.ToInt32(offset);
            int length = Convert.ToInt32(limit);
            List<EbayExcelExport> list1 = new List<EbayExcelExport>();
            var ebayData = Context.EbayExcelExport.FromSqlRaw("GET_DATA_FOR_EBAY_SALES_SEARCH @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { orderNo, orderType, offset, limit, GetStatus, StartDate, EndDate, SearchQuery, NumValue }).ToList();
            foreach (var inc in ebayData)
            {
                list1.Add(inc);
            }

            return list1;
        }
        [HttpPost]
        public IActionResult EbaySalesOrders(string OrderStatus)
        {
            try
            {
                //Pagination
                //var Id = HttpContext.Request.Form["Id"].FirstOrDefault();
                var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
                // Skiping number of Rows count  
                var start = Request.Form["start"].FirstOrDefault();
                // Paging Length 10,20  
                var length = "";
                length = Request.Form["columns[" + 5 + "][search][value]"].FirstOrDefault();
                if (length == "")
                {
                    length = Request.Form["length"].FirstOrDefault();
                }

                // Sort Column Name  
                var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                // Sort Column Direction ( asc ,desc)  
                var sortColumnDirection = "";

                // Search Value from (Search box)  
                var searchValue = Request.Form["columns[" + 2 + "][search][value]"].FirstOrDefault();
                var orderNo = Request.Form["order[0][column]"].FirstOrDefault();
                var GetStatus = Request.Form["columns[" + 1 + "][search][value]"].FirstOrDefault();
                string StartDate = Request.Form["columns[" + 4 + "][search][value]"].FirstOrDefault();
                string EndDate = Request.Form["columns[" + 3 + "][search][value]"].FirstOrDefault();

                //var DateRangSearchQuery = Request.Form["columns[" + 9 + "][search][value]"].FirstOrDefault();
                //string[] DateRangSplit;
                //string StartDate = "";
                //string EndDate = "";
                //if (DateRangSearchQuery != "")
                //{
                //    DateRangSplit = DateRangSearchQuery.Split("|");
                //    StartDate =  DateRangSplit[1];
                //    EndDate = DateRangSplit[0];
                //}
                if (EndDate == "")
                {
                    EndDate = System.DateTime.Now.ToShortDateString();
                }

                sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();

                var getColumnName = string.Empty;
                var GetRecordPerPage = dbContext.ManifestTableSettings.Where(p => p.TableName == "EbaySales").FirstOrDefault();
                if (GetRecordPerPage != null)
                {
                    GetRecordPerPage.RecordPerPage = length;
                    dbContext.SaveChanges();
                }

                //Paging Size (10,20,50,100)  
                int pageSize = length != null ? Convert.ToInt32(length) : 0;
                int skip = start != null ? Convert.ToInt32(start) : 0;
                int recordsTotal = 0;
                var SearchQuery = "";
                var TotalCountValue = "";

                if (searchValue == "" || searchValue == null)
                {

                    List<EbayExcelExport> SaleOrderData = GetSortedDataEbaySales(orderNo, sortColumnDirection, start, length, GetStatus, StartDate, EndDate);

                    //SortData according to order and column name

                    //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();
                    List<List<string>> list1 = new List<List<string>>();

                    foreach (var inc in SaleOrderData)
                    {
                        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { inc.UPC }).ToList();

                        //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                        //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();


                        if (customerData[0] != null && customerData.Count > 0)
                        {
                            var RetailPriceSum = customerData[0].RetailPrice;
                            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                            var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                            List<string> list = new List<string>();
                            list.Add("<input class='checkbox-custom-size' type='checkbox' />");
                            list.Add(inc.SalesRecordNumber.ToString());
                            list.Add(inc.OrderId);
                            list.Add(inc.SKU);
                            list.Add(inc.UPC);
                            list.Add(inc.UserId);
                            list.Add(inc.BuyerFullName);
                            list.Add(inc.ItemNumber.ToString());
                            list.Add(inc.ItemTitle);
                            list.Add(inc.Quantity.ToString());

                            list.Add(inc.SaleDate.ToString());
                            list.Add(string.Format("{0:c}", inc.SalePrice));
                            list.Add(string.Format("{0:c}", inc.US_TaX));
                            list.Add(string.Format("{0:c}", MSRPPrice));
                            list.Add(String.Format("{0:.##}", percentege) + "%");

                            list.Add("");
                            list1.Add(list);
                        }
                        else
                        {
                            List<string> list = new List<string>();
                            list.Add("<input class='checkbox-custom-size' type='checkbox' />");
                            list.Add(inc.SalesRecordNumber.ToString());
                            list.Add(inc.OrderId);
                            list.Add(inc.SKU);
                            list.Add(inc.UPC);
                            list.Add(inc.UserId);
                            list.Add(inc.BuyerFullName);
                            list.Add(inc.ItemNumber.ToString());
                            list.Add(inc.ItemTitle);
                            list.Add(inc.Quantity.ToString());
                            list.Add(inc.SaleDate.ToString());
                            list.Add(string.Format("{0:c}", inc.SalePrice));
                            list.Add(string.Format("{0:c}", inc.US_TaX));
                            list.Add(string.Format("{0:c}", 0));
                            list.Add(Convert.ToString(0) + "%");

                            list.Add("");
                            list1.Add(list);
                        }
                        //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);

                    }

                    //total number of rows count

                    var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES_Default @p0,@p1,@p2", parameters: new object[] { GetStatus, StartDate, EndDate }).ToList();

                    recordsTotal = RecordCounter[0].RecordCounter;

                    var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

                    //Returning Json Data  
                    return Ok(jsonData);
                }
                else
                {

                    var OrignaValue = searchValue;
                    OrignaValue = OrignaValue.Replace("-", "");
                    var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(OrignaValue);
                    var SortingOrder = string.Empty;

                    List<List<string>> list1 = new List<List<string>>();
                    if (checkdigit == true)
                    {
                        SearchQuery = searchValue;
                        TotalCountValue = searchValue;
                        List<EbayExcelExport> SaleOrderData = GetSortedDataEbaySalesBySearch(orderNo, sortColumnDirection, start, length, GetStatus, StartDate, EndDate, "", searchValue);

                        //SortData according to order and column name

                        //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();


                        foreach (var inc in SaleOrderData)
                        {
                            var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { inc.UPC }).ToList();

                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                            //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();


                            if (customerData[0] != null && customerData.Count > 0)
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                                List<string> list = new List<string>();
                                list.Add("<input class='checkbox-custom-size' type='checkbox' />");
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.OrderId);
                                list.Add(inc.SKU);
                                list.Add(inc.UPC);
                                list.Add(inc.UserId);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());

                                list.Add(inc.SaleDate.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(string.Format("{0:c}", inc.US_TaX));
                                list.Add(string.Format("{0:c}", MSRPPrice));
                                list.Add(String.Format("{0:.##}", percentege) + "%");

                                list.Add("");
                                list1.Add(list);
                            }
                            else
                            {
                                List<string> list = new List<string>();
                                list.Add("<input class='checkbox-custom-size' type='checkbox' />");
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.OrderId);
                                list.Add(inc.SKU);
                                list.Add(inc.UPC);
                                list.Add(inc.UserId);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());
                                list.Add(inc.SaleDate.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(string.Format("{0:c}", inc.US_TaX));
                                list.Add(string.Format("{0:c}", 0));
                                list.Add(Convert.ToString(0) + "%");

                                list.Add("");
                                list1.Add(list);
                            }
                            //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);

                        }
                        var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetStatus, StartDate, EndDate, TotalCountValue, "" }).ToList();
                        recordsTotal = RecordCounter[0].RecordCounter;
                    }
                    else
                    {
                        SearchQuery = searchValue;
                        TotalCountValue = searchValue;
                        List<EbayExcelExport> SaleOrderData = GetSortedDataEbaySalesBySearch(orderNo, sortColumnDirection, start, length, GetStatus, StartDate, EndDate, SearchQuery, "");

                        //SortData according to order and column name

                        //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();


                        foreach (var inc in SaleOrderData)
                        {
                            var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { inc.UPC }).ToList();

                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                            //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();


                            if (customerData[0] != null && customerData.Count > 0)
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                                List<string> list = new List<string>();
                                list.Add("<input class='checkbox-custom-size' type='checkbox' />");
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.OrderId);
                                list.Add(inc.SKU);
                                list.Add(inc.UPC);
                                list.Add(inc.UserId);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());

                                list.Add(inc.SaleDate.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(string.Format("{0:c}", inc.US_TaX));
                                list.Add(string.Format("{0:c}", MSRPPrice));
                                list.Add(String.Format("{0:.##}", percentege) + "%");
                                list.Add(searchValue);
                                list.Add("");
                                list1.Add(list);
                            }
                            else
                            {
                                List<string> list = new List<string>();
                                list.Add("<input class='checkbox-custom-size' type='checkbox' />");
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.OrderId);
                                list.Add(inc.SKU);
                                list.Add(inc.UPC);
                                list.Add(inc.UserId);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());
                                list.Add(inc.SaleDate.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(string.Format("{0:c}", inc.US_TaX));
                                list.Add(string.Format("{0:c}", 0));
                                list.Add(Convert.ToString(0) + "%");
                                list.Add(searchValue);
                                list.Add("");
                                list1.Add(list);
                            }
                            //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);

                        }
                        var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetStatus, StartDate, EndDate, "", TotalCountValue }).ToList();
                        recordsTotal = RecordCounter[0].RecordCounter;
                    }


                    //total number of rows count

                    //var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES @p0,@p1,@p2,@p3", parameters: new object[] { GetStatus, StartDate, EndDate, TotalCountValue }).ToList();
                    //recordsTotal = RecordCounter[0].RecordCounter;

                    var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

                    //Returning Json Data  
                    return Ok(jsonData);
                }


            }
            catch (Exception ex)
            {

                var err = ex;
                return null;
            }
        }
        //public async Task LoadFunction()
        //{
        //    await AddCompleteOrder();
        //    //return Json(new { status = "success" });
        //}
        //public async Task AddCompleteOrder(int limit = 200, int offset = 0, string orderfulfillmentstatus = "FULFILLED", string fieldGroups = "TAX_BREAKDOWN", string token = "")
        //{
        //   Task.Run(() =>
        //    {
        //        try
        //        {
        //            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
        //            ApplicationDbContext Context = new ApplicationDbContext(Conn);
        //            var MaxRecord = 0;
        //            var CurrentOffSet = 0;
        //            var TotalRecord = 0;
        //            var Counter = 1;
        //            double TotalPercentage = 0;
        //            var NCounter = Context.Settings.FirstOrDefault();
        //            var NotifyCounter = NCounter.Notify + 1;
        //            var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
        //            rendomname.Notify = NotifyCounter;
        //            Context.SaveChanges();
        //            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
        //            EbaySales saleOrder = new EbaySales();
        //            do
        //            {
        //                limit = 200;

        //                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
        //                var UnshippedItems = eBayAPIsHelperObj.EbayGetCompletedOrders(limit, offset, orderfulfillmentstatus, fieldGroups, token);

        //                if (UnshippedItems.orders.Count > 0)
        //                {
        //                    CurrentOffSet = offset;
        //                    MaxRecord = UnshippedItems.total;
        //                    TotalRecord = MaxRecord;
        //                    EbaySales salesOrderDetailsObj = new EbaySales();
        //                    List<EbaySalesHelper> lst = new List<EbaySalesHelper>();
        //                    //orderFulfillmentStatus = "NOT_STARTED" And orderPaymentStatus = "PAID" and BuyerEmail is not null

        //                    foreach (var item in UnshippedItems.orders)
        //                    {


        //                            if (item.lineItems.Count > 0)

        //                            {
        //                                //SalesOrderDetails ObjSalesOrderDetails = new SalesOrderDetails();

        //                                if (item.lineItems.Count > 0)
        //                                {

        //                                    foreach (var LIten in item.lineItems)
        //                                    {
        //                                        TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
        //                                        EbaySalesHelper ObjSalesOrderDetails = new EbaySalesHelper();
        //                                        ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
        //                                        ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
        //                                        ObjSalesOrderDetails.UserId = item.buyer.username;
        //                                        ObjSalesOrderDetails.SaleDate = item.creationDate;
        //                                        ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
        //                                        ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
        //                                        ObjSalesOrderDetails.BuyerFullName = item.fulfillmentStartInstructions[0].shippingStep.shipTo.fullName;
        //                                        ObjSalesOrderDetails.SaleDate = item.creationDate;
        //                                        ObjSalesOrderDetails.PaidOnDate = item.creationDate;
        //                                        ObjSalesOrderDetails.SKU = LIten.sku;
        //                                        ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
        //                                        ObjSalesOrderDetails.ItemTitle = LIten.title;
        //                                        ObjSalesOrderDetails.Quantity = LIten.quantity;
        //                                        ObjSalesOrderDetails.lineItemId = LIten.lineItemId;
        //                                        ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
        //                                        ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
        //                                        ObjSalesOrderDetails.orderFulfillmentStatus = item.orderFulfillmentStatus;
        //                                        ObjSalesOrderDetails.legacyOrderId = item.legacyOrderId;
        //                                        ObjSalesOrderDetails.OrderId = item.orderId;
        //                                        ObjSalesOrderDetails.BuyerEmail = item.fulfillmentStartInstructions[0].shippingStep.shipTo.email;
        //                                        if (item.pricingSummary.tax !=null)
        //                                        {
        //                                            ObjSalesOrderDetails.US_TaX = Convert.ToDouble(item.pricingSummary.tax.value);
        //                                        }
        //                                        else
        //                                        {
        //                                            ObjSalesOrderDetails.US_TaX = Convert.ToDouble(0);
        //                                        }

        //                                        lst.Add(ObjSalesOrderDetails);

        //                                            var GetResult = Context.EbaySales.Where(x => x.SalesRecordNumber == ObjSalesOrderDetails.SalesRecordNumber
        //                                            && x.ItemNumber == ObjSalesOrderDetails.ItemNumber && x.lineItemId == ObjSalesOrderDetails.lineItemId).Select(x => new { x.SalesRecordNumber }).OrderByDescending(x => x.SalesRecordNumber).FirstOrDefault();


        //                                            if (GetResult == null)
        //                                            {
        //                                                saleOrder.SalesRecordNumber = ObjSalesOrderDetails.SalesRecordNumber;
        //                                                saleOrder.SKU = ObjSalesOrderDetails.SKU;
        //                                                saleOrder.BuyerFullName = ObjSalesOrderDetails.BuyerFullName;
        //                                                saleOrder.BuyerEmail = ObjSalesOrderDetails.BuyerEmail;
        //                                                saleOrder.UserId = ObjSalesOrderDetails.UserId;
        //                                                saleOrder.ItemNumber = ObjSalesOrderDetails.ItemNumber;
        //                                                saleOrder.ItemTitle = ObjSalesOrderDetails.ItemTitle;
        //                                                saleOrder.Quantity = ObjSalesOrderDetails.Quantity;
        //                                                saleOrder.SalePrice = ObjSalesOrderDetails.SalePrice;
        //                                                saleOrder.PaymentMethod = ObjSalesOrderDetails.PaymentMethod;
        //                                                saleOrder.TotalPrice = ObjSalesOrderDetails.TotalPrice;
        //                                                saleOrder.legacyOrderId = ObjSalesOrderDetails.legacyOrderId;
        //                                                saleOrder.OrderId = ObjSalesOrderDetails.OrderId;
        //                                                saleOrder.IsProcessed = false;
        //                                                saleOrder.US_TaX = ObjSalesOrderDetails.US_TaX;
        //                                                saleOrder.AddedDateTime = System.DateTime.Now;
        //                                                saleOrder.ShippedOnDate = System.DateTime.Now;
        //                                                saleOrder.SaleDate = ObjSalesOrderDetails.SaleDate;
        //                                                saleOrder.PaidOnDate = ObjSalesOrderDetails.SaleDate;
        //                                                saleOrder.lineItemId = ObjSalesOrderDetails.lineItemId;
        //                                                if (ObjSalesOrderDetails.orderFulfillmentStatus == "FULFILLED")
        //                                                {
        //                                                    saleOrder.IsFulFilled = true;
        //                                                }
        //                                                else
        //                                                {
        //                                                    saleOrder.IsFulFilled = false;
        //                                                }
        //                                                var LogData = Context.Logs.Where(x => x.SKU == ObjSalesOrderDetails.SKU && x.Quantity > 0 && x.Location != "TEMP").Select(x => new { x.Location }).FirstOrDefault();

        //                                                if (LogData != null)
        //                                                {
        //                                                    saleOrder.Location = LogData.Location;

        //                                                    //if (LogData.Sum(z => z.Quantity) > 0)
        //                                                    //{
        //                                                    //    saleOrder.Location = LogData.Select(y => y.Location).FirstOrDefault();
        //                                                    //}
        //                                                }
        //                                                else
        //                                                {
        //                                                    saleOrder.Location = "TEMP1";
        //                                                }
        //                                                var SkudbData = Context.SKUDb.Where(x => x.SKU == ObjSalesOrderDetails.SKU).FirstOrDefault();
        //                                                if (SkudbData != null)
        //                                                {
        //                                                    var UPCScrapedDataTable = Context.UPCScrapedData.Where(x => x.UniqueID == SkudbData.UniqueId).FirstOrDefault();
        //                                                    if (UPCScrapedDataTable != null)
        //                                                    {
        //                                                        saleOrder.UPC = UPCScrapedDataTable.UPC;
        //                                                        switch (SkudbData.Condition)
        //                                                        {
        //                                                            case "RC":
        //                                                                saleOrder.Condition = "Refurbished Complete";

        //                                                                break;
        //                                                            case "N":
        //                                                                saleOrder.Condition = "New";

        //                                                                break;
        //                                                            case "NO":
        //                                                                saleOrder.Condition = "New Other";

        //                                                                break;
        //                                                            case "GA":
        //                                                                saleOrder.Condition = "Grade A";

        //                                                                break;
        //                                                            case "GB":
        //                                                                saleOrder.Condition = "Grade B";

        //                                                                break;
        //                                                            case "GC":
        //                                                                saleOrder.Condition = "Grade C";

        //                                                                break;
        //                                                            case "NW":
        //                                                                saleOrder.Condition = "New";

        //                                                                break;
        //                                                        case "New":
        //                                                            saleOrder.Condition = "New";

        //                                                            break;
        //                                                        default:
        //                                                                saleOrder.Condition = "Other";

        //                                                                break;
        //                                                        }
        //                                                        Context.EbaySales.Add(saleOrder);
        //                                                        Context.SaveChanges();
        //                                                    }

        //                                                }



        //                                            }


        //                                        lst.Add(ObjSalesOrderDetails);

        //                                        _HubContext.Clients.All.SendAsync("FetchingProgressEbaySales", TotalPercentage);
        //                                        Counter++;
        //                                    }

        //                                }
        //                            }

        //                    }
        //                }
        //                offset = offset + limit;
        //            } while (MaxRecord > CurrentOffSet);

        //            _HubContext.Clients.All.SendAsync("CompleteEbaySalesFetching", TotalPercentage);
        //            var CNCounter = Context.Settings.FirstOrDefault();
        //            var CNotifyCounter = CNCounter.Notify - 1;
        //            var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
        //            Crendomname.Notify = CNotifyCounter;
        //            Context.SaveChanges();
        //            _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
        //        }
        //        catch (Exception ex)
        //        {

        //            var err = ex;

        //        }
        //    });

        //}
        //public async Task LoadExportData(string OrderStatus="")
        //{
        //    await ExportDatas(OrderStatus);

        //}
        [HttpPost]
        public async Task ExportDatas(string OrderStatus = "", string EndDate = "", string StartDate = "", string SearchValue = "")
        {

           await Task.Run(() =>
            {

                try
                {

                    if (EndDate == null)
                    {
                        EndDate = System.DateTime.Now.ToShortDateString();
                    }
                    if (StartDate == null)
                    {
                        StartDate = "";
                    }
                    if (OrderStatus == null)
                    {
                        OrderStatus = "";
                    }
                    if (SearchValue == null)
                    {
                        SearchValue = "";
                    }
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    List<EbaySales> sales = new List<EbaySales>();
                    if (SearchValue == "")
                    {

                        var ebayData = Context.EbayExcelExport.FromSqlRaw("GET_DATA_FOR_EXCEL_EXPORT @p0,@p1,@p2", parameters: new object[] { OrderStatus, StartDate, EndDate }).ToList();
                        var TotalRecord = ebayData.Count();
                        DataTable dt = new DataTable("Grid");
                        dt.Columns.AddRange(new DataColumn[25] { new DataColumn("SalesRecordNumber"),
                                                     new DataColumn("Order Number"),
                                                     new DataColumn("User Name"),
                                                      new DataColumn("BuyerFullName"),
                                                     new DataColumn("ItemNumber"),
                                                     new DataColumn("ItemTitle"),
                                                     new DataColumn("SKU"),
                                                     new DataColumn("UPC"),
                                                     new DataColumn("Quantity"),
                                                     new DataColumn("SalePrice"),
                                                     new DataColumn("MSRPPrice"),
                                                     new DataColumn("percentege"),
                                                     //new DataColumn("ShippingAndHandling"),
                                                     new DataColumn("US_TaX"),
                                                     new DataColumn("TotalPrice"),
                                                     new DataColumn("PaymentMethod"),
                                                     new DataColumn("SaleDate"),
                                                     new DataColumn("PaidOnDate"),
                                                     new DataColumn("ShippedOnDate"),
                                                     new DataColumn("Condition"),
                                                     new DataColumn("IsProcessed"),
                                                     new DataColumn("AddedDateTime"),
                                                     new DataColumn("IsMissing"),
                                                     //new DataColumn("legacyOrderId"),
                                                     new DataColumn("IsCancelled"),
                                                     new DataColumn("IsFulFilled"),
                                                     new DataColumn("CategoryId"),
                });
                        var Counter = 1;
                        double TotalPercentage = 0;
                        var NCounter = Context.Settings.FirstOrDefault();
                        var NotifyCounter = NCounter.Notify + 1;
                        var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                        rendomname.Notify = NotifyCounter;
                        Context.SaveChanges();
                        _HubContext.Clients.All.SendAsync("notify", NotifyCounter);


                        foreach (var item in ebayData)
                        {
                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                            string[] upc = item.UPC.Split("|");

                            item.UPC = upc[0];
                            if (item.UPC == null || item.UPC == "")
                            {
                                var LogsUpc = Context.Logs.Where(x => x.SKU == item.SKU).Select(x => x.UPC).FirstOrDefault();
                                item.UPC = LogsUpc;
                            }
                            var customerData = Context.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                            var CatId = Context.UPCFieldsData.Where(x => x.UPC == item.UPC).Select(x => x.CategoryId).FirstOrDefault();
                            var CategoryId="";
                            var ShippedOnDate = "";
                            var PaidOnDate = "";
                            if (CatId != null)
                            {
                                CategoryId =Convert.ToString(CatId);
                            }
                            else
                            {
                                CategoryId = "null";
                            }
                            if (item.ShippedOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.ShippedOnDate.ToString() == "")
                            {
                                ShippedOnDate = "null";
                            }
                            else
                            {
                                ShippedOnDate = item.ShippedOnDate.ToString();
                            }
                            if (item.PaidOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.PaidOnDate.ToString() == "")
                            {
                                PaidOnDate = "null";
                            }
                            else
                            {
                                PaidOnDate = item.ShippedOnDate.ToString();
                            }
                            if (customerData[0] == null)
                            {
                                if (item.Quantity > 1)
                                {
                                    item.SalePrice = item.SalePrice / item.Quantity;
                                    item.TotalPrice = item.TotalPrice / item.Quantity;
                                    for (int i = 1; i <= item.Quantity; i++)
                                    {
                                        dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                  1,
                                  item.SalePrice, string.Format("{0:c}", 0), string.Format("{0:.###}", "0") + "%",
                                   item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                  item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                  item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                    }
                                }
                                else
                                {
                                    dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                   item.Quantity,
                                   item.SalePrice, string.Format("{0:c}", 0), string.Format("{0:.###}", "0") + "%",
                                    item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                   item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                   item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                }
                            }
                            else
                            {
                                if (item.Quantity > 1)
                                {
                                    item.SalePrice = item.SalePrice / item.Quantity;
                                    item.TotalPrice = item.TotalPrice / item.Quantity;
                                    for (int i = 1; i <= item.Quantity; i++)
                                    {
                                        var RetailPriceSum = customerData[0].RetailPrice;
                                        var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                        
                                        var percentege = Convert.ToDouble(item.SalePrice) / RetailPriceSum * 100;
                                        dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                            1,
                                            item.SalePrice, string.Format("{0:c}", MSRPPrice), string.Format("{0:.###}", percentege) + "%",
                                            item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                            item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                            item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                    }
                                }
                                else
                                {
                                    var RetailPriceSum = customerData[0].RetailPrice;
                                    var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                    
                                    
                                    var percentege = Convert.ToDouble(item.SalePrice) / RetailPriceSum * 100;
                                    dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                        item.Quantity,
                                        item.SalePrice, string.Format("{0:c}", MSRPPrice), string.Format("{0:.###}", percentege) + "%",
                                        item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                        item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                        item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                }
                                    

                            }

                            _HubContext.Clients.All.SendAsync("AddProgressEbaySales", TotalPercentage, OrderStatus, NotifyCounter);
                            Counter++;

                        }

                        using (XLWorkbook wb = new XLWorkbook()) //Install ClosedXml from Nuget for XLWorkbook  
                        {
                            wb.Worksheets.Add(dt);
                            using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                            {
                                wb.SaveAs(stream);

                                byte[] bytes;
                                bytes = stream.ToArray();
                                string FilePath = WriteFile(bytes);
                                _HubContext.Clients.All.SendAsync("CompleteEbaySalesDownload", TotalPercentage, OrderStatus);

                                Notifications Objnotifications = new Notifications();
                                var NoteDetail = GetFileDetail(OrderStatus, StartDate, EndDate, SearchValue);
                                Objnotifications.Detail = NoteDetail;
                                Objnotifications.IsSeen = false;
                                Objnotifications.NotificationDate = DateTime.UtcNow;
                                Objnotifications.status = "Success";
                                Objnotifications.IterationId = 0;
                                Objnotifications.EbayFilePath = FilePath;
                                Context.Notifications.Add(Objnotifications);
                                Context.SaveChanges();
                                var CNCounter = Context.Settings.FirstOrDefault();
                                var CNotifyCounter = CNCounter.Notify - 1;
                                var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                                Crendomname.Notify = CNotifyCounter;
                                Context.SaveChanges();
                                _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                                //var a = (stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EbaySales" + SetName + ".xlsx");

                            }
                        }
                    }
                    else
                    {
                        var OrignaValue = SearchValue;
                        OrignaValue = OrignaValue.Replace("-", "");
                        var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(OrignaValue);
                        var SortingOrder = string.Empty;
                        if (checkdigit == true)
                        {
                            var ebayData = Context.EbayExcelExport.FromSqlRaw("GET_DATA_FOR_EXCEL_EXPORT_SEARCH @p0,@p1,@p2,@p3,@p4", parameters: new object[] { OrderStatus, StartDate, EndDate, SearchValue, "" }).ToList();
                            var TotalRecord = ebayData.Count();
                            DataTable dt = new DataTable("Grid");
                            dt.Columns.AddRange(new DataColumn[25] { new DataColumn("SalesRecordNumber"),
                                                     new DataColumn("Order Number"),
                                                     new DataColumn("User Name"),
                                                      new DataColumn("BuyerFullName"),
                                                     new DataColumn("ItemNumber"),
                                                     new DataColumn("ItemTitle"),
                                                     new DataColumn("SKU"),
                                                     new DataColumn("UPC"),
                                                     new DataColumn("Quantity"),
                                                     new DataColumn("SalePrice"),
                                                     new DataColumn("MSRPPrice"),
                                                     new DataColumn("percentege"),
                                                     //new DataColumn("ShippingAndHandling"),
                                                     new DataColumn("US_TaX"),
                                                     new DataColumn("TotalPrice"),
                                                     new DataColumn("PaymentMethod"),
                                                     new DataColumn("SaleDate"),
                                                     new DataColumn("PaidOnDate"),
                                                     new DataColumn("ShippedOnDate"),
                                                     new DataColumn("Condition"),
                                                     new DataColumn("IsProcessed"),
                                                     new DataColumn("AddedDateTime"),
                                                     new DataColumn("IsMissing"),
                                                     //new DataColumn("legacyOrderId"),
                                                     new DataColumn("IsCancelled"),
                                                     new DataColumn("IsFulFilled"),
                                                     new DataColumn("CategoryId")
                });
                            var Counter = 1;
                            double TotalPercentage = 0;
                            var NCounter = Context.Settings.FirstOrDefault();
                            var NotifyCounter = NCounter.Notify + 1;
                            var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            foreach (var item in ebayData)
                            {
                                TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                string[] upc = item.UPC.Split("|");

                                item.UPC = upc[0];
                                if (item.UPC == null || item.UPC == "")
                                {
                                    var LogsUpc = Context.Logs.Where(x => x.SKU == item.SKU).Select(x => x.UPC).FirstOrDefault();
                                    item.UPC = LogsUpc;
                                }
                                var customerData = Context.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                                var CatId = Context.UPCFieldsData.Where(x => x.UPC == item.UPC).Select(x => x.CategoryId).FirstOrDefault();
                                var CategoryId = "";
                                if (CatId != null)
                                {
                                    CategoryId = Convert.ToString(CatId);
                                }
                                else
                                {
                                    CategoryId = "null";
                                }
                                var ShippedOnDate = "";
                                var PaidOnDate = "";
                                if (item.ShippedOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.ShippedOnDate.ToString() == "")
                                {
                                    ShippedOnDate = "null";
                                }
                                else
                                {
                                    ShippedOnDate = item.ShippedOnDate.ToString();
                                }
                                if (item.PaidOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.PaidOnDate.ToString() == "")
                                {
                                    PaidOnDate = "null";
                                }
                                else
                                {
                                    PaidOnDate = item.ShippedOnDate.ToString();
                                }
                                if (customerData[0] == null)
                                {
                                    if (item.Quantity > 1)
                                    {
                                        item.SalePrice = item.SalePrice / item.Quantity;
                                        item.TotalPrice = item.TotalPrice / item.Quantity;
                                        for (int i = 1; i <= item.Quantity; i++)
                                        {
                                            dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                        1,
                                        item.SalePrice, string.Format("{0:c}", 0), string.Format("{0:.###}", "0") + "%",
                                         item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                        item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                        item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                        }
                                    }
                                    else
                                    {
                                        dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                        item.Quantity,
                                        item.SalePrice, string.Format("{0:c}", 0), string.Format("{0:.###}", "0") + "%",
                                         item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                        item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                        item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                    }
                                        

                                }
                                else
                                {
                                    if (item.Quantity > 1)
                                    {
                                        item.SalePrice = item.SalePrice / item.Quantity;
                                        item.TotalPrice = item.TotalPrice / item.Quantity;
                                        for (int i = 1; i <= item.Quantity; i++)
                                        {
                                            var RetailPriceSum = customerData[0].RetailPrice;
                                            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                            

                                            var percentege = Convert.ToDouble(item.SalePrice) / RetailPriceSum * 100;
                                            dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                                item.Quantity,
                                                item.SalePrice, string.Format("{0:c}", MSRPPrice), string.Format("{0:.###}", percentege) + "%",
                                                item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                                item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                                item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                        }
                                    }
                                    else
                                    {
                                        var RetailPriceSum = customerData[0].RetailPrice;
                                        var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                        var percentege = Convert.ToDouble(item.SalePrice) / RetailPriceSum * 100;
                                        dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                            item.Quantity,
                                            item.SalePrice, string.Format("{0:c}", MSRPPrice), string.Format("{0:.###}", percentege) + "%",
                                            item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                            item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                            item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled, CategoryId);
                                    }
                                        

                                }
                                _HubContext.Clients.All.SendAsync("AddProgressEbaySales", TotalPercentage, OrderStatus);
                                Counter++;

                            }

                            using (XLWorkbook wb = new XLWorkbook()) //Install ClosedXml from Nuget for XLWorkbook  
                            {
                                wb.Worksheets.Add(dt);
                                using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                                {
                                    wb.SaveAs(stream);
                                    //string fileName = "Label " + System.DateTime.Now.ToString("yyyyMMddHHmmssms");
                                    //var SetName = System.DateTime.Now.ToString("dd/MMM/yyyy, hh-mm-ss");
                                    //byte[] byteArray = stream.ToArray();
                                    byte[] bytes;
                                    bytes = stream.ToArray();
                                    string FilePath = WriteFile(bytes);
                                    _HubContext.Clients.All.SendAsync("CompleteEbaySalesDownload", TotalPercentage, OrderStatus);
                                    //return stream.ToArray();
                                    Notifications Objnotifications = new Notifications();
                                    var NoteDetail = GetFileDetail(OrderStatus, StartDate, EndDate, SearchValue);
                                    Objnotifications.Detail = NoteDetail;

                                    Objnotifications.IsSeen = false;
                                    Objnotifications.NotificationDate = DateTime.UtcNow;
                                    Objnotifications.status = "Success";
                                    Objnotifications.IterationId = 0;
                                    Objnotifications.EbayFilePath = FilePath;
                                    Context.Notifications.Add(Objnotifications);
                                    Context.SaveChanges();
                                    var CNCounter = Context.Settings.FirstOrDefault();
                                    var CNotifyCounter = CNCounter.Notify - 1;
                                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                                    Crendomname.Notify = CNotifyCounter;
                                    Context.SaveChanges();
                                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                                    //var a = (stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EbaySales" + SetName + ".xlsx");

                                }
                            }
                        }
                        else
                        {
                            var ebayData = Context.EbayExcelExport.FromSqlRaw("GET_DATA_FOR_EXCEL_EXPORT_SEARCH @p0,@p1,@p2,@p3,@p4", parameters: new object[] { OrderStatus, StartDate, EndDate, "", SearchValue }).ToList();
                            var TotalRecord = ebayData.Count();
                            DataTable dt = new DataTable("Grid");
                            dt.Columns.AddRange(new DataColumn[25] { new DataColumn("SalesRecordNumber"),
                                                     new DataColumn("Order Number"),
                                                     new DataColumn("User Name"),
                                                      new DataColumn("BuyerFullName"),
                                                     new DataColumn("ItemNumber"),
                                                     new DataColumn("ItemTitle"),
                                                     new DataColumn("SKU"),
                                                     new DataColumn("UPC"),
                                                     new DataColumn("Quantity"),
                                                     new DataColumn("SalePrice"),
                                                     new DataColumn("MSRPPrice"),
                                                     new DataColumn("percentege"),
                                                     //new DataColumn("ShippingAndHandling"),
                                                     new DataColumn("US_TaX"),
                                                     new DataColumn("TotalPrice"),
                                                     new DataColumn("PaymentMethod"),
                                                     new DataColumn("SaleDate"),
                                                     new DataColumn("PaidOnDate"),
                                                     new DataColumn("ShippedOnDate"),
                                                     new DataColumn("Condition"),
                                                     new DataColumn("IsProcessed"),
                                                     new DataColumn("AddedDateTime"),
                                                     new DataColumn("IsMissing"),
                                                     //new DataColumn("legacyOrderId"),
                                                     new DataColumn("IsCancelled"),
                                                     new DataColumn("IsFulFilled"),
                                                     new DataColumn("CategoryId")
                });
                            var Counter = 1;
                            double TotalPercentage = 0;
                            var NCounter = Context.Settings.FirstOrDefault();
                            var NotifyCounter = NCounter.Notify + 1;
                            var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            foreach (var item in ebayData)
                            {
                                TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                string[] upc = item.UPC.Split("|");

                                item.UPC = upc[0];
                                if (item.UPC == null || item.UPC == "")
                                {
                                    var LogsUpc = Context.Logs.Where(x => x.SKU == item.SKU).Select(x => x.UPC).FirstOrDefault();
                                    item.UPC = LogsUpc;
                                }
                                var customerData = Context.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                                var CatId = Context.UPCFieldsData.Where(x => x.UPC == item.UPC).Select(x => x.CategoryId).FirstOrDefault();
                                var ShippedOnDate = "";
                                var PaidOnDate = "";
                                if (item.ShippedOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.ShippedOnDate.ToString() == "")
                                {
                                    ShippedOnDate = "null";
                                }
                                else
                                {
                                    ShippedOnDate = item.ShippedOnDate.ToString();
                                }
                                if (item.PaidOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.PaidOnDate.ToString() == "")
                                {
                                    PaidOnDate = "null";
                                }
                                else
                                {
                                    PaidOnDate = item.ShippedOnDate.ToString();
                                }
                                var CategoryId = "";
                                if (CatId != null)
                                {
                                    CategoryId = Convert.ToString(CatId);
                                }
                                else
                                {
                                    CategoryId = "null";
                                }
                                if (customerData[0] == null)
                                {
                                    dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                        item.Quantity,
                                        item.SalePrice, string.Format("{0:c}", 0), string.Format("{0:.###}", "0") + "%",
                                         item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                        item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                        item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled,CategoryId);

                                }
                                else
                                {
                                    var RetailPriceSum = customerData[0].RetailPrice;
                                    var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                    var percentege = Convert.ToDouble(item.SalePrice) / RetailPriceSum * 100;
                                    dt.Rows.Add(item.SalesRecordNumber, item.OrderId, item.UserId, item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                        item.Quantity,
                                        item.SalePrice, string.Format("{0:c}", MSRPPrice), string.Format("{0:.###}", percentege) + "%",
                                        item.US_TaX, item.TotalPrice, item.PaymentMethod,
                                        item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                        item.IsProcessed, item.AddedDateTime, item.IsMissing, item.IsCancelled, item.IsFulFilled,CategoryId);

                                }
                                _HubContext.Clients.All.SendAsync("AddProgressEbaySales", TotalPercentage, OrderStatus);
                                Counter++;

                            }

                            using (XLWorkbook wb = new XLWorkbook()) //Install ClosedXml from Nuget for XLWorkbook  
                            {
                                wb.Worksheets.Add(dt);
                                using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                                {
                                    wb.SaveAs(stream);
                                    //string fileName = "Label " + System.DateTime.Now.ToString("yyyyMMddHHmmssms");
                                    //var SetName = System.DateTime.Now.ToString("dd/MMM/yyyy, hh-mm-ss");
                                    //byte[] byteArray = stream.ToArray();
                                    byte[] bytes;
                                    bytes = stream.ToArray();
                                    string FilePath = WriteFile(bytes);
                                    _HubContext.Clients.All.SendAsync("CompleteEbaySalesDownload", TotalPercentage, OrderStatus);
                                    //return stream.ToArray();
                                    Notifications Objnotifications = new Notifications();
                                    var NoteDetail = GetFileDetail(OrderStatus, StartDate, EndDate, SearchValue);
                                    Objnotifications.Detail = NoteDetail;

                                    Objnotifications.IsSeen = false;
                                    Objnotifications.NotificationDate = DateTime.UtcNow;
                                    Objnotifications.status = "Success";
                                    Objnotifications.IterationId = 0;
                                    Objnotifications.EbayFilePath = FilePath;
                                    Context.Notifications.Add(Objnotifications);
                                    Context.SaveChanges();
                                    var CNCounter = Context.Settings.FirstOrDefault();
                                    var CNotifyCounter = CNCounter.Notify - 1;
                                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                                    Crendomname.Notify = CNotifyCounter;
                                    Context.SaveChanges();
                                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                                    //var a = (stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EbaySales" + SetName + ".xlsx");

                                }
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    var CNCounter = Context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);

                    var err = ex;

                }

            });

        }
        public string GetFileDetail(string OrderStatus, string StartDate, string EndDate, string SearchValue)
        {
            var RendomName = "EbaySaleOrder" + DateTime.Now.ToString("yyyy-MMM-dd") + ".xlsx";
            var NotificationDetail = "";
            if (SearchValue == "")
            {
                if (StartDate != "")
                {
                    if (OrderStatus == "0")
                    {
                        NotificationDetail = "Ebay Not Started Orders File  " + RendomName + " from " + StartDate + "- To " + EndDate + " is ready for download";
                    }
                    if (OrderStatus == "1")
                    {
                        NotificationDetail = "Ebay Fullfilled Orders File  " + RendomName + " from " + StartDate + "- To " + EndDate + " is ready for download";
                    }
                    if (OrderStatus == "")
                    {
                        NotificationDetail = "Ebay Orders File  " + RendomName + " from " + StartDate + "- To " + EndDate + " is ready for download";
                    }
                }
                else
                {
                    if (OrderStatus == "0")
                    {
                        NotificationDetail = "Ebay Not Started Orders File  " + RendomName + " is ready for download";
                    }
                    if (OrderStatus == "1")
                    {
                        NotificationDetail = "Ebay Fullfilled Orders File  " + RendomName + " is ready for download";
                    }
                    if (OrderStatus == "")
                    {
                        NotificationDetail = "Ebay Orders File  " + RendomName + " is ready for download";
                    }
                }
            }
            else
            {
                if (StartDate != "")
                {
                    if (OrderStatus == "0")
                    {
                        NotificationDetail = "Ebay Not Started Orders File  " + RendomName + " from " + StartDate + "- To " + EndDate + " by " + SearchValue + " is ready for download";
                    }
                    if (OrderStatus == "1")
                    {
                        NotificationDetail = "Ebay Fullfilled Orders File  " + RendomName + " from " + StartDate + "- To " + EndDate + " by " + SearchValue + " is ready for download";
                    }
                    if (OrderStatus == "")
                    {
                        NotificationDetail = "Ebay Orders File  " + RendomName + " from " + StartDate + "- To " + EndDate + " by " + SearchValue + " is ready for download";
                    }
                }
                else
                {
                    if (OrderStatus == "0")
                    {
                        NotificationDetail = "Ebay Not Started Orders File  " + RendomName + " by " + SearchValue + " is ready for download";
                    }
                    if (OrderStatus == "1")
                    {
                        NotificationDetail = "Ebay Fullfilled Orders File  " + RendomName + " by " + SearchValue + " is ready for download";
                    }
                    if (OrderStatus == "")
                    {
                        NotificationDetail = "Ebay Orders File  " + RendomName + " by " + SearchValue + " is ready for download";
                    }
                }
            }
            return NotificationDetail;
        }
        private string WriteFile(byte[] contractByte)
        {
            try
            {
                var RendomName = "EbaySaleOrder";
                //string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //string savePath = downloadsPath +  "EbaySalesSheet" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx";
                //string savePath = _webHostEnvironment.WebRootPath + + nid + "_" + "REDF Contract_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
                string webRootPath = _webHostEnvironment.WebRootPath + "/EbaySalesExcelData/" + RendomName + DateTime.Now.ToString("yyyy-MMM-dd") + ".xlsx";
                //System.IO.File.WriteAllBytes(savePath, contractByte);

                System.IO.File.WriteAllBytes(webRootPath, contractByte);
                return webRootPath;

            }
            catch (Exception ex)
            {
                string er = ex.ToString();
                return er;
            }

        }
        public async Task<IActionResult> DownloadFile(string fileSource, string ActiveListingLogId)
        {
            if (!string.IsNullOrEmpty(ActiveListingLogId))
            {
                List<ActiveListingLogs> activeListingLogsList = new List<ActiveListingLogs>();
                string[] IdsList = ActiveListingLogId.Split(',');
                foreach (string NewId in IdsList)
                {
                    if (!string.IsNullOrEmpty(NewId))
                    {
                        int IntegerId = Convert.ToInt32(NewId);
                        var record = dbContext.ActiveListingLogs.Where(p => p.Id == IntegerId).FirstOrDefault();

                        activeListingLogsList.Add(record);
                    }
                }
                if (activeListingLogsList != null && activeListingLogsList.Count > 0)
                {
                    try
                    {

                        string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        string fileName = "Active Listing Logs.xlsx";

                        using (var workbook = new XLWorkbook())
                        {
                            IXLWorksheet worksheet =
                            workbook.Worksheets.Add("Active Listing Logs");
                            int rowCount = 1;
                            if (activeListingLogsList[0].ItemId != null)
                            {
                                worksheet.Cell(1, 1).Value = "SKU";
                                worksheet.Cell(1, 2).Value = "Item Id";
                                worksheet.Cell(1, 3).Value = "Title";
                                worksheet.Cell(1, 4).Value = "Condition";
                                worksheet.Cell(1, 5).Value = "Quantity";

                                foreach (var item in activeListingLogsList)
                                {
                                    rowCount++;
                                    worksheet.Cell(rowCount, 1).Value = item.SKU;
                                    worksheet.Cell(rowCount, 2).Value = item.ItemId;
                                    worksheet.Cell(rowCount, 3).Value = item.ProductName;
                                    worksheet.Cell(rowCount, 4).Value = item.Condition;
                                    worksheet.Cell(rowCount, 5).Value = item.Quantity;
                                }
                            }
                            else
                            {
                                worksheet.Cell(1, 1).Value = "SKU";
                                worksheet.Cell(1, 2).Value = "Short Error";
                                worksheet.Cell(1, 3).Value = "Long Error";
                                worksheet.Cell(1, 4).Value = "Error Code";

                                foreach (var item in activeListingLogsList)
                                {
                                    rowCount++;
                                    worksheet.Cell(rowCount, 1).Value = item.SKU;
                                    worksheet.Cell(rowCount, 2).Value = item.ShortError;
                                    worksheet.Cell(rowCount, 3).Value = item.LongError;
                                    worksheet.Cell(rowCount, 4).Value = item.ErrorCode;
                                }
                            }
                            using (var stream = new MemoryStream())
                            {
                                workbook.SaveAs(stream);
                                var content = stream.ToArray();
                                return File(content, contentType, fileName);
                            }
                            //workbook.SaveAs(DateTime.Now.ToString("yyyy-MM-dd-mm-ss" + "-Active_Listing_Logs.xlsx"));
                        }
                    }

                    catch (Exception ex)
                    {
                        ConstantHelpers.ApiLogs("Admin/DownloadFile", "Excel FIle Problem: " + ex.ToString(), false);
                    }
                }
                return Json(true);
            }
            else
            {
                if (fileSource == null) // testing check
                {
                    fileSource = "123";
                }
                var RendomName = "EbaySaleOrder";
                var net = new WebClient();
                var data = net.DownloadData(fileSource);
                var content = new System.IO.MemoryStream(data);
                var contentType = "APPLICATION/octet-stream";
                return File(content, contentType, RendomName + DateTime.Now.ToString("yyyy-MMM-dd") + ".xlsx");

            }
        }

        public IActionResult GetNotification()
        {
            var NCounter = dbContext.Settings.Select(x => x.Notify).FirstOrDefault();
            return Json(new { status = "success", notify = NCounter });
        }
        // Test Page
        public IActionResult TestIndex()
        {
            ViewBag.PerPageLength = GetRecordSetting("EbaySales");
            return View();
        }
        public IActionResult Test1()
        {
            ViewBag.PerPageLength = GetRecordSetting("EbaySales");
            return View();
        }
        [HttpPost]
        public IActionResult EbaySalesOrdersView(string searchVal = "", string OrderStat = "", string From = "", string To = "", string Length = "", string Offset = "", string Hindex = "", string Svalue = "")
        {
            try
            {
                if (searchVal == null)
                {
                    searchVal = "";
                }
                if (OrderStat == null)
                {
                    OrderStat = "";
                }
                if (From == null)
                {
                    From = "";
                }
                if (To == null || To == "")
                {
                    To = System.DateTime.Now.ToShortDateString();

                }
                if (Offset == null)
                {
                    Offset = "0";
                }
                if (Length == null)
                {
                    Length = "10";
                }
                var searchValue = searchVal;
                var orderNo = "";
                string sortColumnDirection = "";
                if (Hindex == null)
                {
                    orderNo = "6";
                }
                else
                {
                    orderNo = Hindex;
                }
                if (Svalue == null)
                {
                    sortColumnDirection = "desc";
                }
                else
                {
                    sortColumnDirection = Svalue;
                }

                var GetStatus = OrderStat;
                string StartDate = From;
                string EndDate = To;
                string start = Offset;
                string length = Length;

                //var DateRangSearchQuery = Request.Form["columns[" + 9 + "][search][value]"].FirstOrDefault();
                //string[] DateRangSplit;
                //string StartDate = "";
                //string EndDate = "";
                //if (DateRangSearchQuery != "")
                //{
                //    DateRangSplit = DateRangSearchQuery.Split("|");
                //    StartDate =  DateRangSplit[1];
                //    EndDate = DateRangSplit[0];
                //}

                var GetRecordPerPage = dbContext.ManifestTableSettings.Where(p => p.TableName == "EbaySales").FirstOrDefault();
                if (GetRecordPerPage != null)
                {
                    GetRecordPerPage.RecordPerPage = length;
                    dbContext.SaveChanges();
                }


                int recordsTotal = 0;
                var SearchQuery = "";
                var TotalCountValue = "";

                if (searchValue == "" || searchValue == null)
                {

                    List<EbayExcelExport> SaleOrderData = GetSortedDataEbaySales(orderNo, sortColumnDirection, start, length, GetStatus, StartDate, EndDate);

                    //SortData according to order and column name

                    //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();
                    //List<List<EbaySalesHelper>> x = new List<List<EbaySalesHelper>>();
                    List<EbaySalesHelper> List = new List<EbaySalesHelper>();
                    foreach (var inc in SaleOrderData)
                    {
                        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { inc.UPC }).ToList();

                        //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                        //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();

                        var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES_Default @p0,@p1,@p2", parameters: new object[] { GetStatus, StartDate, EndDate }).ToList();
                        recordsTotal = RecordCounter[0].RecordCounter;
                        var GetImage = dbContext.UPCScrapedData.Where(x => x.UPC == inc.UPC).FirstOrDefault();
                        // var GetImage = scrapdata.Where(p => p.UPC == inc.UPC).FirstOrDefault();

                        EbaySalesHelper ObjebaySalesHelper = new EbaySalesHelper();
                        if (customerData[0] != null && customerData.Count > 0)
                        {
                            var RetailPriceSum = customerData[0].RetailPrice;
                            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                            var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;

                            ObjebaySalesHelper.ShippedOnDate = inc.ShippedOnDate;
                            ObjebaySalesHelper.OrderId = inc.OrderId;
                            if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                            {
                                ObjebaySalesHelper.CoverPicture = GetImage.CoverPicture;
                            }
                            else
                            {
                                ObjebaySalesHelper.CoverPicture = null;
                            }
                            ObjebaySalesHelper.ItemNumber = inc.ItemNumber;
                            ObjebaySalesHelper.ItemTitle = inc.ItemTitle;
                            ObjebaySalesHelper.SKU = inc.SKU;
                            ObjebaySalesHelper.Quantity = inc.Quantity;
                            ObjebaySalesHelper.SalePrice = inc.SalePrice;
                            ObjebaySalesHelper.TotalPrice = inc.TotalPrice;
                            ObjebaySalesHelper.SaleDate = inc.SaleDate;
                            ObjebaySalesHelper.BuyerFullName = inc.BuyerFullName;
                            ObjebaySalesHelper.MSRPPrice = MSRPPrice;
                            ObjebaySalesHelper.Percentage = (double)percentege;
                            ObjebaySalesHelper.SalesRecordNumber = inc.SalesRecordNumber;
                            ObjebaySalesHelper.UPC = inc.UPC;
                            ObjebaySalesHelper.UserId = inc.UserId;
                            ObjebaySalesHelper.US_TaX = inc.US_TaX;
                            ObjebaySalesHelper.RecordTotal = recordsTotal;
                            ObjebaySalesHelper.Length = Convert.ToInt32(Length);


                            List.Add(ObjebaySalesHelper);
                        }
                        else
                        {
                            ObjebaySalesHelper.ShippedOnDate = inc.ShippedOnDate;
                            ObjebaySalesHelper.OrderId = inc.OrderId;
                            if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                            {
                                ObjebaySalesHelper.CoverPicture = GetImage.CoverPicture;
                            }
                            else
                            {
                                ObjebaySalesHelper.CoverPicture = null;
                            }
                            ObjebaySalesHelper.ItemNumber = inc.ItemNumber;
                            ObjebaySalesHelper.ItemTitle = inc.ItemTitle;
                            ObjebaySalesHelper.SKU = inc.SKU;
                            ObjebaySalesHelper.Quantity = inc.Quantity;
                            ObjebaySalesHelper.SalePrice = inc.SalePrice;
                            ObjebaySalesHelper.TotalPrice = inc.TotalPrice;
                            ObjebaySalesHelper.SaleDate = inc.SaleDate;
                            ObjebaySalesHelper.BuyerFullName = inc.BuyerFullName;
                            ObjebaySalesHelper.MSRPPrice = 0;
                            ObjebaySalesHelper.Percentage = 0;
                            ObjebaySalesHelper.SalesRecordNumber = inc.SalesRecordNumber;
                            ObjebaySalesHelper.UPC = inc.UPC;
                            ObjebaySalesHelper.UserId = inc.UserId;
                            ObjebaySalesHelper.US_TaX = inc.US_TaX;
                            ObjebaySalesHelper.RecordTotal = recordsTotal;
                            ObjebaySalesHelper.Length = Convert.ToInt32(Length);


                            List.Add(ObjebaySalesHelper);
                        }
                        //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);

                    }

                    //total number of rows count



                    //var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

                    //Returning Json Data  

                    return PartialView("_EbayOrder", List);
                }
                else
                {

                    var OrignaValue = searchValue;
                    OrignaValue = OrignaValue.Replace("-", "");
                    var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(OrignaValue);
                    var SortingOrder = string.Empty;
                    List<EbaySalesHelper> List = new List<EbaySalesHelper>();
                    if (checkdigit == true)
                    {
                        SearchQuery = searchValue;
                        TotalCountValue = searchValue;
                        List<EbayExcelExport> SaleOrderData = GetSortedDataEbaySalesBySearch(orderNo, sortColumnDirection, start, length, GetStatus, StartDate, EndDate, "", searchValue);

                        //SortData according to order and column name

                        //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();


                        foreach (var inc in SaleOrderData)
                        {
                            var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { inc.UPC }).ToList();

                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                            //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();
                            var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetStatus, StartDate, EndDate, TotalCountValue, "" }).ToList();
                            recordsTotal = RecordCounter[0].RecordCounter;
                            var GetImage = dbContext.UPCScrapedData.Where(x => x.UPC == inc.UPC).FirstOrDefault();
                            EbaySalesHelper ObjebaySalesHelper = new EbaySalesHelper();
                            if (customerData[0] != null && customerData.Count > 0)
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                                ObjebaySalesHelper.ShippedOnDate = inc.ShippedOnDate;
                                ObjebaySalesHelper.OrderId = inc.OrderId;
                                if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                                {
                                    ObjebaySalesHelper.CoverPicture = GetImage.CoverPicture;
                                }
                                else
                                {
                                    ObjebaySalesHelper.CoverPicture = null;
                                }
                                ObjebaySalesHelper.ItemNumber = inc.ItemNumber;
                                ObjebaySalesHelper.ItemTitle = inc.ItemTitle;
                                ObjebaySalesHelper.SKU = inc.SKU;
                                ObjebaySalesHelper.Quantity = inc.Quantity;
                                ObjebaySalesHelper.SalePrice = inc.SalePrice;
                                ObjebaySalesHelper.TotalPrice = inc.TotalPrice;
                                ObjebaySalesHelper.SaleDate = inc.SaleDate;
                                ObjebaySalesHelper.BuyerFullName = inc.BuyerFullName;
                                ObjebaySalesHelper.MSRPPrice = MSRPPrice;
                                ObjebaySalesHelper.Percentage = (double)percentege;
                                ObjebaySalesHelper.SalesRecordNumber = inc.SalesRecordNumber;
                                ObjebaySalesHelper.UPC = inc.UPC;
                                ObjebaySalesHelper.UserId = inc.UserId;
                                ObjebaySalesHelper.US_TaX = inc.US_TaX;
                                ObjebaySalesHelper.RecordTotal = recordsTotal;
                                ObjebaySalesHelper.Length = recordsTotal;


                                List.Add(ObjebaySalesHelper);
                            }
                            else
                            {
                                ObjebaySalesHelper.ShippedOnDate = inc.ShippedOnDate;
                                ObjebaySalesHelper.OrderId = inc.OrderId;
                                if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                                {
                                    ObjebaySalesHelper.CoverPicture = GetImage.CoverPicture;
                                }
                                else
                                {
                                    ObjebaySalesHelper.CoverPicture = null;
                                }
                                ObjebaySalesHelper.ItemNumber = inc.ItemNumber;
                                ObjebaySalesHelper.ItemTitle = inc.ItemTitle;
                                ObjebaySalesHelper.SKU = inc.SKU;
                                ObjebaySalesHelper.Quantity = inc.Quantity;
                                ObjebaySalesHelper.SalePrice = inc.SalePrice;
                                ObjebaySalesHelper.TotalPrice = inc.TotalPrice;
                                ObjebaySalesHelper.SaleDate = inc.SaleDate;
                                ObjebaySalesHelper.BuyerFullName = inc.BuyerFullName;
                                ObjebaySalesHelper.MSRPPrice = 0;
                                ObjebaySalesHelper.Percentage = 0;
                                ObjebaySalesHelper.SalesRecordNumber = inc.SalesRecordNumber;
                                ObjebaySalesHelper.UPC = inc.UPC;
                                ObjebaySalesHelper.UserId = inc.UserId;
                                ObjebaySalesHelper.US_TaX = inc.US_TaX;
                                ObjebaySalesHelper.RecordTotal = recordsTotal;
                                ObjebaySalesHelper.Length = recordsTotal;


                                List.Add(ObjebaySalesHelper);
                            }
                            //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);

                        }

                    }
                    else
                    {
                        SearchQuery = searchValue;
                        TotalCountValue = searchValue;
                        List<EbayExcelExport> SaleOrderData = GetSortedDataEbaySalesBySearch(orderNo, sortColumnDirection, start, length, GetStatus, StartDate, EndDate, SearchQuery, "");

                        //SortData according to order and column name

                        //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();


                        foreach (var inc in SaleOrderData)
                        {
                            var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { inc.UPC }).ToList();

                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                            //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();
                            var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetStatus, StartDate, EndDate, "", TotalCountValue }).ToList();
                            recordsTotal = RecordCounter[0].RecordCounter;
                            var GetImage = dbContext.UPCScrapedData.Where(x => x.UPC == inc.UPC).FirstOrDefault();
                            EbaySalesHelper ObjebaySalesHelper = new EbaySalesHelper();
                            if (customerData[0] != null && customerData.Count > 0)
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                                ObjebaySalesHelper.ShippedOnDate = inc.ShippedOnDate;
                                ObjebaySalesHelper.OrderId = inc.OrderId;
                                if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                                {
                                    ObjebaySalesHelper.CoverPicture = GetImage.CoverPicture;
                                }
                                else
                                {
                                    ObjebaySalesHelper.CoverPicture = null;
                                }
                                ObjebaySalesHelper.ItemNumber = inc.ItemNumber;
                                ObjebaySalesHelper.ItemTitle = inc.ItemTitle;
                                ObjebaySalesHelper.SKU = inc.SKU;
                                ObjebaySalesHelper.Quantity = inc.Quantity;
                                ObjebaySalesHelper.SalePrice = inc.SalePrice;
                                ObjebaySalesHelper.TotalPrice = inc.TotalPrice;
                                ObjebaySalesHelper.SaleDate = inc.SaleDate;
                                ObjebaySalesHelper.BuyerFullName = inc.BuyerFullName;
                                ObjebaySalesHelper.MSRPPrice = MSRPPrice;
                                ObjebaySalesHelper.Percentage = (double)percentege;
                                ObjebaySalesHelper.SalesRecordNumber = inc.SalesRecordNumber;
                                ObjebaySalesHelper.UPC = inc.UPC;
                                ObjebaySalesHelper.UserId = inc.UserId;
                                ObjebaySalesHelper.US_TaX = inc.US_TaX;
                                ObjebaySalesHelper.RecordTotal = recordsTotal;
                                ObjebaySalesHelper.Length = Convert.ToInt32(Length);


                                List.Add(ObjebaySalesHelper);
                            }
                            else
                            {
                                ObjebaySalesHelper.ShippedOnDate = inc.ShippedOnDate;
                                ObjebaySalesHelper.OrderId = inc.OrderId;
                                if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                                {
                                    ObjebaySalesHelper.CoverPicture = GetImage.CoverPicture;
                                }
                                else
                                {
                                    ObjebaySalesHelper.CoverPicture = null;
                                }
                                ObjebaySalesHelper.ItemNumber = inc.ItemNumber;
                                ObjebaySalesHelper.ItemTitle = inc.ItemTitle;
                                ObjebaySalesHelper.SKU = inc.SKU;
                                ObjebaySalesHelper.Quantity = inc.Quantity;
                                ObjebaySalesHelper.SalePrice = inc.SalePrice;
                                ObjebaySalesHelper.TotalPrice = inc.TotalPrice;
                                ObjebaySalesHelper.SaleDate = inc.SaleDate;
                                ObjebaySalesHelper.BuyerFullName = inc.BuyerFullName;
                                ObjebaySalesHelper.MSRPPrice = 0;
                                ObjebaySalesHelper.Percentage = 0;
                                ObjebaySalesHelper.SalesRecordNumber = inc.SalesRecordNumber;
                                ObjebaySalesHelper.UPC = inc.UPC;
                                ObjebaySalesHelper.UserId = inc.UserId;
                                ObjebaySalesHelper.US_TaX = inc.US_TaX;
                                ObjebaySalesHelper.RecordTotal = recordsTotal;
                                ObjebaySalesHelper.Length = recordsTotal;


                                List.Add(ObjebaySalesHelper);
                            }
                            //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);

                        }

                    }


                    //total number of rows count

                    //var RecordCounter = dbContext.TotalRecordCount.FromSqlRaw("GET_TOTAL_RECORDS_FOR_EBAY_SALES @p0,@p1,@p2,@p3", parameters: new object[] { GetStatus, StartDate, EndDate, TotalCountValue }).ToList();
                    //recordsTotal = RecordCounter[0].RecordCounter;

                    //var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

                    //Returning Json Data  
                    return PartialView("_EbayOrder", List);
                }


            }
            catch (Exception ex)
            {

                var err = ex;
                return null;
            }
        }

        //Export All Entries SaleOrder Detail
        [HttpGet]
        public async Task ExportAllEntries()
        {

           await Task.Run(() =>
            {

                try
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    List<EbaySales> sales = new List<EbaySales>();
                    

                        var SaleOrderDetailData = Context.ExportSaleOrderDetailsData.FromSqlRaw("GET_DATA_FOR_EXCEL_EXPORT_SALEORDER_DETAILS").ToList();
                        var TotalRecord = SaleOrderDetailData.Count();
                        DataTable dt = new DataTable("Grid");
                        dt.Columns.AddRange(new DataColumn[21] { 
                                                     new DataColumn("SalesRecordNumber"),
                                                     new DataColumn("User Name"),
                                                     new DataColumn("BuyerFullName"),
                                                     new DataColumn("ItemNumber"),
                                                     new DataColumn("ItemTitle"),
                                                     new DataColumn("SKU"),
                                                     new DataColumn("UPC"),
                                                     new DataColumn("Quantity"),
                                                     new DataColumn("SalePrice"),
                                                     new DataColumn("MSRPPrice"),
                                                     new DataColumn("percentege"),
                                                     new DataColumn("US_TaX"),
                                                     new DataColumn("TotalPrice"),
                                                     //new DataColumn("CategoryId"),
                                                     new DataColumn("CategoryName"),
                                                     new DataColumn("PaymentMethod"),
                                                     new DataColumn("SaleDate"),
                                                     new DataColumn("PaidOnDate"),
                                                     new DataColumn("ShippedOnDate"),
                                                     new DataColumn("Condition"),
                                                     new DataColumn("IsProcessed"),
                                                     new DataColumn("IsMissing")
                                                     
                });
                        var Counter = 1;
                        double TotalPercentage = 0;
                        var NCounter = Context.Settings.FirstOrDefault();
                        var NotifyCounter = NCounter.Notify + 1;
                        var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                        rendomname.Notify = NotifyCounter;
                        Context.SaveChanges();
                        _HubContext.Clients.All.SendAsync("notify", NotifyCounter);


                        foreach (var item in SaleOrderDetailData)
                        {
                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                            string[] upc = item.UPC.Split("|");

                            item.UPC = upc[0];
                            if (item.UPC == null || item.UPC == "")
                            {
                                var LogsUpc = Context.Logs.Where(x => x.SKU == item.SKU).Select(x => x.UPC).FirstOrDefault();
                                item.UPC = LogsUpc;
                            }
                            var customerData = Context.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                        //var CatId = Context.UPCFieldsData.Where(x => x.UPC == item.UPC).Select(x => x.CategoryId).FirstOrDefault();
                            var CatName = Context.Logs.Where(x => x.UPC == item.UPC && x.Quantity > 0).Select(x => x.Category).FirstOrDefault();
                            var CategoryId = "";
                            var CategoryName = "";
                            var ShippedOnDate = "";
                            var PaidOnDate = "";
                            if (CatName != null)
                            {
                                //CategoryId = Convert.ToString(CatId);
                                //var CatName = Context.UPCScrapedData.Where(x => x.CategoryID == Convert.ToInt32(CategoryId)).Select(x => x.Category).FirstOrDefault();
                                CategoryName = CatName;    
                            }
                            else
                            {
                                CategoryName = "null";
                            }
                            if (item.ShippedOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.ShippedOnDate.ToString() == "")
                            {
                                ShippedOnDate = "null";
                            }
                            else
                            {
                                ShippedOnDate = item.ShippedOnDate.ToString();
                            }
                            if (item.PaidOnDate.ToString() == "1/1/1900 12:00:00 AM" || item.PaidOnDate.ToString() == "")
                            {
                                PaidOnDate = "null";
                            }
                            else
                            {
                                PaidOnDate = item.ShippedOnDate.ToString();
                            }
                            if (customerData[0] == null)
                            {
                            if (CategoryName == "null")
                            {

                            }
                            else
                            {
                                dt.Rows.Add(item.SalesRecordNumber, item.UserId,
                                item.BuyerFullName, item.ItemNumber, item.ItemTitle, item.SKU, item.UPC,
                                item.Quantity,
                                item.SalePrice, string.Format("{0:c}", 0), string.Format("{0:.###}", "0") + "%",
                                item.US_TaX, item.TotalPrice, CategoryName, item.PaymentMethod,
                                item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                item.IsProcessed, item.IsMissing);
                            }
                                
                            
                            }
                            else
                            {
                            if (CategoryName == "null")
                            {

                            }
                            else
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var MSRPPrice = Convert.ToDouble(RetailPriceSum);

                                var percentege = Convert.ToDouble(item.SalePrice) / RetailPriceSum * 100;
                                dt.Rows.Add(item.SalesRecordNumber, item.UserId, item.BuyerFullName, item.ItemNumber,
                                    item.ItemTitle, item.SKU, item.UPC,
                                    item.Quantity,
                                    item.SalePrice, string.Format("{0:c}", MSRPPrice), string.Format("{0:.###}", percentege) + "%",
                                    item.US_TaX, item.TotalPrice, CategoryName, item.PaymentMethod,
                                    item.SaleDate, PaidOnDate, ShippedOnDate, item.Condition,
                                    item.IsProcessed, item.IsMissing);
                            }
                            
                           
                            }

                            _HubContext.Clients.All.SendAsync("AddProgressEbaySalesOrderDetails", TotalPercentage);
                            Counter++;

                        }

                        using (XLWorkbook wb = new XLWorkbook()) //Install ClosedXml from Nuget for XLWorkbook  
                        {
                            wb.Worksheets.Add(dt);
                            using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                            {
                                wb.SaveAs(stream);

                                byte[] bytes;
                                bytes = stream.ToArray();
                                string FilePath = WriteSaleOrderDetailsFile(bytes);
                                _HubContext.Clients.All.SendAsync("CompleteEbaySalesOrderDetailsDownload", TotalPercentage);

                                Notifications Objnotifications = new Notifications();
                                var NoteDetail = "All records from SaleOrder Details is ready for downloading";
                                Objnotifications.Detail = NoteDetail;
                                Objnotifications.IsSeen = false;
                                Objnotifications.NotificationDate = DateTime.UtcNow;
                                Objnotifications.status = "Success";
                                Objnotifications.IterationId = 0;
                                Objnotifications.EbayFilePath = FilePath;
                                Context.Notifications.Add(Objnotifications);
                                Context.SaveChanges();
                                var CNCounter = Context.Settings.FirstOrDefault();
                                var CNotifyCounter = CNCounter.Notify - 1;
                                var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                                Crendomname.Notify = CNotifyCounter;
                                Context.SaveChanges();
                                _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                                //var a = (stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EbaySales" + SetName + ".xlsx");

                            }
                        }
                    
                    
                }
                catch (Exception ex)
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    Notifications Objnotifications = new Notifications();
                    var NoteDetail = ""+ex+" Error Occur";
                    Objnotifications.Detail = NoteDetail;
                    Objnotifications.IsSeen = false;
                    Objnotifications.NotificationDate = DateTime.UtcNow;
                    Objnotifications.status = "Failed";
                    Objnotifications.IterationId = 0;
                    Objnotifications.EbayFilePath = "";
                    Context.Notifications.Add(Objnotifications);
                    Context.SaveChanges();
                    // Notify
                    var CNCounter = Context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                    var err = ex;
                }
            });
        }

        private string WriteSaleOrderDetailsFile(byte[] contractByte)
        {
            try
            {
                var RendomName = "SaleOrderDetails";
                //string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //string savePath = downloadsPath +  "EbaySalesSheet" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx";
                //string savePath = _webHostEnvironment.WebRootPath + + nid + "_" + "REDF Contract_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
                string webRootPath = _webHostEnvironment.WebRootPath + "/EbaySalesExcelData/" + RendomName + DateTime.Now.ToString("yyyy-MMM-dd") + ".xlsx";
                //System.IO.File.WriteAllBytes(savePath, contractByte);

                System.IO.File.WriteAllBytes(webRootPath, contractByte);
                return webRootPath;

            }
            catch (Exception ex)
            {
                string er = ex.ToString();
                return er;
            }

        }

    }
}
