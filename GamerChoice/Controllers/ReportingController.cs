using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using ClosedXML.Excel;
using ClosedXML.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.ReportingData;

namespace Sku_scanning_app.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class ReportingController : Controller
    {
        protected readonly ApplicationDbContext dbContext;
        public readonly IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;
        public ReportingController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
             
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext;
        }
        ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
        public IActionResult Index()
        {
            ///dropdowns
            var datapackageconfig = dbContext.Preferences.Where(x => x.Key == "PackingConfigurations").FirstOrDefault();

            var PackingConfigurationsArray = JsonConvert.DeserializeObject<PackingConfigurations>(datapackageconfig.Value);
            ViewBag.ShippingClassdropdown = PackingConfigurationsArray.ShippingClass;
            ViewBag.PackageType = PackingConfigurationsArray.PackageTypes;

            ViewBag.Packagecategory = dbContext.PackageCategories.ToList();

            ViewBag.eBayCategories = dbContext.CategorySpecifics.OrderBy(x => x.InternalCategory).ToList();
            /////
            ViewBag.PackingPreset = dbContext.PackingPresets.ToList();
            //////
            ///dropdowns
            return View();
        }

        public IActionResult GetReportedDataPartialView(bool IsListedData, bool IsUnListedData, string StoreName, int PageLength, string searchVal, int PageNo, string LocationType, string SortingValue,string SortingType) 
        {
            

            string baseUrl = "https://idreamtechnology.io";
            ReportingData MainModel = new ReportingData();
            string SKUSearch;
            string ProductNameSearch;
            bool checkdigit=false;
            if (searchVal != null)
            {
                var OrignaValue = searchVal;
                OrignaValue = OrignaValue.Replace("-", "");
                checkdigit = Microsoft.VisualBasic.Information.IsNumeric(OrignaValue);
            }
            if (checkdigit == true)
            {
                SKUSearch = searchVal;
                ProductNameSearch = null;
            }
            else
            {
                SKUSearch = null;
                ProductNameSearch ="%" + searchVal + "%";
            }

            List<GetListedUnlistedItemsByStore> ReportList = new List<GetListedUnlistedItemsByStore>();
 
            try
            {
                int PageNumber = Convert.ToInt32(PageNo);
                int PageDataLength = Convert.ToInt32(PageLength);
                int TakeVal = PageDataLength;
                int SkipVal = PageNumber * (PageDataLength - 1);
                int TotalQuantity = 0;
                double? TotalAmount = 0;
                int Locations = 0;
                MainModel.RecordCount = 0;
                if (IsListedData == true && IsUnListedData == true)
                {
                    PageLength /= 2;
                }
                if (IsListedData)
                {
                    if (ProductNameSearch == "%%")
                    {
                        ProductNameSearch = null;
                    }
                    //var ListedReportList = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, true, PageNo, PageLength, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                    var ListedReportListAll = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, true, 0, 20000, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                    ///baker
                    TotalQuantity += (int)ListedReportListAll.Sum(x => x.WareHouseQuantity);
                    TotalAmount += (double?)ListedReportListAll.Sum(x => x.WareHousePrice);
                    var PagedListedReportListAll = ListedReportListAll.GroupBy(x => x.SKU).Skip(SkipVal).Take(TakeVal);

                    var PagedListedReportListAllPagination = ListedReportListAll.GroupBy(x => x.SKU).ToList();
               

                    foreach (var data in PagedListedReportListAll)
                    {
                        try
                        {
                        
                        var item = data.FirstOrDefault();
                        int WareHouseQty = 0;
                        double? WareHousePrice = 0;
                        foreach (var inc in data)
                        {
                            WareHouseQty += inc.WareHouseQuantity;
                            WareHousePrice += inc.WareHousePrice;
                        }
                        item.WareHousePrice = WareHousePrice;
                        item.WareHouseQuantity = WareHouseQty;

                        if (item.Images != null)
                        {
                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                            if (imagesArray != null && imagesArray.Count > 0)
                            {
                                item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            }
                        }
                        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                        if (customerData[0] != null && customerData.Count > 0)
                        {
                            var RetailPriceSum = customerData[0].RetailPrice;
                            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                            var percentege = Convert.ToDouble(item.Price) / RetailPriceSum * 100;
                            item.MSRPPrice = MSRPPrice;
                            item.Percentage = (double)percentege;
                        }
                        ReportList.Add(item);
                        }
                        catch (Exception EX)
                        {

                            throw;
                        }
                    }
                    //baker
                    //TotalQuantity += (int)ListedReportListAll.Sum(x => x.WareHouseQuantity);
                    //TotalAmount += (double?)ListedReportListAll.Sum(x => x.WareHousePrice);

                    //if (ListedReportListAll != null && ListedReportListAll.Count > 0)
                    //{
                    //    MainModel.RecordCount += ListedReportListAll[0].TotalCount;
                    //}
                    if (PagedListedReportListAllPagination != null && PagedListedReportListAllPagination.Count > 0)
                    {
                        MainModel.RecordCount += PagedListedReportListAllPagination.Count;
                    }
                    Locations += ListedReportListAll.GroupBy(x => x.Location).Count();
                }
                if (IsUnListedData)
                {
                    if (ProductNameSearch == "%%")
                    {
                        ProductNameSearch = null;
                    }
                    //var UnListedReportList = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, false, PageNo, PageLength, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                    var UnListedReportListAll = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, false, 0, 90000, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                    ///baker
                    TotalQuantity += (int)UnListedReportListAll.Sum(x => x.WareHouseQuantity);
                    TotalAmount += (double?)UnListedReportListAll.Sum(x => x.WareHousePrice);
                    var UnListedPagedListedReportListAll = UnListedReportListAll.GroupBy(x => x.SKU).Skip(SkipVal).Take(TakeVal);
                     
                    
                    var UnListedPagedListedReportListAllPageination = UnListedReportListAll.GroupBy(x => x.SKU).ToList();
                    
                    /////
                    foreach (var data in UnListedPagedListedReportListAll)
                    {
                        try
                        {

                       
                        
                        var item = data.FirstOrDefault();
                        int WareHouseQty = 0;
                        double? WareHousePrice = 0;
                        foreach (var inc in data)
                        {
                            WareHouseQty += inc.WareHouseQuantity;
                            WareHousePrice += inc.WareHousePrice;
                        }
                         
                        
                        item.WareHousePrice = WareHousePrice;
                        item.WareHouseQuantity = WareHouseQty;
                            if (item.Images != null)
                            {
                                var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                if (imagesArray != null && imagesArray.Count > 0)
                                {
                                    item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                }
                            }
                        
                        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                        if (customerData[0] != null && customerData.Count > 0)
                        {
                            var RetailPriceSum = customerData[0].RetailPrice;
                            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                            var percentege = Convert.ToDouble(item.Price) / RetailPriceSum * 100;
                            item.MSRPPrice = MSRPPrice;
                            item.Percentage = (double)percentege;
                        }
                        ReportList.Add(item);
                        }
                        catch (Exception ex)
                        {

                            throw;
                        }
                    }
                    ///baker
                    //TotalQuantity += (int)UnListedReportListAll.Sum(x => x.WareHouseQuantity);
                    //TotalAmount += (double?)UnListedReportListAll.Sum(x => x.WareHousePrice);

                    //if (UnListedReportListAll != null && UnListedReportListAll.Count > 0)
                    //{
                    //    MainModel.RecordCount += UnListedReportListAll[0].TotalCount;
                    //}
                    if (UnListedPagedListedReportListAllPageination != null && UnListedPagedListedReportListAllPageination.Count > 0)
                    {
                        MainModel.RecordCount += UnListedPagedListedReportListAllPageination.Count;
                    }
                    Locations += UnListedReportListAll.GroupBy(x => x.Location).Count();
                }
                #region Old Work Commented
                //if (IsListedData)
                //{
                //    var ListedReportList = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, true, PageNo, PageLength, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                //    var ListedReportListAll = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, true, 0, 20000, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                //    foreach (var item in ListedReportList)
                //    {
                //        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                //        if (imagesArray != null && imagesArray.Count > 0)
                //        {
                //            item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                //        }
                //        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                //        if (customerData[0] != null && customerData.Count > 0)
                //        {
                //            var RetailPriceSum = customerData[0].RetailPrice;
                //            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                //            var percentege = Convert.ToDouble(item.Price) / RetailPriceSum * 100;
                //            item.MSRPPrice = MSRPPrice;
                //            item.Percentage = (double)percentege;
                //        }
                //        ReportList.Add(item);
                //    }
                //    Locations += ListedReportListAll.GroupBy(x=>x.Location).Count();
                //    foreach (var item in ListedReportListAll)
                //    {
                //        TotalQuantity += item.WareHouseQuantity;
                //        TotalAmount += item.WareHousePrice;
                //    }
                //    if(ListedReportList!=null && ListedReportList.Count > 0)
                //    {
                //        MainModel.RecordCount += ListedReportList[0].TotalCount;
                //    }
                //}
                //if (IsUnListedData)
                //{
                //    var UnListedReportList = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, false, PageNo, PageLength, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                //    var UnListedReportListAll = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, false, 0, 20000, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                //    foreach (var item in UnListedReportList)
                //    {
                //        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                //        if (imagesArray != null && imagesArray.Count > 0)
                //        {
                //            item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                //        }
                //        var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                //        if (customerData[0] != null && customerData.Count > 0)
                //        {
                //            var RetailPriceSum = customerData[0].RetailPrice;
                //            var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                //            var percentege = Convert.ToDouble(item.Price) / RetailPriceSum * 100;
                //            item.MSRPPrice = MSRPPrice;
                //            item.Percentage = (double)percentege;
                //        }
                //        ReportList.Add(item);
                //    }
                //    Locations += UnListedReportListAll.GroupBy(x => x.Location).Count();
                //    foreach (var item in UnListedReportListAll)
                //    {
                //        TotalQuantity += item.WareHouseQuantity;
                //        TotalAmount += item.WareHousePrice;
                //    }
                //    if (UnListedReportList != null && UnListedReportList.Count > 0)
                //    {
                //        MainModel.RecordCount += UnListedReportList[0].TotalCount;
                //    }
                //}
                #endregion
                if (LocationType.ToLower() == "pend" || LocationType.ToLower() == "miss" || LocationType.ToLower() == "defe")
                {
                    Locations = 1;
                }
                MainModel.NetWorth = (double)TotalAmount;
                MainModel.ReportItem = TotalQuantity;
                MainModel.LocationCount = Locations;
                MainModel.GetListedUnlistedItemsByStoreList = ReportList;

        

                return PartialView("GetReportedDataPartialView", MainModel);
            }
            catch (Exception ex)
            {
                return PartialView("GetReportedDataPartialView", MainModel);
            }
        }

        public async Task DownloadExcelFile(bool IsListedData, bool IsUnListedData, string StoreName, int PageLength, string searchVal, int PageNo, string LocationType, string SortingValue, string SortingType, bool downloadcheck)
        {
            await Task.Run(() =>
            {
                var Counter = 1;
                double TotalPercentage = 0;
                string baseUrl = "https://idreamtechnology.io";
                ReportingData MainModel = new ReportingData();
                string SKUSearch;
                string ProductNameSearch;
                bool checkdigit = false;
                if (searchVal != null)
                {
                    var OrignaValue = searchVal;
                    OrignaValue = OrignaValue.Replace("-", "");
                    checkdigit = Microsoft.VisualBasic.Information.IsNumeric(OrignaValue);
                }
                if (checkdigit == true)
                {
                    SKUSearch = searchVal;
                    ProductNameSearch = null;
                }
                else
                {
                    SKUSearch = null;
                    ProductNameSearch = "%" + searchVal + "%";
                }
                List<GetListedUnlistedItemsByStore> ReportListForExcel = new List<GetListedUnlistedItemsByStore>();
                try
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    var TotalRecord = 0;
                    var NCounter = Context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify + 1;
                    var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                    if (IsListedData == true && IsUnListedData == true)
                    {
                        PageLength /= 2;
                    }
                    if (IsListedData)
                    {
                        if (ProductNameSearch == "%%")
                        {
                            ProductNameSearch = null;
                        }
                        var ListedReportListAll = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, true, 0, 20000, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                        ///baker                 
                        TotalRecord = ListedReportListAll.Count();
                      var PagedListedReportListAllPagination = ListedReportListAll.GroupBy(x => x.SKU).ToList();
                        foreach (var data in PagedListedReportListAllPagination)
                        {
                            try
                            {
                               if(IsListedData == true && IsUnListedData == true)
                                {
                                    TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 50);
                                }
                                else
                                {
                                    TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                }

                                var item = data.FirstOrDefault();
                                int WareHouseQty = 0;
                                double? WareHousePrice = 0;
                                foreach (var inc in data)
                                {
                                    WareHouseQty += inc.WareHouseQuantity;
                                    WareHousePrice += inc.WareHousePrice;
                                }
                                item.WareHousePrice = WareHousePrice;
                                item.WareHouseQuantity = WareHouseQty;

                                if (item.Images != null)
                                {
                                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                    if (imagesArray != null && imagesArray.Count > 0)
                                    {
                                        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                    }
                                }
                                var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                                if (customerData[0] != null && customerData.Count > 0)
                                {
                                    var RetailPriceSum = customerData[0].RetailPrice;
                                    var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                    var percentege = Convert.ToDouble(item.Price) / RetailPriceSum * 100;
                                    item.MSRPPrice = MSRPPrice;
                                    item.Percentage = (double)percentege;
                                }
                                ReportListForExcel.Add(item);
                                _HubContext.Clients.All.SendAsync("AddProgressReportExcelDown", TotalPercentage);
                                Counter++;


                            }
                            catch (Exception EX)
                            {

                                throw;
                            }
                        }
                    }

                    if (IsUnListedData)
                    {
                        if (ProductNameSearch == "%%")
                        {
                            ProductNameSearch = null;
                        }

                        //var UnListedReportList = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, false, PageNo, PageLength, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                        var UnListedReportListAll = dbContext.GetListedUnlistedItemsByStore_Result.FromSqlRaw("GetListedUnlistedItemsByStore @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { SKUSearch, StoreName, false, 0, 20000, SortingValue, SortingType, LocationType, ProductNameSearch }).ToList();
                        ///baker          
                        var UnListedPagedListedReportListAllPageination = UnListedReportListAll.GroupBy(x => x.SKU).ToList();
                        TotalRecord = UnListedReportListAll.Count();


                        foreach (var data in UnListedPagedListedReportListAllPageination)
                        {
                            try
                            {
                                if (IsListedData == true && IsUnListedData == true)
                                {
                                    TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 50);
                                }
                                else
                                {
                                    TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                }

                                var item = data.FirstOrDefault();
                                int WareHouseQty = 0;
                                double? WareHousePrice = 0;
                                foreach (var inc in data)
                                {
                                    WareHouseQty += inc.WareHouseQuantity;
                                    WareHousePrice += inc.WareHousePrice;
                                }


                                item.WareHousePrice = WareHousePrice;
                                item.WareHouseQuantity = WareHouseQty;

                                if (item.Images != null)
                                {
                                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                    if (imagesArray != null && imagesArray.Count > 0)
                                    {
                                        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                    }
                                }
                                var customerData = dbContext.GetAveragePrice.FromSqlRaw("GET_UPC_Averege @p0", parameters: new object[] { item.UPC }).ToList();
                                if (customerData[0] != null && customerData.Count > 0)
                                {
                                    var RetailPriceSum = customerData[0].RetailPrice;
                                    var MSRPPrice = Convert.ToDouble(RetailPriceSum);
                                    var percentege = Convert.ToDouble(item.Price) / RetailPriceSum * 100;
                                    item.MSRPPrice = MSRPPrice;
                                    item.Percentage = (double)percentege;
                                }
                                ReportListForExcel.Add(item);
                                _HubContext.Clients.All.SendAsync("AddProgressReportExcelDown", TotalPercentage);
                                Counter++;
                            }
                            catch (Exception ex)
                            {

                                throw;
                            }
                        }





                    }
                    TotalRecord = ReportListForExcel.Count();
                    var workbook = new XLWorkbook();
                    workbook.AddWorksheet("sheetName");
                    var ws = workbook.Worksheet("sheetName");
                    int row = 1;
                    ws.Cell("A" + row.ToString()).Value = "SKU";
                    ws.Cell("B" + row.ToString()).Value = "UPC";
                    ws.Cell("C" + row.ToString()).Value = "Condition";
                    ws.Cell("D" + row.ToString()).Value = "Title";
                    ws.Cell("E" + row.ToString()).Value = "Category";
                    ws.Cell("F" + row.ToString()).Value = "UniqueID";
                    ws.Cell("G" + row.ToString()).Value = "Price";
                    ws.Cell("H" + row.ToString()).Value = "MSRPPrice";
                    ws.Cell("I" + row.ToString()).Value = "Percentage";
                    ws.Cell("J" + row.ToString()).Value = "Type";
                    ws.Cell("K" + row.ToString()).Value = "ListedQuantity";
                    ws.Cell("L" + row.ToString()).Value = "WareHouseQuantity";
                    ws.Cell("M" + row.ToString()).Value = "TotalPrice";
                    foreach (var item in ReportListForExcel)
                    {
                        
                        row++;
                        if (item.SKU != null)
                        {
                            ws.Cell("A" + row.ToString()).Value = item.SKU.ToString();
                        }
                        else
                        {
                            ws.Cell("A" + row.ToString()).Value = "";
                        }
                        if (item.UPC != null)
                        {
                            ws.Cell("B" + row.ToString()).Value = item.UPC.ToString() ?? "";
                        }
                        else
                        {
                            ws.Cell("B" + row.ToString()).Value = "";

                        }
                        if (item.Condition != null)
                        {
                            ws.Cell("C" + row.ToString()).Value = item.Condition.ToString();
                        }
                        else
                        {
                            ws.Cell("C" + row.ToString()).Value = "";

                        }
                        if (item.Title != null)
                        {
                            ws.Cell("D" + row.ToString()).Value = item.Title.ToString();
                        }
                        else
                        {
                            ws.Cell("D" + row.ToString()).Value = "";

                        }
                        if (item.Category != null)
                        {
                            ws.Cell("E" + row.ToString()).Value = item.Category.ToString();
                        }
                        else
                        {
                            ws.Cell("E" + row.ToString()).Value = "";

                        }
                        if (item.UniqueID != null)
                        {
                            ws.Cell("F" + row.ToString()).Value = item.UniqueID.ToString();
                        }
                        else
                        {
                            ws.Cell("F" + row.ToString()).Value = "";

                        }
                        if (item.Price != null)
                        {
                            ws.Cell("G" + row.ToString()).Value = "$" + item.Price.ToString();
                        }
                        else
                        {
                            ws.Cell("G" + row.ToString()).Value = "";

                        }
                        if (item.MSRPPrice != null)
                        {
                            ws.Cell("H" + row.ToString()).Value = "$" + item.MSRPPrice.ToString();
                        }
                        else
                        {
                            ws.Cell("H" + row.ToString()).Value = "";

                        }
                        if (item.Percentage != null)
                        {
                            ws.Cell("I" + row.ToString()).Value = item.Percentage.ToString() + " %";
                        }
                        else
                        {
                            ws.Cell("I" + row.ToString()).Value = "";

                        }
                        if (item.Type != null)
                        {
                            ws.Cell("J" + row.ToString()).Value = item.Type.ToString();
                        }
                        else
                        {
                            ws.Cell("J" + row.ToString()).Value = "";

                        }
                        if (item.ListedQuantity != null)
                        {
                            ws.Cell("K" + row.ToString()).Value = item.ListedQuantity.ToString();
                        }
                        else
                        {
                            ws.Cell("K" + row.ToString()).Value = "";

                        }

                        if (item.WareHouseQuantity != null)
                        {
                            ws.Cell("L" + row.ToString()).Value = item.WareHouseQuantity.ToString();
                        }
                        else
                        {
                            ws.Cell("L" + row.ToString()).Value = "";

                        }
                        if (item.WareHousePrice != null)
                        {
                            ws.Cell("M" + row.ToString()).Value = "$" + item.WareHousePrice.ToString();
                        }
                        else
                        {
                            ws.Cell("M" + row.ToString()).Value = "";

                        }

                        


                    }
                    string FilePath;
                    using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                    {
                        workbook.SaveAs(stream);

                        byte[] bytes;
                        bytes = stream.ToArray();
                        FilePath = WriteFile(bytes);
                    }
                    TempData["filepath"] = FilePath;
                    ///
                    string DownloadingPath = "/Reporting/DownloadFile?Path=" + FilePath + "";
                    _HubContext.Clients.All.SendAsync("DownloadExcelFileReport", DownloadingPath);
                    ////
                    _HubContext.Clients.All.SendAsync("CompleteReportExcelDownload", TotalPercentage);
                    var CNCounter = Context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);

                }
                catch (Exception ex)
                {
                    //return PartialView("GetReportedDataPartialView", MainModel);
                }
            });
        }



        private string WriteFile(byte[] contractByte)
        {
            try
            {
                var RendomName = "EbaySaleOrder";
                //string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //string savePath = downloadsPath +  "EbaySalesSheet" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx";
                //string savePath = _webHostEnvironment.WebRootPath + + nid + "_" + "REDF Contract_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
                string webRootPath = _webHostEnvironment.WebRootPath + "/EbayReportExcelData/Report.xlsx";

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

        public IActionResult DownloadFile(string Path)
            {
            //var fileSource = TempData["filepath"].ToString();
            //var net = new WebClient();
            //fileSource = fileSource.Replace("/", "\\");
            //var data = net.DownloadData(fileSource);

            //var content = new System.IO.MemoryStream(data);
            //var contentType = "APPLICATION/octet-stream";
            //var fileName = "Report "+DateTime.Now.ToString("R") + ".xlsx";
            //return File(content, contentType, fileName);
            var fileSource = Path;
            var net = new WebClient();
            fileSource = fileSource.Replace("/", "\\");
            var data = net.DownloadData(fileSource);

            var content = new System.IO.MemoryStream(data);
            var contentType = "APPLICATION/octet-stream";
            var fileName = "Report " + DateTime.Now.ToString("R") + ".xlsx";
            return File(content, contentType, fileName);
        }

    }
}
