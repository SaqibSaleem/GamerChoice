using SkuScanningApp.Controllers;
using Quartz;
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
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
//using Sku_scanning_app.Models.JobSchedular;
using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Models.Helpers.EBaySaleOrderHelpers;

namespace Sku_scanning_app.Controllers.EbayOrders
{
    public class CompletedOrdersController : Controller
    {
        public static ApplicationDbContext dbContext;
        public CompletedOrdersController(ApplicationDbContext context)
        {

            
            dbContext = context;

        }
        public IActionResult Index()
        {
            ViewBag.PerPageLength = GetRecordSetting("EbayGetCompleteOrders");
           // AddCompleteOrder(dbContext);
            return View();
        }
        public async Task LoadFunction()
        {
            await AddCompleteOrder();
            //return Json(new { status = "success" });
        }
        public async Task AddCompleteOrder(int limit = 200, int offset = 0, string orderfulfillmentstatus = "FULFILLED", string fieldGroups = "TAX_BREAKDOWN", string token = "")
        {
            Task.Run(() =>
            {
                try
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    var MaxRecord = 0;
                    var CurrentOffSet = 0;


                    do
                    {
                        limit = 200;

                        eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                        var UnshippedItems = eBayAPIsHelperObj.EbayGetCompletedOrders(limit, offset, orderfulfillmentstatus, fieldGroups, token);

                        if (UnshippedItems.orders.Count > 0)
                        {
                            CurrentOffSet = offset;
                            MaxRecord = UnshippedItems.total;
                            EbayCompletedDetails salesOrderDetailsObj = new EbayCompletedDetails();
                            List<EbayCompletedDetailsHelper> lst = new List<EbayCompletedDetailsHelper>();
                            //orderFulfillmentStatus = "NOT_STARTED" And orderPaymentStatus = "PAID" and BuyerEmail is not null

                            foreach (var item in UnshippedItems.orders)
                            {

                                if (item.orderFulfillmentStatus == "FULFILLED" && item.orderPaymentStatus == "PAID" && item.fulfillmentStartInstructions[0].shippingStep.shipTo.email != "")

                                {
                                    if (item.lineItems.Count > 0)

                                    {
                                        //SalesOrderDetails ObjSalesOrderDetails = new SalesOrderDetails();

                                        if (item.lineItems.Count > 0)
                                        {

                                            foreach (var LIten in item.lineItems)
                                            {
                                                EbayCompletedDetailsHelper ObjSalesOrderDetails = new EbayCompletedDetailsHelper();
                                                ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
                                                ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
                                                ObjSalesOrderDetails.BuyerFullName = item.buyer.username;
                                                ObjSalesOrderDetails.SaleDate = item.creationDate;
                                                ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
                                                ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
                                                ObjSalesOrderDetails.BuyerFullName = item.buyer.username;
                                                ObjSalesOrderDetails.SaleDate = item.creationDate;
                                                ObjSalesOrderDetails.SKU = LIten.sku;
                                                ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
                                                ObjSalesOrderDetails.ItemTitle = LIten.title;
                                                ObjSalesOrderDetails.Quantity = LIten.quantity;
                                                ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
                                                ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
                                                if (LIten.taxes.Count > 0)

                                                {
                                                    ObjSalesOrderDetails.SKU = LIten.sku;
                                                    ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
                                                    ObjSalesOrderDetails.ItemTitle = LIten.title;
                                                    ObjSalesOrderDetails.Quantity = LIten.quantity;
                                                    ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
                                                    ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
                                                    if (LIten.taxes.Count > 0)
                                                    {
                                                        foreach (var itemTax in LIten.taxes)
                                                        {
                                                            ObjSalesOrderDetails.US_TaX = Convert.ToDouble(itemTax.value);
                                                        }
                                                    }

                                                    lst.Add(ObjSalesOrderDetails);

                                                    var GetResult = Context.EbayCompletedDetails.Where(x => x.SalesRecordNumber == ObjSalesOrderDetails.SalesRecordNumber
                                                    && x.SKU == ObjSalesOrderDetails.SKU && x.BuyerFullName == ObjSalesOrderDetails.BuyerFullName &&
                                                    x.ItemNumber == ObjSalesOrderDetails.ItemNumber).Select(x => new { x.SalesRecordNumber }).OrderByDescending(x => x.SalesRecordNumber).FirstOrDefault();
                                                    EbayCompletedDetails saleOrder = new EbayCompletedDetails();

                                                    if (GetResult == null)
                                                    {
                                                        saleOrder.SalesRecordNumber = ObjSalesOrderDetails.SalesRecordNumber;
                                                        saleOrder.SKU = ObjSalesOrderDetails.SKU;
                                                        saleOrder.BuyerFullName = ObjSalesOrderDetails.BuyerFullName;
                                                        saleOrder.ItemNumber = ObjSalesOrderDetails.ItemNumber;
                                                        saleOrder.ItemTitle = ObjSalesOrderDetails.ItemTitle;
                                                        saleOrder.Quantity = ObjSalesOrderDetails.Quantity;
                                                        saleOrder.SalePrice = ObjSalesOrderDetails.SalePrice;
                                                        saleOrder.PaymentMethod = ObjSalesOrderDetails.PaymentMethod;
                                                        saleOrder.TotalPrice = ObjSalesOrderDetails.TotalPrice;
                                                        saleOrder.IsProcessed = true;
                                                        saleOrder.US_TaX = ObjSalesOrderDetails.US_TaX;
                                                        saleOrder.AddedDateTime = System.DateTime.Now;
                                                        saleOrder.SaleDate = ObjSalesOrderDetails.SaleDate;
                                                        var LogData = Context.Logs.Where(x => x.SKU == ObjSalesOrderDetails.SKU && x.Quantity > 0 && x.Location != "TEMP").Select(x => new { x.Location }).FirstOrDefault();

                                                        if (LogData != null)
                                                        {
                                                            saleOrder.Location = LogData.Location;

                                                            //if (LogData.Sum(z => z.Quantity) > 0)
                                                            //{
                                                            //    saleOrder.Location = LogData.Select(y => y.Location).FirstOrDefault();
                                                            //}
                                                        }
                                                        else
                                                        {
                                                            saleOrder.Location = "TEMP1";
                                                        }
                                                        var SkudbData = Context.SKUDb.Where(x => x.SKU == ObjSalesOrderDetails.SKU).FirstOrDefault();
                                                        if (SkudbData != null)
                                                        {
                                                            var UPCScrapedDataTable = Context.UPCScrapedData.Where(x => x.UniqueID == SkudbData.UniqueId).FirstOrDefault();
                                                            if (UPCScrapedDataTable != null)
                                                            {
                                                                saleOrder.UPC = UPCScrapedDataTable.UPC;
                                                                switch (SkudbData.Condition)
                                                                {
                                                                    case "RC":
                                                                        saleOrder.Condition = "Refurbished Complete";

                                                                        break;
                                                                    case "N":
                                                                        saleOrder.Condition = "New";

                                                                        break;
                                                                    case "NO":
                                                                        saleOrder.Condition = "New Other";

                                                                        break;
                                                                    case "GA":
                                                                        saleOrder.Condition = "Grade A";

                                                                        break;
                                                                    case "GB":
                                                                        saleOrder.Condition = "Grade B";

                                                                        break;
                                                                    case "GC":
                                                                        saleOrder.Condition = "Grade C";

                                                                        break;
                                                                    default:
                                                                        saleOrder.Condition = "Other";

                                                                        break;
                                                                }
                                                                Context.EbayCompletedDetails.Add(saleOrder);
                                                                Context.SaveChanges();
                                                            }

                                                        }



                                                    }

                                                }
                                                lst.Add(ObjSalesOrderDetails);


                                            }
                                        }

                                    }
                                }

                            }

                        }

                        offset = offset + limit;
                    } while (MaxRecord > CurrentOffSet);
                }
                catch (Exception ex)
                {

                    var err = ex;

                }
            });
            
        }
        [HttpPost]
        public IActionResult EbayGetCompleteOrders()
        {
            try
            {
                //Pagination
                //var Id = HttpContext.Request.Form["Id"].FirstOrDefault();
                var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
                // Skiping number of Rows count  
                var start = Request.Form["start"].FirstOrDefault();
                // Paging Length 10,20  
                var length = Request.Form["length"].FirstOrDefault();
                // Sort Column Name  
                var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                // Sort Column Direction ( asc ,desc)  
                var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                // Search Value from (Search box)  
                var searchValue = Request.Form["search[value]"].FirstOrDefault();
                var orderNo = Request.Form["order[0][column]"].FirstOrDefault();
                var getColumnName = string.Empty;
                var GetRecordPerPage = dbContext.ManifestTableSettings.Where(p => p.TableName == "EbayGetCompleteOrders").FirstOrDefault();
                if (GetRecordPerPage != null)
                {
                    GetRecordPerPage.RecordPerPage = length;
                    dbContext.SaveChanges();
                }

                //Paging Size (10,20,50,100)  
                int pageSize = length != null ? Convert.ToInt32(length) : 0;
                int skip = start != null ? Convert.ToInt32(start) : 0;
                int recordsTotal = 0;
                // Getting all Customer data  
                //var Sales = dbContext.SalesOrderDetails.ToList().OrderByDescending(x => x.SalesRecordNumber);
                if (searchValue == "" || searchValue == null)
                {
                    List<EbayCompletedDetails> SaleOrderData = GetSortedDataCompleteOrdersDetails(orderNo, sortColumnDirection, start, length);

                    //SortData according to order and column name
                    

                    //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();
                    List<List<string>> list1 = new List<List<string>>();

                    foreach (var inc in SaleOrderData)
                    {
                        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new[] { inc.UPC }).ToList();
                        //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                        //var GroupPrice = dbContext.ManifestDB.GroupBy(x=>x.UPC).Where(x => x.Key == inc.UPC).FirstOrDefault();

                  
                        if (customerData != null && customerData.Count>0)
                        {
                            var RetailPriceSum = customerData[0].RetailPrice;
                            var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                            List<string> list = new List<string>();
                            list.Add(inc.SalesRecordNumber.ToString());
                            list.Add(inc.SKU);
                            list.Add(inc.BuyerFullName);
                            list.Add(inc.ItemNumber.ToString());
                            list.Add(inc.ItemTitle);
                            list.Add(inc.Quantity.ToString());
                            list.Add(string.Format("{0:c}", inc.SalePrice));
                            list.Add(String.Format("{0:.###}", percentege)+"%"); 
                            list.Add("");
                            list1.Add(list);
                        }
                        else
                        {
                            List<string> list = new List<string>();
                            list.Add(inc.SalesRecordNumber.ToString());
                            list.Add(inc.SKU);
                            list.Add(inc.BuyerFullName);
                            list.Add(inc.ItemNumber.ToString());
                            list.Add(inc.ItemTitle);
                            list.Add(inc.Quantity.ToString());
                            list.Add(string.Format("{0:c}", inc.SalePrice));
                            list.Add(Convert.ToString(0)+"%");
                            list.Add("");
                            list1.Add(list);
                        }
                        //double RetailPrice =Convert.ToDouble(RPrice.RetailPrice);
                       
                    }

                    //total number of rows count   
                    var Total = (from x in dbContext.EbayCompletedDetails select x.Id).Count();
                    recordsTotal = Total;

                    var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

                    //Returning Json Data  
                    return Ok(jsonData);
                }
                else
                {

                    var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(searchValue);
                    List<List<string>> list1 = new List<List<string>>();
                    List<EbayCompletedDetails> OrderData = GetSortedDataCompleteOrdersDetails(orderNo, sortColumnDirection, start, length);
                    if (checkdigit == true)
                    {
                        searchValue = searchValue.Trim();
                        var SaleOrderPrice = dbContext.EbayCompletedDetails.Where(p => p.SalePrice.ToString() == searchValue).FirstOrDefault();

                        if (SaleOrderPrice == null)
                        {
                            if (searchValue.Contains("$"))
                            {
                                searchValue = searchValue.Replace("$", "").Trim();
                            }
                            if (searchValue.Contains(","))
                            {
                                searchValue = searchValue.Replace(",", "").Trim();
                            }
                        }
                        var GetData = (from tempOrder in OrderData.Where(p => p.SKU.Contains(searchValue.ToString()) || p.BuyerFullName.Contains(searchValue.ToString())
                                        || p.ItemNumber.Contains(searchValue) || p.ItemTitle == searchValue
                                        || p.Quantity == Convert.ToInt32(searchValue) || p.SalePrice.ToString() == searchValue
                                        || p.SalesRecordNumber == Convert.ToDecimal(searchValue)).OrderByDescending(x => x.Id)
                                       select tempOrder);
                        foreach (var inc in GetData)
                        {

                            var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new[] { inc.UPC }).ToList();
                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();

                            if (customerData != null && customerData.Count > 0)
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum * 100;
                                List<string> list = new List<string>();
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.SKU);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(String.Format("{0:.###}", percentege) + "%");
                                list.Add("");
                                list1.Add(list);
                            }
                            else
                            {
                                List<string> list = new List<string>();
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.SKU);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(Convert.ToString(0)+"%");
                                list.Add("");
                                list1.Add(list);
                            }
                        }
                    }
                    else
                    {

                        //searchValue = searchValue.Trim().ToLower();
                        var GetData = (from tempOrder in OrderData.Where(p => p.SKU.Contains(searchValue.ToString()) || p.BuyerFullName.Contains(searchValue.ToString())
                                        || p.ItemNumber.Contains(searchValue.ToString()) || p.ItemTitle.Contains(searchValue.ToString())
                                        || p.Quantity.ToString().Contains(searchValue.ToString())
                                        || p.SalesRecordNumber.ToString().Contains(searchValue.ToString())).OrderByDescending(x => x.Id)
                                       select tempOrder);
                        foreach (var inc in GetData)
                        {

                            var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new[] { inc.UPC }).ToList();
                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();
                            //var RPrice = dbContext.ManifestDB.Where(x => x.UPC == inc.UPC).ToList();

                            if (customerData != null && customerData.Count > 0)
                            {
                                var RetailPriceSum = customerData[0].RetailPrice;
                                var percentege = Convert.ToDouble(inc.SalePrice) / RetailPriceSum*100;
                                List<string> list = new List<string>();
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.SKU);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(String.Format("{0:.###}", percentege) + "%");
                                list.Add("");
                                list1.Add(list);
                            }
                            else
                            {
                                List<string> list = new List<string>();
                                list.Add(inc.SalesRecordNumber.ToString());
                                list.Add(inc.SKU);
                                list.Add(inc.BuyerFullName);
                                list.Add(inc.ItemNumber.ToString());
                                list.Add(inc.ItemTitle);
                                list.Add(inc.Quantity.ToString());
                                list.Add(string.Format("{0:c}", inc.SalePrice));
                                list.Add(Convert.ToString(0)+"%");
                                list.Add("");
                                list1.Add(list);
                            }
                        }

                    }

                    // var data = OrderData.Skip(skip).Take(pageSize).ToArray();



                    //total number of rows count   

                    var Total = (from x in dbContext.EbayCompletedDetails select x.Id).Count();
                    recordsTotal = Total;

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
        public static List<EbayCompletedDetails> GetSortedDataCompleteOrdersDetails(string orderNo, string orderType, string start, string length)
        {
            int Skp = Convert.ToInt32(start);
            int Lngth = Convert.ToInt32(length);
            List<EbayCompletedDetails> list1 = new List<EbayCompletedDetails>();
            if (orderNo == "0")
            {

                if (orderType == "asc")
                {

                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.SalesRecordNumber).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.SalesRecordNumber).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }
            else if (orderNo == "1")
            {
                if (orderType == "asc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.SKU).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.SKU).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }
            else if (orderNo == "2")
            {
                if (orderType == "asc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.BuyerFullName).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.BuyerFullName).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }

            else if (orderNo == "3")
            {
                if (orderType == "asc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.ItemNumber).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.ItemNumber).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }
            else if (orderNo == "4")
            {
                if (orderType == "asc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.ItemTitle).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.ItemTitle).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }
            else if (orderNo == "5")
            {
                if (orderType == "asc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.Quantity).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.Quantity).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }
            else if (orderNo == "6")
            {
                if (orderType == "asc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderBy(x => x.SalePrice).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.SalePrice).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }

            else
            {
                var data = dbContext.EbayCompletedDetails.OrderByDescending(x => x.SalesRecordNumber).Skip(Skp).Take(Lngth).ToList();
                foreach (var inc in data)
                {
                    list1.Add(inc);
                }
            }
            return list1;
        }
        public string GetRecordSetting(string tableName)
        {
            var record = dbContext.ManifestTableSettings.Where(p => p.TableName == "EbayGetCompleteOrders").FirstOrDefault();
            return record.RecordPerPage;
        }
    }
}
