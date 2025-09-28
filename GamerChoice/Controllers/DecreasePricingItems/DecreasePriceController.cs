using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Enums;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.DAL.DecreasePricingItems;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.eBayAPIsHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.EndItemByID;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.RelistItemResponseModel;
using static Sku_scanning_app.Models.Helpers.ImagesJson;

namespace Sku_scanning_app.Controllers.DecreasePricingItems
{
    public class ReListingRes
    {
        public bool ResRelist { get; set; }
        public bool ResPriceUpdate { get; set; }
    }
    [Authorize(Policy = "AdminPolicy")]
    public class DecreasePriceController : Controller
    {
        protected readonly ApplicationDbContext dbContext;
        private IHubContext<chathub> _HubContext;
        string APIName = "DecreasePrice";
        string LogMessage = "";

        public static IHostingEnvironment _environment;
        public DecreasePriceController(ApplicationDbContext context, IHostingEnvironment environment, IHubContext<chathub> HubContext, IWebHostEnvironment webHostEnvironment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
            _HubContext = HubContext;
            _webHostEnvironment = webHostEnvironment;
        }
        public readonly IWebHostEnvironment _webHostEnvironment;
        DecreasePriceDAL ObjDecreasePriceDAL = new DecreasePriceDAL();
        ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
        ConstantHelpers constantHelpers = new ConstantHelpers();
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        string UserId = "";
        public IActionResult Index()
        {
            ViewBag.PerPageLength = GetRecordSetting("DecreasePrice");
            return View();
        }
        public static string GetRecordSetting(string tableName)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext Context = new ApplicationDbContext(Conn);
            var record = Context.ManifestTableSettings.Where(p => p.TableName == "DecreasePrice").FirstOrDefault();
            return record.RecordPerPage;
        }

        [HttpPost]
        public IActionResult GetItemSpecificFieldValue(string UPC, int CategoryId)
        {
            ItemSpecificFieldValue itemSpecificFieldValue = new ItemSpecificFieldValue();
            var ItemSpecificFieldValue = dbContext.ItemSpecificFieldValue.FromSqlRaw("GetItemSpecificFieldValue @p0,@p1", parameters: new object[] { UPC, CategoryId }).ToList();
            if (ItemSpecificFieldValue.Count > 0)
            {
                if (ItemSpecificFieldValue[0].FieldValues != null)
                {
                    itemSpecificFieldValue.FieldValues = ItemSpecificFieldValue[0].FieldValues;
                }
                if (ItemSpecificFieldValue[0].Fields != null && (ItemSpecificFieldValue[0].Fields.Contains("+++") || ItemSpecificFieldValue[0].Fields.Contains("+++")))
                {
                    var tempValuesList = new List<object>();
                    CategorySpecifics_Visbility categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                    var FieldsList = ItemSpecificFieldValue[0].Fields.Split("+++");
                    if (FieldsList != null && FieldsList.Length > 0)
                    {
                        categorySpecificUsageConstaintValues.UsageConstraint = "required";
                        categorySpecificUsageConstaintValues.NameList = new List<CategorySpecificsAndVisibility>();
                        var ValuesList = FieldsList[0].Split(";");
                        if (ValuesList != null && ValuesList.Length > 0)
                        {
                            foreach (var value in ValuesList)
                            {
                                CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility
                                {
                                    Name = value
                                };
                                categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                            }
                        }
                        tempValuesList.Add(categorySpecificUsageConstaintValues);
                        if (FieldsList.Length > 1)
                        {
                            categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                            FieldsList = FieldsList[1].Split("---");
                            if (FieldsList != null && FieldsList.Length > 0)
                            {
                                categorySpecificUsageConstaintValues.UsageConstraint = "recommended";
                                categorySpecificUsageConstaintValues.NameList = new List<CategorySpecificsAndVisibility>();
                                ValuesList = FieldsList[0].Split(";");
                                if (ValuesList != null && ValuesList.Length > 0)
                                {
                                    foreach (var value in ValuesList)
                                    {
                                        CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility
                                        {
                                            Name = value
                                        };
                                        categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                                    }
                                }
                                tempValuesList.Add(categorySpecificUsageConstaintValues);
                                if (FieldsList.Length > 1)
                                {
                                    categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility
                                    {
                                        UsageConstraint = "optional",
                                        NameList = new List<CategorySpecificsAndVisibility>()
                                    };
                                    ValuesList = FieldsList[1].Split(";");
                                    if (ValuesList != null && ValuesList.Length > 0)
                                    {
                                        foreach (var value in ValuesList)
                                        {
                                            CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility
                                            {
                                                Name = value
                                            };
                                            categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                                        }
                                    }
                                    tempValuesList.Add(categorySpecificUsageConstaintValues);
                                }
                            }
                        }
                    }
                    itemSpecificFieldValue.Fields = JsonConvert.SerializeObject(tempValuesList);
                }
                else
                {
                    itemSpecificFieldValue.Fields = ItemSpecificFieldValue[0].Fields;
                }
            }
            else
            {
                itemSpecificFieldValue.Fields = "";
                itemSpecificFieldValue.FieldValues = "";
            }
            return Json(itemSpecificFieldValue);
        }
        [HttpPost]
        public IActionResult UpdateItemSpecific(string json_text, string UPC, string PName, int CategoryId, int newcategoryid, string SKU, string categoryname)
        {
            try
            {
                var ResponseData = "";
                MissingItemListingAppend Obj = new MissingItemListingAppend();
                if (PName != null || PName != "")
                {
                    var ResultLogs = new Logs();

                    if (SKU != null && SKU != "")
                    {
                        ResultLogs = dbContext.Logs.Where(x => x.SKU == SKU).FirstOrDefault();
                    }
                    if (ResultLogs.Category == "Video Games" && (ResultLogs.Condition == "Refurbished Complete" || ResultLogs.Condition == "Refurbished Incomplete"))
                    {
                        var GetResult = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_NAME_IN_LOGS_ON_CONDITION @p0,@p1", parameters: new object[] { PName, SKU }).ToList();
                        var GetData = dbContext.Logs.Where(x => x.SKU == SKU).OrderByDescending(x => x.Id).FirstOrDefault();
                        Obj.ProductName = GetData.ProductName;
                    }
                    else
                    {
                        var logs = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_NAME_IN_LOGS_UPCSCRAPPEDDATA_MANIDESTDB @p0,@p1,@p2", parameters: new object[] { UPC, PName, ResultLogs.Category }).ToList();
                        Obj.ProductName = logs[0].ProductName;
                    }
                }
                var Result = dbContext.UPCFieldsData.Where(x => x.UPC == UPC && x.CategoryId == CategoryId).FirstOrDefault();
                var ResultUpcscrapdataa = dbContext.UPCScrapedData.Where(x => x.UPC == UPC && x.CategoryID == CategoryId).FirstOrDefault();
                var ResultNameofCat = dbContext.Logs.Where(x => x.UPC == UPC).ToList();

                if (Result == null)
                {
                    UPCFieldsData uPCFieldsData = new UPCFieldsData();

                    uPCFieldsData.CategoryId = CategoryId;
                    if (json_text != "[]")
                    {
                        uPCFieldsData.FieldValues = json_text;
                    }
                    uPCFieldsData.IsScraped = true;
                    uPCFieldsData.UniqueId = Convert.ToInt32(ResultUpcscrapdataa.UniqueID);
                    uPCFieldsData.UPC = UPC;
                    dbContext.UPCFieldsData.Add(uPCFieldsData);
                }
                else
                {
                    if (json_text != "[]")
                    {
                        Result.FieldValues = json_text;
                    }
                    Result.CategoryId = newcategoryid;
                }
                foreach (var item in ResultNameofCat)
                {
                    item.Category = categoryname;
                }
                //

                ResultUpcscrapdataa.CategoryID = newcategoryid;
                dbContext.SaveChanges();


                //update in api\
                var eF_Active_Listings = dbContext.EF_Active_Listings.FromSqlRaw("GetActiveSKUByUPC @p0", parameters: new object[] { UPC }).ToList();
                SkuDAL skuDAL = new SkuDAL();
                if (eF_Active_Listings.Count > 0)
                {
                    string APINameupdate = "api/UPCScrapedData/UpdateUpcFieldsDataAndScrapedData";
                    skuDAL.UpdateListedItems(dbContext, eF_Active_Listings, "", APINameupdate, true);
                }
                //update in api 


                if (Result == null)
                {
                    Obj.CategoryId = CategoryId;
                    Obj.FieldValues = json_text;
                    Obj.UPC = UPC;
                    Obj.UniqueID = Convert.ToInt32(ResultUpcscrapdataa.UniqueID);
                }
                else
                {
                    Obj.CategoryId = (int)Result.CategoryId;
                    Obj.FieldValues = Result.FieldValues;
                    Obj.UPC = Result.UPC;
                    Obj.UniqueID = Result.UniqueId;
                }


                Obj.Category = categoryname;
                Obj.CategoryId = newcategoryid;
                if (ResponseData != "")
                {
                    return Json(ResponseData);
                }
                else
                {
                    return Json(Obj);
                }
            }
            catch (Exception e)
            {
                throw;
            }
        }

        private List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper> GetReportData(DecreasePriceFilter decreasePriceFilter)
        {
            List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper> ReadyItemsList = new List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper>();
            if (decreasePriceFilter.Index == null)
            {
                decreasePriceFilter.Index = "0";
            }
            if (decreasePriceFilter.Value == null)
            {
                decreasePriceFilter.Value = "desc";
            }
            if (decreasePriceFilter.DaysNo != 0)
            {
                var Result = ObjDecreasePriceDAL.DecreasePriceList(dbContext, decreasePriceFilter);
                if (Result != null)
                {
                    //var ReadyItemsList = new List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper>();
                    foreach (var item in Result)
                    {
                        GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper Obj = new GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper
                        {
                            SKU = item.SKU,
                            UPC = item.UPC,
                            ProductName = item.ProductName,
                            Condition = item.Condition,
                            Location = item.Location,
                            UniqueID = item.UniqueID,
                            Category = item.Category,
                            WareHouseQuantity = item.WareHouseQuantity,
                            //Images = item.Images,
                            ItemId = item.ItemId,
                            StartDate = item.StartDate,
                            LastSoldDAte = item.LastSoldDAte,
                            LastPriceChangeDate = item.LastPriceChangeDate,
                            // OfferId = item.OfferId,
                            ActualWareHouseQuantity = item.ActualWareHouseQuantity,
                            eBayUrl = item.eBayUrl,
                            FinalPrice = item.CurrentPrice,
                            // CategoryId = item.CategoryId
                        };
                        ///////////
                        if (decreasePriceFilter.PriceType == "Avg. Price Scrape Sold Data")
                        {
                            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            var marketStatics = readyItemsListingDAL.CalculateMarketStaticsMinMaxAver(dbContext, item.UPC, UserId, true, false);
                            double? avgPrice = 0.0;
                            if (item.Condition == "New" || item.Condition == "Brand New")
                            {
                                if (!string.IsNullOrEmpty(marketStatics.PriceAverage_New) && !marketStatics.PriceAverage_New.Contains("0.0"))
                                {
                                    var priceAverage = marketStatics.PriceAverage_New.Replace("$", string.Empty);
                                    avgPrice = Convert.ToDouble(priceAverage);
                                    Obj.EstimatedPrice = (double)avgPrice;
                                    if (!(Obj.FinalPrice <= avgPrice))
                                    {
                                        Obj.PriceDifference = Obj.FinalPrice - avgPrice;
                                    }
                                }
                            }
                            else if (item.Condition != "New" || item.Condition != "Brand New")
                            {
                                if (!string.IsNullOrEmpty(marketStatics.PriceAverage_Used) && !marketStatics.PriceAverage_Used.Contains("0.0"))
                                {
                                    var priceAverage = marketStatics.PriceAverage_Used.Replace("$", string.Empty);
                                    avgPrice = Convert.ToDouble(priceAverage);
                                    Obj.EstimatedPrice = (double)avgPrice;
                                    if (!(Obj.FinalPrice <= avgPrice))
                                    {
                                        Obj.PriceDifference = Obj.FinalPrice - avgPrice;
                                    }
                                }
                            }



                            if (Obj.EstimatedPrice == 0.0)
                            {
                                if (Obj.FinalPrice <= decreasePriceFilter.FloorPrice)
                                {
                                    //Obj.EstimatedPrice = (double)Obj.FinalPrice;
                                    //Obj.PriceDifference = 0.00;
                                    Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;

                                    var pricediffer = Obj.EstimatedPrice - Obj.FinalPrice;
                                    Obj.PriceDifference = pricediffer;
                                }
                                else
                                {
                                    if (item.EstimatedPrice <= decreasePriceFilter.FloorPrice)
                                    {
                                        Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;
                                    }
                                    else
                                    {
                                        Obj.EstimatedPrice = item.EstimatedPrice;
                                    }
                                    Obj.PriceDifference = item.PriceDifference;
                                }
                            }
                        }
                        else
                        {
                            //////////
                            if (Obj.FinalPrice <= decreasePriceFilter.FloorPrice)
                            {
                                //Obj.EstimatedPrice = (double)Obj.FinalPrice;
                                //Obj.PriceDifference = 0.00;
                                Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;

                                var pricediffer = Obj.EstimatedPrice - Obj.FinalPrice;
                                Obj.PriceDifference = pricediffer;
                            }
                            else
                            {
                                if (item.EstimatedPrice <= decreasePriceFilter.FloorPrice)
                                {
                                    Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;
                                }
                                else
                                {
                                    Obj.EstimatedPrice = item.EstimatedPrice;
                                }
                                Obj.PriceDifference = item.PriceDifference;
                            }
                        }

                        //Obj.TotalRecord = Result.Count();
                        //if (Obj.TotalRecord == 0)
                        //{
                        //    Obj.TotalRecord = 1;
                        //}
                        //Obj.CurrentRecords = Result.Count();
                        //Obj.CurrentRecords *= decreasePriceFilter.PageNo;
                        //  Obj.TotalPages = Math.Round(Convert.ToDouble(Obj.TotalRecord) / Convert.ToDouble(decreasePriceFilter.Length));
                        ReadyItemsList.Add(Obj);
                    }

                }
            }
            return ReadyItemsList;
        }

        #region Excel File
        //method to download Excel Report
        public async Task ExcelDecreasePriceReport(DecreasePriceFilter decreasePriceFilter)
        {
            await Task.Run(() =>
            {
                var reportData = GetReportData(decreasePriceFilter);
                //var res = true;
                if (reportData != null && reportData.Count > 0)
                {
                    var workbook = new XLWorkbook();
                    workbook.AddWorksheet("DecreasePriceReport");
                    var ws = workbook.Worksheet("DecreasePriceReport");
                    int row = 1;
                    ws.Cell("A" + row.ToString()).Value = "Product Name";
                    ws.Cell("B" + row.ToString()).Value = "SKU";
                    ws.Cell("C" + row.ToString()).Value = "UPC";
                    ws.Cell("D" + row.ToString()).Value = "EBayUrl";
                    ws.Cell("E" + row.ToString()).Value = "Listed Date";
                    ws.Cell("F" + row.ToString()).Value = "Sold Date";
                    ws.Cell("G" + row.ToString()).Value = "Price Update Date";
                    ws.Cell("H" + row.ToString()).Value = "Quantity";
                    ws.Cell("I" + row.ToString()).Value = "Price";
                    ws.Cell("J" + row.ToString()).Value = "Estimated Price";
                    ws.Cell("K" + row.ToString()).Value = "Price Difference";
                    ws.Cell("L" + row.ToString()).Value = "Category";
                    ws.Cell("M" + row.ToString()).Value = "Condition";
                    ws.Cell("N" + row.ToString()).Value = "WareHouse Quantity";
                    ws.Cell("O" + row.ToString()).Value = "Unique ID";
                    ws.Cell("P" + row.ToString()).Value = "Item Id";
                    ws.Cell("Q" + row.ToString()).Value = "Location";
                    foreach (var item in reportData)
                    {
                        row++;
                        ws.Cell("a" + row.ToString()).Value = item.ProductName != null ? item.ProductName.ToString() : "";
                        var inputfield = "";
                        if (item.SKU != null)
                        {
                            inputfield = constantHelpers.GetSevenDigitSkuString(item.SKU);

                        }

                        ws.Cell("b" + row.ToString()).Value = item.SKU != null ? "'" + inputfield : "";
                        ws.Cell("c" + row.ToString()).Value = item.UPC != null ? "'" + item.UPC.ToString() : "";
                        ws.Cell("d" + row.ToString()).Value = item.eBayUrl != null ? item.eBayUrl.ToString() : "";
                        ws.Cell("e" + row.ToString()).Value = item.StartDate != null ? item.StartDate.ToString() : "";
                        ws.Cell("f" + row.ToString()).Value = item.LastSoldDAte != null ? item.LastSoldDAte.ToString() : "";
                        ws.Cell("g" + row.ToString()).Value = item.LastPriceChangeDate != null ? item.LastPriceChangeDate.ToString() : "";
                        ws.Cell("h" + row.ToString()).Value = item.WareHouseQuantity != 0 ? item.WareHouseQuantity.ToString() : "0";
                        ws.Cell("i" + row.ToString()).Value = item.FinalPrice != 0 ? item.FinalPrice.ToString() : "0";
                        ws.Cell("j" + row.ToString()).Value = item.EstimatedPrice != 0 ? item.EstimatedPrice.ToString() : "0";
                        ws.Cell("k" + row.ToString()).Value = item.PriceDifference != 0 ? item.PriceDifference.ToString() : "0";
                        ws.Cell("l" + row.ToString()).Value = item.Category != null ? item.Category.ToString() : "";
                        ws.Cell("m" + row.ToString()).Value = item.Condition != null ? item.Condition.ToString() : "";
                        ws.Cell("n" + row.ToString()).Value = item.ActualWareHouseQuantity != 0 ? item.ActualWareHouseQuantity.ToString() : "0";
                        ws.Cell("o" + row.ToString()).Value = item.UniqueID != 0 ? item.UniqueID.ToString() : "0";
                        ws.Cell("p" + row.ToString()).Value = item.ItemId != null ? "'" + item.ItemId.ToString() : "";
                        ws.Cell("q" + row.ToString()).Value = item.Location != null ? item.Location.ToString() : "";
                    }
                    string FilePath;
                    using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                    {
                        workbook.SaveAs(stream);

                        byte[] bytes;
                        bytes = stream.ToArray();
                        FilePath = WriteFile(bytes);
                    }
                    //string DownloadingPath = "/BuyingTool/DownloadFile?Path=" + FilePath + "";
                    TempData["path"] = FilePath;
                }
            });

        }
        public IActionResult downloadfile()
        {
            var fileSource = TempData["path"].ToString();
            var net = new WebClient();
            fileSource = fileSource.Replace("/", "\\");
            var data = net.DownloadData(fileSource);

            var content = new System.IO.MemoryStream(data);

            var contentType = "APPLICATION/octet-stream";
            var fileName = "DecreasePriceItem " + DateTime.Now.ToString("R") + ".xlsx";
            return File(content, contentType, fileName);
        }
        private string WriteFile(byte[] contractByte)
        {
            try
            {

                string webRootPath = _webHostEnvironment.WebRootPath + "/BuyingTool/ProcessedExcel/DecreasePriceItem.xlsx";
                System.IO.File.WriteAllBytes(webRootPath, contractByte);
                return webRootPath;

            }
            catch (Exception ex)
            {
                string er = ex.ToString();
                return er;
            }

        }
        #endregion
        public IActionResult DecreasePricePartialView(DecreasePriceFilter decreasePriceFilter)
        {
            var datapackageconfig = dbContext.Preferences.Where(x => x.Key == "PackingConfigurations").FirstOrDefault();

            var PackingConfigurationsArray = JsonConvert.DeserializeObject<PackingConfigurations>(datapackageconfig.Value);
            ViewBag.ShippingClassdropdown = PackingConfigurationsArray.ShippingClass;
            ViewBag.PackageType = PackingConfigurationsArray.PackageTypes;

            ViewBag.Packagecategory = dbContext.PackageCategories.ToList();

            ViewBag.eBayCategories = dbContext.CategorySpecifics.OrderBy(x => x.InternalCategory).ToList();
            /////
            ViewBag.PackingPreset = dbContext.PackingPresets.ToList();
            //////
            if (decreasePriceFilter.Index == null)
            {
                decreasePriceFilter.Index = "0";
            }
            if (decreasePriceFilter.Value == null)
            {
                decreasePriceFilter.Value = "desc";
            }

            var ReadyItemsList = new List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper>();

            if (decreasePriceFilter.DaysNo == 0)
            {
                return PartialView("DecreasePricePartialView", ReadyItemsList);
            }
            else
            {
                var GetRecordPerPage = dbContext.ManifestTableSettings.Where(p => p.TableName == "DecreasePrice").FirstOrDefault();
                if (GetRecordPerPage != null)
                {
                    GetRecordPerPage.RecordPerPage = Convert.ToString(decreasePriceFilter.Length);
                    dbContext.SaveChanges();
                }
                try
                {
                    var Result = ObjDecreasePriceDAL.DecreasePriceList(dbContext, decreasePriceFilter);

                    if (Result != null)
                    {
                        foreach (var item in Result)
                        {
                            GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper Obj = new GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper
                            {
                                SKU = item.SKU,
                                UPC = item.UPC,
                                ProductName = item.ProductName,
                                Condition = item.Condition,
                                Location = item.Location,
                                UniqueID = item.UniqueID,
                                Category = item.Category,
                                WareHouseQuantity = item.WareHouseQuantity,
                                Images = item.Images,
                                ItemId = item.ItemId,
                                StartDate = item.StartDate,
                                LastSoldDAte = item.LastSoldDAte,
                                LastPriceChangeDate = item.LastPriceChangeDate,
                                OfferId = item.OfferId,
                                ActualWareHouseQuantity = item.ActualWareHouseQuantity,
                                eBayUrl = item.eBayUrl,
                                FinalPrice = item.CurrentPrice,
                                CategoryId = item.CategoryId
                            };
                            ///////////
                            if (decreasePriceFilter.PriceType == "Avg. Price Scrape Sold Data")
                            {
                                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                                var marketStatics = readyItemsListingDAL.CalculateMarketStaticsMinMaxAver(dbContext, item.UPC, UserId, true, false);
                                double? avgPrice = 0.0;
                                if (item.Condition == "New" || item.Condition == "Brand New")
                                {
                                    if (!string.IsNullOrEmpty(marketStatics.PriceAverage_New) && !marketStatics.PriceAverage_New.Contains("0.0"))
                                    {
                                        var priceAverage = marketStatics.PriceAverage_New.Replace("$", string.Empty);
                                        avgPrice = Convert.ToDouble(priceAverage);
                                        Obj.EstimatedPrice = (double)avgPrice;
                                        if (!(Obj.FinalPrice <= avgPrice))
                                        {
                                            Obj.PriceDifference = Obj.FinalPrice - avgPrice;
                                        }
                                    }
                                }
                                else if (item.Condition != "New" || item.Condition != "Brand New")
                                {
                                    if (!string.IsNullOrEmpty(marketStatics.PriceAverage_Used) && !marketStatics.PriceAverage_Used.Contains("0.0"))
                                    {
                                        var priceAverage = marketStatics.PriceAverage_Used.Replace("$", string.Empty);
                                        avgPrice = Convert.ToDouble(priceAverage);
                                        Obj.EstimatedPrice = (double)avgPrice;
                                        if (!(Obj.FinalPrice <= avgPrice))
                                        {
                                            Obj.PriceDifference = Obj.FinalPrice - avgPrice;
                                        }
                                    }
                                }

                                if (Obj.EstimatedPrice == 0.0)
                                {
                                    if (Obj.FinalPrice <= decreasePriceFilter.FloorPrice)
                                    {
                                        //Obj.EstimatedPrice = (double)Obj.FinalPrice;
                                        //Obj.PriceDifference = 0.00;
                                        Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;

                                        var pricediffer = Obj.EstimatedPrice - Obj.FinalPrice;
                                        Obj.PriceDifference = pricediffer;
                                    }
                                    else
                                    {
                                        if (item.EstimatedPrice <= decreasePriceFilter.FloorPrice)
                                        {
                                            Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;
                                        }
                                        else
                                        {
                                            Obj.EstimatedPrice = item.EstimatedPrice;
                                        }
                                        Obj.PriceDifference = item.PriceDifference;
                                    }
                                }
                            }
                            else
                            {
                                //////////
                                if (Obj.FinalPrice <= decreasePriceFilter.FloorPrice)
                                {
                                    //Obj.EstimatedPrice = (double)Obj.FinalPrice;
                                    //Obj.PriceDifference = 0.00;
                                    Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;

                                    var pricediffer = Obj.EstimatedPrice - Obj.FinalPrice;
                                    Obj.PriceDifference = pricediffer;
                                }
                                else
                                {
                                    if (item.EstimatedPrice <= decreasePriceFilter.FloorPrice)
                                    {
                                        Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;
                                    }
                                    else
                                    {
                                        Obj.EstimatedPrice = item.EstimatedPrice;
                                    }
                                    Obj.PriceDifference = item.PriceDifference;
                                }
                            }
                            Obj.TotalRecord = Result.Count();
                            if (Obj.TotalRecord == 0)
                            {
                                Obj.TotalRecord = 1;
                            }
                            Obj.CurrentRecords = Result.Count();
                            Obj.CurrentRecords *= decreasePriceFilter.PageNo;
                            Obj.TotalPages = Math.Round(Convert.ToDouble(Obj.TotalRecord) / Convert.ToDouble(decreasePriceFilter.Length));
                            ReadyItemsList.Add(Obj);
                        }

                    }
                }
                catch (Exception ex)
                {

                }

                return PartialView("DecreasePricePartialView", ReadyItemsList);
            }

        }

        [HttpPost]
        public async Task<bool> BulkReviseEbayActiveListingItemPrices(List<UpdatePriceList> ItemsList, string StoreName)
        {
            bool isPriceUpdated = false;
            int priceUpdateCounter = 0;
            await Task.Run(() =>
            {
                try
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    APIName += "BulkReviseEbayActiveListingItemPrices";
                    LogMessage = "Bulk Revise Ebay Active Listing Item Prices Successfully";
                    var Counter = 1;
                    double TotalPercentage = 0;
                    var TotalRecord = ItemsList.Count();
                    var NCounter = Context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify + 1;
                    var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                    eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                    Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();

                    List<float?> NewPrice_List = new List<float?>();
                    int SuccessCount = 0;
                    string SuccessLogSKU = "";

                    int FailureCount = 0;
                    string FailureLogSKU = "";
                    Guid TransactionId = Guid.NewGuid();
                    var Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == StoreName).FirstOrDefault();
                    if (ItemsList.Count > 0 && ItemsList != null)
                    {
                        foreach (var item in ItemsList)
                        {
                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                            _HubContext.Clients.All.SendAsync("UpdateListedItemsPrice", TotalPercentage);

                            var response = _eBayAPIsHelper.ReviseEbayActiveListingItem(item.ItemId, item.StartPrice, null, Store.AccessToken);
                            //var response = eBayAPIsHelper.BulkUpdatePriceQuantity(lst, Store.AccessToken);
                            if (response != null)
                            {
                                var ActiveListing = dbContext.EF_Active_Listings.Where(x => x.ItemId == item.ItemId).FirstOrDefault();
                                var log = dbContext.Logs.Where(x => x.SKU == ActiveListing.SKU).FirstOrDefault();
                                if (response.Contains("Success") == true || response.Contains("Warning"))
                                {
                                    var Result = pricing_Db_DAL.UpdateActiveListingItemsPrices(ActiveListing.ItemId, item.StartPrice, Context);
                                    priceUpdateCounter++;
                                    AppNotifications appNote = new AppNotifications
                                    {
                                        SKU = ActiveListing.SKU,
                                        UPC = log.UPC,
                                        ProductName = ActiveListing.Title,
                                        Date = Convert.ToString(DateTime.Now),
                                        Action = "Item Price is updated",
                                        NewPrice = (float)item.StartPrice,
                                        OldPrice = (float)ActiveListing.CurrentPrice,
                                        TransactionId = TransactionId,
                                        IsSuccess = true,
                                        StoreName = StoreName
                                    };
                                    Context.AppNotifications.Add(appNote);
                                    Context.SaveChanges();
                                    SuccessCount++;
                                    SuccessLogSKU += ActiveListing.SKU + ",";
                                }
                                else
                                {
                                    AppNotifications appNote = new AppNotifications
                                    {
                                        SKU = ActiveListing.SKU,
                                        UPC = log.UPC,
                                        ProductName = ActiveListing.Title,
                                        Date = Convert.ToString(DateTime.Now),
                                        Action = "Item Price is not updated",
                                        NewPrice = (float)item.StartPrice,
                                        OldPrice = (float)ActiveListing.CurrentPrice,
                                        TransactionId = TransactionId,
                                        IsSuccess = false,
                                        StoreName = StoreName
                                    };
                                    Context.AppNotifications.Add(appNote);
                                    Context.SaveChanges();
                                    FailureCount++;
                                    FailureLogSKU += ActiveListing.SKU + ",";
                                }
                                Counter++;
                            }

                        }
                        if (SuccessCount > 0)
                        {
                            Notifications notifications = new Notifications
                            {
                                Detail = SuccessCount + " item(s) Prices are Updated Successfully",
                                IsSeen = false,
                                status = "Success",
                                IterationId = 0,
                                UpdatedPriceSKU = SuccessLogSKU,
                                NotificationDate = DateTime.Now,
                                StoreName = StoreName
                            };
                            Context.Notifications.Add(notifications);
                            Context.SaveChanges();
                        }
                        if (FailureCount > 0)
                        {
                            Notifications notifications = new Notifications
                            {
                                Detail = FailureCount + " item(s) Prices are not Updated.",
                                IsSeen = false,
                                status = "Failed",
                                IterationId = 0,
                                UpdatedPriceSKU = FailureLogSKU,
                                NotificationDate = DateTime.Now,
                                StoreName = StoreName
                            };
                            Context.Notifications.Add(notifications);
                            Context.SaveChanges();
                        }

                    }
                    _HubContext.Clients.All.SendAsync("ListedItemsPriceUpdateCompleted", TotalPercentage);
                    var CNCounter = Context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                    if (priceUpdateCounter > 0)
                        isPriceUpdated = true;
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
                }
            });

            return isPriceUpdated;
        }

        [HttpGet]
        public IActionResult AddNewItemPrice(string SKU, double? Price, string ItemId, string ProductName, double? OldPrice, string UPC, string StoreName)
        {
            int SuccessCount = 0;
            string SuccessLogSKU = "";
            int FailureCount = 0;
            string FailureLogSKU = "";
            APIName += "AddSKUPrice";
            LogMessage = ConstantHelpers.AddData;
            Pricing_db_DAL Pricing_db_DAL = new Pricing_db_DAL();
            var Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == StoreName).FirstOrDefault();

            var response = _eBayAPIsHelper.ReviseEbayActiveListingItem(ItemId, Price, null, Store.AccessToken);
            if (response != null)
            {
                if (response.Contains("Success") == true || response.Contains("Warning"))
                {
                    Pricing_db_DAL.UpdateActiveListingItemsPrices(ItemId, Price, dbContext);
                    Guid TransactionId = Guid.NewGuid();
                    AppNotifications appNote = new AppNotifications
                    {
                        SKU = SKU,
                        UPC = UPC,
                        ProductName = ProductName,
                        Date = Convert.ToString(DateTime.Now),
                        Action = "Item Price is updated",
                        NewPrice = (float)Price,
                        OldPrice = (float)OldPrice,
                        TransactionId = TransactionId,
                        StoreName = StoreName,
                        IsSuccess = true,
                        Description = "Price has been updated from $" + OldPrice + " to $" + Price,
                    };
                    dbContext.AppNotifications.Add(appNote);
                    dbContext.SaveChanges();
                    SuccessCount++;
                    SuccessLogSKU += SKU + ",";
                }
                else
                {
                    FailureCount++;
                    FailureLogSKU += SKU + ",";
                }
                if (SuccessCount > 0)
                {
                    Notifications notifications = new Notifications
                    {
                        Detail = SuccessCount + " item Price are Updated Successfully",
                        IsSeen = false,
                        status = "Success",
                        IterationId = 0,
                        UpdatedPriceSKU = SuccessLogSKU,
                        StoreName = StoreName,
                        NotificationDate = DateTime.Now,
                    };
                    dbContext.Notifications.Add(notifications);
                    dbContext.SaveChanges();
                    return Json(true);
                }
                if (FailureCount > 0)
                {
                    Notifications notifications = new Notifications
                    {
                        Detail = FailureCount + " item Price not Updated.",
                        IsSeen = false,
                        status = "Failed",
                        IterationId = 0,
                        UpdatedPriceSKU = FailureLogSKU,
                        StoreName = StoreName,
                        NotificationDate = DateTime.Now
                    };
                    dbContext.Notifications.Add(notifications);
                    dbContext.SaveChanges();
                    return Json(false);
                }
            }

            return Json(true);
        }


        #region Trading API Add Item Ebay Listing

        [HttpPost]
        public async void AddItemEbayListing(List<FixedPriceItemObj> ItemsList, string StoreName)
        {
            await Task.Run(() =>
            {
                var Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == StoreName).FirstOrDefault();
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext Context = new ApplicationDbContext(Conn);
                try
                {
                    if (Store != null)
                    {
                        if (ItemsList != null && ItemsList.Count > 0)
                        {
                            int Counter = 0;
                            double percentage = 0;
                            var NCounter = Context.Settings.FirstOrDefault();
                            var NotifyCounter = NCounter.Notify + 1;
                            var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            int SuccessCount = 0;
                            string SuccessLogId = "";
                            int FailureCount = 0;
                            string FailureLogId = "";
                            foreach (var item in ItemsList)
                            {
                                Counter++;
                                if (Counter > 0 && (Counter % 100) == 0)
                                {
                                    Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == StoreName).FirstOrDefault();
                                }
                                percentage = Math.Round(Convert.ToDouble(Counter) / ItemsList.Count * 100, 2);
                                var ReadyLogs = readyItemsListingDAL.ReadyItemsList(Context, item.SKU, false, Store.StoreName, false).FirstOrDefault();
                                if (ReadyLogs != null)
                                {
                                    AddItemListingResponse response = AddSingleItemListing(ReadyLogs, Context, Store);
                                    if (response != null && response.status == true)
                                    {
                                        SuccessCount++;
                                        SuccessLogId += response.Id + ",";
                                    }
                                    else if (response != null && response.status == false && response.Id != 0)
                                    {
                                        FailureCount++;
                                        FailureLogId += response.Id + ",";
                                    }
                                }
                                _HubContext.Clients.All.SendAsync("ListAllItemOnEbayStarted", percentage, Store.StoreName);
                            }
                            if (SuccessCount > 0)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = SuccessCount + " item(s) listed Sucessfully",
                                    IsSeen = false,
                                    status = "Success",
                                    IterationId = 0,
                                    ActiveListingLogId = SuccessLogId,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                            }
                            if (FailureCount > 0)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = FailureCount + " item(s) could not list.",
                                    IsSeen = false,
                                    status = "Failed",
                                    IterationId = 0,
                                    ActiveListingLogId = FailureLogId,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                            }
                            _HubContext.Clients.All.SendAsync("ListAllItemOnEbayCompleted", percentage, Store.StoreName);
                            NCounter = Context.Settings.FirstOrDefault();
                            NotifyCounter = NCounter.Notify - 1;
                            rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                        }
                    }
                }
                catch (Exception ex)
                {
                    var NCounter = Context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify - 1;
                    var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    Context.SaveChanges();
                }
            });
        }

        [HttpPost]
        public async Task<ReListingRes> ReListItemEbayListing(List<FixedPriceItemObj> ActiveItems, GeneralModel generalModel)
        {
            int res = 0;
            var resObj = new ReListingRes();
            resObj.ResRelist = false;
            resObj.ResPriceUpdate = false;
            await Task.Run(() =>
            {
                var Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == generalModel.StoreName).FirstOrDefault();
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext Context = new ApplicationDbContext(Conn);
                eBayAPIsHelper apihelper = new eBayAPIsHelper();
                Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                try
                {
                    if (Store != null)
                    {
                        if (ActiveItems != null && ActiveItems.Count > 0)
                        {
                            int Counter = 0;
                            double percentage = 0;
                            var NCounter = Context.Settings.FirstOrDefault();
                            var NotifyCounter = NCounter.Notify + 1;
                            var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            int SuccessCount = 0;
                            string SuccessLogId = "";
                            int FailureCount = 0;
                            string FailureLogId = "";

                            foreach (var item in ActiveItems)
                            {
                                Counter++;
                                var itemId = string.Empty;
                                var efActiveListing = Context.EF_Active_Listings.FirstOrDefault(efal => efal.SKU == item.SKU);
                                if (efActiveListing != null)
                                    itemId = efActiveListing.ItemId;
                                if (Counter > 0 && (Counter % 100) == 0)
                                {
                                    Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == generalModel.StoreName).FirstOrDefault();
                                }
                                percentage = Math.Round(Convert.ToDouble(Counter) / ActiveItems.Count * 100, 2);
                                _HubContext.Clients.All.SendAsync("ListItemOnEbayStarted", percentage, Store.StoreName);
                                var ReadyLogs = readyItemsListingDAL.ReadyItemsReList(Context, item.SKU, false, Store.StoreName, false, false, generalModel).FirstOrDefault();
                                if (ReadyLogs != null)
                                {
                                    var endItemResponse = apihelper.EndItemById(Store.AccessToken, itemId, EndReasonCodeType.SellToHighBidder);
                                    AddItemListingResponse response = new AddItemListingResponse();
                                    if (endItemResponse.Ack != "Failure" ||
                                    (endItemResponse.Errors.ShortMessage == "The auction has been closed." ||
                                    endItemResponse.Errors.LongMessage == "The auction has already been closed."))
                                    {
                                        var activeListing = Context.EF_Active_Listings.FirstOrDefault(a => a.SKU == item.SKU);
                                        if (generalModel.PriceType == "Avg. Price Scrape Sold Data")
                                        {
                                            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                                            var marketStatics = readyItemsListingDAL.CalculateMarketStaticsMinMaxAver(Context, item.UPC, UserId, true, false);
                                            double? avgPrice = 0.0;
                                            if (item.Condition == "New" || item.Condition == "Brand New")
                                            {
                                                if (!string.IsNullOrEmpty(marketStatics.PriceAverage_New) && !marketStatics.PriceAverage_New.Contains("0.0"))
                                                {
                                                    var priceAverage = marketStatics.PriceAverage_New.Replace("$", string.Empty);
                                                    avgPrice = Convert.ToDouble(priceAverage);
                                                    ReadyLogs.FinalPrice = (float)avgPrice;
                                                    resObj.ResPriceUpdate = true;
                                                }
                                            }
                                            else if (item.Condition != "New" || item.Condition != "Brand New")
                                            {
                                                if (!string.IsNullOrEmpty(marketStatics.PriceAverage_Used) && !marketStatics.PriceAverage_Used.Contains("0.0"))
                                                {
                                                    var priceAverage = marketStatics.PriceAverage_Used.Replace("$", string.Empty);
                                                    avgPrice = Convert.ToDouble(priceAverage);
                                                    ReadyLogs.FinalPrice = (float)avgPrice;
                                                    resObj.ResPriceUpdate = true;
                                                }
                                            }
                                        }
                                        pricing_Db_DAL.UpdateActiveListingItemsPrices(activeListing.ItemId, ReadyLogs.FinalPrice, Context);
                                        response = AddSingleItemListing(ReadyLogs, Context, Store);
                                    }
                                    if (response != null && response.status == true)
                                    {
                                        SuccessCount++;
                                        SuccessLogId += response.Id + ",";
                                    }
                                    else if (response != null && response.status == false && response.Id != 0)
                                    {
                                        FailureCount++;
                                        FailureLogId += response.Id + ",";
                                    }
                                }
                            }

                            if (SuccessCount > 0)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = SuccessCount + " item(s) re-listed Sucessfully",
                                    IsSeen = false,
                                    status = "Success",
                                    IterationId = 0,
                                    ActiveListingLogId = SuccessLogId,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                                res++;
                            }

                            if (FailureCount > 0)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = FailureCount + " item(s) could not be re-listed.",
                                    IsSeen = false,
                                    status = "Failed",
                                    IterationId = 0,
                                    ActiveListingLogId = FailureLogId,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                            }
                            _HubContext.Clients.All.SendAsync("ListItemOnEbayCompleted", percentage, Store.StoreName);
                            NCounter = Context.Settings.FirstOrDefault();
                            NotifyCounter = NCounter.Notify - 1;
                            rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            if (res > 0)
                                resObj.ResRelist = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    var NCounter = Context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify - 1;
                    var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    Context.SaveChanges();
                }
            });

            return resObj;
        }

        [HttpGet]
        public async Task<ReListingRes> ReListAllItemsEbayListing(DecreasePriceFilter decreasePriceFilter)
        {
            int res = 0;
            var resObj = new ReListingRes();
            resObj.ResRelist = false;
            resObj.ResPriceUpdate = false;
            await Task.Run(() =>
            {
                if (decreasePriceFilter.SearchValue == null)
                {
                    decreasePriceFilter.SearchValue = "";
                }
                decreasePriceFilter.Index = "0";
                decreasePriceFilter.Value = "desc";
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext Context = new ApplicationDbContext(Conn);
                List<FixedPriceItemObj> lst = new List<FixedPriceItemObj>();
                eBayAPIsHelper apihelper = new eBayAPIsHelper();
                Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                var refreshToken = Context.EbayStores.FirstOrDefault(e => e.StoreName == decreasePriceFilter.StoreName).RefreshToken; //ConstantHelpers.eBay_Refresh_token;
                var RefreshTokenResponse = apihelper.RefreshEbayToken(refreshToken);
                var ItemsList = ObjDecreasePriceDAL.DecreasePriceList(Context, decreasePriceFilter);

                var Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == decreasePriceFilter.StoreName).FirstOrDefault();
                try
                {
                    if (Store != null)
                    {
                        if (ItemsList != null && ItemsList.Count > 0)
                        {
                            int Counter = 0;
                            double percentage = 0;
                            var NCounter = Context.Settings.FirstOrDefault();
                            var NotifyCounter = NCounter.Notify + 1;
                            var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            int SuccessCount = 0;
                            string SuccessLogId = "";
                            int FailureCount = 0;
                            string FailureLogId = "";
                            RelistItemResponse relistItemResponse = new RelistItemResponse();

                            foreach (var item in ItemsList)
                            {
                                Counter++;
                                if (Counter > 0 && (Counter % 100) == 0)
                                {
                                    Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == decreasePriceFilter.StoreName).FirstOrDefault();
                                }
                                percentage = Math.Round(Convert.ToDouble(Counter) / ItemsList.Count * 100, 2);
                                _HubContext.Clients.All.SendAsync("ListAllItemOnEbayStarted", percentage, Store.StoreName);
                                var ReadyLogs = readyItemsListingDAL.ReadyItemsReList(Context, item.SKU, false, Store.StoreName, false, false, new GeneralModel() { StoreName = decreasePriceFilter.StoreName, PriceType = decreasePriceFilter.PriceType }).FirstOrDefault();
                                if (ReadyLogs != null)
                                {
                                    var endItemResponse = apihelper.EndItemById(Store.AccessToken, item.ItemId, EndReasonCodeType.SellToHighBidder);
                                    AddItemListingResponse response = new AddItemListingResponse();
                                    if (endItemResponse.Ack != "Failure" ||
                                    (endItemResponse.Errors.ShortMessage == "The auction has been closed." ||
                                    endItemResponse.Errors.LongMessage == "The auction has already been closed."))
                                    {
                                        var activeListing = Context.EF_Active_Listings.FirstOrDefault(a => a.SKU == item.SKU);
                                        if (decreasePriceFilter.PriceType == "Avg. Price Scrape Sold Data")
                                        {
                                            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                                            var marketStatics = readyItemsListingDAL.CalculateMarketStaticsMinMaxAver(Context, item.UPC, UserId, true, false);
                                            double? avgPrice = 0.0;
                                            if (item.Condition == "New" || item.Condition == "Brand New")
                                            {
                                                if (!string.IsNullOrEmpty(marketStatics.PriceAverage_New) && !marketStatics.PriceAverage_New.Contains("0.0"))
                                                {
                                                    var priceAverage = marketStatics.PriceAverage_New.Replace("$", string.Empty);
                                                    avgPrice = Convert.ToDouble(priceAverage);
                                                    ReadyLogs.FinalPrice = (float)avgPrice;
                                                    resObj.ResPriceUpdate = true;
                                                }
                                            }
                                            else if (item.Condition != "New" || item.Condition != "Brand New")
                                            {
                                                if (!string.IsNullOrEmpty(marketStatics.PriceAverage_Used) && !marketStatics.PriceAverage_Used.Contains("0.0"))
                                                {
                                                    var priceAverage = marketStatics.PriceAverage_Used.Replace("$", string.Empty);
                                                    avgPrice = Convert.ToDouble(priceAverage);
                                                    ReadyLogs.FinalPrice = (float)avgPrice;
                                                    resObj.ResPriceUpdate = true;
                                                }
                                            }
                                        }
                                        pricing_Db_DAL.UpdateActiveListingItemsPrices(activeListing.ItemId, ReadyLogs.FinalPrice, Context);
                                        response = AddSingleItemListing(ReadyLogs, Context, Store);
                                    }
                                    if (response != null && response.status == true)
                                    {
                                        SuccessCount++;
                                        SuccessLogId += response.Id + ",";
                                    }
                                    else if (response != null && response.status == false && response.Id != 0)
                                    {
                                        FailureCount++;
                                        FailureLogId += response.Id + ",";
                                    }
                                }

                            }

                            if (SuccessCount > 0)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = SuccessCount + " item(s) re-listed Sucessfully",
                                    IsSeen = false,
                                    status = "Success",
                                    IterationId = 0,
                                    ActiveListingLogId = SuccessLogId,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                                res++;
                            }
                            if (FailureCount > 0)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = FailureCount + " item(s) could not be re-listed.",
                                    IsSeen = false,
                                    status = "Failed",
                                    IterationId = 0,
                                    ActiveListingLogId = FailureLogId,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                            }
                            _HubContext.Clients.All.SendAsync("ListAllItemOnEbayCompleted", percentage, Store.StoreName);
                            NCounter = Context.Settings.FirstOrDefault();
                            NotifyCounter = NCounter.Notify - 1;
                            rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            rendomname.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            if (res > 0)
                                resObj.ResRelist = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    var NCounter = Context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify - 1;
                    var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    Context.SaveChanges();
                }
            });

            return resObj;
        }

        public AddItemListingResponse AddSingleItemListing(GET_READY_LOGS_FOR_LISTING_Helper ReadyLogsForListing, ApplicationDbContext _dbContext, EbayStores ebayStore)
        {
            try
            {
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();

                var upc = _dbContext.Logs.Where(x => x.SKU == ReadyLogsForListing.SKU).Select(x => x.UPC).FirstOrDefault();
                var UPCScraped_Data = _dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { upc }).ToList();

                string specs = "<ItemSpecifics>";
                if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                {
                    var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
                    var UPCFieldsDataList = new List<ItemSpecifics>();
                    try
                    {
                        if (UPCFieldsData != null)
                        {
                            UPCFieldsDataList = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData);
                        }
                    }
                    catch (Exception ex)
                    {
                        UPCFieldsDataList = null;
                    }

                    ItemSpecs itemSpecs = new ItemSpecs();
                    List<Models.NameValueList> list = new List<Models.NameValueList>();
                    bool isUPC = false;
                    foreach (var field in UPCFieldsDataList)
                    {
                        if ("UPC" == field.Name)
                        {
                            isUPC = true;
                        }
                        specs += "<NameValueList>";
                        specs += "<Name>" + field.Name + "</Name>";
                        specs += "<Value>" + field.Value + "</Value>";
                        specs += "</NameValueList>";
                    }
                    if (isUPC == false)
                    {
                        specs += "<NameValueList>";
                        specs += "<Name>UPC</Name>";
                        specs += "<Value>" + upc + "</Value>";
                        specs += "</NameValueList>";
                    }
                }

                specs += "</ItemSpecifics>";
                ReadyLogsForListing.Specifics = specs;
                ReadyLogsForListing.ListingHtml = readyItemsListingDAL.ListingHtml(ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, ReadyLogsForListing.ProductName, ReadyLogsForListing.SKU, _dbContext, ebayStore.StoreName);

                AddItemListingResponse response = _eBayAPIsHelper.AddItemListing(ReadyLogsForListing, _dbContext, ebayStore);
                return response;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion

        [HttpGet]
        public async Task<bool> SelectAllItemsForPriceDecrease(DecreasePriceFilter decreasePriceFilter)
        {
            bool allPricesUpdateRes = false;
            int numberOfPricesUpdate = 0;
            await Task.Run(() =>
            {
                try
                {
                    decreasePriceFilter.PageNo = 1;
                    decreasePriceFilter.Length = 10000;
                    decreasePriceFilter.Index = "0";
                    decreasePriceFilter.Value = "desc";
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext Context = new ApplicationDbContext(Conn);
                    APIName += "BulkReviseEbayActiveListingItemPrices";
                    LogMessage = "Bulk Revise Ebay Active Listing Item Prices Successfully";
                    var ItemsList = ObjDecreasePriceDAL.DecreasePriceList(Context, decreasePriceFilter);
                    var Counter = 1;
                    double TotalPercentage = 0;
                    var TotalRecord = ItemsList.Count();
                    var NCounter = Context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify + 1;
                    var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                    eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                    Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();

                    List<float?> NewPrice_List = new List<float?>();
                    int SuccessCount = 0;
                    string SuccessLogSKU = "";

                    int FailureCount = 0;
                    string FailureLogSKU = "";
                    Guid TransactionId = Guid.NewGuid();
                    var Store = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == decreasePriceFilter.StoreName).FirstOrDefault();

                    if (ItemsList.Count > 0 && ItemsList != null)
                    {
                        foreach (var item in ItemsList)
                        {
                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                            _HubContext.Clients.All.SendAsync("UpdateListedItemsPrice", TotalPercentage);
                            var FinalPrice = item.CurrentPrice;
                            if (FinalPrice <= decreasePriceFilter.FloorPrice)
                            {
                                item.EstimatedPrice = (double)FinalPrice;
                                item.PriceDifference = 0.00;
                            }
                            else
                            {
                                if (item.EstimatedPrice <= decreasePriceFilter.FloorPrice)
                                {
                                    item.EstimatedPrice = decreasePriceFilter.FloorPrice;
                                }
                                else
                                {
                                    item.EstimatedPrice = item.EstimatedPrice;
                                }
                            }

                            var response = _eBayAPIsHelper.ReviseEbayActiveListingItem(item.ItemId, item.EstimatedPrice, null, Store.AccessToken);
                            if (response != null)
                            {
                                if (response.Contains("Success") == true || response.Contains("Warning"))
                                {
                                    var Result = pricing_Db_DAL.UpdateActiveListingItemsPrices(item.ItemId, item.EstimatedPrice, Context);
                                    AppNotifications appNote = new AppNotifications
                                    {
                                        SKU = item.SKU,
                                        UPC = item.UPC,
                                        ProductName = item.ProductName,
                                        Date = Convert.ToString(DateTime.Now),
                                        Action = "Item Price is updated",
                                        NewPrice = (float)item.EstimatedPrice,
                                        OldPrice = (float)item.CurrentPrice,
                                        TransactionId = TransactionId,
                                        IsSuccess = true,
                                        StoreName = decreasePriceFilter.StoreName
                                    };
                                    Context.AppNotifications.Add(appNote);
                                    Context.SaveChanges();
                                    SuccessCount++;
                                    SuccessLogSKU += item.SKU + ",";
                                }
                                else
                                {
                                    AppNotifications appNote = new AppNotifications
                                    {
                                        SKU = item.SKU,
                                        UPC = item.UPC,
                                        ProductName = item.ProductName,
                                        Date = Convert.ToString(DateTime.Now),
                                        Action = "Item Price is updated",
                                        NewPrice = (float)item.EstimatedPrice,
                                        OldPrice = (float)item.CurrentPrice,
                                        TransactionId = TransactionId,
                                        IsSuccess = false,
                                        StoreName = decreasePriceFilter.StoreName
                                    };
                                    Context.AppNotifications.Add(appNote);
                                    Context.SaveChanges();
                                    FailureCount++;
                                    FailureLogSKU += item.SKU + ",";
                                }
                                Counter++;
                            }
                        }
                        if (SuccessCount > 0)
                        {
                            Notifications notifications = new Notifications
                            {
                                Detail = SuccessCount + " item(s) Prices are Updated Successfully",
                                IsSeen = false,
                                status = "Success",
                                IterationId = 0,
                                UpdatedPriceSKU = SuccessLogSKU,
                                NotificationDate = DateTime.Now,
                                StoreName = decreasePriceFilter.StoreName
                            };
                            Context.Notifications.Add(notifications);
                            Context.SaveChanges();
                            numberOfPricesUpdate++;
                        }
                        if (FailureCount > 0)
                        {
                            Notifications notifications = new Notifications
                            {
                                Detail = FailureCount + " item(s) Prices are not Updated.",
                                IsSeen = false,
                                status = "Failed",
                                IterationId = 0,
                                UpdatedPriceSKU = FailureLogSKU,
                                NotificationDate = DateTime.Now,
                                StoreName = decreasePriceFilter.StoreName
                            };
                            Context.Notifications.Add(notifications);
                            Context.SaveChanges();
                        }
                    }
                    _HubContext.Clients.All.SendAsync("ListedItemsPriceUpdateCompleted", TotalPercentage);
                    var CNCounter = Context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = Context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    Context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                    if (numberOfPricesUpdate > 0)
                        allPricesUpdateRes = true;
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
                    ConstantHelpers.ApiLogs(APIName + "/SelectAllItemsForPriceDecrease", ex.Message, false);
                }
            });

            return allPricesUpdateRes;
        }
    }
}