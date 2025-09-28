using System;

using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
//using static System.Linq.Queryable;
//using static System.Linq.Enumerable;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using static Sku_scanning_app.Controllers.WebScrapping;
using static Sku_scanning_app.Models.ManifestBackgroundProcessing;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using ClosedXML.Excel;
using System.Net;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Collections.Concurrent;

using Sku_scanning_app.Models.ViewModel;

using Microsoft.EntityFrameworkCore;
//using Dasync.Collections;
using System.Threading.Tasks.Dataflow;
using DocumentFormat.OpenXml.InkML;
using System.ComponentModel;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using RestSharp;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Sku_scanning_app.Controllers
{
    public static class AsyncExtensions
    {
        public static Task ParallelForEachAsync<T>(this IEnumerable<T> source, Func<T, Task> body, int maxDop = DataflowBlockOptions.Unbounded, TaskScheduler scheduler = null)
        {
            var options = new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = maxDop
            };
            if (scheduler != null)
                options.TaskScheduler = scheduler;

            var block = new ActionBlock<T>(body, options);

            foreach (var item in source)
                block.Post(item);

            block.Complete();
            return block.Completion;
        }
    }
    public class BuyingToolController : Controller
    {

        double priceAverageUsed = 0.00;
        double priceAverageAll = 0.00;

        string UserId = "";
        public ApplicationDbContext dbContext;
        public readonly IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;

        public BuyingToolController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext;


        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AllBuyingToolResults()
        {
            try
            {

                await Task.Run(() =>
                {
                    //////

                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);
                    ///
                    ///
                    var Counter = 1;
                    double TotalPercentage = 30;
                    ///
                    var TotalRecord = 0;
                    //var NCounter = _dbContext.Settings.FirstOrDefault();
                    //var NotifyCounter = NCounter.Notify + 1;
                    //var rendomname = _dbContext.Settings.AsQueryable().Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    //rendomname.Notify = NotifyCounter;
                    //_dbContext.SaveChanges();
                    //_HubContext.Clients.All.SendAsync("notify", NotifyCounter);

                    ///
                    List<BuyingToolMsrp> buyingToolMsrps = new List<BuyingToolMsrp>();


                    var msrp1 = _dbContext.BuyingToolMsrp
                                         .FromSqlRaw("SELECT * FROM dbo.BuyingToolMsrp").Where(b => b.calculationStatus == 0)
                                          .ToList();


                    var msrpc = _dbContext.BuyingToolMsrp
                                         .FromSqlRaw("SELECT * FROM dbo.BuyingToolMsrp").Where(b => b.execuationStatus == 0)
                                          .ToList();
                    if (msrpc.Count == 0)
                    {
                        if (msrp1 != null)
                        {
                            List<USPSFirstClass> firstClasses = new List<USPSFirstClass>()
                        {
                        new USPSFirstClass { Weight = "1", Price = "$3.48" },
                        new USPSFirstClass { Weight = "2", Price = "$3.48" },
                        new USPSFirstClass { Weight = "3", Price = "$3.48" },
                        new USPSFirstClass { Weight = "4", Price = "$3.48" },
                        new USPSFirstClass { Weight = "5", Price = "$3.87" },
                        new USPSFirstClass { Weight = "6", Price = "$3.87" },
                        new USPSFirstClass { Weight = "7", Price = "$3.87" },
                        new USPSFirstClass { Weight = "8", Price = "$3.87" },
                        new USPSFirstClass { Weight = "9", Price = "$4.50" },
                        new USPSFirstClass { Weight = "10", Price = "$4.50" },
                        new USPSFirstClass { Weight = "11", Price = "$4.50" },
                        new USPSFirstClass { Weight = "12", Price = "$4.50" },
                        new USPSFirstClass { Weight = "13", Price = "$5.72" },
                        new USPSFirstClass { Weight = "14", Price = "$5.72" },
                        new USPSFirstClass { Weight = "15", Price = "$5.72" },
                        new USPSFirstClass { Weight = "15.999", Price = "$5.72" },
                        new USPSFirstClass { Weight = "16", Price = "$5.72" },
                        };

                            ////////////
                            List<USPSPriorityMail> priorityMail = new List<USPSPriorityMail>()
                        {
                        new USPSPriorityMail { Weight = "0.5", Price = "$8.12" },
                        new USPSPriorityMail { Weight = "1", Price = "$8.12" },
                        new USPSPriorityMail { Weight = "2", Price = "$9.12" },
                        new USPSPriorityMail { Weight = "3", Price = "$9.93" },
                        new USPSPriorityMail { Weight = "4", Price = "$11.54" },
                        new USPSPriorityMail { Weight = "5", Price = "$12.71" },
                        new USPSPriorityMail { Weight = "6", Price = "$13.63" },
                        new USPSPriorityMail { Weight = "7", Price = "$14.50" },
                        new USPSPriorityMail { Weight = "8", Price = "$15.38" },
                        new USPSPriorityMail { Weight = "9", Price = "$16.64" },
                        new USPSPriorityMail { Weight = "10", Price = "$17.74" },


                        };

                            TotalRecord = msrp1.Count;
                            foreach (var item in msrp1)
                            {

                                //
                                TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                _HubContext.Clients.All.SendAsync("AddProgressBuyingToolExcelDown", TotalPercentage);
                                Counter++;
                                //

                                var exceldataforsummaryupdate = _dbContext.BuyingToolExcelDetails
                                         .FromSqlRaw("SELECT * FROM dbo.BuyingToolExcelDetails").Where(b => b.UniqueBTId == item.ExcelSheetId)
                                          .ToList();
                                ///

                                if (exceldataforsummaryupdate.Count > 0)
                                {

                                    double AvgRoi = 0.00;
                                    var countAvgRoi = 0;
                                    var sumextnetshow = 0.00;
                                    double netavg = 0.00;
                                    var countnetavg = 0;
                                    var extcostsum = 0.00;
                                    var costavg = 0.00;
                                    var countcostavg = 0;

                                    foreach (var rowofdb in exceldataforsummaryupdate)
                                    {

                                        string shipfeepack = "";

                                        var skubyupc = _dbContext.Logs.Where(x => x.UPC == rowofdb.UPC).Select(x => x.SKU).FirstOrDefault();
                                        var packinginfo = _dbContext.SkuPackingInfo.Where(x => x.SkuTitle == skubyupc).FirstOrDefault();
                                        if (packinginfo != null)
                                        {
                                            if (!(Convert.ToInt32(packinginfo.SkuWeightMajor) > 5))
                                            {
                                                if (packinginfo.SkuWeightMinor != "0" && packinginfo.SkuWeightMajor == "0")
                                                {
                                                    shipfeepack = firstClasses.Where(x => x.Weight == packinginfo.SkuWeightMinor).Select(x => x.Price).FirstOrDefault();
                                                }
                                                else if (packinginfo.SkuWeightMajor == "1" && packinginfo.SkuWeightMinor == "0")
                                                {
                                                    shipfeepack = firstClasses.Where(x => x.Weight == "16").Select(x => x.Price).FirstOrDefault();

                                                }
                                                else
                                                {
                                                    if (Convert.ToInt32(packinginfo.SkuWeightMinor) > 5)
                                                    {
                                                        var wmajor = Convert.ToInt32(packinginfo.SkuWeightMajor) + 1;
                                                        shipfeepack = priorityMail.Where(x => Convert.ToDouble(x.Weight) == Convert.ToDouble(wmajor)).Select(x => x.Price).FirstOrDefault();
                                                    }
                                                    else
                                                    {
                                                        shipfeepack = priorityMail.Where(x => x.Weight == packinginfo.SkuWeightMajor).Select(x => x.Price).FirstOrDefault();
                                                    }

                                                }
                                            }
                                        }


                                        ////////////////
                                        ////////////////
                                        ////////////////
                                        var val1 = (Convert.ToDouble(item.TotalCost) + Convert.ToDouble(item.ShippingFeePer)) / Convert.ToDouble(item.Msrp);

                                        var costc = Convert.ToDouble(rowofdb.RetailPrice) * (val1);
                                        ////
                                        double extCost = costc * Convert.ToDouble(rowofdb.Quantity);

                                        var ShippingFee = 0.00;
                                        if (shipfeepack == "")
                                        {
                                            var ebaypercentage = Convert.ToDouble(item.ebayFee) / 100;


                                            if (rowofdb.Sell != "" && rowofdb.Sell != "$NaN" && rowofdb.Sell != null)
                                            {

                                                ShippingFee = Convert.ToDouble(rowofdb.Sell.Split("$")[1]) * (ebaypercentage);
                                            }
                                            else
                                            {

                                                ShippingFee = 0.00;
                                            }
                                        }
                                        else
                                        {
                                            ShippingFee = Convert.ToDouble(shipfeepack.Split("$")[1]);
                                        }
                                        double? ShipFeeExt = 0.00;

                                        ShipFeeExt = ShippingFee * rowofdb.Quantity;



                                        double Net = 0.00;
                                        if (rowofdb.Sell != "" && rowofdb.Sell != "$NaN" && rowofdb.Sell != null)
                                        {

                                            var a1 = (Convert.ToDouble(rowofdb.Sell.Split("$")[1]) - ShippingFee);
                                            Net = a1 - costc;
                                        }
                                        else
                                        {
                                            Net = 0.00;
                                        }



                                        ///
                                        double ExtNet = Net * Convert.ToDouble(rowofdb.Quantity);

                                        ///
                                        double ROI = 0.00;
                                        if (rowofdb.Sell != "" && rowofdb.Sell != "$NaN" && rowofdb.Sell != null)
                                        {
                                            ROI = (double)(ExtNet / extCost) * 100;

                                        }
                                        else
                                        {
                                            ROI = -100;
                                        }
                                        ////////
                                        ////////
                                        ////////
                                        ///

                                        sumextnetshow = sumextnetshow + ExtNet;

                                        extcostsum = extcostsum + extCost;

                                        netavg = netavg + Net;

                                        AvgRoi = AvgRoi + ROI;

                                        costavg = costavg + costc;

                                        countAvgRoi++;
                                        countcostavg++;
                                        countnetavg++;

                                        ////////////////


                                    };
                                    //});
                                    var buyingToolMsrp = new BuyingToolMsrp();


                                    //buyingToolMsrp.avgRoi = (AvgRoi / countAvgRoi).ToString();
                                    //if (buyingToolMsrp.avgRoi == "NaN")
                                    //{
                                    //    buyingToolMsrp.avgRoi = "0";
                                    //}
                                    //buyingToolMsrp.netAvg = (netavg / countnetavg).ToString();
                                    //if (buyingToolMsrp.netAvg == "NaN")
                                    //{
                                    //    buyingToolMsrp.netAvg = "0";
                                    //}
                                    //buyingToolMsrp.sumExtNetShow = sumextnetshow.ToString();
                                    //buyingToolMsrp.extCostSum = extcostsum.ToString();
                                    //buyingToolMsrp.costAvg = (costavg / countcostavg).ToString();
                                    //if (buyingToolMsrp.costAvg == "NaN")
                                    //{
                                    //    buyingToolMsrp.costAvg = "0";
                                    //}

                                    //buyingToolMsrp.Msrp = item.Msrp;
                                    //buyingToolMsrp.ShippingFeePer = item.ShippingFeePer;
                                    //buyingToolMsrp.TotalCost = item.TotalCost;
                                    //buyingToolMsrp.ebayFee = item.ebayFee;
                                    //buyingToolMsrp.execuationStatus = item.execuationStatus;
                                    //buyingToolMsrp.FileName = item.FileName;
                                    //buyingToolMsrp.Id = item.Id;
                                    //buyingToolMsrp.InsertedDate = item.InsertedDate;


                                    //buyingToolMsrps.Add(buyingToolMsrp);

                                    item.avgRoi = (AvgRoi / countAvgRoi).ToString();
                                    item.netAvg = (netavg / countnetavg).ToString();
                                    item.sumExtNetShow = sumextnetshow.ToString();
                                    item.extCostSum = extcostsum.ToString();
                                    item.costAvg = (costavg / countcostavg).ToString();
                                    item.calculationStatus = 1;

                                    //msrp1.Msrp = msrp;
                                    //msrp1.ShippingFeePer = shipper;
                                    //msrp1.TotalCost = cost;
                                    //msrp1.ebayFee = eabyfee;
                                    _dbContext.SaveChanges();

                                    //UpdateDataSell(UpdateSellValues, "BuyingToolExcelDetails");

                                }

                            }

                            _HubContext.Clients.All.SendAsync("CompleteReportBuyingToolDownload", TotalPercentage);
                            //var CNCounter = _dbContext.Settings.FirstOrDefault();
                            //var CNotifyCounter = CNCounter.Notify - 1;
                            //var Crendomname = _dbContext.Settings.AsQueryable().Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                            //Crendomname.Notify = CNotifyCounter;
                            //_dbContext.SaveChanges();
                            //_HubContext.Clients.All.SendAsync("notify", CNotifyCounter);

                        }



                    }
                    ////
                    //ViewBag.datalist = dbContext.BuyingToolMsrp.OrderByDescending(x => x.InsertedDate).ToList();
                    BuyingToolVM buyingTool = new BuyingToolVM();
                    buyingTool = GetBuyingToolMsrp(1, 10);
                    return View(buyingTool);
                    //ViewBag.datalist = buyingToolMsrps;
                });
            }
            catch (Exception e)
            {

                throw;
            }
            return View();

            //ViewBag.datalist = dbContext.BuyingToolMsrp.OrderBy(x => x.InsertedDate).ToList();



        }
        [HttpPost]
        public IActionResult AllBuyingToolResults(int currentPageIndex, int maxRows)
        {
            BuyingToolVM result = new BuyingToolVM();
            result = GetBuyingToolMsrp(currentPageIndex, maxRows);
            return PartialView("AllBuyingToolResultsPartialView", result);

        }
        //partial view for all buying tool
        public IActionResult AllBuyingToolResultsPartialView()
        {
            return PartialView();
        }
        #region Private Method
        //method to get result according to pagination
        private BuyingToolVM GetBuyingToolMsrp(int currentPage, int maxRows)
        {
            BuyingToolVM buyingToolVM = new BuyingToolVM();
            List<BuyingToolMsrp> buyingToolMsrps = new List<BuyingToolMsrp>();
            var totalNumberofRecords = dbContext.BuyingToolMsrp.Count();
            var recordToSkip = (currentPage - 1) * maxRows;
            if (maxRows > totalNumberofRecords || recordToSkip > totalNumberofRecords)
            {
                currentPage = 1;
            }
            buyingToolMsrps = dbContext.BuyingToolMsrp.OrderByDescending(x => x.Id).ThenBy(x => x.execuationStatus).Skip((currentPage - 1) * maxRows)
                    .Take(maxRows).ToList();
            double pageCount = Math.Ceiling((double)((decimal)totalNumberofRecords / Convert.ToDecimal(maxRows)));
            buyingToolVM.BuyingToolMsrps = buyingToolMsrps;
            if (pageCount == 0)
            {
                pageCount = 1;
            }
            buyingToolVM.PageCount = pageCount;
            buyingToolVM.CurrentPageIndex = currentPage;
            buyingToolVM.recordCountToShow = maxRows;
            return buyingToolVM;
        }
        #endregion
        public IActionResult BuyingToolBulkMood()
        {
            return View();
        }

        public async Task<IActionResult> SaveBuyingToolIteration()
        {
            try
            {


                string webRootPath = _webHostEnvironment.WebRootPath;
                string localpath = _webHostEnvironment.ContentRootPath;
                var SectionCount = Convert.ToInt32(Request.Form["SectionCount"].ToString());
                var CountList = Request.Form["CountList"];
                var getlist = CountList[0].Split(",");

                List<BuyingTools> buyingTools = new List<BuyingTools>();

                var UploadFiles = Request.Form.Files.ToList();
                for (var i = 0; i < getlist.Count(); i++)
                {
                    List<string> CustomExcel = new List<string>();
                    List<IFormFile> ExcelSheets = new List<IFormFile>();
                    BuyingTools buyingToolsobj = new BuyingTools();

                    if (getlist[i] != "0")
                    {
                        buyingToolsobj.TotalCost = Request.Form["totalcost-" + getlist[i] + ""].ToString();
                        buyingToolsobj.Msrp = Request.Form["MSRP-" + getlist[i] + ""].ToString();
                        buyingToolsobj.ShippingFeePer = Request.Form["ShippingFee-" + getlist[i] + ""].ToString();
                        buyingToolsobj.ebayFee = Request.Form["ebayFee-" + getlist[i] + ""].ToString();
                        buyingToolsobj.FileName = UploadFiles[i].FileName;
                        buyingToolsobj.ExcelFiles = new List<string>();
                        foreach (var file in UploadFiles)
                        {
                            if (getlist[i] != "0")
                            {

                                if (file.Name == "ExcelSheets-" + getlist[i] + "")
                                {
                                    ExcelSheets.Add(file);
                                }

                            }
                        }
                        //Save Excel to Folder
                        foreach (var Excel in ExcelSheets)
                        {
                            var GetSaveFileSource = SaveFile(Excel, "/BuyingTool/Excel/", webRootPath);
                            CustomExcel.Add(GetSaveFileSource);

                        }
                        buyingToolsobj.ExcelFiles.AddRange(CustomExcel);

                        buyingTools.Add(buyingToolsobj);
                    }
                }


                int a = await SaveBuyingtool(_HubContext, buyingTools, "Direct Liquidation");
                return Json("");
            }
            catch (Exception e)
            {

                throw;
            }
        }





        //[RequestSizeLimit(999_999_999)]
        public async Task<IActionResult> savebuyingtoolReconIteration()
        {
            try
            {


                string webRootPath = _webHostEnvironment.WebRootPath;
                string localpath = _webHostEnvironment.ContentRootPath;
                var SectionCount = Convert.ToInt32(Request.Form["SectionCountR"].ToString());
                var CountList = Request.Form["CountList"];
                var getlist = CountList[0].Split(",");

                List<BuyingTools> buyingTools = new List<BuyingTools>();

                var UploadFiles = Request.Form.Files.ToList();
                for (var i = 0; i < getlist.Count(); i++)
                {
                    List<string> CustomExcel = new List<string>();
                    List<IFormFile> ExcelSheets = new List<IFormFile>();
                    BuyingTools buyingToolsobj = new BuyingTools();

                    if (getlist[i] != "0")
                    {

                        buyingToolsobj.ShippingFeePer = Request.Form["unp-" + getlist[i] + ""].ToString();
                        buyingToolsobj.ebayFee = Request.Form["ebayFeer-" + getlist[i] + ""].ToString();
                        buyingToolsobj.FileName = UploadFiles[i].FileName;
                        buyingToolsobj.ExcelFiles = new List<string>();
                        foreach (var file in UploadFiles)
                        {
                            if (getlist[i] != "0")
                            {

                                if (file.Name == "ExcelSheets-" + getlist[i] + "")
                                {
                                    ExcelSheets.Add(file);
                                }

                            }
                        }
                        //Save Excel to Folder
                        foreach (var Excel in ExcelSheets)
                        {
                            var GetSaveFileSource = SaveFile(Excel, "/BuyingTool/Excel/", webRootPath);
                            CustomExcel.Add(GetSaveFileSource);

                        }
                        buyingToolsobj.ExcelFiles.AddRange(CustomExcel);

                        buyingTools.Add(buyingToolsobj);
                    }
                }


                int a = await SaveBuyingtool(_HubContext, buyingTools, "Recon");
                return Json("");
            }
            catch (Exception e)
            {

                throw;
            }
        }


        public async Task<int> SaveBuyingtool(IHubContext<chathub> _HubContext, List<BuyingTools> buyingToolss, string typeofprocess)
        {
            try
            {


                await Task.Run(() =>
                {

                    for (int i = 0; i < buyingToolss.Count(); i++)
                    {
                        Guid obj = Guid.NewGuid();

                        var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                        ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);
                        ////
                        string webRootPath = _webHostEnvironment.WebRootPath;
                        List<string> ExcelString = new List<string>();
                        var ExcelFileName = webRootPath + buyingToolss[i].ExcelFiles[0].Replace("/", "\\");
                        ///////
                        BuyingToolMsrp buyingToolMsrp = new BuyingToolMsrp();
                        buyingToolMsrp.ExcelSheetId = obj.ToString();
                        buyingToolMsrp.TotalCost = buyingToolss[i].TotalCost;
                        buyingToolMsrp.ebayFee = buyingToolss[i].ebayFee;
                        buyingToolMsrp.Msrp = buyingToolss[i].Msrp;
                        if (buyingToolss[i].ShippingFeePer != "")
                        {
                            buyingToolMsrp.ShippingFeePer = buyingToolss[i].ShippingFeePer;
                        }
                        else
                        {
                            buyingToolMsrp.ShippingFeePer = "";
                        }
                        buyingToolMsrp.FileName = buyingToolss[i].FileName;
                        buyingToolMsrp.InsertedDate = DateTime.Now;
                        buyingToolMsrp.ExcelFilePath = ExcelFileName;
                        buyingToolMsrp.execuationStatus = 0;
                        buyingToolMsrp.calculationStatus = 0;
                        if (typeofprocess == "Direct Liquidation")
                        {
                            buyingToolMsrp.TypeOfProcess = "Direct Liquidation";
                        }
                        else
                        {
                            buyingToolMsrp.TypeOfProcess = "Recon Group";
                        }
                        _dbContext.BuyingToolMsrp.Add(buyingToolMsrp);
                        _dbContext.SaveChanges();
                        ///////
                        ///var GetExcelRecord = GetExcelData(ExcelFileName,  webRootPath, obj.ToString());

                        ///

                    }
                    var GetExcelRecord = GetExcelData("", "", "");

                });
                return 1;
            }
            catch (Exception e)
            {

                throw;
            }
        }



        //////////////



        public async Task<int> GetExcelData(string filename, string webRootPath, string uniquid)
        {


            string conn = string.Empty;

            DataTable dtexcel = new DataTable();

            //conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filename + ";Extended Properties='Excel 12.0;HDR=NO'";

            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            try
            {
                await Task.Run(() =>
                {

                    //////
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);
                    ///
                    var listtoexec = _dbContext.BuyingToolMsrp.AsQueryable().Where(x => x.execuationStatus == 0).ToList();
                    foreach (var item in listtoexec)
                    {//////
                        DataTable dt1 = new DataTable();



                        //////
                        var Counter = 1;
                        double TotalPercentage = 0;

                        ////
                        conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + item.ExcelFilePath + ";Extended Properties='Excel 12.0;HDR=YES'";
                        using (OleDbConnection excelOledbConnection = new OleDbConnection(conn))
                        {
                            using (OleDbCommand excelDbCommand = new OleDbCommand())
                            {
                                using (OleDbDataAdapter excelDataAdapter = new OleDbDataAdapter())
                                {
                                    excelDbCommand.Connection = excelOledbConnection;
                                    excelOledbConnection.Open();
                                    //Get schema from excel sheet
                                    DataTable excelSchema = GetSchemaFromExcel(excelOledbConnection);
                                    excelOledbConnection.Close();
                                    //Read Data from First Sheet.
                                    //excelOledbConnection.Open();

                                    //excelOledbConnection.Close();


                                    if (item.TypeOfProcess == "Recon Group")
                                    {
                                        //excelDbCommand.CommandText = "SELECT *From [Export1$] Where SortingIndex Like '9040 ELECTRONICS'";
                                        //excelDbCommand.CommandText = "SELECT *From [Export1$]";
                                        excelDbCommand.CommandText = "SELECT MAX(SortingIndex) AS 'SortingIndex', MAX(LocationID) AS 'LocationID', MAX(TRGID) AS 'TRGID', MAX(Manufacturer) AS 'Manufacturer',MAX(UPC) AS 'UPC', MAX(Title) AS 'Title', MAX(CategoryName) AS 'CategoryName', MAX(MR_LMR_UPC_AverageCategoryRetail) AS 'MR_LMR_UPC_AverageCategoryRetail', MAX(SellPrice) AS 'SellPrice',COUNT(UPC) AS 'Upcqty' From [Export1$] WHERE SortingIndex ALIKE '%ELECTRONICS%' GROUP BY LocationID,UPC;";
                                    }
                                    else
                                    {
                                        excelDbCommand.CommandText = "SELECT *From [Summary$]";

                                    }


                                    excelDataAdapter.SelectCommand = excelDbCommand;
                                    //Fill datatable from adapter
                                    excelDataAdapter.Fill(dt1);
                                    excelOledbConnection.Close();
                                    var countcheck = dt1.Rows.Count;
                                    var countcheckcolumn = dt1.Columns.Count;
                                    ////
                                    var TotalRecord = 0;
                                    var NCounter = _dbContext.Settings.FirstOrDefault();
                                    var NotifyCounter = NCounter.Notify + 1;
                                    var rendomname = _dbContext.Settings.AsQueryable().Where(x => x.Id == NCounter.Id).FirstOrDefault();
                                    rendomname.Notify = NotifyCounter;
                                    _dbContext.SaveChanges();
                                    _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                                    TotalRecord = countcheck;

                                    List<BuyingToolExcelDetails> runparallel = new List<BuyingToolExcelDetails>();
                                    if (countcheckcolumn == 10)
                                    {
                                        runparallel = (from DataRow row in dt1.Rows

                                                       select new BuyingToolExcelDetails
                                                       {
                                                           Title = row.ItemArray[0].ToString(),
                                                           Manufacturer = row.ItemArray[1].ToString(),
                                                           Category = row.ItemArray[2].ToString(),
                                                           Model = row.ItemArray[3].ToString(),
                                                           Functionality = row.ItemArray[4].ToString(),
                                                           Condition = row.ItemArray[5].ToString(),
                                                           UPC = row.ItemArray[6].ToString(),

                                                           Sell = "",
                                                           UniqueBTId = item.ExcelSheetId,
                                                           Quantity = Convert.ToInt32(row.ItemArray[7]),
                                                           RetailPrice = (row.ItemArray[8]).ToString(),
                                                           ExtendedRetailPrice = (row.ItemArray[9]).ToString(),

                                                       }).ToList();



                                        Parallel.ForEach(runparallel, new ParallelOptions { MaxDegreeOfParallelism = 25 }, row =>
                                        {


                                            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                                            ApplicationDbContext _dbContext11 = new ApplicationDbContext(Conn);
                                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                            _HubContext.Clients.All.SendAsync("AddProgressBuyingToolExcelDown1", TotalPercentage, item.Id);
                                            Counter++;
                                            BuyingToolExcelDetails obj = new BuyingToolExcelDetails();

                                            obj.Title = row.Title;
                                            obj.Manufacturer = row.Manufacturer;
                                            obj.Category = row.Category;
                                            obj.Model = row.Model;
                                            obj.Functionality = row.Functionality;
                                            obj.Condition = row.Condition;
                                            obj.UPC = row.UPC;

                                            // var uPCScrapedDatacheck = _dbContext11.UPCScrapedData.AsQueryable().Where(x => x.UPC == obj.UPC).FirstOrDefault();
                                            var uPCScrapedDatacheck = _dbContext11.UPCScrapedData
                                             .FromSqlRaw("SELECT * FROM dbo.UPCScrapedData").Where(b => b.UPC == obj.UPC)
                                              .FirstOrDefault();
                                            if (uPCScrapedDatacheck == null)
                                            {
                                                GetScrappedDataOfMultipleUpcsNextPage(_dbContext11, obj.UPC);
                                            }
                                            else
                                            {
                                                SaveNewEggAndWalMart(obj.UPC);
                                            }

                                            var scrapdetails = _dbContext11.ScrappedProductDetail
                                             .FromSqlRaw("SELECT * FROM dbo.ScrappedProductDetail").Where(b => b.Upc == obj.UPC)
                                              .ToList();
                                            if (scrapdetails.Count == 0)
                                            {
                                                GetScrappedListOfProducts(_dbContext11, obj.UPC);
                                            }


                                            obj.Sell = "";
                                            obj.UniqueBTId = item.ExcelSheetId;
                                            obj.Quantity = row.Quantity;
                                            obj.RetailPrice = row.RetailPrice;
                                            obj.ExtendedRetailPrice = row.ExtendedRetailPrice;
                                            _dbContext11.BuyingToolExcelDetails.Add(obj);
                                            _dbContext11.SaveChanges();

                                            CalculateMarketStaticsMinMaxAver(_dbContext11, obj.UPC, item.ExcelSheetId);




                                        });


                                        var listtoexec1111 = _dbContext.BuyingToolMsrp.AsQueryable().Where(x => x.ExcelSheetId == item.ExcelSheetId).FirstOrDefault();

                                        listtoexec1111.execuationStatus = 1;
                                        _dbContext.SaveChanges();
                                    }
                                    else
                                    {
                                        var listtoexec1111 = _dbContext.BuyingToolMsrp.AsQueryable().Where(x => x.ExcelSheetId == item.ExcelSheetId).FirstOrDefault();

                                        listtoexec1111.execuationStatus = -1;
                                        listtoexec1111.calculationStatus = -1;
                                        _dbContext.SaveChanges();
                                    }
                                    //////
                                    _HubContext.Clients.All.SendAsync("CompleteReportBuyingToolDownload1", TotalPercentage, item.Id);
                                    var CNCounter = _dbContext.Settings.FirstOrDefault();
                                    var CNotifyCounter = CNCounter.Notify - 1;
                                    var Crendomname = _dbContext.Settings.AsQueryable().Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                                    Crendomname.Notify = CNotifyCounter;
                                    _dbContext.SaveChanges();
                                    ////
                                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                                }
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                var TextFile = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {
                    writer.WriteLine("Error In Extract Excel Sheeet (" + TextFile + "): " + ex.Message);
                }
            }



            return 1;

        }


        //public async Task<int> saveexceldata(DataRow row, string sheetid)
        //{
        //    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
        //    ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);





        //    BuyingToolExcelDetails obj = new BuyingToolExcelDetails();


        //    obj.UPC = row.ItemArray[6].ToString();

        //    var getupc = GetScrappedDataOfMultipleUpcsNextPage(_dbContext, obj.UPC);
        //    string resultforsell = "";
        //    if (getupc.Count > 0)
        //    {
        //        resultforsell = CalculateMarketStaticsMinMaxAver(_dbContext, getupc[0].Upc);
        //    }
        //    else
        //    {
        //        resultforsell = "";
        //    }
        //    obj.Sell = resultforsell;
        //    obj.UniqueBTId = sheetid;




        //    //////////////////////

        //    DataRow dr = tblformainloop.NewRow();
        //    dr["Title"] = row.ItemArray[0].ToString();
        //    dr["Manufacturer"] = row.ItemArray[1].ToString();
        //    dr["Category"] = row.ItemArray[2].ToString();
        //    dr["Model"] = row.ItemArray[3].ToString();
        //    dr["Functionality"] = row.ItemArray[4].ToString();
        //    dr["Condition"] = row.ItemArray[5].ToString();
        //    dr["UPC"] = row.ItemArray[6].ToString();
        //    dr["Quantity"] = Convert.ToInt32(row.ItemArray[7]);
        //    dr["RetailPrice"] = (row.ItemArray[8]).ToString();
        //    dr["ExtendedRetailPrice"] = (row.ItemArray[9]).ToString();
        //    dr["Sell"] = resultforsell;
        //    dr["UniqueBTId"] = sheetid;



        //    tblformainloop.Rows.Add(dr);

        //    ////////////





        //    return 1;
        //}

        private static DataTable GetSchemaFromExcel(OleDbConnection excelOledbConnection)
        {
            return excelOledbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        }

        public static string SaveFile(IFormFile file, string source, string WebRootPath)
        {
            string fileSource = string.Empty;
            var ExtraName = RandomString(3);
            var XPOfileName = System.IO.Path.GetFileName(file.FileName);
            var XPOsource = WebRootPath + source;
            var DBSource = source + ExtraName + "-" + XPOfileName.Replace("#", "").Replace(",", "");
            var filePath = XPOsource + ExtraName + "-" + XPOfileName.Replace("#", "").Replace(",", "");
            try
            {
                if (file.Length > 0)
                {
                    using (FileStream filestream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(filestream);
                        filestream.Flush();
                        fileSource = filestream.Name;

                    }
                }
            }
            catch (Exception ex)
            {

            }
            return DBSource;
            //return DBSource + "," + XPOfileName.Replace("#", "");
        }

        private static Random random = new Random();

        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        ///Web Scraping
        ///
        public List<ProductUpc> GetScrappedDataOfMultipleUpcsNextPage(ApplicationDbContext _db, string Upcs = "")
        {

            List<ProductUpc> list = new List<ProductUpc>();
            HttpClient client = new HttpClient();
            if (!string.IsNullOrEmpty(Upcs))
            {
                int p = 0;
                foreach (var upc in Upcs.Split(','))
                {
                    try
                    {
                        ConstantHelpers constantHelpers = new ConstantHelpers();
                        UPCScrapedData obj = new UPCScrapedData();




                        obj = _db.UPCScrapedData.AsQueryable().Where(x => x.UPC == upc).FirstOrDefault();

                        if (obj == null)
                        {
                            ProductUpc ucpProduct = new ProductUpc()
                            {
                                Id = p,
                                Upc = upc,
                                ProductTitle = new UPCScrapedDataDAL().ScrapUPCData(new LogsHelper.GetLogsForScanningProductHelper()
                                {
                                    UPC = upc,
                                    ProductName = null,
                                    Category = null,
                                    isForScrap = null,
                                    ScrapPartialData = null,
                                    Condition = null
                                },
                                _db,
                               "api/UPCScrapedData/",
                                ""
                                ).ProductName
                            };
                            //if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                            list.Add(ucpProduct);



                            ////////////////////////////////

                            string eggobj = "";
                            string walmartobj = "";
                            //var updatescrape = _dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();

                            eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                            var walmartchk = _db.WalMartApiResult.Where(x => x.upc == upc).FirstOrDefault();
                            var eggvalchk = _db.NewEggApiResult.Where(x => x.upc == upc).FirstOrDefault();

                            //////////////////////////////////////////////////////
                            ///
                            if (walmartchk == null)
                            {
                                var walmartokechk = true;
                                string reponsestringtok = "";
                                while (walmartokechk)
                                {


                                    var client6 = new RestClient("https://marketplace.walmartapis.com/v3/token");
                                    client6.Timeout = -1;
                                    var request = new RestRequest(Method.POST);
                                    request.AddHeader("Authorization", "Basic YzMwNDkyOTEtOGI2Mi00ZjE1LTkzMjctMTYwYTdhZjFhMGM5OkF3cUNoSFZEWGhqNEU3NHd0Nll6V1loakVBc0ZrNGZNcGNaWXJ1cTVNMjNpcTd4SnQ5WURsX1pyblZ4UERDUFhzUzdsWklNOEhTbV9pMnR2bVZ5ZjFB");
                                    request.AddHeader("WM_QOS.CORRELATION_ID", "464c1b48-3c66-4c8d-ad93-620af675cc0d");
                                    request.AddHeader("WM_SVC.NAME", "Token API");
                                    request.AddParameter("grant_type", "client_credentials");

                                    IRestResponse response = client6.Execute(request);
                                    if (response == null)
                                    {

                                    }
                                    else
                                    {
                                        walmartokechk = false;
                                        var reponsestring = response.Content;
                                        var outputResult = JsonConvert.DeserializeObject<WalmartToken>(reponsestring);

                                        reponsestringtok = outputResult.access_token;
                                    }


                                }
                                //////////////////
                                string walmarttoken = reponsestringtok;
                                var client1 = new RestClient("https://marketplace.walmartapis.com/v3/items/walmart/search?upc=" + upc + "");
                                client1.Timeout = -1;
                                var request1 = new RestRequest(Method.GET);
                                request1.AddHeader("WM_QOS.CORRELATION_ID", "1234hfvgtr");
                                request1.AddHeader("WM_SVC.NAME", "WM_SVC.NAME");
                                request1.AddHeader("WM_SVC.VERSION", "3.0.0");
                                request1.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                                request1.AddHeader("WM_SEC.ACCESS_TOKEN", walmarttoken);
                                request1.AddHeader("Accept", "application/json");
                                request1.AddHeader("Authorization", "Basic YzMwNDkyOTEtOGI2Mi00ZjE1LTkzMjctMTYwYTdhZjFhMGM5OkF3cUNoSFZEWGhqNEU3NHd0Nll6V1loakVBc0ZrNGZNcGNaWXJ1cTVNMjNpcTd4SnQ5WURsX1pyblZ4UERDUFhzUzdsWklNOEhTbV9pMnR2bVZ5ZjFB");


                                IRestResponse response1 = client1.Execute(request1);

                                var reponsestringwal = response1.Content;

                                walmartobj = reponsestringwal;
                            }


                            if (eggvalchk == null)
                            {
                                var client2 = new RestClient("https://newegg-data-scraper.p.rapidapi.com/search/" + upc + "");
                                client2.Timeout = -1;
                                var request2 = new RestRequest(Method.GET);
                                request2.AddHeader("searchQuery", upc);
                                request2.AddHeader("X-RapidAPI-Key", "810b58abc9msh80e87bea517e4a3p15c981jsnaaf1f895ad7a");
                                request2.AddHeader("X-RapidAPI-Host", "newegg-data-scraper.p.rapidapi.com");

                                IRestResponse response2 = client2.Execute(request2);

                                var reponsestringegg = response2.Content;
                                eggobj = reponsestringegg;
                            }


                            if (eggvalchk == null)
                            {
                                var eggval = JsonConvert.DeserializeObject<EggApi>(eggobj);
                                if (eggval != null)
                                {
                                    for (int j = 0; j < eggval.products.Length; j++)
                                    {
                                        NewEggApiResult newEgg = new NewEggApiResult();
                                        var egggvall = Regex.Replace(eggval.products[j].price.Trim(), @"\s+", "@").Split("@")[0];
                                        newEgg.price = egggvall;
                                        newEgg.Eggid = eggval.products[j].id;
                                        newEgg.title = eggval.products[j].title;
                                        newEgg.link = eggval.products[j].link;
                                        newEgg.image = eggval.products[j].image;
                                        newEgg.shipping = eggval.products[j].shipping;
                                        newEgg.InsertedDate = DateTime.Now;
                                        newEgg.upc = upc;
                                        _db.NewEggApiResult.Add(newEgg);
                                        _db.SaveChanges();
                                    }
                                }
                            }

                            if (walmartchk == null)
                            {

                                var Walmartval = JsonConvert.DeserializeObject<WalMartResult>(walmartobj);
                                if (Walmartval != null && Walmartval.items != null)
                                {
                                    for (int k = 0; k < Walmartval.items.Length; k++)
                                    {
                                        var imglists = new List<string>();
                                        var catlists = new List<string>();

                                        if (Walmartval.items[k].price != null)
                                        {
                                            for (int f = 0; f < Walmartval.items[k].images.Length; f++)
                                            {
                                                var img = Walmartval.items[k].images[f].url.ToString();

                                                imglists.Add(img);


                                            }
                                        }
                                        string jsonforimg = JsonConvert.SerializeObject(imglists);

                                        if (Walmartval.items[k].properties != null)
                                        {
                                            if (Walmartval.items[k].properties.categories != null)
                                            {
                                                for (int f = 0; f < Walmartval.items[k].properties.categories.Length; f++)
                                                {
                                                    var cat = Walmartval.items[k].properties.categories[f].ToString();

                                                    catlists.Add(cat);

                                                }
                                            }
                                        }
                                        string jsonforcat = JsonConvert.SerializeObject(catlists);

                                        var walMartApiResult = new WalMartApiResult();
                                        walMartApiResult.brand = Walmartval.items[k].brand;
                                        walMartApiResult.images = jsonforimg;
                                        if (Walmartval.items[k].properties != null)
                                        {
                                            if (Walmartval.items[k].properties.num_reviews != null)
                                            {
                                                walMartApiResult.numReviews = Convert.ToInt32(Walmartval.items[k].properties.num_reviews);
                                            }
                                            else
                                            {
                                                walMartApiResult.numReviews = 0;
                                            }
                                        }
                                        walMartApiResult.title = Walmartval.items[k].title;
                                        walMartApiResult.isMarketPlaceItem = Walmartval.items[k].isMarketPlaceItem;
                                        walMartApiResult.customerRating = Walmartval.items[k].customerRating;
                                        walMartApiResult.freeShipping = Walmartval.items[k].freeShipping;
                                        walMartApiResult.offerCount = Walmartval.items[k].offerCount;
                                        walMartApiResult.productType = Walmartval.items[k].productType;
                                        walMartApiResult.itemId = Walmartval.items[k].itemId;

                                        if (Walmartval.items[k].price != null)
                                        {
                                            walMartApiResult.price = Walmartval.items[k].price.amount.ToString();
                                        }
                                        else { walMartApiResult.price = ""; }
                                        walMartApiResult.categories = jsonforcat;
                                        walMartApiResult.InsertedDate = DateTime.Now;
                                        walMartApiResult.upc = upc;
                                        _db.WalMartApiResult.Add(walMartApiResult);
                                        _db.SaveChanges();
                                    }
                                }
                            }



                            //////////////////////////////////
                        }
                        else
                        {
                            ProductUpc ucpProduct = new ProductUpc()
                            {
                                Id = p,
                                Upc = upc,

                                ProductTitle = obj != null ? obj.ProductName : ""
                            };
                            //if (!string.IsNullOrEmpty(ucpProduct.ProductTitle))
                            list.Add(ucpProduct);


                            ////////////////////////////////////////////////////////////
                            string eggobj = "";
                            string walmartobj = "";
                            //var updatescrape = _dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();

                            eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                            var walmartchk = _db.WalMartApiResult.Where(x => x.upc == upc).FirstOrDefault();
                            var eggvalchk = _db.NewEggApiResult.Where(x => x.upc == upc).FirstOrDefault();

                            //////////////////////////////////////////////////////
                            ///
                            if (walmartchk == null)
                            {
                                var walmartokechk = true;
                                string reponsestringtok = "";
                                while (walmartokechk)
                                {


                                    var client7 = new RestClient("https://marketplace.walmartapis.com/v3/token");
                                    client7.Timeout = -1;
                                    var request = new RestRequest(Method.POST);
                                    request.AddHeader("Authorization", "Basic YzMwNDkyOTEtOGI2Mi00ZjE1LTkzMjctMTYwYTdhZjFhMGM5OkF3cUNoSFZEWGhqNEU3NHd0Nll6V1loakVBc0ZrNGZNcGNaWXJ1cTVNMjNpcTd4SnQ5WURsX1pyblZ4UERDUFhzUzdsWklNOEhTbV9pMnR2bVZ5ZjFB");
                                    request.AddHeader("WM_QOS.CORRELATION_ID", "464c1b48-3c66-4c8d-ad93-620af675cc0d");
                                    request.AddHeader("WM_SVC.NAME", "Token API");
                                    request.AddParameter("grant_type", "client_credentials");

                                    IRestResponse response = client7.Execute(request);
                                    if (response == null)
                                    {

                                    }
                                    else
                                    {
                                        walmartokechk = false;
                                        var reponsestring = response.Content;
                                        var outputResult = JsonConvert.DeserializeObject<WalmartToken>(reponsestring);

                                        reponsestringtok = outputResult.access_token;
                                    }


                                }
                                //////////////////
                                string walmarttoken = reponsestringtok;
                                var client1 = new RestClient("https://marketplace.walmartapis.com/v3/items/walmart/search?upc=" + upc + "");
                                client1.Timeout = -1;
                                var request1 = new RestRequest(Method.GET);
                                request1.AddHeader("WM_QOS.CORRELATION_ID", "1234hfvgtr");
                                request1.AddHeader("WM_SVC.NAME", "WM_SVC.NAME");
                                request1.AddHeader("WM_SVC.VERSION", "3.0.0");
                                request1.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                                request1.AddHeader("WM_SEC.ACCESS_TOKEN", walmarttoken);
                                request1.AddHeader("Accept", "application/json");
                                request1.AddHeader("Authorization", "Basic YzMwNDkyOTEtOGI2Mi00ZjE1LTkzMjctMTYwYTdhZjFhMGM5OkF3cUNoSFZEWGhqNEU3NHd0Nll6V1loakVBc0ZrNGZNcGNaWXJ1cTVNMjNpcTd4SnQ5WURsX1pyblZ4UERDUFhzUzdsWklNOEhTbV9pMnR2bVZ5ZjFB");


                                IRestResponse response1 = client1.Execute(request1);

                                var reponsestringwal = response1.Content;

                                walmartobj = reponsestringwal;
                            }


                            if (eggvalchk == null)
                            {
                                var client2 = new RestClient("https://newegg-data-scraper.p.rapidapi.com/search/" + upc + "");
                                client2.Timeout = -1;
                                var request2 = new RestRequest(Method.GET);
                                request2.AddHeader("searchQuery", upc);
                                request2.AddHeader("X-RapidAPI-Key", "810b58abc9msh80e87bea517e4a3p15c981jsnaaf1f895ad7a");
                                request2.AddHeader("X-RapidAPI-Host", "newegg-data-scraper.p.rapidapi.com");

                                IRestResponse response2 = client2.Execute(request2);

                                var reponsestringegg = response2.Content;
                                eggobj = reponsestringegg;
                            }

                            if (eggvalchk == null)
                            {
                                var eggval = JsonConvert.DeserializeObject<EggApi>(eggobj);
                                if (eggval != null)
                                {
                                    for (int i = 0; i < eggval.products.Length; i++)
                                    {
                                        NewEggApiResult newEgg = new NewEggApiResult();
                                        var egggvall = Regex.Replace(eggval.products[i].price.Trim(), @"\s+", "@").Split("@")[0];
                                        newEgg.price = egggvall;
                                        newEgg.Eggid = eggval.products[i].id;
                                        newEgg.title = eggval.products[i].title;
                                        newEgg.link = eggval.products[i].link;
                                        newEgg.image = eggval.products[i].image;
                                        newEgg.shipping = eggval.products[i].shipping;
                                        newEgg.InsertedDate = DateTime.Now;
                                        newEgg.upc = upc;
                                        _db.NewEggApiResult.Add(newEgg);
                                        _db.SaveChanges();
                                    }
                                }
                            }

                            if (walmartchk == null)
                            {

                                var Walmartval = JsonConvert.DeserializeObject<WalMartResult>(walmartobj);
                                if (Walmartval != null && Walmartval.items != null)
                                {
                                    for (int i = 0; i < Walmartval.items.Length; i++)
                                    {
                                        var imglists = new List<string>();
                                        var catlists = new List<string>();

                                        if (Walmartval.items[i].price != null)
                                        {
                                            for (int f = 0; f < Walmartval.items[i].images.Length; f++)
                                            {
                                                var img = Walmartval.items[i].images[f].url.ToString();

                                            }
                                        }
                                        string jsonforimg = JsonConvert.SerializeObject(imglists);

                                        if (Walmartval.items[i].properties != null)
                                        {
                                            if (Walmartval.items[i].properties.categories != null)
                                            {
                                                for (int f = 0; f < Walmartval.items[i].properties.categories.Length; f++)
                                                {
                                                    var cat = Walmartval.items[i].properties.categories[f].ToString();

                                                    catlists.Add(cat);

                                                }
                                            }
                                        }
                                        string jsonforcat = JsonConvert.SerializeObject(catlists);

                                        var walMartApiResult = new WalMartApiResult();
                                        walMartApiResult.brand = Walmartval.items[i].brand;
                                        walMartApiResult.images = jsonforimg;
                                        if (Walmartval.items[i].properties != null)
                                        {
                                            if (Walmartval.items[i].properties.num_reviews != null)
                                            {
                                                walMartApiResult.numReviews = Convert.ToInt32(Walmartval.items[i].properties.num_reviews);
                                            }
                                            else
                                            {
                                                walMartApiResult.numReviews = 0;
                                            }
                                        }
                                        walMartApiResult.title = Walmartval.items[i].title;
                                        walMartApiResult.isMarketPlaceItem = Walmartval.items[i].isMarketPlaceItem;
                                        walMartApiResult.customerRating = Walmartval.items[i].customerRating;
                                        walMartApiResult.freeShipping = Walmartval.items[i].freeShipping;
                                        walMartApiResult.offerCount = Walmartval.items[i].offerCount;
                                        walMartApiResult.productType = Walmartval.items[i].productType;
                                        walMartApiResult.itemId = Walmartval.items[i].itemId;

                                        if (Walmartval.items[i].price != null)
                                        {
                                            walMartApiResult.price = Walmartval.items[i].price.amount.ToString();
                                        }
                                        else { walMartApiResult.price = ""; }
                                        walMartApiResult.categories = jsonforcat;
                                        walMartApiResult.InsertedDate = DateTime.Now;
                                        walMartApiResult.upc = upc;
                                        _db.WalMartApiResult.Add(walMartApiResult);
                                        _db.SaveChanges();
                                    }
                                }
                            }
                            ////////////////////////////////////////////////////////////



                        }

                    }
                    catch (Exception e)
                    {

                        //return partialview("_upcslistmapping",upcs);
                    }
                    p++;
                }
            }
            return list;

        }

        List<Task<string>> scrapedetaillist = new List<Task<string>>();
        public String CalculateMarketStaticsMinMaxAver(ApplicationDbContext _db, string upc, string uniquesheetid, bool outliersShouldApply = true, bool showExcluded = false, string condition = "Used", int? selectedSelect = null, int scrapingMod = 1, string startDate = null, string endDate = null, double LowerBound = 50, double UpperBound = 50, bool WithShipping = true)
        {
            string PriceAverage_Used = "";
            ViewBag.LowerBound = LowerBound;
            ViewBag.UpperBound = UpperBound;

            var upccategory = "";
            var categsires = new CategorySpecifics();
            try
            {
                var productsList = new List<ScrappedProductDetail>();
                var NewproductsList = new List<ScrappedProductDetail>();


                var productsListAll = new List<ScrappedProductDetail>();

                if (scrapingMod == 1)
                {
                    //productsListAll = _db.ScrappedProductDetail.AsQueryable().Where(x => x.Upc == upc).ToList();

                    productsListAll = _db.ScrappedProductDetail
                                      .FromSqlRaw("SELECT * FROM dbo.ScrappedProductDetail").Where(b => b.Upc == upc)
                                       .ToList();

                    //if (productsListAll.Count == 0)
                    //{

                    //    productsListAll = GetScrappedListOfProducts(_db, upc);
                    //}
                    //var productsListAll12 = _db.ScrappedProductDetail.AsQueryable().Where(x => x.Upc == upc).ToList();
                    var productsListAll12 = _db.ScrappedProductDetail
                                         .FromSqlRaw("SELECT * FROM dbo.ScrappedProductDetail").Where(b => b.Upc == upc)
                                          .ToList();
                    ///baker
                    //UPCScrapedData obj = _db.UPCScrapedData.AsQueryable().Where(x => x.UPC == upc).FirstOrDefault();
                    UPCScrapedData obj = _db.UPCScrapedData
                                         .FromSqlRaw("SELECT * FROM dbo.UPCScrapedData").Where(b => b.UPC == upc)
                                          .FirstOrDefault();


                    if (obj != null)
                    {
                        upccategory = _db.UPCScrapedData.Where(b => b.UPC == upc).Select(x => x.Category).FirstOrDefault();
                        //categsires = _db.CategorySpecifics.AsQueryable().Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                        categsires = _db.CategorySpecifics
                                         .FromSqlRaw("SELECT * FROM dbo.CategorySpecifics").Where(b => b.EbayCategoryID == obj.CategoryID)
                                          .FirstOrDefault();
                        //var listofnegativewordsgeneral = _db.NegativeWordScrapData.AsQueryable().Where(x => x.TypeOfWord == "general").ToList();
                        var listofnegativewordsgeneral = _db.NegativeWordScrapData
                                        .FromSqlRaw("SELECT * FROM dbo.NegativeWordScrapData").Where(b => b.TypeOfWord == "general")
                                         .ToList();
                        var listofnegativewordscategory = new List<NegativeWordScrapData>();
                        if (categsires == null)
                        {
                            //listofnegativewordscategory = _db.NegativeWordScrapData.AsQueryable().Where(x => x.TypeOfWord == obj.Category).ToList();
                            listofnegativewordscategory = _db.NegativeWordScrapData
                                        .FromSqlRaw("SELECT * FROM dbo.NegativeWordScrapData").Where(b => b.TypeOfWord == obj.Category)
                                         .ToList();
                        }
                        else
                        {
                            //listofnegativewordscategory = _db.NegativeWordScrapData.AsQueryable().Where(x => x.TypeOfWord == categsires.InternalCategory).ToList();
                            listofnegativewordscategory = _db.NegativeWordScrapData
                                        .FromSqlRaw("SELECT * FROM dbo.NegativeWordScrapData").Where(b => b.TypeOfWord == categsires.InternalCategory)
                                         .ToList();
                        }



                        foreach (var negwordg in listofnegativewordsgeneral)
                        {
                            var negtive = negwordg.NegativeWord.ToLower();

                            foreach (var item in productsListAll.ToList())
                            {
                                var ok = item.Title.ToLower().Contains(negtive);
                                if (ok)
                                {
                                    productsListAll.Remove(item);

                                }
                            }
                        }
                        if (listofnegativewordscategory.Count > 0)
                        {
                            foreach (var negwordgi in listofnegativewordscategory)
                            {
                                var negtolower = negwordgi.NegativeWord.ToLower();

                                foreach (var item in productsListAll.ToList())
                                {
                                    var ok = item.Title.ToLower().Contains(negtolower);
                                    if (ok)
                                    {
                                        productsListAll.Remove(item);

                                    }
                                }
                            }

                        }
                    }



                    if (!(productsListAll.Count > 0))
                    {
                        productsListAll = productsListAll12;
                    }

                    ///baker

                }
                /////get ebay sold data

                List<GetItemsConditions> ourebaysale = new List<GetItemsConditions>();
                var ebayData = _db.GetItemsConditions.FromSqlRaw("SP_GET_LAST_SOLD_DATA_ON_CONDITION @p0", parameters: new object[] { upc }).ToList();


                //if (ebayData != null && ebayData.Count > 0)
                //{
                //    var GetDataSorted = ebayData.GroupBy(x => new { x.Condition }).ToList();
                //    foreach (var item in GetDataSorted)
                //    {

                //        var Result = ebayData.Where(x => x.Condition == item.Key.Condition.ToString()).FirstOrDefault();

                //        GetItemsConditions Obj = new GetItemsConditions();
                //        Obj.SalePrice = Result.SalePrice;
                //        Obj.Condition = Result.Condition;
                //        Obj.SaleDate = Result.SaleDate;

                //        ourebaysale.Add(Obj);
                //    }

                //}

                var bsetting = _db.SettingsBuyingToll.FirstOrDefault();

                var ourebaysalenew = new GetItemsConditions();
                var ourebaysaleused = new GetItemsConditions();
                var currentdate = DateTime.Now.Date;
                ourebaysaleused = ebayData.Where(x => (x.Condition != "New" && x.Condition != "Brand New")).FirstOrDefault();
                if (ourebaysaleused != null)
                {

                    int noofdayforuse = (currentdate - ourebaysaleused.SaleDate.Date).Days;
                    if (noofdayforuse < bsetting.NoOfDays)
                    {
                        ourebaysaleused = ebayData.Where(x => (x.Condition != "New" && x.Condition != "Brand New")).FirstOrDefault();
                    }
                    else
                    {
                        ourebaysaleused = null;
                    }

                }
                ourebaysalenew = ebayData.Where(x => (x.Condition == "New" || x.Condition == "Brand New")).FirstOrDefault();
                if (ourebaysalenew != null)
                {
                    int noofdayfornew = (currentdate - ourebaysalenew.SaleDate.Date).Days;
                    if (noofdayfornew < bsetting.NoOfDays)
                    {
                        ourebaysalenew = ebayData.Where(x => (x.Condition == "New" || x.Condition == "Brand New")).FirstOrDefault();
                    }
                    else
                    {
                        ourebaysalenew = null;
                    }
                }
                //////////////
                List<ScrappedProductDetail> productsListVaildTotalPrices = new List<ScrappedProductDetail>();

                List<ScrappedProductDetail> _new, _used, newOther = new List<ScrappedProductDetail>();






                /// productsListAll = ApplyOutlier(_db, productsListAll, LowerBound, UpperBound, showExcluded, WithShipping);
                var result = _db.Users_Settings.AsQueryable().Where(c => c.UserId == UserId).FirstOrDefault();

                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();

                var priceAverageAll1 = 0.00;
                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in productsListAll)
                    {

                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    var priceAverage = sum / productsListAll.Count;
                    priceAverage = Math.Round(priceAverage, 2);

                    var priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);

                    var priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);


                    priceAverageAll1 = ((priceUpperBound + priceLowerBound) / 2);
                    priceAverageAll1 = priceAverage;


                    foreach (var item in productsListAll)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                        {
                            if ((double.Parse(item.TotalPrice.Split('$')[1]) >= priceLowerBound && double.Parse(item.TotalPrice.Split('$')[1]) <= priceUpperBound))
                            {

                                listFiltered.Add(item);
                            }


                        }
                    }

                    var afterfilteravg = listFiltered.Sum(x => double.Parse(x.TotalPrice.Split('$')[1]));
                    priceAverageAll1 = afterfilteravg / listFiltered.Count;
                }

                productsListAll = listFiltered;
                /////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                if (productsListAll.Count > 0)
                {


                    ////////1
                    //if (bsetting.PrimaryPref == "New")
                    //{
                    //    productsListAll = productsListAll.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                    //}
                    //else if (bsetting.PrimaryPref == "Used")
                    //{
                    //    productsListAll = productsListAll.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)") && x.Upc == upc).ToList();
                    //}
                    //else if (bsetting.PrimaryPref == "All")
                    //{

                    //}
                    ////////2
                    //if (productsListAll.Count == 0)
                    //{
                    //    if (bsetting.SecondaryPref == "New")
                    //    {
                    //        productsListAll = productsListAll.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                    //    }
                    //    else if (bsetting.SecondaryPref == "Used")
                    //    {
                    //        productsListAll = productsListAll.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)") && x.Upc == upc).ToList();
                    //    }
                    //    else if (bsetting.SecondaryPref == "All")
                    //    {

                    //    }
                    //}
                    ////////3
                    //if (productsListAll.Count == 0)
                    //{
                    //    if (bsetting.TertiaryPref == "New")
                    //    {
                    //        productsListAll = productsListAll.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                    //    }
                    //    else if (bsetting.TertiaryPref == "Used")
                    //    {
                    //        productsListAll = productsListAll.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)") && x.Upc == upc).ToList();
                    //    }
                    //    else if (bsetting.TertiaryPref == "All")
                    //    {

                    //    }
                    //}



                    foreach (var item in productsListAll)
                    {

                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to") && !string.IsNullOrEmpty(item.SoldDate))
                        {
                            productsListVaildTotalPrices.Add(item);
                        }



                    }
                    ///for video game cateogory
                    if (upccategory == "Video Games")
                    {
                        _new = productsListVaildTotalPrices.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                        if (_new.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(_new, LowerBound, UpperBound, showExcluded, "New", WithShipping);
                            ///
                            var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                            var countoused = NewproductsList.Count();
                            var avg = sumofused / countoused;
                            if (ourebaysalenew != null)
                            {
                                if (avg > ourebaysalenew.SalePrice)
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + ourebaysalenew.SalePrice.ToString();
                                }
                            }
                            else
                            {
                                PriceAverage_Used = '$' + avg.ToString();
                            }
                            //
                            //PriceAverage_Used = '$' + priceAverageUsed.ToString();

                        }
                    }


                    //////1
                    ///
                    if (PriceAverage_Used == "")
                    {
                        if (bsetting.PrimaryPref == "New")
                        {
                            _new = productsListVaildTotalPrices.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                            if (_new.Count > 0)
                            {
                                NewproductsList = ConditionApplyOutlier(_new, LowerBound, UpperBound, showExcluded, "New", WithShipping);
                                ///
                                var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                                var countoused = NewproductsList.Count();
                                var avg = sumofused / countoused;
                                if (ourebaysalenew != null)
                                {
                                    if (avg > ourebaysalenew.SalePrice)
                                    {
                                        PriceAverage_Used = '$' + avg.ToString();
                                    }
                                    else
                                    {
                                        PriceAverage_Used = '$' + ourebaysalenew.SalePrice.ToString();
                                    }
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }
                                //
                                //PriceAverage_Used = '$' + priceAverageUsed.ToString();

                            }
                        }
                        else if (bsetting.PrimaryPref == "Used")
                        {
                            _used = productsListVaildTotalPrices.Where(x => (x.Condition != "New" && x.Condition != "Brand New") && x.Upc == upc).ToList();
                            if (_used.Count > 0)
                            {
                                NewproductsList = ConditionApplyOutlier(_used, LowerBound, UpperBound, showExcluded, "Used", WithShipping);
                                ///
                                var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                                var countoused = NewproductsList.Count();
                                var avg = sumofused / countoused;
                                if (ourebaysaleused != null)
                                {
                                    if (avg > ourebaysaleused.SalePrice)
                                    {
                                        PriceAverage_Used = '$' + avg.ToString();
                                    }
                                    else
                                    {
                                        PriceAverage_Used = '$' + ourebaysaleused.SalePrice.ToString();
                                    }
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }
                                //
                                // PriceAverage_Used = '$' + priceAverageUsed.ToString();
                                /////////
                                //var updatesell = _db.BuyingToolExcelDetails
                                //            .FromSqlRaw("SELECT * FROM dbo.BuyingToolExcelDetails").Where(b => b.UPC == upc && b.UniqueBTId == uniquesheetid)
                                //             .FirstOrDefault();

                                //updatesell.Sell = PriceAverage_Used;
                                //_db.SaveChanges();

                            }
                        }
                        else if (bsetting.PrimaryPref == "All")
                        {
                            PriceAverage_Used = '$' + priceAverageAll1.ToString();
                        }

                    }
                    //////2
                    if (PriceAverage_Used == "")
                    {
                        if (bsetting.SecondaryPref == "New")
                        {
                            _new = productsListVaildTotalPrices.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                            if (_new.Count > 0)
                            {
                                NewproductsList = ConditionApplyOutlier(_new, LowerBound, UpperBound, showExcluded, "New", WithShipping);
                                ///
                                var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                                var countoused = NewproductsList.Count();
                                var avg = sumofused / countoused;
                                if (ourebaysalenew != null)
                                {
                                    if (avg > ourebaysalenew.SalePrice)
                                    {
                                        PriceAverage_Used = '$' + avg.ToString();
                                    }
                                    else
                                    {
                                        PriceAverage_Used = '$' + ourebaysalenew.SalePrice.ToString();
                                    }
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }                            //
                                //PriceAverage_Used = '$' + priceAverageUsed.ToString();

                            }
                        }
                        else if (bsetting.SecondaryPref == "Used")
                        {
                            _used = productsListVaildTotalPrices.Where(x => (x.Condition != "New" && x.Condition != "Brand New") && x.Upc == upc).ToList();
                            if (_used.Count > 0)
                            {
                                NewproductsList = ConditionApplyOutlier(_used, LowerBound, UpperBound, showExcluded, "Used", WithShipping);
                                ///
                                var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                                var countoused = NewproductsList.Count();
                                var avg = sumofused / countoused;
                                if (ourebaysaleused != null)
                                {
                                    if (avg > ourebaysaleused.SalePrice)
                                    {
                                        PriceAverage_Used = '$' + avg.ToString();
                                    }
                                    else
                                    {
                                        PriceAverage_Used = '$' + ourebaysaleused.SalePrice.ToString();
                                    }
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }                            //
                                // PriceAverage_Used = '$' + priceAverageUsed.ToString();

                            }
                        }
                        else if (bsetting.SecondaryPref == "All")
                        {
                            PriceAverage_Used = '$' + priceAverageAll1.ToString();
                            //////////////
                            //var updatesell = _db.BuyingToolExcelDetails
                            //            .FromSqlRaw("SELECT * FROM dbo.BuyingToolExcelDetails").Where(b => b.UPC == upc && b.UniqueBTId == uniquesheetid)
                            //             .FirstOrDefault();

                            //updatesell.Sell = PriceAverage_Used;
                            //_db.SaveChanges();
                        }
                    }
                    //////3
                    if (PriceAverage_Used == "")
                    {
                        if (bsetting.TertiaryPref == "New")
                        {
                            _new = productsListVaildTotalPrices.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                            if (_new.Count > 0)
                            {
                                NewproductsList = ConditionApplyOutlier(_new, LowerBound, UpperBound, showExcluded, "New", WithShipping);
                                ///
                                var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                                var countoused = NewproductsList.Count();
                                var avg = sumofused / countoused;
                                if (ourebaysalenew != null)
                                {
                                    if (avg > ourebaysalenew.SalePrice)
                                    {
                                        PriceAverage_Used = '$' + avg.ToString();
                                    }
                                    else
                                    {
                                        PriceAverage_Used = '$' + ourebaysalenew.SalePrice.ToString();
                                    }
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }                                //
                                // PriceAverage_Used = '$' + priceAverageUsed.ToString();

                            }
                        }
                        else if (bsetting.TertiaryPref == "Used")
                        {
                            _used = productsListVaildTotalPrices.Where(x => (x.Condition != "New" && x.Condition != "Brand New") && x.Upc == upc).ToList();
                            if (_used.Count > 0)
                            {
                                NewproductsList = ConditionApplyOutlier(_used, LowerBound, UpperBound, showExcluded, "Used", WithShipping);
                                ///
                                var sumofused = NewproductsList.Select(x => double.Parse(x.TotalPrice.Split('$')[1])).Sum();
                                var countoused = NewproductsList.Count();
                                var avg = sumofused / countoused;
                                if (ourebaysaleused != null)
                                {
                                    if (avg > ourebaysaleused.SalePrice)
                                    {
                                        PriceAverage_Used = '$' + avg.ToString();
                                    }
                                    else
                                    {
                                        PriceAverage_Used = '$' + ourebaysaleused.SalePrice.ToString();
                                    }
                                }
                                else
                                {
                                    PriceAverage_Used = '$' + avg.ToString();
                                }                                //
                                //PriceAverage_Used = '$' + priceAverageUsed.ToString();

                            }
                        }
                        else if (bsetting.TertiaryPref == "All")
                        {
                            PriceAverage_Used = '$' + priceAverageAll1.ToString();
                        }
                    }

                    ////////////
                    var updatesell = _db.BuyingToolExcelDetails
                                .FromSqlRaw("SELECT * FROM dbo.BuyingToolExcelDetails").Where(b => b.UPC == upc && b.UniqueBTId == uniquesheetid)
                                 .FirstOrDefault();

                    updatesell.Sell = PriceAverage_Used;
                    _db.SaveChanges();

                }



                return PriceAverage_Used;


            }

            catch (Exception e)
            {
                return "";
            }

        }


        List<ScrappedProductDetail> ApplyOutlier(ApplicationDbContext _db, List<ScrappedProductDetail> list, double LowerBound, double UpperBound, bool showExcluded = false, bool WithShipping = true)
        {
            try
            {

                //UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = _db.Users_Settings.AsQueryable().Where(c => c.UserId == UserId).FirstOrDefault();

                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();


                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {

                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    var priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);

                    var priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);

                    var priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);


                    priceAverageAll = ((priceUpperBound + priceLowerBound) / 2);


                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                        {
                            if ((double.Parse(item.TotalPrice.Split('$')[1]) >= priceLowerBound && double.Parse(item.TotalPrice.Split('$')[1]) <= priceUpperBound))
                            {

                                listFiltered.Add(item);
                            }


                        }
                    }


                }



                return listFiltered;
            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }

        List<ScrappedProductDetail> ConditionApplyOutlier(List<ScrappedProductDetail> list, double LowerBound, double UpperBound, bool showExcluded = false, string Condition = "Used", bool WithShipping = true)
        {
            try
            {
                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();




                double sum = 0;
                var Count = 0;

                foreach (var item in list)
                {
                    if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                        sum += double.Parse(item.TotalPrice.Split('$')[1]);
                    Count = Count + 1;
                }
                var a = Count;


                priceAverageUsed = sum / list.Count;
                priceAverageUsed = Math.Round(priceAverageUsed, 2);
                // priceUpperBoundUsed = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                //priceLowerBoundUsed = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);





                foreach (var item in list)
                {
                    listFiltered.Add(item);
                }



                return listFiltered;



            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }


        List<ScrappedProductDetail> GetScrappedListOfProducts(ApplicationDbContext _db, string upc, int scrapingMod = 1, string orderPrices = "")
        {
            try
            {
                string key = "c2f1512745b1ea789c1048dc927484f9";
                //string key = "57cf05b11e86e7d42096bcd371a2a639";
                string source = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_sadis=1000&_fspt=1";
                //string source = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_fspt=1";
                string sourceListing = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&LH_PrefLoc=1&_ipg=400&LH_All=1";
                string Url = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={source}";
                string listingUrl = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={sourceListing}";
                // string str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                string str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(str);
                var resultsCount = doc.DocumentNode.SelectNodes("//h1[@class=\"srp-controls__count-heading\"]");
                List<ScrappedProductDetail> list = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetailListing> list_listing = new List<ScrappedProductDetailListing>();
                List<ScrappedProductDetailListing> listFiltered_listing = new List<ScrappedProductDetailListing>();
                HtmlNode totalCount = null;
                if (resultsCount != null)
                {
                    foreach (var node in resultsCount)
                    {
                        totalCount = node.SelectSingleNode(".//span[@class='BOLD']"); //That will get the first <h2> node
                        break;
                    }

                    var resultStringTotal = string.Join("", totalCount.InnerText.ToCharArray().Where(Char.IsDigit));
                    int totalProductsCount = int.Parse(resultStringTotal);
                    if (totalProductsCount > 60)
                    {
                        totalProductsCount = 60;
                    }
                    //int totalProductsCount = int.Parse(totalCount.InnerText.Replace(",", ""));
                    int i = 1;
                    while (totalProductsCount > 0)
                    {
                        string _source = $"{source}&_pgn=" + i;
                        Url = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={_source}";
                        string _sourceListing = $"{sourceListing}&_pgn=" + i;
                        listingUrl = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={_sourceListing}";
                        str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                        doc = new HtmlDocument();
                        doc.LoadHtml(str);
                        var productsList = doc.DocumentNode.SelectNodes("//li[contains(@class,'s-item s-item__pl-on-bottom') or contains(@class,'s-item__etrs-text') or contains(@class,'s-item s-item__pl-on-bottom s-item__before-answer')]");
                        if (productsList == null)
                        {
                            return new List<ScrappedProductDetail>();
                        }
                        else
                        {
                            foreach (var item in productsList)
                            {
                                var heading = item.SelectSingleNode(".//a[@class='s-item__link']");
                                var headingLink = item.SelectSingleNode(".//a[@class='s-item__link']");
                                var imageLink = item.SelectSingleNode(".//img[@class='s-item__image-img']");
                                var price = item.SelectSingleNode(".//span[@class='s-item__price']");
                                var shippingPrice = item.SelectSingleNode(".//span[@class='s-item__shipping s-item__logisticsCost']");
                                var condition = item.SelectSingleNode(".//span[@class='SECONDARY_INFO']");
                                var soldDate = item.SelectSingleNode(".//span[@class='POSITIVE']");
                                var sellerStatus = item.SelectSingleNode(".//span[@class='s-item__etrs']");
                                var sponsored_data = item.SelectNodes(".//div[@class='s-item__detail s-item__detail--primary']");
                                var sponsored = item.SelectSingleNode(".//div[@class='s-item__detail s-item__detail--primary']");
                                //foreach (var sp in sponsored_data)
                                //{
                                //    sponsored = sp;
                                //}
                                if (scrapingMod == 1)
                                {
                                    ScrappedProductDetail detail = new ScrappedProductDetail()
                                    {
                                        Upc = upc,
                                        Title = heading != null ? heading.InnerText.Replace("Opens in a new window or tab", "") : "", // to replace the specific text with blank : "",
                                        TitleLink = headingLink != null ? headingLink.GetAttributeValue("href", null) + "," + source + "," + sourceListing : "",
                                        ImageLink = imageLink != null ? imageLink.GetAttributeValue("src", null) : "",
                                        Price = price != null ? price.InnerText : "",
                                        ShippingPrice = shippingPrice != null ? shippingPrice.InnerText.Split(' ')[0] : "",
                                        Condition = condition != null ? condition.InnerText : "",
                                        SoldDate = soldDate != null ? soldDate.InnerText : "",
                                        SellerStatus = sellerStatus != null ? sellerStatus.InnerText : "",
                                        UpdatedDateTime = DateTime.Now.ToString(),
                                        ScrapppedDateTime = DateTime.Now.ToString(),
                                    };
                                    if (detail.SellerStatus.Contains("Top"))
                                    {
                                        detail.SellerStatus = "Top Rated Seller";
                                    }
                                    if (detail.ShippingPrice != "Free" && detail.ShippingPrice != "Shipping" && detail.ShippingPrice != "" && !detail.Price.Contains("to"))
                                    {
                                        double totalPrice = double.Parse(detail.Price.Substring(1, detail.Price.Length - 2)) + double.Parse(detail.ShippingPrice.Substring(2, detail.ShippingPrice.Length - 2));
                                        detail.TotalPrice = '$' + String.Format("{0:0.00}", totalPrice);
                                    }
                                    else
                                    {
                                        if (!detail.Price.Contains("to"))
                                        {
                                            detail.TotalPrice = detail.Price;
                                        }
                                        else
                                        {
                                            int zeroprice = 0;
                                            detail.TotalPrice = '$' + String.Format("{0:0.00}", zeroprice);
                                        }
                                    }
                                    //if (!string.IsNullOrEmpty(detail.SoldDate))
                                    //{
                                    //dbContext.ScrappedProductDetail.Add(detail);
                                    //dbContext.SaveChanges();
                                    // if (!sponsored.InnerText.Contains("Sponsored"))
                                    // {
                                    list.Add(detail);
                                    //}
                                    //}

                                }
                                else
                                {
                                    ScrappedProductDetailListing detail = new ScrappedProductDetailListing()
                                    {
                                        Upc = upc,
                                        Title = heading != null ? heading.InnerText.Replace("Opens in a new window or tab", "") : "", // to replace the specific text with blank : "",
                                        TitleLink = headingLink != null ? headingLink.GetAttributeValue("href", null) + "," + source + "," + listingUrl : "",
                                        ImageLink = imageLink != null ? imageLink.GetAttributeValue("src", null) : "",
                                        Price = price != null ? price.InnerText : "",
                                        ShippingPrice = shippingPrice != null ? shippingPrice.InnerText.Split(' ')[0] : "",
                                        Condition = condition != null ? condition.InnerText : "",
                                        SoldDate = soldDate != null ? soldDate.InnerText : "",
                                        SellerStatus = sellerStatus != null ? sellerStatus.InnerText : "",
                                        UpdatedDateTime = DateTime.Now.ToString(),
                                        ScrappedDateTime = DateTime.Now.ToString(),

                                    };
                                    if (detail.SellerStatus.Contains("Top"))
                                    {
                                        detail.SellerStatus = "Top Rated Seller";
                                    }
                                    if (detail.ShippingPrice != "Free" && detail.ShippingPrice != "Shipping" && detail.ShippingPrice != "" && !detail.Price.Contains("to"))
                                    {
                                        double totalPrice = double.Parse(detail.Price.Substring(1, detail.Price.Length - 2)) + double.Parse(detail.ShippingPrice.Substring(2, detail.ShippingPrice.Length - 2));
                                        detail.TotalPrice = '$' + String.Format("{0:0.00}", totalPrice);
                                    }
                                    else
                                    {
                                        //if (!detail.Price.Contains("to"))
                                        detail.TotalPrice = detail.Price;
                                    }
                                    //if (!string.IsNullOrEmpty(detail.SoldDate))
                                    //{
                                    //dbContext.ScrappedProductDetail.Add(detail);
                                    //dbContext.SaveChanges();
                                    list_listing.Add(detail);
                                    //}

                                }

                            }
                        }

                        totalProductsCount = totalProductsCount - 60;
                        i++;
                    }
                }
                if (scrapingMod == 1)
                {
                    List<ScrappedProductDetail> list_DB = _db.ScrappedProductDetail.AsQueryable().Where(x => x.Upc == upc && !string.IsNullOrEmpty(x.SoldDate)).ToList();
                    list.RemoveAt(0);
                    if (list_DB != null && list_DB.Count > 0)
                    {
                        DateTime maxDate = list_DB.Max(i => DateTime.Parse(i.SoldDate.Split("Sold")[1].Trim()));
                        foreach (var item in list)
                        {
                            if (!string.IsNullOrEmpty(item.SoldDate))
                            {
                                DateTime myDate = DateTime.Parse(item.SoldDate.Split("Sold")[1].Trim());
                                if (myDate > maxDate)
                                {
                                    item.ScrapppedDateTime = DateTime.Now.ToString();
                                    _db.ScrappedProductDetail.Add(item);
                                    _db.SaveChanges();
                                }
                            }
                            //else
                            //{

                            //    dbContext.ScrappedProductDetail.Add(item);
                            //    dbContext.SaveChanges();
                            //}
                            listFiltered.Add(item);
                        }
                    }
                    else
                    {

                        DataTable tbl = new DataTable();
                        //tbl.Columns.Add(new DataColumn("ID", typeof(Int32)));
                        tbl.Columns.Add(new DataColumn("Title", typeof(string)));
                        tbl.Columns.Add(new DataColumn("Upc", typeof(string)));
                        tbl.Columns.Add(new DataColumn("Price", typeof(string)));
                        tbl.Columns.Add(new DataColumn("Location", typeof(string)));
                        tbl.Columns.Add(new DataColumn("ProductReviewsCount", typeof(string)));
                        tbl.Columns.Add(new DataColumn("SoldDate", typeof(string)));
                        tbl.Columns.Add(new DataColumn("ShippingPrice", typeof(string)));
                        tbl.Columns.Add(new DataColumn("TotalPrice", typeof(string)));
                        tbl.Columns.Add(new DataColumn("SellerStatus", typeof(string)));
                        tbl.Columns.Add(new DataColumn("Condition", typeof(string)));
                        tbl.Columns.Add(new DataColumn("TitleLink", typeof(string)));
                        tbl.Columns.Add(new DataColumn("ScheduleInterval", typeof(string)));
                        tbl.Columns.Add(new DataColumn("ImageLink", typeof(string)));
                        tbl.Columns.Add(new DataColumn("UpdatedDateTime", typeof(string)));
                        tbl.Columns.Add(new DataColumn("ScrapppedDateTime", typeof(string)));

                        foreach (var item in list)
                        {
                            DataRow dr = tbl.NewRow();
                            dr["Title"] = item.Title;
                            dr["Upc"] = item.Upc;
                            dr["Price"] = item.Price;
                            dr["Location"] = item.Location;
                            dr["ProductReviewsCount"] = item.ProductReviewsCount;
                            dr["SoldDate"] = item.SoldDate;
                            dr["ShippingPrice"] = item.ShippingPrice;
                            dr["TotalPrice"] = item.TotalPrice;
                            dr["SellerStatus"] = item.SellerStatus;
                            dr["Condition"] = item.Condition;
                            dr["TitleLink"] = item.TitleLink;
                            dr["ScheduleInterval"] = item.ScheduleInterval;
                            dr["ImageLink"] = item.ImageLink;
                            dr["UpdatedDateTime"] = item.UpdatedDateTime;
                            dr["ScrapppedDateTime"] = DateTime.Now.ToString();


                            tbl.Rows.Add(dr);
                            //item.ScrapppedDateTime = DateTime.Now.ToString();
                            //_db.ScrappedProductDetail.Add(item);
                            //_db.SaveChanges();
                            listFiltered.Add(item);
                        }

                        ///
                        string connection = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                        SqlConnection con = new SqlConnection(connection);
                        //create object of SqlBulkCopy which help to insert  
                        SqlBulkCopy objbulk = new SqlBulkCopy(con);

                        //assign Destination table name  
                        objbulk.DestinationTableName = "ScrappedProductDetail";

                        ///
                        objbulk.ColumnMappings.Add("Title", "Title");
                        objbulk.ColumnMappings.Add("Upc", "Upc");
                        objbulk.ColumnMappings.Add("Price", "Price");
                        objbulk.ColumnMappings.Add("Location", "Location");
                        objbulk.ColumnMappings.Add("ProductReviewsCount", "ProductReviewsCount");
                        objbulk.ColumnMappings.Add("SoldDate", "SoldDate");
                        objbulk.ColumnMappings.Add("ShippingPrice", "ShippingPrice");
                        objbulk.ColumnMappings.Add("TotalPrice", "TotalPrice");
                        objbulk.ColumnMappings.Add("SellerStatus", "SellerStatus");
                        objbulk.ColumnMappings.Add("Condition", "Condition");
                        objbulk.ColumnMappings.Add("TitleLink", "TitleLink");
                        objbulk.ColumnMappings.Add("ScheduleInterval", "ScheduleInterval");
                        objbulk.ColumnMappings.Add("ImageLink", "ImageLink");
                        objbulk.ColumnMappings.Add("UpdatedDateTime", "UpdatedDateTime");
                        objbulk.ColumnMappings.Add("ScrapppedDateTime", "ScrapppedDateTime");

                        con.Open();
                        //insert bulk Records into DataBase.  
                        objbulk.WriteToServer(tbl);
                        con.Close();



                    }
                }
                else
                {
                    List<ScrappedProductDetailListing> list_DB = _db.ScrappedProductDetailListing.AsQueryable().Where(x => x.Upc == upc).ToList();
                    list_listing.RemoveAt(0);
                    if (list_DB != null && list_DB.Count > 0)
                    {
                        foreach (var item in list_listing)
                        {
                            if (!string.IsNullOrEmpty(item.SoldDate))
                            {
                                DateTime myDate = DateTime.Parse(item.SoldDate.Split("Sold")[1].Trim());
                                DateTime maxDate = list_DB.Max(i => DateTime.Parse(i.SoldDate.Split("Sold")[1].Trim()));

                                if (myDate > maxDate)
                                {
                                    item.ScrappedDateTime = DateTime.Now.ToString();
                                    _db.ScrappedProductDetailListing.Add(item);
                                    _db.SaveChanges();
                                }
                            }
                            //else
                            //{

                            //    dbContext.ScrappedProductDetailListing.Add(item);
                            //    dbContext.SaveChanges();
                            //}
                            listFiltered_listing.Add(item);
                        }
                    }
                    else
                    {
                        foreach (var item in list_listing)
                        {
                            item.UpdatedDateTime = DateTime.Now.ToString();
                            _db.ScrappedProductDetailListing.Add(item);
                            _db.SaveChanges();
                            listFiltered_listing.Add(item);
                        }
                    }
                }

                ApiLogs("WebScrapping/GetScrappedListOfProducts", "Success GetScrappedListOfProducts", true);
                if (scrapingMod == 1)
                {
                    listFiltered = _db.ScrappedProductDetail.AsQueryable().Where(x => x.Upc == upc).ToList();
                    foreach (var item in listFiltered)
                    {
                        item.ScrapppedDateTime = DateTime.Now.ToString();
                        _db.SaveChanges();
                        break;
                    }
                    return listFiltered;
                }
                else
                {
                    var listing = _db.ScrappedProductDetailListing.AsQueryable().Where(x => x.Upc == upc).ToList();
                    foreach (var item in listing)
                    {
                        item.ScrappedDateTime = DateTime.Now.ToString();
                        _db.SaveChanges();
                        break;
                    }
                    listFiltered = listing.Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval,
                        ScrapppedDateTime = x.ScrappedDateTime
                    }).ToList();

                    return listFiltered;
                }
            }
            catch (Exception e)
            {
                ApiLogs("WebScrapping/GetScrappedListOfProducts", e.Message, false);
                return new List<ScrappedProductDetail>();
            }
        }
        ///////End Scrapin

        public async Task CalculateAndDownlaodExcel(string fileid)
        {


            await Task.Run(() =>
            {
                try
                {
                    List<USPSFirstClass> firstClasses = new List<USPSFirstClass>()
                    {
                        new USPSFirstClass { Weight = "1", Price = "$3.48" },
                        new USPSFirstClass { Weight = "2", Price = "$3.48" },
                        new USPSFirstClass { Weight = "3", Price = "$3.48" },
                        new USPSFirstClass { Weight = "4", Price = "$3.48" },
                        new USPSFirstClass { Weight = "5", Price = "$3.87" },
                        new USPSFirstClass { Weight = "6", Price = "$3.87" },
                        new USPSFirstClass { Weight = "7", Price = "$3.87" },
                        new USPSFirstClass { Weight = "8", Price = "$3.87" },
                        new USPSFirstClass { Weight = "9", Price = "$4.50" },
                        new USPSFirstClass { Weight = "10", Price = "$4.50" },
                        new USPSFirstClass { Weight = "11", Price = "$4.50" },
                        new USPSFirstClass { Weight = "12", Price = "$4.50" },
                        new USPSFirstClass { Weight = "13", Price = "$5.72" },
                        new USPSFirstClass { Weight = "14", Price = "$5.72" },
                        new USPSFirstClass { Weight = "15", Price = "$5.72" },
                        new USPSFirstClass { Weight = "15.999", Price = "$5.72" },
                        new USPSFirstClass { Weight = "16", Price = "$5.72" },
                    };

                    ////////////
                    List<USPSPriorityMail> priorityMail = new List<USPSPriorityMail>()
                    {
                        new USPSPriorityMail { Weight = "0.5", Price = "$8.12" },
                        new USPSPriorityMail { Weight = "1", Price = "$8.12" },
                        new USPSPriorityMail { Weight = "2", Price = "$9.12" },
                        new USPSPriorityMail { Weight = "3", Price = "$9.93" },
                        new USPSPriorityMail { Weight = "4", Price = "$11.54" },
                        new USPSPriorityMail { Weight = "5", Price = "$12.71" },
                        new USPSPriorityMail { Weight = "6", Price = "$13.63" },
                        new USPSPriorityMail { Weight = "7", Price = "$14.50" },
                        new USPSPriorityMail { Weight = "8", Price = "$15.38" },
                        new USPSPriorityMail { Weight = "9", Price = "$16.64" },
                        new USPSPriorityMail { Weight = "10", Price = "$17.74" },


                    };



                    //////////////////////////////////////////////////


                    var Counter = 1;
                    double TotalPercentage = 0;
                    //
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);
                    var msrp = _dbContext.BuyingToolMsrp.AsQueryable().Where(x => x.Id == Convert.ToInt32(fileid)).FirstOrDefault();
                    var exceldata = _dbContext.BuyingToolExcelDetails.AsQueryable().Where(x => x.UniqueBTId == msrp.ExcelSheetId).ToList();
                    ///
                    var TotalRecord = 0;
                    var NCounter = _dbContext.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify + 1;
                    var rendomname = _dbContext.Settings.AsQueryable().Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    _dbContext.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                    TotalRecord = exceldata.Count();
                    ///

                    var workbook = new XLWorkbook();
                    workbook.AddWorksheet("sheetName");
                    var ws = workbook.Worksheet("sheetName");
                    int row = 1;
                    ///
                    //ws.Column(11).CellsUsed().SetDataType(XLDataType.Number);
                    //ws.Cell("K").Style.NumberFormat.Format = "$ #,##0.00";
                    string fmt2 = "$ #,##0.00;$ ( #,##0.00)";

                    ///
                    ws.Cell("A" + row.ToString()).Value = "Title";
                    ws.Cell("B" + row.ToString()).Value = "Manufacturer";
                    ws.Cell("C" + row.ToString()).Value = "Category";
                    ws.Cell("D" + row.ToString()).Value = "Model";
                    ws.Cell("E" + row.ToString()).Value = "Functionality";
                    ws.Cell("F" + row.ToString()).Value = "Condition";
                    ws.Cell("G" + row.ToString()).Value = "UPC";
                    ws.Cell("H" + row.ToString()).Value = "Quantity";
                    ws.Cell("I" + row.ToString()).Value = "RetailPrice";
                    ws.Cell("J" + row.ToString()).Value = "Extended RetailPrice";
                    ws.Cell("K" + row.ToString()).Value = "Cost";
                    ws.Cell("L" + row.ToString()).Value = "Ext Cost";
                    ws.Cell("M" + row.ToString()).Value = "Sell";
                    ws.Cell("N" + row.ToString()).Value = "Shipping/Fee";
                    ws.Cell("O" + row.ToString()).Value = "Ship/Fee Ext";
                    ws.Cell("P" + row.ToString()).Value = "Net";
                    ws.Cell("Q" + row.ToString()).Value = "Ext Net";
                    ws.Cell("R" + row.ToString()).Value = "ROI";
                    ws.Cell("S" + row.ToString()).Value = "Total ROI";
                    ws.Cell("T" + row.ToString()).Value = "Margin";
                    ws.Cell("U" + row.ToString()).Value = "NewEgg Price";
                    ws.Cell("V" + row.ToString()).Value = "WalMart Price";
                    ws.Cell("W" + row.ToString()).Value = "UPC Weight";

                    //Margin = Net / Sell

                    ////
                    foreach (var item in exceldata)
                    {
                        var shipfeepack = "";
                        string upcweight = "";
                        //
                        TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                        _HubContext.Clients.All.SendAsync("AddProgressBuyingToolExcelDown", TotalPercentage);
                        Counter++;
                        //
                        string finalegg = _dbContext.NewEggApiResult.Where(x => x.upc == item.UPC).Select(x => x.price).FirstOrDefault();
                        string finalwalmart = _dbContext.WalMartApiResult.Where(x => x.upc == item.UPC).Select(x => x.price).FirstOrDefault();

                        var skubyupc = _dbContext.Logs.Where(x => x.UPC == item.UPC).Select(x => x.SKU).FirstOrDefault();
                        var packinginfo = _dbContext.SkuPackingInfo.Where(x => x.SkuTitle == skubyupc).FirstOrDefault();
                        if (packinginfo != null)
                        {
                            if (Convert.ToInt32(packinginfo.SkuWeightMajor) != 0)
                            {
                                upcweight = packinginfo.SkuWeightMajor + " lbs" + " " + packinginfo.SkuWeightMinor + " oz";
                            }
                            else
                            {
                                upcweight = packinginfo.SkuWeightMinor + " oz";

                            }
                            if (!(Convert.ToInt32(packinginfo.SkuWeightMajor) > 5))
                            {
                                if (packinginfo.SkuWeightMinor != "0" && packinginfo.SkuWeightMajor == "0")
                                {
                                    shipfeepack = firstClasses.Where(x => x.Weight == packinginfo.SkuWeightMinor).Select(x => x.Price).FirstOrDefault();
                                }
                                else if (packinginfo.SkuWeightMajor == "1" && packinginfo.SkuWeightMinor == "0")
                                {
                                    shipfeepack = firstClasses.Where(x => x.Weight == "16").Select(x => x.Price).FirstOrDefault();

                                }
                                else
                                {
                                    if (Convert.ToInt32(packinginfo.SkuWeightMinor) > 5)
                                    {
                                        var wmajor = Convert.ToInt32(packinginfo.SkuWeightMajor) + 1;
                                        shipfeepack = priorityMail.Where(x => Convert.ToDouble(x.Weight) == Convert.ToDouble(wmajor)).Select(x => x.Price).FirstOrDefault();
                                    }
                                    else
                                    {
                                        shipfeepack = priorityMail.Where(x => x.Weight == packinginfo.SkuWeightMajor).Select(x => x.Price).FirstOrDefault();
                                    }

                                }
                            }
                        }


                        row++;
                        if (item.Title != null)
                        {
                            ws.Cell("A" + row.ToString()).Value = item.Title.ToString();
                        }
                        else
                        {
                            ws.Cell("A" + row.ToString()).Value = "";
                        }
                        if (item.Manufacturer != null)
                        {
                            ws.Cell("B" + row.ToString()).Value = item.Manufacturer.ToString() ?? "";
                        }
                        else
                        {
                            ws.Cell("B" + row.ToString()).Value = "";

                        }
                        if (item.Category != null)
                        {
                            ws.Cell("C" + row.ToString()).Value = item.Category.ToString();
                        }
                        else
                        {
                            ws.Cell("C" + row.ToString()).Value = "";

                        }
                        if (item.Model != null)
                        {
                            ws.Cell("D" + row.ToString()).Value = item.Model.ToString();
                        }
                        else
                        {
                            ws.Cell("D" + row.ToString()).Value = "";

                        }
                        if (item.Functionality != null)
                        {
                            ws.Cell("E" + row.ToString()).Value = item.Functionality.ToString();
                        }
                        else
                        {
                            ws.Cell("E" + row.ToString()).Value = "";

                        }
                        if (item.Condition != null)
                        {
                            ws.Cell("F" + row.ToString()).Value = item.Condition.ToString();
                        }
                        else
                        {
                            ws.Cell("F" + row.ToString()).Value = "";

                        }
                        if (item.UPC != null)
                        {
                            ws.Cell("G" + row.ToString()).Value = "'" + item.UPC.ToString();

                        }
                        else
                        {
                            ws.Cell("G" + row.ToString()).Value = "";

                        }
                        if (item.Quantity != null)
                        {
                            ws.Cell("H" + row.ToString()).Value = item.Quantity.ToString();
                        }
                        else
                        {
                            ws.Cell("H" + row.ToString()).Value = "";

                        }
                        if (item.RetailPrice != null)
                        {
                            ws.Cell("I" + row.ToString()).Value = "$ " + item.RetailPrice.ToString();
                            ws.Cell("I" + row.ToString()).Style.NumberFormat.Format = fmt2;
                        }
                        else
                        {
                            ws.Cell("I" + row.ToString()).Value = "";

                        }
                        if (item.ExtendedRetailPrice != null)
                        {
                            ws.Cell("J" + row.ToString()).Value = "$ " + item.ExtendedRetailPrice.ToString();
                            ws.Cell("J" + row.ToString()).Style.NumberFormat.Format = fmt2;
                        }
                        else
                        {
                            ws.Cell("J" + row.ToString()).Value = "";

                        }



                        var val1 = (Convert.ToDouble(msrp.TotalCost) + Convert.ToDouble(msrp.ShippingFeePer)) / Convert.ToDouble(msrp.Msrp);

                        var cost = Convert.ToDouble(item.RetailPrice) * (val1);
                        cost = Math.Round(cost, 3);
                        var extCost = cost * item.Quantity;
                        extCost = Math.Round((double)extCost, 3);
                        ///
                        if (cost != null)
                        {

                            ws.Cell("K" + row.ToString()).Value = "-" + cost.ToString();
                            ws.Cell("K" + row.ToString()).Style.NumberFormat.Format = fmt2;

                        }
                        else
                        {
                            ws.Cell("K" + row.ToString()).Value = "";

                        }

                        if (extCost != null)
                        {
                            ws.Cell("L" + row.ToString()).Value = "-" + extCost.ToString();
                            ws.Cell("L" + row.ToString()).Style.NumberFormat.Format = fmt2;
                        }
                        else
                        {
                            ws.Cell("L" + row.ToString()).Value = "";

                        }
                        if (item.Sell != null && item.Sell.ToString() != "$NaN" && item.Sell.ToString() != "")
                        {
                            var sellvaluee = Math.Round(Convert.ToDouble(item.Sell.Split("$")[1]), 2).ToString();
                            ws.Cell("M" + row.ToString()).Value = "$" + sellvaluee;
                        }
                        else
                        {
                            ws.Cell("M" + row.ToString()).Value = "$ -";

                        }

                        var ShippingFee = 0.00;
                        if (item.Sell != "" && item.Sell.ToString() != "$NaN" && item.Sell.ToString() != "")
                        {
                            if (shipfeepack == "")
                            {
                                var ebaypercentage = Convert.ToDouble(msrp.ebayFee) / 100;
                                //ShippingFee = Convert.ToDouble(item.Sell.Split("$")[1]) * (-ebaypercentage);
                                ShippingFee = Convert.ToDouble(item.Sell.Split("$")[1]) * (ebaypercentage);
                                //ShippingFee = (Convert.ToDouble(msrp.TotalCost) + Convert.ToDouble(msrp.ShippingFeePer)) / Convert.ToDouble(msrp.Msrp);
                                ShippingFee = Math.Round(ShippingFee, 3);
                                ws.Cell("N" + row.ToString()).Value = "-" + ShippingFee.ToString();
                                ws.Cell("N" + row.ToString()).Style.NumberFormat.Format = fmt2;
                            }
                            else
                            {
                                ShippingFee = Convert.ToDouble(shipfeepack.Split("$")[1]);
                                ws.Cell("N" + row.ToString()).Value = "-" + ShippingFee.ToString();
                                ws.Cell("N" + row.ToString()).Style.NumberFormat.Format = fmt2;

                                //var hjhjh =  shipfeepack.Substring(shipfeepack.IndexOf('$') + 1);
                            }
                        }
                        else
                        {
                            ws.Cell("N" + row.ToString()).Value = "$ -";

                        }

                        double? ShipFeeExt = 0.00;
                        if (item.Quantity != null)
                        {
                            ShipFeeExt = ShippingFee * item.Quantity;
                            ShipFeeExt = Math.Round((double)ShipFeeExt, 3);
                            ws.Cell("O" + row.ToString()).Value = "-" + ShipFeeExt.ToString();
                            ws.Cell("O" + row.ToString()).Style.NumberFormat.Format = fmt2;
                        }
                        else
                        {
                            ws.Cell("O" + row.ToString()).Value = "";

                        }

                        double Net = 0.00;
                        if (item.Sell != "" && item.Sell.ToString() != "$NaN" && item.Sell.ToString() != "")
                        {
                            //var Net = cost * ShippingFee;
                            var a1 = (Convert.ToDouble(item.Sell.Split("$")[1]) - ShippingFee);
                            Net = a1 - cost;
                            Net = Math.Round(Net, 3);
                            ws.Cell("P" + row.ToString()).Value = Net.ToString();

                            ws.Cell("P" + row.ToString()).Style.NumberFormat.Format = fmt2;
                        }
                        else
                        {
                            //Net = (Convert.ToDouble(0) - ShippingFee) - cost;
                            //Net = Math.Round(Net, 3);
                            ws.Cell("P" + row.ToString()).Value = Net.ToString();
                            ws.Cell("P" + row.ToString()).Style.NumberFormat.Format = fmt2;

                        }
                        ///
                        var ExtNet = Net * item.Quantity;
                        ExtNet = Math.Round((double)ExtNet, 3);
                        ws.Cell("Q" + row.ToString()).Value = ExtNet.ToString();
                        ws.Cell("Q" + row.ToString()).Style.NumberFormat.Format = fmt2;
                        ///
                       // var ROI = ExtNet / (extCost) * 100;
                        var ROI = ExtNet / extCost;
                        if (item.Sell.ToString() != "$NaN" && item.Sell.ToString() != "")
                        {
                            ws.Cell("R" + row.ToString()).Value = ROI.ToString();

                            ws.Cell("R" + row.ToString()).Style.NumberFormat.Format = "0.0%";
                            //ROI = Math.Round((double)ROI, 2);
                            // ws.Cell("R" + row.ToString()).Value = ROI.ToString() + " %";
                        }
                        else
                        {
                            ROI = -1.00;
                            ws.Cell("R" + row.ToString()).Value = ROI.ToString();
                            ws.Cell("R" + row.ToString()).Style.NumberFormat.Format = "0.0%";

                            // ws.Cell("R" + row.ToString()).Value = "-100 %";

                        }
                        ///
                        var totalROI = Convert.ToDouble(msrp.sumExtNetShow) / Convert.ToDouble(msrp.extCostSum);
                        totalROI = Math.Round(totalROI, 2);
                        ws.Cell("S" + row.ToString()).Value = totalROI.ToString();
                        ////
                        if (item.Sell.ToString() != "$NaN" && item.Sell.ToString() != "")
                        {
                            var margin = Net / Convert.ToDouble(item.Sell.Split("$")[1]);
                            margin = Math.Round(margin, 2);
                            ws.Cell("T" + row.ToString()).Value = margin.ToString();

                        }
                        else
                        {
                            ws.Cell("T" + row.ToString()).Value = "";

                        }


                        if (finalwalmart != null && finalwalmart != "")
                        {
                            finalwalmart = Math.Round(Convert.ToDouble(finalwalmart), 2).ToString();
                        }
                        ws.Cell("U" + row.ToString()).Value = (finalegg ?? "").ToString();
                        ws.Cell("V" + row.ToString()).Value = ("$" + finalwalmart ?? "").ToString();
                        ws.Cell("W" + row.ToString()).Value = (upcweight ?? "").ToString();
                    }

                    //ws.Column(7).CellsUsed().Style.NumberFormat.NumberFormatId = 49;

                    string FilePath;
                    using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                    {
                        workbook.SaveAs(stream);

                        byte[] bytes;
                        bytes = stream.ToArray();
                        FilePath = WriteFile(bytes);
                    }


                    string DownloadingPath = "/BuyingTool/DownloadFile?Path=" + FilePath + "";
                    _HubContext.Clients.All.SendAsync("DownloadExcelFileBuyingTool", DownloadingPath);
                    ////
                    _HubContext.Clients.All.SendAsync("CompleteReportBuyingToolDownload", TotalPercentage);
                    var CNCounter = _dbContext.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = _dbContext.Settings.AsQueryable().Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    _dbContext.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                }
                catch (Exception e)
                {

                    throw;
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
                string webRootPath = _webHostEnvironment.WebRootPath + "/BuyingTool/ProcessedExcel/Report1.xlsx";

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
            var fileSource = Path;
            var net = new WebClient();
            fileSource = fileSource.Replace("/", "\\");
            var data = net.DownloadData(fileSource);

            var content = new System.IO.MemoryStream(data);

            var contentType = "APPLICATION/octet-stream";
            var fileName = "BuyingToolReport " + DateTime.Now.ToString("R") + ".xlsx";
            return File(content, contentType, fileName);
        }

        public IActionResult UpdateMsrpValue(string fileid, string cost, string msrp, string shipper, string eabyfee)
        {
            try
            {
                var msrp1 = dbContext.BuyingToolMsrp.AsQueryable().Where(x => x.Id == Convert.ToInt32(fileid)).FirstOrDefault();

                if (msrp1 != null)
                {
                    var exceldataforsummaryupdate = dbContext.BuyingToolExcelDetails.AsQueryable().Where(x => x.UniqueBTId == msrp1.ExcelSheetId).ToList();
                    ///

                    double AvgRoi = 0.00;
                    var countAvgRoi = 0;
                    var sumextnetshow = 0.00;
                    double netavg = 0.00;
                    var countnetavg = 0;
                    var extcostsum = 0.00;
                    var costavg = 0.00;
                    var countcostavg = 0;

                    Parallel.ForEach(exceldataforsummaryupdate, rowofdb =>
                    {


                        ////////////////
                        ////////////////
                        ////////////////
                        var val1 = (Convert.ToDouble(cost) + Convert.ToDouble(shipper)) / Convert.ToDouble(msrp);
                        //0.0970449961476225
                        //var cost = Convert.ToDouble(obj.RetailPrice) * (-val1);
                        var costc = Convert.ToDouble(rowofdb.RetailPrice) * (val1);
                        ////
                        double extCost = costc * Convert.ToDouble(rowofdb.Quantity);

                        var ShippingFee = 0.00;

                        var ebaypercentage = Convert.ToDouble(eabyfee) / 100;
                        if (rowofdb.Sell != "" && rowofdb.Sell != "$NaN" && rowofdb.Sell != null)
                        {

                            ShippingFee = Convert.ToDouble(rowofdb.Sell.Split("$")[1]) * (ebaypercentage);
                        }
                        else
                        {
                            //ShippingFee = Convert.ToDouble(0) * (ebaypercentage);
                            ShippingFee = 0.00;
                        }
                        double? ShipFeeExt = 0.00;

                        ShipFeeExt = ShippingFee * rowofdb.Quantity;



                        double Net = 0.00;
                        if (rowofdb.Sell != "" && rowofdb.Sell != "$NaN" && rowofdb.Sell != null)
                        {

                            var a1 = (Convert.ToDouble(rowofdb.Sell.Split("$")[1]) - ShippingFee);
                            Net = a1 - costc;
                        }
                        else
                        {
                            //var a1 = (Convert.ToDouble(0) - ShippingFee);
                            //Net = a1 - cost;
                            Net = 0.00;
                        }



                        ///
                        double ExtNet = Net * Convert.ToDouble(rowofdb.Quantity);

                        ///
                        double ROI = 0.00;
                        if (rowofdb.Sell != "" && rowofdb.Sell != "$NaN" && rowofdb.Sell != null)
                        {
                            ROI = (double)(ExtNet / extCost) * 100;

                        }
                        else
                        {
                            ROI = -100;
                        }
                        ////////
                        ////////
                        ////////
                        ///

                        sumextnetshow = sumextnetshow + ExtNet;

                        extcostsum = extcostsum + extCost;

                        netavg = netavg + Net;

                        AvgRoi = AvgRoi + ROI;

                        costavg = costavg + costc;

                        countAvgRoi++;
                        countcostavg++;
                        countnetavg++;

                        ////////////////


                    });

                    msrp1.avgRoi = (AvgRoi / countAvgRoi).ToString();
                    msrp1.netAvg = (netavg / countnetavg).ToString();
                    msrp1.sumExtNetShow = sumextnetshow.ToString();
                    msrp1.extCostSum = extcostsum.ToString();
                    msrp1.costAvg = (costavg / countcostavg).ToString();


                    msrp1.Msrp = msrp;
                    msrp1.ShippingFeePer = shipper;
                    msrp1.TotalCost = cost;
                    msrp1.ebayFee = eabyfee;
                    dbContext.SaveChanges();
                }

                return Json("");
            }
            catch (Exception e)
            {

                throw;
            }

        }


        public IActionResult GetMsrpDbVAlue(string fileid)
        {
            var msrp1 = dbContext.BuyingToolMsrp.AsQueryable().Where(x => x.Id == Convert.ToInt32(fileid)).FirstOrDefault();

            return Json(msrp1);
        }


        public IActionResult ReconGroupBulkMood()
        {
            //var GetExcelRecord = GetExcelData("", "", "");
            //noname();
            return View();
        }

        public IActionResult GetBuyingTollSettings()
        {
            try
            {
                var bsetting = dbContext.SettingsBuyingToll.FirstOrDefault();
                return Json(bsetting);
            }
            catch (Exception e)
            {

                throw;
            }

        }

        public IActionResult UpdateBuyingTollSettings(string primval, string secondval, string tertval, int noofday)
        {
            try
            {
                var bsetting = dbContext.SettingsBuyingToll.FirstOrDefault();
                bsetting.PrimaryPref = primval;
                bsetting.SecondaryPref = secondval;
                bsetting.TertiaryPref = tertval;
                bsetting.UpdateTime = DateTime.Now;
                bsetting.NoOfDays = noofday;
                dbContext.SaveChanges();
                return Json(bsetting);
            }
            catch (Exception e)
            {

                throw;
            }
        }

        [HttpPost]
        public ActionResult DeleteRecords(IFormCollection formCollection)
        {
            try
            {
                string[] ids = formCollection["ID"];
                if (ids.Length > 0)
                {
                    for (int i = 0; i < ids.Length; i++)
                    {
                        var foundfile = dbContext.BuyingToolMsrp.Find(int.Parse(ids[i]));

                        dbContext.BuyingToolMsrp.Remove(foundfile);

                        var exceldetail = dbContext.BuyingToolExcelDetails.Where(x => x.UniqueBTId == foundfile.ExcelSheetId).ToList();
                        foreach (var item in exceldetail)
                        {
                            dbContext.BuyingToolExcelDetails.Remove(item);

                        }

                        dbContext.SaveChanges();

                        //var ListedReportListAll = dbContext.BuyingToolExcelDetails.FromSqlRaw("EXECUTE dbo.DeleteExcelDetailsBuying @p0", parameters: new object[] { foundfile.ExcelSheetId });

                    }
                }
            }
            catch (Exception e)
            {

                throw;
            }
            return RedirectToAction("AllBuyingToolResults");
        }

        public void noname()
        {
            List<string> strings = new List<string> { "s1", "s2", "s3" };
            Parallel.ForEach(strings, s =>
            {
                Console.WriteLine("Main Thread Started");
                //Creating Threads
                Thread t1 = new Thread(() => DoSomething(s))
                {
                    Name = "Thread1"
                };
                Thread t2 = new Thread(() => DoSomething1(s))
                {
                    Name = "Thread1"
                };
                Thread t3 = new Thread(() => DoSomething2(s))
                {
                    Name = "Thread1"
                };

                //Executing the methods
                t1.Start();
                t2.Start();
                t3.Start();
                Console.WriteLine("Main Thread Ended");
                Console.Read();
                t1.Abort();
                t2.Abort();
                t3.Abort();
                //Console.WriteLine(s);
                //DoSomething(s);
                //DoSomething1(s);
                //DoSomething2(s);
            });

            //await Task.Run(() => Parallel.ForEach(strings, s =>
            //{




            //}));


            //return Json("");
        }

        static void DoSomething(string s)
        {
            Thread.Sleep(4000);
            Console.WriteLine(s + "111");
            Thread.Sleep(4000);

        }
        static void DoSomething1(string s)
        {
            Thread.Sleep(3000);
            Console.WriteLine(s + "2222");
            Thread.Sleep(3000);

        }
        static void DoSomething2(string s)
        {
            Thread.Sleep(2000);
            Console.WriteLine(s + "3333");
            Thread.Sleep(2000);

        }


        public static void UpdateDataSell<T>(List<T> list, string TableName)
        {
            string connection = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            SqlConnection conn = new SqlConnection(connection);



            DataTable dt = new DataTable("MyTable");
            dt = ConvertToDataTable(list);


            using (SqlCommand command = new SqlCommand("", conn))
            {
                try
                {
                    conn.Open();

                    //Creating temp table on database
                    command.CommandText = "CREATE TABLE #TmpTable(...)";
                    command.ExecuteNonQuery();

                    //Bulk insert into temp table
                    using (SqlBulkCopy bulkcopy = new SqlBulkCopy(conn))
                    {
                        bulkcopy.BulkCopyTimeout = 660;
                        bulkcopy.DestinationTableName = "ScrappedProductDetail";
                        bulkcopy.WriteToServer(dt);
                        bulkcopy.Close();
                    }

                    // Updating destination table, and dropping temp table
                    command.CommandTimeout = 300;
                    command.CommandText = "UPDATE T SET ... FROM " + TableName + " T INNER JOIN #TmpTable Temp ON ...; DROP TABLE #TmpTable;";
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle exception properly
                }
                finally
                {
                    conn.Close();
                }
            }

        }


        public static DataTable ConvertToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties) row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }

        public void SaveNewEggAndWalMart(string upc)
        {
            try
            {


                ////
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);
                string eggobj = "";
                string walmartobj = "";
                //var updatescrape = _dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();

                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                var walmartchk = _dbContext.WalMartApiResult.Where(x => x.upc == upc).FirstOrDefault();
                var eggvalchk = _dbContext.NewEggApiResult.Where(x => x.upc == upc).FirstOrDefault();

                //////////////////////////////////////////////////////
                ///
                if (walmartchk == null)
                {
                    var walmartokechk = true;
                    string reponsestringtok = "";
                    while (walmartokechk)
                    {


                        var client = new RestClient("https://marketplace.walmartapis.com/v3/token");
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        request.AddHeader("Authorization", "Basic YzMwNDkyOTEtOGI2Mi00ZjE1LTkzMjctMTYwYTdhZjFhMGM5OkF3cUNoSFZEWGhqNEU3NHd0Nll6V1loakVBc0ZrNGZNcGNaWXJ1cTVNMjNpcTd4SnQ5WURsX1pyblZ4UERDUFhzUzdsWklNOEhTbV9pMnR2bVZ5ZjFB");
                        request.AddHeader("WM_QOS.CORRELATION_ID", "464c1b48-3c66-4c8d-ad93-620af675cc0d");
                        request.AddHeader("WM_SVC.NAME", "Token API");
                        request.AddParameter("grant_type", "client_credentials");

                        IRestResponse response = client.Execute(request);
                        if (response == null && response.StatusDescription != "OK")
                        {

                        }
                        else
                        {
                            walmartokechk = false;
                            var reponsestring = response.Content;
                            var outputResult = JsonConvert.DeserializeObject<WalmartToken>(reponsestring);

                            reponsestringtok = outputResult.access_token;
                        }


                    }
                    //////////////////
                    string walmarttoken = reponsestringtok;
                    var client1 = new RestClient("https://marketplace.walmartapis.com/v3/items/walmart/search?upc=" + upc + "");
                    client1.Timeout = -1;
                    var request1 = new RestRequest(Method.GET);
                    request1.AddHeader("WM_QOS.CORRELATION_ID", "1234hfvgtr");
                    request1.AddHeader("WM_SVC.NAME", "WM_SVC.NAME");
                    request1.AddHeader("WM_SVC.VERSION", "3.0.0");
                    request1.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    request1.AddHeader("WM_SEC.ACCESS_TOKEN", walmarttoken);
                    request1.AddHeader("Accept", "application/json");
                    request1.AddHeader("Authorization", "Basic YzMwNDkyOTEtOGI2Mi00ZjE1LTkzMjctMTYwYTdhZjFhMGM5OkF3cUNoSFZEWGhqNEU3NHd0Nll6V1loakVBc0ZrNGZNcGNaWXJ1cTVNMjNpcTd4SnQ5WURsX1pyblZ4UERDUFhzUzdsWklNOEhTbV9pMnR2bVZ5ZjFB");


                    IRestResponse response1 = client1.Execute(request1);

                    var reponsestringwal = response1.Content;

                    walmartobj = reponsestringwal;
                }
                //////////////////////////////////////////////////////
                //var walmartobj = eBayAPIsHelper.getScrappedDataWalMart(upc);

                // var eggobj = eBayAPIsHelper.getScarppedByNewEgg(upc);

                if (eggvalchk == null)
                {
                    var client2 = new RestClient("https://newegg-data-scraper.p.rapidapi.com/search/" + upc + "");
                    client2.Timeout = -1;
                    var request2 = new RestRequest(Method.GET);
                    request2.AddHeader("searchQuery", upc);
                    request2.AddHeader("X-RapidAPI-Key", "810b58abc9msh80e87bea517e4a3p15c981jsnaaf1f895ad7a");
                    request2.AddHeader("X-RapidAPI-Host", "newegg-data-scraper.p.rapidapi.com");

                    IRestResponse response2 = client2.Execute(request2);

                    var reponsestringegg = response2.Content;
                    eggobj = reponsestringegg;
                }
                //if (updatescrape != null)
                //{
                //    if (updatescrape.eggApiResult == null || updatescrape.walMartApiResult == null)
                //    {
                //        updatescrape.eggApiResult = eggobj;
                //        updatescrape.walMartApiResult = walmartobj;
                //        _dbContext.SaveChanges();
                //    }
                //}


                //////

                if (eggvalchk == null)
                {
                    var eggval = JsonConvert.DeserializeObject<EggApi>(eggobj);
                    if (eggval != null)
                    {
                        for (int i = 0; i < eggval.products.Length; i++)
                        {
                            NewEggApiResult newEgg = new NewEggApiResult();
                            var egggvall = Regex.Replace(eggval.products[i].price.Trim(), @"\s+", "@").Split("@")[0];
                            newEgg.price = egggvall;
                            newEgg.Eggid = eggval.products[i].id;
                            newEgg.title = eggval.products[i].title;
                            newEgg.link = eggval.products[i].link;
                            newEgg.image = eggval.products[i].image;
                            newEgg.shipping = eggval.products[i].shipping;
                            newEgg.InsertedDate = DateTime.Now;
                            newEgg.upc = upc;
                            _dbContext.NewEggApiResult.Add(newEgg);
                            _dbContext.SaveChanges();
                        }
                    }
                }

                if (walmartchk == null)
                {

                    var Walmartval = JsonConvert.DeserializeObject<WalMartResult>(walmartobj);
                    if (Walmartval != null && Walmartval.items != null)
                    {
                        for (int i = 0; i < Walmartval.items.Length; i++)
                        {
                            var imglists = new List<string>();
                            var catlists = new List<string>();

                            if (Walmartval.items[i].price != null)
                            {
                                for (int f = 0; f < Walmartval.items[i].images.Length; f++)
                                {
                                    var img = Walmartval.items[i].images[f].url.ToString();

                                    imglists.Add(img);

                                }
                            }
                            string jsonforimg = JsonConvert.SerializeObject(imglists);

                            if (Walmartval.items[i].properties != null)
                            {
                                if (Walmartval.items[i].properties.categories != null)
                                {
                                    for (int f = 0; f < Walmartval.items[i].properties.categories.Length; f++)
                                    {
                                        var cat = Walmartval.items[i].properties.categories[f].ToString();

                                        catlists.Add(cat);

                                    }
                                }
                            }
                            string jsonforcat = JsonConvert.SerializeObject(catlists);

                            var walMartApiResult = new WalMartApiResult();
                            walMartApiResult.brand = Walmartval.items[i].brand;
                            walMartApiResult.images = jsonforimg;
                            if (Walmartval.items[i].properties != null)
                            {
                                if (Walmartval.items[i].properties.num_reviews != null)
                                {
                                    walMartApiResult.numReviews = Convert.ToInt32(Walmartval.items[i].properties.num_reviews);
                                }
                                else
                                {
                                    walMartApiResult.numReviews = 0;
                                }
                            }
                            walMartApiResult.title = Walmartval.items[i].title;
                            walMartApiResult.isMarketPlaceItem = Walmartval.items[i].isMarketPlaceItem;
                            walMartApiResult.customerRating = Walmartval.items[i].customerRating;
                            walMartApiResult.freeShipping = Walmartval.items[i].freeShipping;
                            walMartApiResult.offerCount = Walmartval.items[i].offerCount;
                            walMartApiResult.productType = Walmartval.items[i].productType;
                            walMartApiResult.itemId = Walmartval.items[i].itemId;

                            if (Walmartval.items[i].price != null)
                            {
                                walMartApiResult.price = Walmartval.items[i].price.amount.ToString();
                            }
                            else { walMartApiResult.price = ""; }
                            walMartApiResult.categories = jsonforcat;
                            walMartApiResult.InsertedDate = DateTime.Now;
                            walMartApiResult.upc = upc;
                            _dbContext.WalMartApiResult.Add(walMartApiResult);
                            _dbContext.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception e)
            {

                throw;
            }
        }


    }
}
