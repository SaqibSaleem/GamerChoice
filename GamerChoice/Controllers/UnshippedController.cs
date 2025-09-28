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
using Microsoft.AspNetCore.Authorization;

namespace Sku_scanning_app.Controllers
{
    [Authorize(Policy = "AdminPolicy")]

    public class UnshippedController : Controller
    {
        public static ApplicationDbContext dbContext;
        public UnshippedController(ApplicationDbContext context)
        { 
            dbContext = context; 
        }

        public IActionResult Index()
        { 
            ViewBag.PerPageLength = GetRecordSetting("SalesOrderDetails");
            return View();
        }
        public IActionResult MainPage()
        {
            return PartialView("MainPage");
        }
        [System.Web.Http.HttpPost]
        public IActionResult GetUnshippedItems(int PageNo, int EntriesPerPage, string PaidNotShipped = "PaidNotShipped", string Token = "")
        {
            try
            {
                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                var UnshippedItems = eBayAPIsHelperObj.GetUnshipedItems(PageNo, PaidNotShipped, Token, EntriesPerPage);
                SalesOrderDetails salesOrderDetailsObj = new SalesOrderDetails();
                List<SalesOrderDetails> lst = new List<SalesOrderDetails>();

                foreach (var item in UnshippedItems.SaleRecord)
                {
                    SalesOrderDetails ObjSalesOrderDetails = new SalesOrderDetails();
                    if (item.SellingManagerSoldTransaction.Count > 1)
                    {
                        foreach (var SellManager in item.SellingManagerSoldTransaction)
                        {
                            ObjSalesOrderDetails.PaymentMethod = item.OrderStatus.PaymentMethodUsed;
                            ObjSalesOrderDetails.SaleDate = Convert.ToDateTime(item.CreationTime);
                            ObjSalesOrderDetails.PaidOnDate = Convert.ToDateTime(item.OrderStatus.PaidTime);
                            ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(SellManager.SaleRecordID);
                            ObjSalesOrderDetails.ItemNumber = SellManager.ItemID;
                            ObjSalesOrderDetails.ItemTitle = SellManager.ItemTitle;
                            ObjSalesOrderDetails.Quantity = Convert.ToInt32(SellManager.QuantitySold);
                            ObjSalesOrderDetails.PaymentMethod = UnshippedItems.SaleRecord[0].OrderStatus.PaymentMethodUsed;
                            ObjSalesOrderDetails.SaleDate = Convert.ToDateTime(UnshippedItems.SaleRecord[0].CreationTime);
                            ObjSalesOrderDetails.PaidOnDate = Convert.ToDateTime(UnshippedItems.SaleRecord[0].OrderStatus.PaidTime);
                            //Get Item Price
                            eBayAPIsHelper eObjBayAPIsHelper = new eBayAPIsHelper();
                            var ItemPrice = eObjBayAPIsHelper.GetUnshipItemPrice(SellManager.ItemID, SellManager.TransactionID, Token);
                            var Price = Convert.ToDouble(ItemPrice.Item.SellingStatus.CurrentPrice.Text);
                            ObjSalesOrderDetails.SalePrice = Price;
                            lst.Add(ObjSalesOrderDetails);

                        }
                    }
                    else
                    {
                        foreach (var SellManager in item.SellingManagerSoldTransaction)
                        {
                            ObjSalesOrderDetails.PaymentMethod = item.OrderStatus.PaymentMethodUsed;
                            ObjSalesOrderDetails.SaleDate = Convert.ToDateTime(item.CreationTime);
                            ObjSalesOrderDetails.PaidOnDate = Convert.ToDateTime(item.OrderStatus.PaidTime);
                            ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(SellManager.SaleRecordID);
                            ObjSalesOrderDetails.ItemNumber = SellManager.ItemID;
                            ObjSalesOrderDetails.ItemTitle = SellManager.ItemTitle;
                            ObjSalesOrderDetails.Quantity = Convert.ToInt32(SellManager.QuantitySold);
                            ObjSalesOrderDetails.PaymentMethod = UnshippedItems.SaleRecord[0].OrderStatus.PaymentMethodUsed;
                            ObjSalesOrderDetails.SaleDate = Convert.ToDateTime(UnshippedItems.SaleRecord[0].CreationTime);
                            ObjSalesOrderDetails.PaidOnDate = Convert.ToDateTime(UnshippedItems.SaleRecord[0].OrderStatus.PaidTime);
                            ObjSalesOrderDetails.SalePrice = Convert.ToDouble(item.SalePrice.Text) / Convert.ToDouble(item.TotalQuantity);
                            ////Get Item Price
                            //eBayAPIsHelper eObjBayAPIsHelper = new eBayAPIsHelper();
                            //var ItemPrice = eObjBayAPIsHelper.GetUnshipItemPrice(SellManager.ItemID, SellManager.TransactionID,Token);
                            //ObjSalesOrderDetails.SalePrice = Convert.ToDouble(ItemPrice.Item.SellingStatus.CurrentPrice.Text);

                            lst.Add(ObjSalesOrderDetails);

                        }
                    }

                }
                return Json(lst);
            }
            catch (Exception ex)
            {

                var err = ex;
                return null;
            }
        }
        [HttpPost]
        public IActionResult EbayGetOrders()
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
                var GetRecordPerPage = dbContext.ManifestTableSettings.Where(p => p.TableName == "SalesOrderDetails").FirstOrDefault();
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
                    List<SalesOrderDetails> SaleOrderData = GetSortedDataSaleOrderDetails(orderNo, sortColumnDirection,start,length);

                    //SortData according to order and column name


                    //var data = SaleOrderData.Skip(skip).Take(pageSize).ToArray();
                    List<List<string>> list1 = new List<List<string>>();

                    foreach (var inc in SaleOrderData)
                    {

                        List<string> list = new List<string>();
                        list.Add(inc.SalesRecordNumber.ToString());
                        list.Add(inc.SKU);
                        list.Add(inc.BuyerFullName);
                        list.Add(inc.ItemNumber.ToString());
                        list.Add(inc.ItemTitle);
                        list.Add(inc.Quantity.ToString());
                        list.Add(string.Format("{0:c}", inc.SalePrice));


                        list.Add("");

                        list1.Add(list);
                    }

                    //total number of rows count   
                    var Total = (from x in dbContext.SalesOrderDetails select x.Id).Count();
                    recordsTotal = Total;

                    var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

                    //Returning Json Data  
                    return Ok(jsonData);
                }
                else
                {

                    var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(searchValue);
                    List<List<string>> list1 = new List<List<string>>();
                    List<SalesOrderDetails> OrderData = GetSortedDataSaleOrderDetails(orderNo, sortColumnDirection,start,length);
                    if (checkdigit == true)
                    {
                        searchValue = searchValue.Trim();
                        var SaleOrderPrice = dbContext.SalesOrderDetails.Where(p => p.SalePrice.ToString() == searchValue).FirstOrDefault();
                        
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

                            List<string> list = new List<string>();
                            list.Add(inc.SalesRecordNumber.ToString());
                            list.Add(inc.SKU);
                            list.Add(inc.BuyerFullName);

                            list.Add(inc.ItemNumber.ToString());
                            list.Add(inc.ItemTitle);
                            list.Add(inc.Quantity.ToString());
                            list.Add(string.Format("{0:c}", inc.SalePrice));
                            list1.Add(list);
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

                            List<string> list = new List<string>();
                            list.Add(inc.SalesRecordNumber.ToString());
                            list.Add(inc.SKU);
                            list.Add(inc.BuyerFullName);

                            list.Add(inc.ItemNumber.ToString());
                            list.Add(inc.ItemTitle);
                            list.Add(inc.Quantity.ToString());
                            list.Add(string.Format("{0:c}", inc.SalePrice));
                            list1.Add(list);
                        }
                        
                    }

                   // var data = OrderData.Skip(skip).Take(pageSize).ToArray();
                    
                   

                    //total number of rows count   

                    var Total = (from x in dbContext.SalesOrderDetails select x.Id).Count();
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
        public static int GetSchedule()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            var Timer = dbContext.Settings.Select(x => x.ScheduleTime).FirstOrDefault();
            return Timer;
        }
        public static List<SalesOrderDetails> GetSortedDataSaleOrderDetails(string orderNo, string orderType, string start, string length)
        {
            int Skp =Convert.ToInt32(start);
            int Lngth =Convert.ToInt32(length);
            List<SalesOrderDetails> list1 = new List<SalesOrderDetails>();
            if (orderNo == "0")
            {
                
                if (orderType == "asc")
                {   

                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.SalesRecordNumber).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.SalesRecordNumber).Skip(Skp).Take(Lngth).ToList();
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
                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.SKU).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.SKU).Skip(Skp).Take(Lngth).ToList();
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
                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.BuyerFullName).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.BuyerFullName).Skip(Skp).Take(Lngth).ToList();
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
                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.ItemNumber).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.ItemNumber).Skip(Skp).Take(Lngth).ToList();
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
                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.ItemTitle).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.ItemTitle).Skip(Skp).Take(Lngth).ToList();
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
                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.Quantity).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.Quantity).Skip(Skp).Take(Lngth).ToList();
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
                    var data = dbContext.SalesOrderDetails.OrderBy(x => x.SalePrice).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }
                else if (orderType == "desc")
                {
                    var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.SalePrice).Skip(Skp).Take(Lngth).ToList();
                    foreach (var inc in data)
                    {
                        list1.Add(inc);
                    }
                }


            }

            else
            {
                var data = dbContext.SalesOrderDetails.OrderByDescending(x => x.SalesRecordNumber).Skip(Skp).Take(Lngth).ToList();
                foreach (var inc in data)
                {
                    list1.Add(inc);
                }
            }
            return list1;
        }
        public static string GetRecordSetting(string tableName)
        {
            var record = dbContext.ManifestTableSettings.Where(p => p.TableName == "SalesOrderDetails").FirstOrDefault();
            return record.RecordPerPage;
        }
        public IActionResult GetCancelOrder()
        {
            try
            {
                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                var CancelOrder = eBayAPIsHelperObj.EbayGetCancelOrders();
                SalesOrderDetails salesOrderDetailsObj = new SalesOrderDetails();
                List<SalesOrderDetails> lst = new List<SalesOrderDetails>();
                if (CancelOrder.cancellations.Count>0)
                {
                    
                }
               
                return Json(lst);
            }
            catch (Exception ex)
            {

                var err = ex;
                return null;
            }
        }
    }
}
