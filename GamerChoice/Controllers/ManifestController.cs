
using Ionic.Zip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nancy.Json;
using Newtonsoft.Json;
using RestSharp;
using Sku_scanning_app.Data;

using Sku_scanning_app.Models;
using Sku_scanning_app.Models.BL;
using Sku_scanning_app.Models.BL;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Spire.Doc;
using Spire.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using static Sku_scanning_app.Models.ManifestBackgroundProcessing;
using static Sku_scanning_app.XMLFormatClass;

namespace Sku_scanning_app.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class ManifestController : Controller
    {

        public ApplicationDbContext dbContext;
        public readonly IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;

        public ManifestController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext;


        }

        public IActionResult Index(int? IterationId = 0)
        {
            List<ManifestDB> List = new List<ManifestDB>();
            ViewBag.PerPageLength = GetTablePerPage(2);

            if (IterationId == 0)
            {
                return View(List);
            }
            else
            {
                List = dbContext.ManifestDB.Where(p => p.IterationID == IterationId).ToList();
                ViewBag.MinRetailPirce = (float)Math.Round(List.Min(p => p.RetailPrice) * 100) / 100;
                ViewBag.MaxRetailPirce = (float)Math.Round(List.Max(p => p.RetailPrice) * 100) / 100;
                ViewBag.MinProductCost = (float)Math.Round(List.Min(p => p.ProductCost) * 100) / 100;
                ViewBag.MaxProductCost = (float)Math.Round(List.Max(p => p.ProductCost) * 100) / 100;
                return View(List);
            }

        }

        public IActionResult AddManifest()
        {

            return View();
        }
        public IActionResult UpdateManifest()
        {
            return View();
        }

        public IActionResult ManifestIterations()
        {

            var cal = GetManifestIteration();
            ViewBag.PerPageLength = GetTablePerPage(1);
            if (cal.Count != 0)
            {
                ViewBag.ShipmentPercentage = (cal.Sum(p => p.ShipmentTotal) / cal.Sum(p => p.TotalCost)) * 100;
                ViewBag.ShipmentPercentage = (float)Math.Round(ViewBag.ShipmentPercentage * 100) / 100;

            }
            return View();
        }

        public IActionResult ManifestDB()
        {
            ViewBag.PerPageLength = GetTablePerPage(3);
            return View();
        }

        public IActionResult ManifestBulkMood()
        {
            return View();
        }

        public async Task<IActionResult> SaveManifestIteration()
        {

            string webRootPath = _webHostEnvironment.WebRootPath;
            string localpath = _webHostEnvironment.ContentRootPath;
            var SectionCount = Convert.ToInt32(Request.Form["SectionCount"].ToString());
            var CountList = Request.Form["CountList"];
            var getlist = CountList[0].Split(",");
            ManifestData ManifestMainList = new ManifestData();
            List<Iterations> iterationlist = new List<Iterations>();
            var UploadFiles = Request.Form.Files.ToList();


            for (var i = 0; i < getlist.Count(); i++)
            {

                List<string> CustomPdf = new List<string>();
                List<string> CustomExcel = new List<string>();

                List<IFormFile> pdfFiles = new List<IFormFile>();
                List<IFormFile> ExcelSheets = new List<IFormFile>();


                Iterations obj = new Iterations();
                if (getlist[i] != "0")
                {
                    var xpofile = Request.Form.Files["XPOLogistic-" + getlist[i] + ""];
                    obj.spreadType = Request.Form["SpreadType-" + getlist[i] + ""].ToString();
                    //IterationName = RandomString(9);
                    obj.xpologisticInvoice = Request.Form["xpoLogisticInvoice-" + getlist[i] + ""].ToString();
                    obj.xpologisticTotal = Request.Form["xpoLogisticTotal-" + getlist[i] + ""].ToString();
                    obj.productInvoice = Request.Form["productInvoice-" + getlist[i] + ""].ToString();
                    obj.productTotal = Request.Form["produrctInvoiceTotal-" + getlist[i] + ""].ToString();
                    obj.xpologisticInputType = Request.Form["XPOLogisticInputeType-" + getlist[i] + ""].ToString();
                    obj.productinvoiceInputType = Request.Form["ProductInvoiceInputType-" + getlist[i] + ""].ToString();
                    obj.dlshipmentTotal = Request.Form["DlShipmentTotal-" + getlist[i] + ""].ToString();
                    obj.customspreadName = Request.Form["CustomSpreadName-" + getlist[i] + ""].ToString();

                    obj.PdfFiles = new List<string>();
                    obj.ExcelFiles = new List<string>();

                    foreach (var file in UploadFiles)
                    {
                        if (getlist[i] != "0")
                        {
                            if (file.Name == "pdf-" + getlist[i] + "")
                            {
                                pdfFiles.Add(file);
                            }
                            if (file.Name == "ExcelSheets-" + getlist[i] + "")
                            {
                                ExcelSheets.Add(file);
                            }
                        }
                    }
                    //Save PDF to Folder
                    foreach (var pdf in pdfFiles)
                    {
                        var GetSaveFileSource = SaveFile(pdf, "/Manifest/pdf/", webRootPath);
                        CustomPdf.Add(GetSaveFileSource);

                    }
                    //Save Excel to Folder
                    foreach (var Excel in ExcelSheets)
                    {
                        var GetSaveFileSource = SaveFile(Excel, "/Manifest/Excel/", webRootPath);
                        CustomExcel.Add(GetSaveFileSource);

                    }
                    if (xpofile != null)
                    {
                        obj.xpologisticFIle = SaveFile(xpofile, "/Manifest/XPOLogistic/", webRootPath);
                    }
                    obj.PdfFiles.AddRange(CustomPdf);
                    obj.ExcelFiles.AddRange(CustomExcel);
                }
                else
                {
                    var xpofile = Request.Form.Files["XPOLogistic"];
                    obj.spreadType = Request.Form["SpreadType"].ToString();
                    //IterationName = RandomString(9);
                    obj.xpologisticInvoice = Request.Form["xpoLogisticInvoice"].ToString();
                    obj.xpologisticTotal = Request.Form["xpoLogisticTotal"].ToString();
                    obj.productInvoice = Request.Form["productInvoice"].ToString();
                    obj.productTotal = Request.Form["produrctInvoiceTotal"].ToString();
                    obj.xpologisticInputType = Request.Form["XPOLogisticInputeType"].ToString();
                    obj.productinvoiceInputType = Request.Form["ProductInvoiceInputType"].ToString();
                    obj.dlshipmentTotal = Request.Form["DlShipmentTotal"].ToString();
                    obj.customspreadName = Request.Form["CustomSpreadName"].ToString();
                    obj.PdfFiles = new List<string>();
                    obj.ExcelFiles = new List<string>();

                    obj.PdfFiles = new List<string>();
                    foreach (var file in UploadFiles)
                    {
                        if (file.Name == "pdf")
                        {
                            pdfFiles.Add(file);
                        }
                        if (file.Name == "ExcelSheets")
                        {
                            ExcelSheets.Add(file);
                        }
                    }
                    foreach (var pdf in pdfFiles)
                    {
                        var GetSaveFileSource = SaveFile(pdf, "/Manifest/pdf/", webRootPath);
                        CustomPdf.Add(GetSaveFileSource);

                    }
                    //Save Excel to Folder
                    foreach (var Excel in ExcelSheets)
                    {
                        var GetSaveFileSource = SaveFile(Excel, "/Manifest/Excel/", webRootPath);
                        CustomExcel.Add(GetSaveFileSource);

                    }
                    if (xpofile != null)
                    {
                        obj.xpologisticFIle = SaveFile(xpofile, "/Manifest/XPOLogistic/", webRootPath);
                    }
                    obj.PdfFiles.AddRange(CustomPdf);
                    obj.ExcelFiles.AddRange(CustomExcel);
                }
                iterationlist.Add(obj);
            }

            ManifestMainList.ManifestIterationList = new List<Iterations>();
            ManifestMainList.GetList = new List<string>();
            ManifestMainList.files = new List<IFormFile>();


            ManifestMainList.ManifestIterationList.AddRange(iterationlist);
            ManifestMainList.GetList.AddRange(getlist);
            ManifestMainList.files.AddRange(UploadFiles);

            int a = await SaveManifest(_HubContext, ManifestMainList);
            //SaveManifest(dbContext,_HubContext);
            return Json(new { status = "success" });
        }

        public async Task<int> SaveManifest(IHubContext<chathub> _HubContext, ManifestData ManifestMainList)
        {
            double TotalPercentage = 0;
            var NCounter = dbContext.Settings.FirstOrDefault();
            var NotifyCounter = NCounter.Notify + 1;
            var rendomname = dbContext.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
            rendomname.Notify = NotifyCounter;
            dbContext.SaveChanges();
            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
            await Task.Run(() =>
            {
                var IterationDeletedId = 0;
                try
                {
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);

                    var Time = DateTime.UtcNow;
                    double CheckQuantity = Convert.ToDouble(_dbContext.Settings.FirstOrDefault().QuantityRelax);
                    // var SectionCount = Convert.ToInt32(Request.Form["SectionCount"].ToString());
                    var getlist = ManifestMainList.GetList;

                    _HubContext.Clients.All.SendAsync("TotalIteration", getlist.Count());

                    _HubContext.Clients.All.SendAsync("OutofIteration", 0, getlist.Count());

                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 3, getlist.Count(), 0);
                    Thread.Sleep(1000);
                    for (var i = 0; i < ManifestMainList.ManifestIterationList.Count(); i++)
                    {

                        var LoopJump = false;
                        List<IFormFile> PdfFiles = new List<IFormFile>();
                        List<IFormFile> ExcelSheet = new List<IFormFile>();
                        List<string> pdfstring = new List<string>();
                        List<string> ExcelString = new List<string>();
                        ManifestIterationList iteration = new ManifestIterationList();
                        ManifestExcel MExcel = new ManifestExcel();
                        ManifestPdf MPdf = new ManifestPdf();
                        List<ManifestDBList> AllExcelSheetData = new List<ManifestDBList>();


                        pdfstring = ManifestMainList.ManifestIterationList[i].PdfFiles;
                        ExcelString = ManifestMainList.ManifestIterationList[i].ExcelFiles;

                        _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 5, getlist.Count(), i);
                        Thread.Sleep(1000);

                        //Get All Files
                        string webRootPath = _webHostEnvironment.WebRootPath;
                        string localpath = _webHostEnvironment.ContentRootPath;
                        var IterationCreatingDateTime = DateTime.Now;
                        var UploadFiles = ManifestMainList.files;
                        // string savingsource = $"{Microsoft.AspNetCore.Http.DefaultHttpContext.HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
                        string XPOLogisticFile;
                        var SpreadType = string.Empty;
                        // var IterationName = RandomString(9);


                        var XPOLogisticInvoice = string.Empty;
                        var XPOLogisticTotal = string.Empty;
                        var ProductInvoiceId = string.Empty;
                        var ProductTotol = string.Empty;
                        var XPOLogisticInputType = string.Empty;
                        var ProductInvoiceInputType = string.Empty;
                        var DlShipmentTotal = string.Empty;
                        var SpreadCustomeName = string.Empty;

                        XPOLogisticFile = ManifestMainList.ManifestIterationList[i].xpologisticFIle;
                        SpreadType = ManifestMainList.ManifestIterationList[i].spreadType;
                        //IterationName = RandomString(9);
                        XPOLogisticInvoice = ManifestMainList.ManifestIterationList[i].xpologisticInvoice;
                        XPOLogisticTotal = ManifestMainList.ManifestIterationList[i].xpologisticTotal;
                        ProductInvoiceId = ManifestMainList.ManifestIterationList[i].productInvoice;
                        ProductTotol = ManifestMainList.ManifestIterationList[i].productTotal;
                        XPOLogisticInputType = ManifestMainList.ManifestIterationList[i].xpologisticInputType;
                        ProductInvoiceInputType = ManifestMainList.ManifestIterationList[i].productinvoiceInputType;
                        DlShipmentTotal = ManifestMainList.ManifestIterationList[i].dlshipmentTotal;
                        SpreadCustomeName = ManifestMainList.ManifestIterationList[i].customspreadName;

                        _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 10, getlist.Count(), i);
                        Thread.Sleep(1000);


                        _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 15, getlist.Count(), i);
                        Thread.Sleep(1000);

                        //SpreadExcel According to SpreadMode
                        //SpreadType 1 =Direct Liqiuadation (Dl)
                        //SpreadType 2 =XPOLOgistic (XPO)
                        //SpreadType 3 =The recon group (TRG)
                        //SpreadType 4 =Freight Quote (FQ)

                        if (SpreadType == "2" || SpreadType == "4" || SpreadType == "5")
                        {

                            List<string> ProductInvoicesStrings = new List<string>();
                            if (SpreadType == "5")
                            {
                                iteration.SpreadType = SpreadCustomeName;
                            }
                            else
                            {
                                iteration.SpreadType = SpreadType;
                            }

                            _dbContext.ManifestIterationList.Add(iteration);
                            _dbContext.SaveChanges();
                            IterationDeletedId = iteration.Id;

                            decimal shipmmentTotalAmount = 0;
                            var ShipmentInvoiceId = string.Empty;
                            var XPOSaveFile = string.Empty;
                            if (XPOLogisticInputType == "1")
                            {
                                //Save XPOLogistc to Folder               
                                XPOSaveFile = XPOLogisticFile;
                                var XPOFileSPlite = XPOSaveFile.Split(",");
                                var XPOFileSource = webRootPath + XPOFileSPlite[0].Replace("/", "\\");
                                //Get XPOLogisticInfo
                                var XPOLogisticInfo = GetXPoLogisticData(XPOFileSource, webRootPath, SpreadType);
                                _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 25, getlist.Count(), i);


                                if (XPOLogisticInfo.SpreadSheetID != null)
                                {
                                    if (XPOLogisticInfo.SpreadSheetID.Contains("."))
                                    {
                                        XPOLogisticInfo.SpreadSheetID = XPOLogisticInfo.SpreadSheetID.Replace(".", "");
                                    }
                                    if (XPOLogisticInfo.SpreadSheetID.Contains("#"))
                                    {
                                        XPOLogisticInfo.SpreadSheetID = XPOLogisticInfo.SpreadSheetID.Replace("#", "");
                                    }
                                    if (XPOLogisticInfo.SpreadSheetID.Contains("S"))
                                    {
                                        XPOLogisticInfo.SpreadSheetID = XPOLogisticInfo.SpreadSheetID.Replace("S", "");
                                    }

                                }

                                //XPOLogistic
                                if (XPOLogisticFile != null)
                                {
                                    MPdf.ManifestIterationID = iteration.Id;
                                    MPdf.PdfType = 2;
                                    if (SpreadType == "2")
                                    {
                                        MPdf.FileName = "XPO Invoice-" + XPOLogisticInfo.SpreadSheetID + ".pdf";
                                    }
                                    else if (SpreadType == "4")
                                    {
                                        MPdf.FileName = "FQ Invoice-" + XPOLogisticInfo.SpreadSheetID + ".pdf";
                                    }
                                    MPdf.FileName = MPdf.FileName.Replace("/", "-");
                                    MPdf.PdfSource = XPOFileSPlite[0];
                                    MPdf.status = "success";
                                    _dbContext.ManifestPdf.Add(MPdf);
                                    _dbContext.SaveChanges();
                                }

                                ShipmentInvoiceId = XPOLogisticInfo.InvoiceNO.Trim();
                                if (_dbContext.ManifestIterationList.Where(p => p.ShipmentInvoice == ShipmentInvoiceId).FirstOrDefault() != null)
                                {


                                    Notifications Error = new Notifications();
                                    var manifestSet = i + 1;
                                    var ShipmentInvoiceType = string.Empty;
                                    if (SpreadType == "2")
                                    {
                                        ShipmentInvoiceType = "XPO";
                                    }
                                    if (SpreadType == "4")
                                    {
                                        ShipmentInvoiceType = "FQ";
                                    }
                                    Error.Detail = "" + ShipmentInvoiceType + " Invoice-" + ShipmentInvoiceId + " already exist in database.(Manifest Set: " + manifestSet + ")";
                                    Error.IsSeen = false;
                                    Error.status = "Failed";
                                    Error.IterationId = IterationDeletedId;
                                    Error.NotificationDate = DateTime.UtcNow;
                                    _dbContext.Notifications.Add(Error);
                                    _dbContext.SaveChanges();
                                    iteration.IterationStatus = "Failed";
                                    _dbContext.SaveChanges();

                                    foreach (var PI in pdfstring)
                                    {
                                        var pdfFileNameSearch = PI;
                                        var pdfFileNameSplit = pdfFileNameSearch.Split(",");
                                        var ProductInvoiceFileName = webRootPath + pdfFileNameSplit[0].Replace("/", "\\");
                                        var GetProductInfo = GetProductInfoes(ProductInvoiceFileName, webRootPath);
                                        string[] ProductData = GetProductInfo.Split("|");
                                        ManifestPdf ProductPdf = new ManifestPdf();
                                        ProductPdf.PdfType = 1;
                                        ProductPdf.PdfSource = pdfFileNameSplit[0];
                                        ProductPdf.FileName = ProductData[4] + " Invoice order-" + ProductData[0] + "-" + ProductData[5] + ".pdf";
                                        ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                        ProductPdf.ManifestIterationID = iteration.Id;
                                        ProductPdf.status = "Failed";
                                        _dbContext.ManifestPdf.Add(ProductPdf);
                                        _dbContext.SaveChanges();
                                    }
                                    foreach (var inc in ExcelString)
                                    {
                                        var FinalExcelSheet = inc;
                                        var ExcelSplit = FinalExcelSheet.Split(",");
                                        var ExcelFileName = webRootPath + ExcelSplit[0].Replace("/", "\\");
                                        ManifestExcel ManifestExcels = new ManifestExcel();
                                        ManifestExcels.Excelource = ExcelSplit[0];
                                        ManifestExcels.FileName = ExcelSplit[1];
                                        ManifestExcels.FileName = ManifestExcels.FileName.Replace("/", "-");

                                        ManifestExcels.ManifestIterationID = iteration.Id;
                                        ManifestExcels.status = "Failed";
                                        _dbContext.ManifestExcel.Add(ManifestExcels);
                                        _dbContext.SaveChanges();
                                    }


                                    _HubContext.Clients.All.SendAsync("OutofIteration", i + 1, getlist.Count());

                                    continue;
                                }
                                shipmmentTotalAmount = Convert.ToDecimal(XPOLogisticInfo.TotalAmount);
                                var PdfCount = 0;
                                var ExcelCount = 0;
                                _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 30, getlist.Count(), i);
                                Thread.Sleep(3000);
                                _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 35, getlist.Count(), i);

                            }
                            else if (XPOLogisticInputType == "2")
                            {
                                if (XPOLogisticInvoice != "")
                                {
                                    ShipmentInvoiceId = XPOLogisticInvoice;
                                }
                                else
                                {
                                    ShipmentInvoiceId = RandomString(6);
                                }

                                if (XPOLogisticTotal != "")
                                {
                                    shipmmentTotalAmount = Convert.ToDecimal(XPOLogisticTotal);
                                }

                                _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 35, getlist.Count(), i);


                            }
                            //Get Totlal Extended RetailPrice of All Excel Sheets
                            decimal TotlalERPrice = 0;
                            decimal ProductTotalSum = 0;
                            var InvoiceDate = string.Empty;
                            List<string> DateList = new List<string>();
                            if (ProductInvoiceInputType == "1")
                            {
                                foreach (var PI in pdfstring)
                                {
                                    var pdfFileNameSearch = PI;
                                    var pdfFileNameSplit = pdfFileNameSearch.Split(",");
                                    var ProductInvoiceFileName = webRootPath + pdfFileNameSplit[0].Replace("/", "\\");
                                    var GetProductInfo = GetProductInfoes(ProductInvoiceFileName, webRootPath);
                                    string[] ProductData = GetProductInfo.Split("|");

                                    if (_dbContext.ManifestIterationList.Where(p => p.ProductInvoices == ProductData[0].Trim() || p.ProductInvoices.Contains(ProductData[0].Trim())).FirstOrDefault() != null)
                                    {


                                        Notifications Error = new Notifications();
                                        var manifestSet = i + 1;
                                        var ShipmentInvoiceType = string.Empty;
                                        if (SpreadType == "1")
                                        {
                                            ShipmentInvoiceType = "DL";
                                        }
                                        if (SpreadType == "4")
                                        {
                                            ShipmentInvoiceType = "FQ";
                                        }
                                        Error.Detail = "" + ProductData[4] + " Invoice Order-" + ProductData[0] + " already exist in database.(Manifest Set: " + manifestSet + ")";
                                        Error.IsSeen = false;
                                        Error.status = "Failed";
                                        Error.IterationId = iteration.Id;
                                        Error.NotificationDate = DateTime.UtcNow;
                                        _dbContext.Notifications.Add(Error);
                                        _dbContext.SaveChanges();

                                        iteration.IterationStatus = "Failed";
                                        _dbContext.SaveChanges();

                                        ManifestPdf ProductPdf = new ManifestPdf();
                                        ProductPdf.PdfType = 1;
                                        ProductPdf.PdfSource = pdfFileNameSplit[0];
                                        ProductPdf.FileName = ProductData[4] + " Invoice order-" + ProductData[0] + "-" + ProductData[5] + ".pdf";
                                        ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                        ProductPdf.ManifestIterationID = iteration.Id;
                                        _dbContext.ManifestPdf.Add(ProductPdf);
                                        _dbContext.SaveChanges();
                                        _HubContext.Clients.All.SendAsync("OutofIteration", i + 1, getlist.Count());

                                        LoopJump = true;
                                        continue;

                                    }
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 45, getlist.Count(), i);

                                    //skip the perent loop iteraion
                                    if (LoopJump == true) { continue; }

                                    var ProductInvoice = ProductData[0];
                                    var ProductTotal = Convert.ToDecimal(ProductData[1]);
                                    double TotalQuantity = Convert.ToDouble(ProductData[3]);
                                    ProductTotalSum += ProductTotal;
                                    //SearchOption Excel Sheet related to that pdf
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 50, getlist.Count(), i);
                                    //var SearchQUeryForExcelName = pdfFileLIst.FileName.ToLower().Replace("pdf", "").Trim();
                                    var FinalExcelSheet = string.Empty;
                                    List<ManifestDBList> GetExcelRecord = new List<ManifestDBList>();
                                    bool FileMatch = false;
                                    foreach (var inc in ExcelString)
                                    {
                                        FinalExcelSheet = inc;
                                        var ExcelSplit = FinalExcelSheet.Split(",");
                                        var ExcelFileName = webRootPath + ExcelSplit[0].Replace("/", "\\");
                                        GetExcelRecord = GetExcelData(ExcelFileName, ProductInvoice, ShipmentInvoiceId, ProductTotal, shipmmentTotalAmount, webRootPath);
                                        var maxcheck = TotalQuantity + CheckQuantity;
                                        var mincheck = TotalQuantity - CheckQuantity;
                                        if (GetExcelRecord.Sum(p => p.Quantity) == TotalQuantity || (GetExcelRecord.Sum(p => p.Quantity) <= maxcheck && GetExcelRecord.Sum(p => p.Quantity) >= mincheck))
                                        {

                                            DateList.Add(ProductData[5]);
                                            FileMatch = true;
                                            ManifestPdf ProductPdf = new ManifestPdf();
                                            var pdfSPlit = inc.Split(",");
                                            ProductPdf.PdfType = 1;
                                            ProductPdf.PdfSource = pdfFileNameSplit[0];
                                            ProductPdf.FileName = ProductData[4] + " Invoice order-" + ProductData[0] + "-" + ProductData[5] + ".pdf";
                                            ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                            ProductPdf.ManifestIterationID = iteration.Id;
                                            ProductPdf.status = "success";
                                            _dbContext.ManifestPdf.Add(ProductPdf);
                                            _dbContext.SaveChanges();
                                            ManifestExcel ManifestExcels = new ManifestExcel();
                                            ManifestExcels.Excelource = ExcelSplit[0];
                                            ManifestExcels.FileName = ProductData[4] + " Manifest order-" + ProductData[0] + ".xlsx";
                                            ManifestExcels.FileName = ManifestExcels.FileName.Replace("/", "-");
                                            ManifestExcels.ManifestIterationID = iteration.Id;
                                            ManifestExcels.status = "success";
                                            _dbContext.ManifestExcel.Add(ManifestExcels);
                                            _dbContext.SaveChanges();
                                            break;
                                        }
                                    }
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 60, getlist.Count(), i);

                                    if (FileMatch == true)
                                    {
                                        foreach (var inc in GetExcelRecord)
                                        {
                                            AllExcelSheetData.Add(inc);
                                        }
                                    }
                                    else if (FileMatch == false)
                                    {

                                        Notifications Error = new Notifications();
                                        var manifestSet = i + 1;
                                        Error.Detail = "Product Invoice " + ProductInvoice + " not match with any excel file. Please add relative file.(Manifest Set: " + manifestSet + ")";
                                        Error.IsSeen = false;
                                        Error.status = "Failed";
                                        Error.IterationId = iteration.Id;
                                        Error.NotificationDate = DateTime.UtcNow;
                                        _dbContext.Notifications.Add(Error);
                                        _dbContext.SaveChanges();

                                        foreach (var pdfinvoice in pdfstring)
                                        {
                                            var pdfFileNameSearch1 = pdfinvoice;
                                            var pdfFileNameSplit1 = pdfFileNameSearch1.Split(",");
                                            var ProductInvoiceFileName1 = webRootPath + pdfFileNameSplit1[0].Replace("/", "\\");
                                            var GetProductInfo1 = GetProductInfoes(ProductInvoiceFileName1, webRootPath);
                                            string[] ProductData1 = GetProductInfo1.Split("|");
                                            ManifestPdf ProductPdf = new ManifestPdf();
                                            ProductPdf.PdfType = 1;
                                            ProductPdf.PdfSource = pdfFileNameSplit[0];
                                            ProductPdf.FileName = ProductData1[4] + " Invoice order-" + ProductData1[0] + "-" + ProductData1[5] + ".pdf";
                                            ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                            ProductPdf.ManifestIterationID = iteration.Id;
                                            ProductPdf.status = "Failed";
                                            _dbContext.ManifestPdf.Add(ProductPdf);
                                            _dbContext.SaveChanges();
                                        }
                                        foreach (var inc in ExcelString)
                                        {
                                            var FinalExcelSheet1 = inc;
                                            var ExcelSplit = FinalExcelSheet1.Split(",");
                                            var ExcelFileName = webRootPath + ExcelSplit[0].Replace("/", "\\");
                                            ManifestExcel ManifestExcels = new ManifestExcel();
                                            ManifestExcels.Excelource = ExcelSplit[0];
                                            ManifestExcels.FileName = ExcelSplit[1];
                                            ManifestExcels.FileName = ManifestExcels.FileName.Replace("/", "-");
                                            ManifestExcels.ManifestIterationID = iteration.Id;
                                            ManifestExcels.status = "Failed";
                                            _dbContext.ManifestExcel.Add(ManifestExcels);
                                            _dbContext.SaveChanges();
                                        }

                                        iteration.IterationStatus = "Failed";
                                        _dbContext.SaveChanges();

                                        _HubContext.Clients.All.SendAsync("OutofIteration", i + 1, getlist.Count());

                                        LoopJump = true;
                                        continue;

                                    }

                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 70, getlist.Count(), i);

                                    //skip the child loop iteraton
                                    if (LoopJump == true) { continue; }
                                }
                                //skip the perent loop iteraion
                                if (LoopJump == true) { continue; }
                            }
                            else if (ProductInvoiceInputType == "2")
                            {
                                var ProductInvoice = RandomString(6);
                                if (ProductInvoiceId != null)
                                {
                                    ProductInvoice = ProductInvoiceId.ToString();
                                }
                                _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 45, getlist.Count(), i);


                                var ProductTotal = Convert.ToDecimal(ProductTotol);
                                foreach (var ExcelList in ExcelString)
                                {
                                    var excelSplit = ExcelList.Split(",");
                                    var ExcelFileName = webRootPath + excelSplit[0].Replace("/", "\\");

                                    var GetExcelRecord = GetExcelData(ExcelFileName, ProductInvoice, ShipmentInvoiceId, ProductTotal, shipmmentTotalAmount, webRootPath);
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 55, getlist.Count(), i);
                                    foreach (var inc in GetExcelRecord)
                                    {
                                        AllExcelSheetData.Add(inc);
                                    }

                                }
                                _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 65, getlist.Count(), i);



                            }

                            var MSRPTotal = AllExcelSheetData.Sum(p => p.ExtendedRetailPrice);
                            decimal ShimpentTotal = shipmmentTotalAmount;

                            decimal TotalCost = ShimpentTotal + ProductTotalSum;
                            var ProductInvoicesList = AllExcelSheetData.Select(p => p.ProductInvoiceId).Distinct().ToList();
                            var UniqueProductInvoices = string.Empty;
                            for (var j = 0; j < ProductInvoicesList.Count(); j++)
                            {
                                if (j == 0)
                                {
                                    UniqueProductInvoices += ProductInvoicesList[j];
                                }
                                else
                                {
                                    UniqueProductInvoices += "," + ProductInvoicesList[j];
                                }
                            }
                            for (var g = 0; g < DateList.Count(); g++)
                            {
                                if (g == 0)
                                {
                                    InvoiceDate += DateList[g];
                                }
                                else
                                {
                                    InvoiceDate += ", " + DateList[g];
                                }
                            }

                            _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 70, getlist.Count(), i);
                            iteration.ShipmentInvoice = ShipmentInvoiceId;
                            iteration.ShipmentTotal = ShimpentTotal;
                            iteration.ProductInvoices = UniqueProductInvoices;
                            iteration.IterationName = "Iteration order-" + UniqueProductInvoices;
                            iteration.ProductTotal = ProductTotalSum;
                            iteration.TotalCost = TotalCost;
                            iteration.IterationStatus = "success";
                            iteration.CreatedTime = DateTime.Now.ToString();
                            iteration.InvoiceDate = InvoiceDate;
                            iteration.MSRPPercentage = Convert.ToDecimal(TotalCost / MSRPTotal * 100);
                            iteration.TotalMSRP = MSRPTotal;
                            iteration.Quantity = AllExcelSheetData.Sum(p => p.Quantity);
                            //_dbContext.SaveChanges();
                            //SaveFile Product Invoice in XPO File Name

                            ManifestPdf GetXPOFIleName123 = _dbContext.ManifestPdf.Where(p => p.ManifestIterationID == iteration.Id && p.PdfType == 2).FirstOrDefault();
                            if (GetXPOFIleName123 != null)
                            {
                                var fileNameRemovePdf = GetXPOFIleName123.FileName.Replace(".pdf", "");
                                fileNameRemovePdf = fileNameRemovePdf + "-" + InvoiceDate;
                                fileNameRemovePdf = fileNameRemovePdf + ".pdf";
                                GetXPOFIleName123.FileName = fileNameRemovePdf.Replace("/", "-");
                            }

                            _dbContext.SaveChanges();


                            _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 80, getlist.Count(), i);


                            SaveMenifestDB(AllExcelSheetData, webRootPath, iteration.Id, iteration.MSRPPercentage, _dbContext);
                            //Save Pdf and excel Source in In DB
                            _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 100, getlist.Count(), i);

                            Notifications savexpo = new Notifications();

                            savexpo.Detail = "Iteration Order-" + UniqueProductInvoices + " save in db successfully.";
                            savexpo.IsSeen = false;
                            savexpo.status = "Success";
                            savexpo.IterationId = iteration.Id;
                            savexpo.NotificationDate = DateTime.Now;
                            _dbContext.Notifications.Add(savexpo);
                            _dbContext.SaveChanges();

                        }
                        else if (SpreadType == "1" || SpreadType == "3")
                        {

                            //iteration.IterationName = IterationName;
                            iteration.SpreadType = SpreadType;
                            _dbContext.ManifestIterationList.Add(iteration);
                            _dbContext.SaveChanges();

                            IterationDeletedId = iteration.Id;
                            _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 20, getlist.Count(), i);
                            var ShhipmentInvoice = RandomString(6);
                            decimal ShipmentTotal = 0;
                            decimal ProductTotalSum = 0;
                            var ProductLotId = string.Empty;
                            var InvoiceDate = string.Empty;
                            if (ProductInvoiceInputType == "1")
                            {
                                foreach (var pdfFileLIst in pdfstring)
                                {
                                    var TotalQuantity = 0;
                                    var pdfFileNameSearch = pdfFileLIst;

                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 30, getlist.Count(), i);
                                    var pdfSplit = pdfFileNameSearch.Split(",");
                                    var ProductInvoiceFileName = webRootPath + pdfSplit[0].Replace("/", "\\");
                                    var GetProductInfo = GetProductInfoes(ProductInvoiceFileName, webRootPath, "DL");
                                    string[] ProductData = GetProductInfo.Split("|");
                                    if (_dbContext.ManifestIterationList.Where(p => p.ProductInvoices == ProductData[0].Trim() || p.ProductInvoices.Contains(ProductData[0].Trim())).FirstOrDefault() != null)
                                    {


                                        Notifications Error = new Notifications();
                                        var manifestSet = i + 1;
                                        var ShipmentInvoiceType = string.Empty;
                                        if (SpreadType == "1")
                                        {
                                            ShipmentInvoiceType = "DL";
                                        }
                                        if (SpreadType == "4")
                                        {
                                            ShipmentInvoiceType = "FQ";
                                        }
                                        Error.Detail = "" + ProductData[4] + " Invoice lot-" + ProductData[0] + " already exist in database.(Manifest Set: " + manifestSet + ")";
                                        Error.IsSeen = false;
                                        Error.status = "Failed";
                                        Error.IterationId = iteration.Id;
                                        Error.NotificationDate = DateTime.Now;
                                        _dbContext.Notifications.Add(Error);
                                        _dbContext.SaveChanges();

                                        ManifestPdf ProductPdf = new ManifestPdf();
                                        ProductPdf.PdfType = 1;
                                        ProductPdf.PdfSource = pdfSplit[0];
                                        ProductPdf.FileName = ProductData[4] + " Invoice lot-" + ProductData[0] + "-" + ProductData[5] + ".pdf";
                                        ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                        ProductPdf.ManifestIterationID = iteration.Id;
                                        ProductPdf.status = "success";
                                        _dbContext.ManifestPdf.Add(ProductPdf);

                                        iteration.IterationStatus = "Failed";
                                        _dbContext.SaveChanges();


                                        _HubContext.Clients.All.SendAsync("OutofIteration", i + 1, getlist.Count());

                                        LoopJump = true;
                                        continue;
                                    }
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 50, getlist.Count(), i);
                                    Thread.Sleep(1000);

                                    //skip the parent loop iteration 
                                    if (LoopJump == true) { continue; }

                                    var ProductInvoice = ProductData[0];
                                    ProductLotId = ProductData[0];
                                    var ProductTotal = Convert.ToDecimal(ProductData[1]);
                                    var DLShipmentTotal = Convert.ToDecimal(ProductData[2]);
                                    TotalQuantity = Convert.ToInt32(ProductData[3]);

                                    ProductTotalSum += ProductTotal;
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 60, getlist.Count(), i);
                                    Thread.Sleep(1000);
                                    if (DLShipmentTotal != 0)
                                    {
                                        ShipmentTotal = DLShipmentTotal;
                                        ShhipmentInvoice = ProductInvoice;
                                    }
                                    //SearchOption Excel Sheet related to that pdf


                                    var FinalExcelSheet = string.Empty;
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 65, getlist.Count(), i);
                                    Thread.Sleep(1000);
                                    List<ManifestDBList> GetExcelRecord = new List<ManifestDBList>();
                                    bool FileMatch = false;
                                    foreach (var inc in ExcelString)
                                    {

                                        FinalExcelSheet = inc;
                                        var excelSplit = FinalExcelSheet.Split(",");
                                        var excelFIleName = webRootPath + excelSplit[0].Replace("/", "\\");
                                        GetExcelRecord = GetExcelData(excelFIleName, ProductInvoice, ShhipmentInvoice, ProductTotal, ShipmentTotal, webRootPath);
                                        var maxcheck = TotalQuantity + CheckQuantity;
                                        var mincheck = TotalQuantity - CheckQuantity;
                                        if (GetExcelRecord.Sum(p => p.Quantity) == TotalQuantity || (GetExcelRecord.Sum(p => p.Quantity) <= maxcheck && GetExcelRecord.Sum(p => p.Quantity) >= mincheck))
                                        {
                                            InvoiceDate = ProductData[5];
                                            FileMatch = true;
                                            ManifestPdf ProductPdf = new ManifestPdf();
                                            var pdfSPlit = inc.Split(",");
                                            ProductPdf.PdfType = 1;
                                            ProductPdf.PdfSource = pdfSplit[0];
                                            ProductPdf.FileName = ProductData[4] + " Invoice lot-" + ProductData[0] + "-" + ProductData[5] + ".pdf";
                                            ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                            ProductPdf.ManifestIterationID = iteration.Id;
                                            ProductPdf.status = "success";
                                            _dbContext.ManifestPdf.Add(ProductPdf);
                                            _dbContext.SaveChanges();
                                            ManifestExcel ManifestExcels = new ManifestExcel();
                                            ManifestExcels.Excelource = excelSplit[0];
                                            ManifestExcels.FileName = ProductData[4] + " Manifest lot-" + ProductData[0] + ".xlsx";
                                            ManifestExcels.FileName = ManifestExcels.FileName.Replace("/", "-");
                                            ManifestExcels.ManifestIterationID = iteration.Id;
                                            ManifestExcels.status = "success";
                                            _dbContext.ManifestExcel.Add(ManifestExcels);
                                            _dbContext.SaveChanges();
                                            break;
                                        }

                                    }
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 70, getlist.Count(), i);
                                    Thread.Sleep(1000);

                                    if (FileMatch == true)
                                    {
                                        foreach (var inc in GetExcelRecord)
                                        {
                                            AllExcelSheetData.Add(inc);
                                        }
                                    }
                                    else if (FileMatch == false)
                                    {

                                        Notifications Error = new Notifications();
                                        var manifestSet = i + 1;
                                        Error.Detail = "Product Invoice lot-" + ProductInvoice + " not match with any excel file. Please add relative file.(Manifest Set: " + manifestSet + ")";
                                        Error.IsSeen = false;
                                        Error.status = "Failed";
                                        Error.IterationId = iteration.Id;
                                        Error.NotificationDate = DateTime.Now;
                                        _dbContext.Notifications.Add(Error);
                                        _dbContext.SaveChanges();

                                        foreach (var PI in pdfstring)
                                        {
                                            var pdfFileNameSearch1 = PI;
                                            var pdfFileNameSplit = pdfFileNameSearch1.Split(",");
                                            var ProductInvoiceFileName1 = webRootPath + pdfFileNameSplit[0].Replace("/", "\\");
                                            var GetProductInfo1 = GetProductInfoes(ProductInvoiceFileName1, webRootPath);
                                            string[] ProductData1 = GetProductInfo.Split("|");
                                            ManifestPdf ProductPdf = new ManifestPdf();
                                            ProductPdf.PdfType = 1;
                                            ProductPdf.PdfSource = pdfFileNameSplit[0];
                                            ProductPdf.FileName = ProductData1[4] + " Invoice order-" + ProductData1[0] + "-" + ProductData1[5] + ".pdf";
                                            ProductPdf.FileName = ProductPdf.FileName.Replace("/", "-");
                                            ProductPdf.ManifestIterationID = iteration.Id;
                                            ProductPdf.status = "Failed";
                                            _dbContext.ManifestPdf.Add(ProductPdf);
                                            _dbContext.SaveChanges();
                                        }
                                        foreach (var inc in ExcelString)
                                        {
                                            var FinalExcelSheet1 = inc;
                                            var ExcelSplit = FinalExcelSheet1.Split(",");
                                            var ExcelFileName = webRootPath + ExcelSplit[0].Replace("/", "\\");
                                            ManifestExcel ManifestExcels = new ManifestExcel();
                                            ManifestExcels.Excelource = ExcelSplit[0];
                                            ManifestExcels.FileName = ExcelSplit[1]; ;
                                            ManifestExcels.FileName = ManifestExcels.FileName.Replace("/", "-");
                                            ManifestExcels.ManifestIterationID = iteration.Id;
                                            ManifestExcels.status = "Failed";
                                            _dbContext.ManifestExcel.Add(ManifestExcels);
                                            _dbContext.SaveChanges();
                                        }

                                        iteration.IterationStatus = "Failed";
                                        _dbContext.SaveChanges();

                                        _HubContext.Clients.All.SendAsync("OutofIteration", i + 1, getlist.Count());

                                        LoopJump = true;
                                        continue;
                                    }

                                    if (LoopJump == true) { continue; }


                                }

                                // skip the parent loop iteration
                                if (LoopJump == true) { continue; }
                            }
                            else if (ProductInvoiceInputType == "2")
                            {
                                var ProductInvoice = RandomString(6);


                                if (ProductInvoiceId.ToString() != "")
                                {
                                    ProductInvoice = ProductInvoiceId.ToString();
                                }
                                if (DlShipmentTotal != "")
                                {
                                    ShipmentTotal = Convert.ToDecimal(DlShipmentTotal);
                                    ShhipmentInvoice = ProductInvoice;
                                }

                                var ProductTotal = Convert.ToDecimal(ProductTotol);

                                ProductTotalSum = ProductTotal;
                                //SearchOption Excel Sheet related to that pdf


                                foreach (var ExcelList in ExcelString)
                                {
                                    var ExcelSplit = ExcelList.Split(",");
                                    var ExcelFileName = webRootPath + ExcelSplit[0].Replace("/", "\\");
                                    var GetExcelRecord = GetExcelData(ExcelFileName, ProductInvoice, ShhipmentInvoice, ProductTotal, ShipmentTotal, webRootPath);
                                    _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 80, getlist.Count(), i);
                                    Thread.Sleep(1000);
                                    foreach (var inc in GetExcelRecord)
                                    {
                                        AllExcelSheetData.Add(inc);
                                    }
                                }

                            }

                            var MSRPTotal = AllExcelSheetData.Sum(p => p.ExtendedRetailPrice);
                            //var ProductInvoicesList = AllExcelSheetData.Select(p => p.ProductInvoiceId).Distinct();
                            //var ProductInvoices = string.Empty;
                            //foreach (var inc in ProductInvoicesList)
                            //{
                            //    ProductInvoices += " " + inc;
                            //}
                            decimal TotalCost = ShipmentTotal + ProductTotalSum;
                            iteration.ShipmentInvoice = ShhipmentInvoice;
                            iteration.ProductInvoices = ProductLotId;
                            iteration.IterationName = "Iteration lot-" + ProductLotId;
                            iteration.ShipmentTotal = ShipmentTotal;
                            iteration.ProductTotal = ProductTotalSum;
                            iteration.TotalCost = TotalCost;
                            iteration.IterationStatus = "success";
                            iteration.CreatedTime = DateTime.Now.ToString();
                            iteration.InvoiceDate = InvoiceDate;
                            iteration.MSRPPercentage = Convert.ToDecimal(TotalCost / MSRPTotal * 100);
                            iteration.TotalMSRP = MSRPTotal;
                            iteration.Quantity = AllExcelSheetData.Sum(p => p.Quantity);
                            _dbContext.SaveChanges();

                            SaveMenifestDB(AllExcelSheetData, webRootPath, iteration.Id, iteration.MSRPPercentage, _dbContext);
                            _HubContext.Clients.All.SendAsync("AddProgress", "Please wait", 100, getlist.Count(), i);
                            Thread.Sleep(1000);

                            Notifications dlnotification = new Notifications();

                            dlnotification.Detail = "Iteration lot-" + ProductLotId + " save in db successfully.";
                            dlnotification.IsSeen = false;
                            dlnotification.status = "Success";
                            dlnotification.IterationId = iteration.Id;
                            dlnotification.NotificationDate = DateTime.Now;
                            _dbContext.Notifications.Add(dlnotification);
                            _dbContext.SaveChanges();
                        }

                        _HubContext.Clients.All.SendAsync("OutofIteration", i + 1, getlist.Count());
                    }

                    var CNCounter1 = _dbContext.Settings.FirstOrDefault();
                    var CNotifyCounter1 = CNCounter1.Notify - 1;
                    var Crendomname1 = _dbContext.Settings.Where(x => x.Id == CNCounter1.Id).FirstOrDefault();
                    Crendomname1.Notify = CNotifyCounter1;
                    _dbContext.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter1);
                }
                catch (Exception ex)
                {
                    DeleteIteration(IterationDeletedId);
                }
            });
            return 0;
            //return Json(new { status = "success" });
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
            return DBSource + "," + XPOfileName.Replace("#", "");
        }
        public static XPOLogistic GetXPoLogisticData(string file, string webRootPath, string SpreadType)
        {
            XPOLogistic data = new XPOLogistic();
            PdfDocument doc = new PdfDocument();

            var DocsName = RandomString(6) + ".docx";
            var xmlName = RandomString(6) + ".xml";

            doc.LoadFromFile(@"" + file + "");

            StringBuilder buffer = new StringBuilder();

            //Read and extract the pdf content

            foreach (PdfPageBase page in doc.Pages)
            {
                buffer.Append(page.ExtractText());
            }
            doc.Close();

            //Create new world document to save pdf content
            Document NewDoc = new Document();
            Spire.Doc.Section section = NewDoc.AddSection();
            var DocxSaveSource = webRootPath + "/Manifest/TemporaryFiles/" + DocsName;
            NewDoc.SaveToFile(DocxSaveSource, Spire.Doc.FileFormat.Docx);

            //Copy all the pdf content in above new docx document

            System.IO.File.WriteAllText(DocxSaveSource, buffer.ToString());


            //Convert the docx in xml to convert into json formate
            Document document = new Document();

            document.LoadFromFile(@"" + DocxSaveSource + "");

            //Save xml file.
            var XMLSaveSource = webRootPath + "/Manifest/TemporaryFiles/" + xmlName;
            document.SaveToFile(XMLSaveSource, Spire.Doc.FileFormat.Xml);


            XmlDocument XmlDoc = new XmlDocument();
            XmlDoc.Load(@"" + XMLSaveSource + "");
            var x = XmlDoc;
            string jsonText = JsonConvert.SerializeXmlNode(XmlDoc);

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(XmlDocument));
                StringReader str_rdr = new StringReader(XmlDoc.InnerXml.ToString());
                var outputResult = serializer.Deserialize(str_rdr);
                string JsonData = JsonConvert.SerializeObject(outputResult);
                //Final output
                var UPCFieldsDataList = JsonConvert.DeserializeObject<Root>(JsonData);
                var SearchableItems = UPCFieldsDataList.OML.sections.section.body.paragraphs.item.ToList();
                if (SpreadType == "2")
                {
                    foreach (var obj in SearchableItems)
                    {
                        if (obj.items != null && obj.items.item.text != null)
                        {
                            var SearchString = obj.items.item.text.Trim();
                            if (SearchString != null)
                            {
                                if (SearchString.Contains("LTL INVOICE#"))
                                {
                                    var InvoiceId = SearchString.Split("# ");
                                    data.InvoiceNO = InvoiceId[1].Trim();
                                }
                                if (SearchString.Contains("TOTAL DUE"))
                                {
                                    var TotalAmount = SearchString.Split("$");
                                    data.TotalAmount = TotalAmount[1].Trim();
                                }
                                ////Get Excel Sheets ID
                                if (SearchString.Trim().Contains("ORDER ID"))
                                {
                                    var PUOrderId = SearchString.Trim();
                                    PUOrderId = PUOrderId.Replace(" ", "");
                                    if (PUOrderId.Contains("NEEDORDERIDSFORPU"))
                                    {

                                        string[] test;
                                        if (PUOrderId.Contains("1PLT"))
                                        {
                                            test = PUOrderId.Split("1PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("NEEDORDERIDSFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                            else if (GetOrderId.Contains("NEEDORDERIDSFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (PUOrderId.Contains("2PLT"))
                                        {
                                            test = PUOrderId.Split("2PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERIDSFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                            else if (GetOrderId.Contains("ORDERIDSFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }
                                        else if (PUOrderId.Contains("3PLT"))
                                        {
                                            test = PUOrderId.Split("3PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERIDSFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                            else if (GetOrderId.Contains("ORDERIDSFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }
                                        else if (PUOrderId.Contains("5PLT"))
                                        {
                                            test = PUOrderId.Split("5PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERIDSFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                            else if (GetOrderId.Contains("ORDERIDSFORPUO:RDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDSFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }

                                    }
                                    else if (PUOrderId.Contains("NEEDORDERIDFORPU"))
                                    {

                                        string[] test;
                                        if (PUOrderId.Contains("1PLT"))
                                        {
                                            test = PUOrderId.Split("1PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("NEEDORDERIDFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                            else if (GetOrderId.Contains("NEEDORDERIDFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (PUOrderId.Contains("2PLT"))
                                        {
                                            test = PUOrderId.Split("2PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERIDFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                            else if (GetOrderId.Contains("NEEDORDERIDFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (PUOrderId.Contains("3PLT"))
                                        {
                                            test = PUOrderId.Split("3PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("NEEDORDERIDFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                            else if (GetOrderId.Contains("NEEDORDERIDFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }
                                        else if (PUOrderId.Contains("5PLT"))
                                        {
                                            test = PUOrderId.Split("5PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("NEEDORDERIDFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                            else if (GetOrderId.Contains("NEEDORDERIDFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERIDFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }

                                    }
                                    else if (PUOrderId.Contains("NEEDORDERID/LOTFORPU"))
                                    {

                                        string[] test;
                                        if (PUOrderId.Contains("1PLT"))
                                        {
                                            test = PUOrderId.Split("1PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("NEEDORDERID/LOTFORPU"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                            else if (GetOrderId.Contains("NEEDORDERID/LOTFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                        }
                                        else if (PUOrderId.Contains("2PLT"))
                                        {
                                            test = PUOrderId.Split("2PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERID/LOTFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                            else if (GetOrderId.Contains("ORDERID/LOTFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                        }
                                        else if (PUOrderId.Contains("3PLT"))
                                        {
                                            test = PUOrderId.Split("3PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERID/LOTFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                            else if (GetOrderId.Contains("ORDERID/LOTFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }
                                        else if (PUOrderId.Contains("5PLT"))
                                        {
                                            test = PUOrderId.Split("5PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDERID/LOTFORPUORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPUORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                            else if (GetOrderId.Contains("ORDERID/LOTFORPU:ORDERID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ORDERID/LOTFORPU:ORDERID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }

                                    }

                                    else if (SearchString.Contains("ORDER ID#S"))
                                    {

                                        string[] test;
                                        if (SearchString.Contains("1 PLT"))
                                        {
                                            test = SearchString.Split("1 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID#S"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID#S");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (SearchString.Contains("2 PLT"))
                                        {
                                            test = SearchString.Split("2 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID#S"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID#S");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (SearchString.Contains("3 PLT"))
                                        {
                                            test = SearchString.Split("3 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID#S"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID#S");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }
                                        else if (SearchString.Contains("5 PLT"))
                                        {
                                            test = SearchString.Split("5 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID#S"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID#S");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }

                                    }
                                    else if (SearchString.Contains("ORDER IDS"))
                                    {

                                        string[] test;
                                        if (SearchString.Contains("1 PLT"))
                                        {
                                            test = SearchString.Split("1 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER IDS"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("IDS");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (SearchString.Contains("2 PLT"))
                                        {
                                            test = SearchString.Split("2 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER IDS"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("IDS");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                        }
                                        else if (SearchString.Contains("3 PLT"))
                                        {
                                            test = SearchString.Split("3 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER IDS"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("IDS");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                        }
                                        else if (SearchString.Contains("5 PLT"))
                                        {
                                            test = SearchString.Split("5 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER IDS"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("IDS");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        string[] test;
                                        if (SearchString.Contains("1 PLT"))
                                        {
                                            test = SearchString.Split("1 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (SearchString.Contains("2 PLT"))
                                        {
                                            test = SearchString.Split("2 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;


                                            }
                                        }
                                        else if (SearchString.Contains("3 PLT"))
                                        {
                                            test = SearchString.Split("3 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }
                                        else if (SearchString.Contains("5 PLT"))
                                        {
                                            test = SearchString.Split("5 PLT");
                                            var IdStrings = string.Empty;
                                            var GetOrderId = test[0];
                                            if (GetOrderId.Contains("ORDER ID"))
                                            {
                                                //get Ids List
                                                string[] IdsWithOrder = GetOrderId.Split("ID");
                                                IdStrings = IdsWithOrder[1];
                                                data.SpreadSheetID = IdStrings;

                                            }
                                        }

                                    }

                                }




                            }

                        }
                    }
                }
                else if (SpreadType == "4")
                {
                    foreach (var obj in SearchableItems)
                    {
                        if (obj.items != null && obj.items.item.text != null)
                        {
                            var SearchString = obj.items.item.text.Trim();
                            if (SearchString.Contains("Invoice Number"))
                            {
                                var InvoiceSplit = SearchString.Split("Invoice Number");
                                var InvoiceNumber = InvoiceSplit[1];
                                if (InvoiceNumber.Contains(":"))
                                {
                                    InvoiceNumber = InvoiceNumber.Trim().Replace(":", " ");
                                    InvoiceNumber = InvoiceNumber.Replace(" ", "");
                                }

                                data.InvoiceNO = InvoiceNumber;

                            }
                            if (SearchString.Contains("Actual Tota"))
                            {
                                if (SearchString.Contains("Actual Total"))
                                {
                                    var TotalAmountSplit = SearchString.Split("Actual Total");
                                    var TotalAmount = TotalAmountSplit[1];
                                    if (TotalAmount.Contains(":"))
                                    {
                                        TotalAmount = TotalAmount.Replace(":", "");
                                    }
                                    if (TotalAmount.Contains("USD"))
                                    {
                                        TotalAmount = TotalAmount.Replace("USD", "");
                                        TotalAmount = TotalAmount.Replace(" ", "");
                                    }
                                    data.TotalAmount = TotalAmount;
                                }
                            }
                            if (SearchString.Contains("PU Num: ORDER#"))
                            {
                                var FirstSplitByPUNUM = SearchString.Split("PU Num:");
                                var GetStringContainingId = FirstSplitByPUNUM[1];
                                var SecondSplit = GetStringContainingId.Split("P/U");
                                var GetSecondStringContainId = SecondSplit[0];
                                var thirdSplit = GetSecondStringContainId.Split("#");
                                var GetIds = thirdSplit[1];
                                data.SpreadSheetID = GetIds;
                            }
                            if (SearchString.Contains("PU Num: Order id"))
                            {
                                var FirstSplitByPUNUM = SearchString.Split("PU Num:");
                                var GetStringContainingId = FirstSplitByPUNUM[1];

                                if (GetStringContainingId.Contains("P/U"))
                                {
                                    var SecondSplit = GetStringContainingId.Split("P/U");
                                    var GetSecondStringContainId = SecondSplit[0];
                                    var thirdSplit = GetSecondStringContainId.Split("#");
                                    var GetIds = thirdSplit[1];
                                    data.SpreadSheetID = GetIds;
                                }
                                else
                                {
                                    var thirdSplit = GetStringContainingId.Split("#");
                                    var GetIds = thirdSplit[1];
                                    data.SpreadSheetID = GetIds;
                                }


                            }
                            else if (SearchString.Contains("PU Num: Order Id"))
                            {
                                var FirstSplitByPUNUM = SearchString.Split("PU Num:");
                                var GetStringContainingId = FirstSplitByPUNUM[1];

                                if (GetStringContainingId.Contains("P/U"))
                                {
                                    var SecondSplit = GetStringContainingId.Split("P/U");
                                    var GetSecondStringContainId = SecondSplit[0];
                                    var thirdSplit = GetSecondStringContainId.Split("#");
                                    var GetIds = thirdSplit[1];
                                    data.SpreadSheetID = GetIds;
                                }
                                else
                                {
                                    var thirdSplit = GetStringContainingId.Split("#");
                                    var GetIds = thirdSplit[1];
                                    data.SpreadSheetID = GetIds;
                                }
                            }
                            else if (SearchString.Contains("PU Num: Order ID"))
                            {
                                var FirstSplitByPUNUM = SearchString.Split("PU Num:");
                                var GetStringContainingId = FirstSplitByPUNUM[1];

                                if (GetStringContainingId.Contains("P/U"))
                                {
                                    var SecondSplit = GetStringContainingId.Split("P/U");
                                    var GetSecondStringContainId = SecondSplit[0];
                                    var thirdSplit = GetSecondStringContainId.Split("#");
                                    var GetIds = thirdSplit[1];
                                    data.SpreadSheetID = GetIds;
                                }
                                else
                                {
                                    var thirdSplit = GetStringContainingId.Split("#");
                                    var GetIds = thirdSplit[1];
                                    data.SpreadSheetID = GetIds;
                                }
                            }
                        }
                    }
                }

                //Deleted Temporary files
                if (System.IO.File.Exists(DocxSaveSource))
                {
                    System.IO.File.Delete(DocxSaveSource);
                }
                if (System.IO.File.Exists(XMLSaveSource))
                {
                    System.IO.File.Delete(XMLSaveSource);
                }

            }
            catch (Exception ex)
            {
                var filename = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(filename, true)) //// true to append data to the file
                {
                    writer.WriteLine("GetXPoLogisticData Error: " + ex.Message);
                }
            }
            return data;
        }
        public static string GetProductInfoes(string file, string webRootPath, string PdfType = "")
        {

            PdfDocument doc = new PdfDocument();
            var requiredInfo = string.Empty;
            var total = string.Empty;
            var ShipmentTotal = string.Empty;
            var DocsName = RandomString(6) + ".docx";
            var xmlName = RandomString(6) + ".xml";
            try
            {
                doc.LoadFromFile(@"" + file + "");

                StringBuilder buffer = new StringBuilder();

                //Read and extract the pdf content

                foreach (PdfPageBase page in doc.Pages)
                {
                    buffer.Append(page.ExtractText());
                }
                doc.Close();

                //Create new world document to save pdf content
                Document NewDoc = new Document();
                Spire.Doc.Section section = NewDoc.AddSection();
                var DocxSaveSource = webRootPath + "/Manifest/TemporaryFiles/" + DocsName;
                NewDoc.SaveToFile(DocxSaveSource, Spire.Doc.FileFormat.Docx);

                //Copy all the pdf content in above new docx document

                System.IO.File.WriteAllText(DocxSaveSource, buffer.ToString());


                //Convert the docx in xml to convert into json formate
                Document document = new Document();

                document.LoadFromFile(@"" + DocxSaveSource + "");

                //Save xml file.
                var XMLSaveSource = webRootPath + "/Manifest/TemporaryFiles/" + xmlName;
                document.SaveToFile(XMLSaveSource, Spire.Doc.FileFormat.Xml);


                XmlDocument XmlDoc = new XmlDocument();
                XmlDoc.Load(@"" + XMLSaveSource + "");
                var x = XmlDoc;
                string jsonText = JsonConvert.SerializeXmlNode(XmlDoc);


                XmlSerializer serializer = new XmlSerializer(typeof(XmlDocument));
                StringReader str_rdr = new StringReader(XmlDoc.InnerXml.ToString());
                var outputResult = serializer.Deserialize(str_rdr);
                string JsonData = JsonConvert.SerializeObject(outputResult);
                //Final output
                var UPCFieldsDataList = JsonConvert.DeserializeObject<Root>(JsonData);

                var SearchableItems = UPCFieldsDataList.OML.sections.section.body.paragraphs.item.ToList();
                var OrderIdIndex = 0;
                var CompanyName = string.Empty;
                var Amount = SearchableItems.FindIndex(a => a.items != null && a.items.item != null && a.items.item.text != null && a.items.item.text.ToLower().Trim().Contains("tax"));
                var TotalQuantityString = SearchableItems[Amount - 3].items.item.text.Trim();
                var InvoiceId = "";
                if (PdfType == "DL")
                {
                    OrderIdIndex = SearchableItems.FindIndex(a => a.items != null && a.items.item != null && a.items.item.text.Contains("Lot ID"));
                    requiredInfo = SearchableItems[OrderIdIndex + 2].items.item.text.Trim();
                    requiredInfo = Regex.Replace(requiredInfo, @"\s+", " ");
                    string[] InvoiceIdLIst = requiredInfo.Split(" ");
                    InvoiceId = InvoiceIdLIst.LastOrDefault();
                }
                else
                {
                    OrderIdIndex = SearchableItems.FindIndex(a => a.items != null && a.items.item != null && a.items.item.text.Contains("Order ID"));
                    requiredInfo = SearchableItems[OrderIdIndex + 1].items.item.text.Trim();
                    string[] InvoiceIdLIst = requiredInfo.Split("  ");
                    InvoiceId = InvoiceIdLIst.FirstOrDefault().Trim();
                }
                var InvoiceDateIndex = SearchableItems.FindIndex(a => a.items != null && a.items.item != null && a.items.item.text.Contains("Date"));
                var InvoiceDateValue = SearchableItems[InvoiceDateIndex + 1].items.item.text.Trim();
                InvoiceDateValue = Regex.Replace(InvoiceDateValue, @"\s+", " ");
                string[] InvoiceDateSplit = InvoiceDateValue.Split(" ");

                var Date = InvoiceDateSplit.Where(p => p.Contains("/") || p.Contains("-")).FirstOrDefault();
                try
                {
                    var checkDateOrNot = Convert.ToDateTime(Date);
                }
                catch (Exception ex)
                {
                    var backslashIndex = Date.IndexOf("/");
                    var stringStart = backslashIndex - 1;
                    var stringEnd = Date.Length;
                    Date = Date.Substring(stringStart, 9);
                }


                foreach (var obj in SearchableItems)
                {
                    if (obj.items != null && obj.items.item.text != null)
                    {
                        var SearchString = obj.items.item.text.Trim();
                        if (SearchString != null)
                        {

                            if (SearchString.Contains("Total"))
                            {
                                var Getstring = SearchString.Trim();
                                string[] splitString = Getstring.Split("$");
                                total = splitString[1];
                            }
                            if (SearchString.Contains("Shipping"))
                            {
                                var Getstring = SearchString.Trim();
                                string[] splitString = Getstring.Split("$");
                                ShipmentTotal = splitString[1];
                            }
                            if (SearchString.Contains("Direct Liquidation LLP"))
                            {
                                CompanyName = "DL";
                            }
                            if (SearchString.Contains("The Recon Group LLP"))
                            {
                                CompanyName = "goTRG";
                            }
                        }

                    }
                }

                //Get InviceId





                //Get TotalQuantity
                TotalQuantityString = Regex.Replace(TotalQuantityString, @"\s+", " ");
                string[] TotalQuantity = TotalQuantityString.Split(" ");
                var Quantity = TotalQuantity.FirstOrDefault();

                requiredInfo = InvoiceId + "|" + total + "|" + ShipmentTotal + "|" + Quantity + "|" + CompanyName + "|" + Date;
                //Deleted Temporary files
                if (System.IO.File.Exists(DocxSaveSource))
                {
                    System.IO.File.Delete(DocxSaveSource);
                }
                if (System.IO.File.Exists(XMLSaveSource))
                {
                    System.IO.File.Delete(XMLSaveSource);
                }
            }
            catch (Exception ex)
            {
                var filename = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(filename, true)) //// true to append data to the file
                {

                    writer.WriteLine("Error in Prodcut Info function: " + ex.Message);
                }
            }
            return requiredInfo;
        }
        public static List<ManifestDBList> GetExcelData(string filename, string ProductInvoice, string ShipmentInvoice, decimal ProductTotalAmount, decimal ShipmentTotalAmount, string webRootPath)
        {            
            var filer123 = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
            using (StreamWriter writer = new StreamWriter(filer123, true)) //// true to append data to the file
            {
                writer.WriteLine("Enter in GetExcelData Function: ");
            }
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext _dbContext = new ApplicationDbContext(Conn);
            string conn = string.Empty;
            List<ManifestDBList> DataList = new List<ManifestDBList>();
            DataTable dtexcel = new DataTable();
            ProductInvoice = "21448056";
            conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filename + ";Extended Properties='Excel 12.0;HDR=NO'";
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            try
            {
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
                            excelOledbConnection.Open();
                            excelDbCommand.CommandText = "SELECT *From [Item Details$]";
                            excelDataAdapter.SelectCommand = excelDbCommand;
                            //Fill datatable from adapter                           
                            excelDataAdapter.Fill(dt);
                            excelOledbConnection.Close();
                            ManifestDetailDB detailmanifest = new ManifestDetailDB();
                            List<ManifestDetailDB> detailmanifestList = new List<ManifestDetailDB>();
                            if (dt.Rows.Count > 0)
                            {
                                var pinvoiceidcheck = _dbContext.ManifestDetailDB.Where(a => a.ProductInvoiceId == ProductInvoice).Count();
                                if (pinvoiceidcheck > 0)
                                {

                                }
                                else
                                {
                                    int upc=1000;
                                    int itemid=1000;
                                    int Locationid=1000;
                                    for (int j = 0; j < dt.Columns.Count; j++)
                                    {
                                        if (dt.Rows[0][j].ToString() == "UPC")
                                        {
                                            upc = j;
                                        }
                                        if (dt.Rows[0][j].ToString() == "Item ID" || dt.Rows[0][j].ToString() == "ItemID")
                                        {
                                            itemid = j;
                                        }
                                        if (dt.Rows[0][j].ToString() == "Location ID" || dt.Rows[0][j].ToString() == "LocationID")
                                        {
                                            Locationid = j;
                                        }
                                    }
                                    
                                    var IgnoreFirstIteration1 = 0;
                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        if (IgnoreFirstIteration1 == 0)
                                        {
                                            IgnoreFirstIteration1 += 1;
                                        }
                                        else
                                        {
                                            detailmanifest = new ManifestDetailDB();
                                            detailmanifest.UPC = dt.Rows[i][upc].ToString();
                                            if (itemid == 1000)
                                            {
                                                detailmanifest.ItemID = "";
                                            }
                                            else
                                            {
                                                detailmanifest.ItemID = dt.Rows[i][itemid].ToString();
                                            }
                                            if (Locationid == 1000)
                                            {
                                                detailmanifest.LocationID = "";
                                            }
                                            else
                                            {
                                                detailmanifest.LocationID = dt.Rows[i][Locationid].ToString();
                                            }                                            
                                            detailmanifest.ProductInvoiceId = ProductInvoice;                                            
                                            detailmanifestList.Add(detailmanifest);                                            
                                        }
                                    }
                                    _dbContext.ManifestDetailDB.AddRange(detailmanifestList);
                                    _dbContext.SaveChanges();
                                }
                                dt.Rows.Clear();
                                dt.Clear();
                            }
                            
                            excelDbCommand.CommandText = "SELECT *From [Summary$]";
                            excelDataAdapter.SelectCommand = excelDbCommand;
                            //Fill datatable from adapter
                            excelDataAdapter.Fill(dt1);
                            excelOledbConnection.Close();
                            var countcheck = dt1.Rows.Count;
                            var IgnoreFirstIteration = 0;
                            foreach (DataRow row in dt1.Rows)
                            {
                                if (IgnoreFirstIteration == 0)
                                {
                                    IgnoreFirstIteration += 1;
                                }
                                else
                                {
                                    ManifestDBList obj = new ManifestDBList();
                                    obj.productTotal = ProductTotalAmount;
                                    obj.shipmentTotal = ShipmentTotalAmount;
                                    obj.ProductInvoiceId = ProductInvoice;
                                    obj.ShipmentOnvoiceId = ShipmentInvoice;
                                    obj.Title = row.ItemArray[0].ToString();
                                    obj.Manufacturer = row.ItemArray[1].ToString();
                                    obj.Category = row.ItemArray[2].ToString();
                                    obj.Model = row.ItemArray[3].ToString();
                                    obj.Functionality = row.ItemArray[4].ToString();
                                    obj.Condition = row.ItemArray[5].ToString();
                                    obj.UPC = row.ItemArray[6].ToString();
                                    obj.Quantity = Convert.ToInt32(row.ItemArray[7]);
                                    obj.RetailPrice = Convert.ToDecimal(row.ItemArray[8]);
                                    obj.ExtendedRetailPrice = Convert.ToDecimal(row.ItemArray[9]);
                                    DataList.Add(obj);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var TextFile = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {
                    writer.WriteLine("Error In Extract Excel Sheeet (" + TextFile + "): " + ex.Message);
                }
            }

            if (DataList.Count > 0)
            {
                var TextFile = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {
                    writer.WriteLine("Excel Data Append data Lenth: " + DataList.Count + ": ");
                }
            }

            return DataList;

        }
        public static List<ManifestDBList> GetExcelDetailData(string filename, string ProductInvoice, string ShipmentInvoice, decimal ProductTotalAmount, decimal ShipmentTotalAmount, string webRootPath)
        {
            var filer123 = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
            using (StreamWriter writer = new StreamWriter(filer123, true)) //// true to append data to the file
            {
                writer.WriteLine("Enter in GetExcelData Function: ");
            }
            string conn = string.Empty;
            List<ManifestDBList> DataList = new List<ManifestDBList>();
            DataTable dtexcel = new DataTable();
            conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filename + ";Extended Properties='Excel 12.0;HDR=NO'";
            DataTable dt = new DataTable();
            try
            {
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
                            excelOledbConnection.Open();
                            excelDbCommand.CommandText = "SELECT *From [Item Details$]";
                            excelDataAdapter.SelectCommand = excelDbCommand;
                            //Fill datatable from adapter
                            excelDataAdapter.Fill(dt);
                            excelOledbConnection.Close();
                            var countcheck = dt.Rows.Count;

                            var IgnoreFirstIteration = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                if (IgnoreFirstIteration == 0)
                                {
                                    IgnoreFirstIteration += 1;
                                }
                                else
                                {
                                    ManifestDBList obj = new ManifestDBList();
                                    obj.productTotal = ProductTotalAmount;
                                    obj.shipmentTotal = ShipmentTotalAmount;
                                    obj.ProductInvoiceId = ProductInvoice;
                                    obj.ShipmentOnvoiceId = ShipmentInvoice;
                                    obj.Title = row.ItemArray[0].ToString();
                                    obj.Manufacturer = row.ItemArray[1].ToString();
                                    obj.Category = row.ItemArray[2].ToString();
                                    obj.Model = row.ItemArray[3].ToString();
                                    obj.Functionality = row.ItemArray[4].ToString();
                                    obj.Condition = row.ItemArray[5].ToString();
                                    obj.UPC = row.ItemArray[6].ToString();
                                    obj.Quantity = Convert.ToInt32(row.ItemArray[7]);
                                    obj.RetailPrice = Convert.ToDecimal(row.ItemArray[8]);
                                    obj.ExtendedRetailPrice = Convert.ToDecimal(row.ItemArray[9]);
                                    DataList.Add(obj);
                                }


                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                var TextFile = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {

                    writer.WriteLine("Error In Extract Excel Sheeet (" + TextFile + "): " + ex.Message);
                }
            }

            if (DataList.Count > 0)
            {
                var TextFile = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {
                    writer.WriteLine("Excel Data Append data Lenth: " + DataList.Count + ": ");
                }
            }
            return DataList;
        }

        public static void SaveMenifestDB(List<ManifestDBList> ManifestList, string webRootPath, int IterationId, decimal MSRPPercentage, ApplicationDbContext _dbContext)
        {

            var TextFile = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
            using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
            {

                writer.WriteLine("Enter in SaveManifestDB Function");
            }
            decimal Sum = 0;
            decimal TotlalERPrice = Convert.ToDecimal(ManifestList.Sum(x => x.ExtendedRetailPrice));

            var GetSaveManifestDB = _dbContext.ManifestDB.ToList();
            try
            {
                var IgnoreFirstIteration = 0;
                foreach (var row in ManifestList)
                {

                    ManifestDB obj = new ManifestDB();
                    obj.IterationID = IterationId;
                    obj.ProductInvoiceId = row.ProductInvoiceId;
                    obj.ShipmentOnvoiceId = row.ShipmentOnvoiceId;
                    obj.Title = row.Title;
                    obj.Manufacturer = row.Manufacturer;
                    obj.Category = row.Category;
                    obj.Model = row.Model;
                    obj.Functionality = row.Functionality;
                    obj.Condition = row.Condition;
                    obj.UPC = row.UPC;
                    obj.Quantity = row.Quantity;
                    obj.RetailPrice = Convert.ToSingle(row.RetailPrice);
                    obj.ExtendedRetailPrice = Convert.ToSingle(row.ExtendedRetailPrice);

                    var RowCost = row.ExtendedRetailPrice;


                    // decimal ProductTotalCost = RowCost / TotlalERPrice * row.productTotal;
                    // decimal ShipmentTotCost = 0;
                    decimal TotalCost = 0;
                    //if (row.ShipmentOnvoiceId !="" && row.shipmentTotal != 0)
                    //{
                    //     ShipmentTotCost = RowCost / TotlalERPrice * row.shipmentTotal;
                    //     TotalCost = ProductTotalCost + ShipmentTotCost;
                    //     obj.ShipmentCost = (float)Math.Round(ShipmentTotCost * 100) / 100;
                    //}
                    //else
                    //{
                    //     TotalCost = ProductTotalCost + 0;
                    //    obj.ShipmentCost = 0;
                    //}
                    TotalCost = row.RetailPrice * (MSRPPercentage / 100);


                    obj.ProductCost = (float)Math.Round(TotalCost * 100) / 100;


                    //Get Upc Quantity
                    var TotalUpcQuantity = 0;

                    //Search upc form list
                    foreach (var inc in ManifestList)
                    {
                        if (inc.UPC == row.UPC)
                        {
                            TotalUpcQuantity += inc.Quantity;
                        }

                    }

                    //Search Upc form DB
                    foreach (var inc in GetSaveManifestDB)
                    {
                        if (inc.UPC == row.UPC)
                        {
                            TotalUpcQuantity += inc.Quantity;
                        }
                    }
                    float PerUpcCost = obj.ProductCost / TotalUpcQuantity;
                    obj.PerUPCPrice = (float)Math.Round(PerUpcCost * 100) / 100;

                    decimal EPC = TotalCost * obj.Quantity;
                    obj.ExtendedPC = (float)Math.Round(EPC * 100) / 100;

                    _dbContext.ManifestDB.Add(obj);


                }
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                var abc = webRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
                using (StreamWriter writer = new StreamWriter(abc, true)) //// true to append data to the file
                {

                    writer.WriteLine("Error while saving Manigest DB " + ex.Message);
                }
            }

        }
        private static Random random = new Random();
        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        private static DataTable GetSchemaFromExcel(OleDbConnection excelOledbConnection)
        {
            return excelOledbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        }
        public static List<ManifestDB> GetManifestRecord()
        {

            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);
            var record = StaticdbContext.ManifestDB.ToList();
            return record;
        }

        public IActionResult GetManifestDBDataTable()
        {
            var TextFile = _webHostEnvironment.WebRootPath + "/Manifest/TemporaryFiles/ErrorINText.txt";
            using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
            {

                writer.WriteLine("Enter in ManifestDB Funtions Function :" + DateTime.Now + "");
            }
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
            var searchValue = Request.Form["search[value]"].FirstOrDefault().ToLower();
            if (searchValue.Contains("trg") || searchValue.Contains("trg-"))
            {
                searchValue = searchValue.Replace("trg", "");
                searchValue = searchValue.Replace("-", "");
            }
            ViewBag.searchValueemp = searchValue;
            //if (searchValue.Contains("TRG-"))
            //{
            //    searchValue = searchValue.Replace("TRG-", "");
            //}
            //Paging Size (10,20,50,100)  
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;
            var orderNo = Request.Form["order[0][column]"].FirstOrDefault();
            var getColumnName = string.Empty;
            var GetTableRecord = dbContext.ManifestTableSettings.Where(p => p.TableName == "ManifestDB Table").FirstOrDefault();

            var ManufectureIndex = GetManifestDBColumnOrderNo("Manufacturer");
            var ManufectureSearchQuery = Request.Form["columns[" + ManufectureIndex + "][search][value]"].FirstOrDefault();
            string[] ManufacturerSplit;
            if (ManufectureSearchQuery != "")
            {
                ManufacturerSplit = ManufectureSearchQuery.Split(";");
                ManufectureSearchQuery = string.Empty;
                foreach (var inc in ManufacturerSplit)
                {
                    ManufectureSearchQuery += inc + ";";
                }
                ManufectureSearchQuery = ManufectureSearchQuery[..^1];
            }

            var CategoryureIndex = GetManifestDBColumnOrderNo("Category");
            var CategorySearchQuery = Request.Form["columns[" + CategoryureIndex + "][search][value]"].FirstOrDefault();
            string[] CategorySplit;
            if (CategorySearchQuery != "")
            {
                CategorySplit = CategorySearchQuery.Split(";");
                CategorySearchQuery = string.Empty;
                foreach (var inc in CategorySplit)
                {
                    CategorySearchQuery += inc + ";";
                }
                CategorySearchQuery = CategorySearchQuery[..^1];
            }
            var AverageRetailPriceIndex = GetManifestDBColumnOrderNo("Average Retail Price");
            var RetailPriceSearchQuery = Request.Form["columns[" + AverageRetailPriceIndex + "][search][value]"].FirstOrDefault();

            string[] RetailPriceSplit;
            float MinRetail = 0;
            float MaxRetail = 0;
            if (RetailPriceSearchQuery != "")
            {
                RetailPriceSplit = RetailPriceSearchQuery.Split("-");
                MinRetail = Convert.ToSingle(RetailPriceSplit[0].Replace("$", ""));
                MaxRetail = Convert.ToSingle(RetailPriceSplit[1].Replace("$", ""));
            }
            var AverageCostIndex = GetManifestDBColumnOrderNo("Average Cost");
            var AverageCostSearchQuery = Request.Form["columns[" + AverageCostIndex + "][search][value]"].FirstOrDefault();
            string[] AverageCostSplit;
            float MinCost = 0;
            float MaxCost = 0;
            if (AverageCostSearchQuery != "")
            {
                AverageCostSplit = AverageCostSearchQuery.Split("-");
                MinCost = Convert.ToSingle(AverageCostSplit[0].Replace("$", ""));
                MaxCost = Convert.ToSingle(AverageCostSplit[1].Replace("$", ""));
            }
            if (GetTableRecord != null)
            {
                GetTableRecord.RecordPerPage = length;
                dbContext.SaveChanges();
            }
            if (orderNo != null)
            {
                getColumnName = dbContext.ManifestDBColumn.Where(p => p.OderNo == Convert.ToInt32(orderNo) + 1).FirstOrDefault().ColumnName;
            }
            // Getting all Customer data  
            //Paging   
            var GetManifestDbColumn = dbContext.ManifestDBColumn.ToList().OrderBy(x => x.OderNo);

            using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
            {

                writer.WriteLine("Save filter data and defaul jquery data table data in variables :" + DateTime.Now + "");
            }
            List<ManifestDBFiltersData> customerData = new List<ManifestDBFiltersData>();
            if (searchValue == "" && (ManufectureSearchQuery == "" || ManufectureSearchQuery == null) && (CategorySearchQuery == "" || CategorySearchQuery == null) && MinRetail == 0 && MaxRetail == 0 && MinCost == 0 && MaxCost == 0 && (sortColumnDirection == "" || sortColumnDirection == null) && getColumnName == "")
            {
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {

                    writer.WriteLine("Enter in Non Searchable condition :" + DateTime.Now + "");
                }
                var SortingOrder = string.Empty;
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {

                    writer.WriteLine("Getting Data (Store Procedure Call) :" + DateTime.Now + "");
                }
                customerData = ManifestDAL.GetManifestDBData(dbContext);
                using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                {

                    writer.WriteLine("Get Data :" + DateTime.Now + "");
                }
            }
            else
            {
                searchValue = searchValue.ToString();
                var SortingOrder = string.Empty;
                if (sortColumnDirection != null)
                {
                    SortingOrder = sortColumnDirection;
                }
                //var stringProperties = typeof(ManifestDB).GetProperties().Where(prop  =>prop.PropertyType == searchValue.GetType());
                var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(searchValue);
                if (checkdigit == true)
                {
                    searchValue = searchValue.Trim();
                    var CheckProductInvoice = dbContext.ManifestIterationList.Where(p => p.ProductInvoices == searchValue || p.ProductInvoices.Contains(searchValue)).FirstOrDefault();
                    if (CheckProductInvoice == null)
                    {
                        if (searchValue.Contains("$"))

                        {
                            searchValue = searchValue.Replace("$", "").Trim();
                        }
                        if (searchValue.Contains(","))
                        {
                            searchValue = searchValue.Replace(",", "").Trim();
                        }
                        searchValue = searchValue.Trim();
                        using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                        {

                            writer.WriteLine("Getting Data (Store Procedure Call) :" + DateTime.Now + "");
                        }
                        var checkitemid = dbContext.ManifestDetailDB.Where(a => a.ItemID == searchValue).Count();
                        if (checkitemid > 0)
                        {
                            customerData = dbContext.ManifestDBFiltersData.FromSqlRaw("Get_ManifestDetailDB_Data @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9", parameters: new object[] { getColumnName, SortingOrder, searchValue, "", CategorySearchQuery, ManufectureSearchQuery, MinRetail, MaxRetail, MinCost, MaxCost }).ToList();
                        }
                        else
                        {
                            customerData = dbContext.ManifestDBFiltersData.FromSqlRaw("Get_ManifestDB_Data @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9", parameters: new object[] { getColumnName, SortingOrder, searchValue, "", CategorySearchQuery, ManufectureSearchQuery, MinRetail, MaxRetail, MinCost, MaxCost }).ToList();
                        }
                        using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                        {

                            writer.WriteLine("Get Data :" + DateTime.Now + "");
                        }
                    }
                }
                else
                {
                    searchValue = searchValue.Trim().Replace("  ", " ");
                    string[] SearchSplit;
                    if (searchValue != "")
                    {
                        SearchSplit = searchValue.Split(" ");
                        searchValue = string.Empty;
                        var searchLenth = SearchSplit.Count();
                        foreach (var inc in SearchSplit)
                        {
                            if (searchLenth != 1)
                            {
                                searchValue += '"' + inc + '"' + " AND ";
                            }
                            else
                            {
                                searchValue += '"' + inc + '"';
                            }

                            searchLenth--;
                        }
                    }

                    decimal? NumberSearch = null;
                    if (searchValue != "")
                    {
                        var stringSplit = searchValue.Trim().Split(" ");
                        //var finalstring = "";
                        //var preference = 1;
                        //foreach(var inc in stringSplit)
                        //{
                        //    if(preference == 1)
                        //    {
                        //        finalstring = "'"+inc+"'";
                        //    }
                        //    else
                        //    {
                        //        finalstring = finalstring+"and"+ "'" + inc + "'";
                        //    }
                        //}
                    }
                    using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                    {

                        writer.WriteLine("Getting Data :" + DateTime.Now + "");
                    }
                    customerData = dbContext.ManifestDBFiltersData.FromSqlRaw("Get_ManifestDB_Data @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9", parameters: new object[] { getColumnName, SortingOrder, "", searchValue, CategorySearchQuery, ManufectureSearchQuery, MinRetail, MaxRetail, MinCost, MaxCost }).ToList();
                    using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
                    {

                        writer.WriteLine("Get Data :" + DateTime.Now + "");
                    }
                }
            }
            using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
            {

                writer.WriteLine("Pagination :" + DateTime.Now + "");
            }
            var data = customerData.Skip(skip).Take(pageSize).ToList();
            var scrapdata = dbContext.UPCScrapedData.ToList();
            recordsTotal = customerData.Count();
            using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
            {

                writer.WriteLine("Appending data According to Customize View :" + DateTime.Now + "");
            }
            List<List<string>> list1 = new List<List<string>>();

            foreach (var inc in data)
            {
                List<string> list = new List<string>();
                foreach (var columnCheck in GetManifestDbColumn)
                {
                    if (columnCheck.IsShow == true && columnCheck.IdentityNo == 3)
                    {
                        list.Add(inc.Title);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 4)
                    {
                        list.Add(inc.Manufacturer);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 5)
                    {
                        list.Add(inc.Category);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 6)
                    {
                        list.Add(inc.Model);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 7)
                    {
                        list.Add(inc.Functionality);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 8)
                    {
                        list.Add(inc.Condition);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 9)
                    {

                        list.Add("<button type='button' style='background:none; border:none; color:blue' data-toggle='modal' data-target='#BarCodeModel' onclick='GeBarcode(this)' id='" + inc.UPC + "' value='" + inc.UPC + "'>" + inc.UPC + "</button><img  class='copyupc' style='cursor: pointer;margin-left: 9px;height: 26px;' src='/assets/images/copyiconn.png' alt='copy'/>");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 10)
                    {
                        list.Add(inc.SumofQuantity.ToString());
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 11)
                    {
                        list.Add("<button type='button' style='background:none; border:none; color:blue' data-toggle='modal' data-target='#RetailPricesModel' onclick='GetRetailPrices(this)' value='" + inc.UPC + "'>" + string.Format("{0:c}", inc.RetailPriceAverage) + "</button>");

                    }

                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 13)
                    {
                        list.Add("<button type='button' style='background:none; border:none; color:blue' data - toggle='modal' data-target='#AverageCostModel' onclick = 'GetProductCost(this)' value = '" + inc.UPC + "')'>" + string.Format("{0:c}", inc.AverageCost) + "</button>");
                    }

                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 15)
                    {
                        list.Add("$" + inc.SumOfExtendedCost + "");
                    }

                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 17)
                    {
                        list.Add("$" + inc.AveragePerUPCPrice + "");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 18)
                    {
                        var GetImage = scrapdata.Where(p => p.UPC == inc.UPC).FirstOrDefault();
                        if (GetImage != null && GetImage.CoverPicture != null && GetImage.CoverPicture.Contains("http"))
                        {
                            var path = ManifestDAL.DonwoadAndSaveImage(GetImage.CoverPicture, inc.UPC, dbContext);
                            if (path != "")
                            {
                                list.Add("<button  type='button' class='btn' data-toggle='modal' data-target='#UpcImageModel' onclick='UpcImageGet(this)' value = '" + inc.UPC + "' style='border:none; border:none'><img src='" + GetImage.CoverPicture + "' style='width:70px; height:60px'></button>");
                            }
                            else
                            {
                                list.Add("<p style='color:#4e73df'>Not Available</p>");
                            }
                        }
                        else
                        {
                            if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                            {
                                list.Add("<button  type='button' class='btn' data-toggle='modal' data-target='#UpcImageModel' onclick='UpcImageGet(this)' value = '" + inc.UPC + "' style='border:none; border:none'><img src='" + GetImage.CoverPicture + "' style='width:70px; height:60px'></button>");
                            }
                            else
                            {
                                list.Add("<p style='color:#4e73df'>Not Available</p>");
                            }
                        }

                    }
                }
                list1.Add(list);
            }
            //total number of rows count   
            using (StreamWriter writer = new StreamWriter(TextFile, true)) //// true to append data to the file
            {

                writer.WriteLine("Sending response :" + DateTime.Now + "");
            }
            recordsTotal = customerData.Count();
            var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };
            //Returning Json Data  

            return Ok(jsonData);

        }
        public IActionResult GetManifestDBByIdDataTable()
        {

            var Id = HttpContext.Request.Form["Id"].FirstOrDefault();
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

            var ManufectureIndex = GetColumnOrderNo("Manufacturer");
            var ManufectureSearchQuery = Request.Form["columns[" + ManufectureIndex + "][search][value]"].FirstOrDefault();
            string[] manufacturersplit;

            if (ManufectureSearchQuery != "")
            {
                manufacturersplit = ManufectureSearchQuery.Split(";");
                ManufectureSearchQuery = string.Empty;
                foreach (var inc in manufacturersplit)
                {
                    ManufectureSearchQuery += inc + ";";
                }


                ManufectureSearchQuery = ManufectureSearchQuery[..^1];
            }

            //ManufectureSearchQuery = "," + ManufectureSearchQuery + ",";

            var CategoryureIndex = GetColumnOrderNo("Category");
            var CategorySearchQuery = Request.Form["columns[" + CategoryureIndex + "][search][value]"].FirstOrDefault();
            string[] CategorySplit;

            if (CategorySearchQuery != "")
            {
                CategorySplit = CategorySearchQuery.Split(";");
                CategorySearchQuery = string.Empty;
                foreach (var inc in CategorySplit)
                {
                    CategorySearchQuery += inc + ";";
                }
                CategorySearchQuery = CategorySearchQuery[..^1];
            }


            //CategorySearchQuery = "," + CategorySearchQuery + ",";
            var RetailPriceIndex = GetColumnOrderNo("Retail Price");
            var RetailPriceSearchQuery = Request.Form["columns[" + RetailPriceIndex + "][search][value]"].FirstOrDefault();
            var rootPath = _webHostEnvironment.WebRootPath;
            string[] RetailPriceSplit;
            float MinRetail = 0;
            float MaxRetail = 0;
            if (RetailPriceSearchQuery != "")
            {
                RetailPriceSplit = RetailPriceSearchQuery.Split("-");
                MinRetail = Convert.ToSingle(RetailPriceSplit[0].Replace("$", ""));
                MaxRetail = Convert.ToSingle(RetailPriceSplit[1].Replace("$", ""));
            }


            var ProductCostIndex = GetColumnOrderNo("Product Cost");
            var ProductCostSearchQuery = Request.Form["columns[" + ProductCostIndex + "][search][value]"].FirstOrDefault();
            string[] ProductCostSplit;
            float MinProductCost = 0;
            float MaxProductCost = 0;
            if (ProductCostSearchQuery != "")
            {
                ProductCostSplit = ProductCostSearchQuery.Split("-");
                MinProductCost = Convert.ToSingle(ProductCostSplit[0].Replace("$", ""));
                MaxProductCost = Convert.ToSingle(ProductCostSplit[1].Replace("$", ""));
            }


            //Paging Size (10,20,50,100)  
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;
            var orderNo = Request.Form["order[0][column]"].FirstOrDefault();
            var getColumnName = string.Empty;

            var GetTableRecord = dbContext.ManifestTableSettings.Where(p => p.TableName == "Manifest Iteration Detail Table").FirstOrDefault();
            if (GetTableRecord != null)
            {
                GetTableRecord.RecordPerPage = length;
                dbContext.SaveChanges();
            }

            if (orderNo != null)
            {
                getColumnName = dbContext.ManifestColumns.Where(p => p.OderNo == Convert.ToInt32(orderNo) + 1).FirstOrDefault().ColumnName;

            }

            // Getting all Customer data  

            //Paging   


            var id = Convert.ToInt32(Id);

            var GetManifestIterationDetailColumn = dbContext.ManifestColumns.ToList().OrderBy(x => x.OderNo);
            var UPCImages = dbContext.UPCScrapedData.Select(p => new { p.UPC, p.CoverPicture });

            List<ManifestDB> customerData = new List<ManifestDB>();
            if (searchValue == "" && ManufectureSearchQuery == "" && CategorySearchQuery == "" && RetailPriceSearchQuery == "" && ProductCostSearchQuery == "")
            {

                var SortingOrder = string.Empty;
                if (sortColumnDirection != null)
                {
                    SortingOrder = sortColumnDirection;
                }
                customerData = dbContext.ManifestDB.FromSqlRaw("GET_ITERATION_Detail_SORTED_DATA @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9,@p10", parameters: new object[] { getColumnName, SortingOrder, Id, "", "", CategorySearchQuery, ManufectureSearchQuery, MaxRetail, MinRetail, MaxProductCost, MinProductCost }).ToList();
                //var customerData = GetIterationDetailSortedData(id, getColumnName, sortColumnDirection);
            }
            else
            {

                var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(searchValue);
                var SortingOrder = string.Empty;
                if (sortColumnDirection != null)
                {
                    SortingOrder = sortColumnDirection;
                }
                //IQueryable<ManifestDB> customerData = GetIterationDetailSortedData(id, getColumnName, sortColumnDirection);
                if (checkdigit == true)
                {
                    searchValue = searchValue.Trim();

                    var CheckProductInvoice = dbContext.ManifestIterationList.Where(p => p.ProductInvoices == searchValue || p.ProductInvoices.Contains(searchValue)).FirstOrDefault();
                    if (CheckProductInvoice == null)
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

                    searchValue = searchValue.Trim();
                    customerData = dbContext.ManifestDB.FromSqlRaw("GET_ITERATION_Detail_SORTED_DATA @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9,@p10", parameters: new object[] { getColumnName, SortingOrder, Id, searchValue, "", CategorySearchQuery, ManufectureSearchQuery, MaxRetail, MinRetail, MaxProductCost, MinProductCost }).ToList();

                    //customerData = customerData.Where(p => p.IterationID == id && (p.UPC == searchValue.ToString()
                    //               || p.Title.Contains(searchValue)
                    //               || p.Manufacturer.Contains(searchValue == "" ? p.Title : searchValue)
                    //               || p.ProductInvoiceId.Contains(searchValue == "" ? p.ProductInvoiceId : searchValue)
                    //               || p.ShipmentOnvoiceId.Contains(searchValue == "" ? p.ShipmentOnvoiceId : searchValue)
                    //               || p.Category.Contains(searchValue == "" ? p.Category : searchValue)
                    //               || p.Model.Contains(searchValue == "" ? p.Model : searchValue)
                    //               || p.Functionality.Contains(searchValue == "" ? p.Functionality : searchValue)
                    //               || p.Condition.Contains(searchValue == "" ? p.Condition : searchValue)
                    //               || p.Quantity == Convert.ToDouble(searchValue)
                    //               || p.RetailPrice == (searchValue == "" ? p.RetailPrice : Convert.ToSingle(searchValue))
                    //               || p.ExtendedRetailPrice == (searchValue == "" ? p.ExtendedRetailPrice : Convert.ToSingle(searchValue))
                    //               || p.ProductCost == (searchValue == "" ? p.ProductCost : Convert.ToSingle(searchValue))
                    //               || p.ExtendedPC == (searchValue == "" ? p.ExtendedPC : Convert.ToSingle(searchValue)))
                    //               && p.Manufacturer == (ManufectureSearchQuery == null ? p.Manufacturer : ManufectureSearchQuery)
                    //               && p.Category == (CategorySearchQuery == null ? p.Category : CategorySearchQuery)
                    //               && p.RetailPrice >= (MinRetail == 0 ? p.RetailPrice : MinRetail)
                    //               && p.RetailPrice <= (MaxRetail == 0 ? p.RetailPrice : MaxRetail)
                    //               && p.ProductCost >= (MinProductCost == 0 ? p.ProductCost : MinProductCost)
                    //               && p.ProductCost <= (MaxProductCost == 0 ? p.ProductCost : MaxProductCost)).ToList();

                }
                else
                {
                    searchValue = searchValue.Trim().ToLower();
                    string[] SearchSplit;
                    if (searchValue != "")
                    {
                        SearchSplit = searchValue.Split(" ");
                        searchValue = string.Empty;
                        var searchLenth = SearchSplit.Count();
                        foreach (var inc in SearchSplit)
                        {
                            if (searchLenth != 1)
                            {
                                searchValue += '"' + inc + '"' + " AND ";
                            }
                            else
                            {
                                searchValue += '"' + inc + '"';
                            }

                            searchLenth--;
                        }
                    }
                    customerData = dbContext.ManifestDB.FromSqlRaw("GET_ITERATION_Detail_SORTED_DATA @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9,@p10", parameters: new object[] { getColumnName, SortingOrder, Id, "", searchValue, CategorySearchQuery, ManufectureSearchQuery, MaxRetail, MinRetail, MaxProductCost, MinProductCost }).ToList();

                    //customerData = customerData.Where(p => p.IterationID == id && (p.UPC.ToLower().Contains(searchValue == "" ? p.UPC : searchValue)
                    //               || p.Title.ToLower().Contains(searchValue == "" ? p.Title : searchValue)
                    //               || p.Manufacturer.ToLower().Contains(searchValue == "" ? p.Manufacturer : searchValue)
                    //               || p.Category.ToLower().Contains(searchValue == "" ? p.Category : searchValue)
                    //               || p.Model.ToLower().Contains(searchValue == "" ? p.Model : searchValue)
                    //               || p.Functionality.ToLower().Contains(searchValue == "" ? p.Functionality : searchValue)
                    //               || p.Condition.ToLower().Contains(searchValue == "" ? p.Condition : searchValue))
                    //               && p.Manufacturer == (ManufectureSearchQuery == "" ? p.Manufacturer : ManufectureSearchQuery)
                    //               && p.Category == (CategorySearchQuery == "" ? p.Category : CategorySearchQuery)
                    //               && p.RetailPrice >= (MinRetail == 0 ? p.RetailPrice : MinRetail)
                    //               && p.RetailPrice <= (MaxRetail == 0 ? p.RetailPrice : MaxRetail)
                    //               && p.ProductCost >= (MinProductCost == 0 ? p.ProductCost : MinProductCost)
                    //               && p.ProductCost <= (MaxProductCost == 0 ? p.ProductCost : MaxProductCost)).ToList();

                }

            }
            var data = customerData.Skip(skip).Take(pageSize).ToArray();
            var scrapdata = dbContext.UPCScrapedData.ToList();



            List<List<string>> list1 = new List<List<string>>();
            foreach (var inc in data)
            {
                List<string> list = new List<string>();

                foreach (var columnCheck in GetManifestIterationDetailColumn)
                {
                    if (columnCheck.IsShow == true && columnCheck.IdentityNo == 1)
                    {
                        list.Add(inc.ShipmentOnvoiceId);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 2)
                    {
                        list.Add(inc.ProductInvoiceId);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 3)
                    {
                        list.Add(inc.Title);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 4)
                    {
                        list.Add(inc.Manufacturer);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 5)
                    {
                        list.Add(inc.Category);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 6)
                    {
                        list.Add(inc.Model);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 7)
                    {
                        list.Add(inc.Functionality);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 8)
                    {
                        list.Add(inc.Condition);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 9)
                    {
                        list.Add(inc.UPC);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 10)
                    {
                        list.Add(inc.Quantity.ToString());
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 11)
                    {
                        list.Add(string.Format("{0:c}", inc.RetailPrice));
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 12)
                    {
                        list.Add(string.Format("{0:c}", inc.ExtendedRetailPrice));
                    }

                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 14)
                    {
                        list.Add(string.Format("{0:c}", inc.ProductCost));
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 15)
                    {
                        list.Add(string.Format("{0:c}", inc.ExtendedPC));
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 16)
                    {
                        var GetImage = scrapdata.Where(p => p.UPC == inc.UPC).FirstOrDefault();
                        if (GetImage != null && GetImage.CoverPicture != null && GetImage.CoverPicture.Contains("http"))
                        {
                            var path = ManifestDAL.DonwoadAndSaveImage(GetImage.CoverPicture, inc.UPC, dbContext);
                            if (path != "")
                            {
                                list.Add("<button  type='button' class='btn' data-toggle='modal' data-target='#UpcImageModel' onclick='UpcImageGet(this)' value = '" + inc.UPC + "' style='border:none; border:none'><img src='" + GetImage.CoverPicture + "' style='width:70px; height:60px'></button>");
                            }
                            else
                            {
                                list.Add("<p style='color:#4e73df'>Not Available</p>");
                            }
                        }
                        else
                        {
                            if (GetImage != null && GetImage.CoverPicture != "" && GetImage.CoverPicture != null)
                            {
                                list.Add("<button  type='button' class='btn' data-toggle='modal' data-target='#UpcImageModel' onclick='UpcImageGet(this)' value = '" + inc.UPC + "' style='border:none; border:none'><img src='" + GetImage.CoverPicture + "' style='width:70px; height:60px'></button>");
                            }
                            else
                            {
                                list.Add("<p style='color:#4e73df'>Not Available</p>");
                            }
                        }

                    }
                }
                list1.Add(list);

            }
            //total number of rows count   
            recordsTotal = customerData.Count();
            var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };
            //Returning Json Data  
            return Ok(jsonData);
        }
        public static List<ManifestIterationList> GetManifestIteration()
        {

            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);
            var record = StaticdbContext.ManifestIterationList.Where(p => p.IterationStatus == "success").ToList();
            List<ManifestIterationList> list = new List<ManifestIterationList>();
            foreach (var inc in record)
            {
                var XPO = false;
                var ProductPDF = false;
                var ExcelFile = false;
                var CheckXPO = StaticdbContext.ManifestPdf.Where(p => p.ManifestIterationID == inc.Id && p.PdfType == 2).FirstOrDefault();
                if (CheckXPO != null)
                {
                    XPO = true;
                }
                var CheckProductPdf = StaticdbContext.ManifestPdf.Where(p => p.ManifestIterationID == inc.Id && p.PdfType == 1).ToList();
                if (CheckProductPdf.Count != 0)
                {

                    ProductPDF = true;
                }
                var CheckExcelFile = StaticdbContext.ManifestExcel.Where(p => p.ManifestIterationID == inc.Id).ToList();
                if (CheckProductPdf.Count != 0)
                {
                    ExcelFile = true;
                }
                list.Add(inc);

            }
            return list;
        }
        public static DateTime DatetimeConverter(string datestring)
        {
            var getDate = Convert.ToDateTime(datestring.Split(",")[0]);
            return getDate.Date;
        }
        public IActionResult GetManifestIterationList()
        {

            var Id = HttpContext.Request.Form["Id"].FirstOrDefault();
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
            var DateRangValue = dbContext.ManifestIterationListColumns.Where(p => p.ColumnName.ToLower() == "invoice date").FirstOrDefault();
            var DateRang = DateRangValue.OderNo - 1;
            var DateRangSearchQuery = Request.Form["columns[" + DateRang + "][search][value]"].FirstOrDefault();
            string[] DateRangSplit;
            DateTime MinDate = DateTime.MinValue;
            DateTime MaxDate = DateTime.MinValue;
            if (DateRangSearchQuery != "")
            {
                DateRangSplit = DateRangSearchQuery.Split("|");
                // MinDate = DateTime.ParseExact(DateRangSplit[0].Substring(0, 33), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                MinDate = Convert.ToDateTime(DateRangSplit[0]);
                //MaxDate = DateTime.ParseExact(DateRangSplit[0], "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture); 
                MaxDate = Convert.ToDateTime(DateRangSplit[1]);
            }

            var GetTableRecord = dbContext.ManifestTableSettings.Where(p => p.TableName == "Manifest Iteration Table").FirstOrDefault();
            if (GetTableRecord != null)
            {
                GetTableRecord.RecordPerPage = length;
                dbContext.SaveChanges();
            }

            if (orderNo != null)
            {
                getColumnName = dbContext.ManifestIterationListColumns.Where(p => p.OderNo == Convert.ToInt32(orderNo)).FirstOrDefault().ColumnName;
            }
            //Paging Size (10,20,50,100)  
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            // Getting all Customer data  
            var id = Convert.ToInt32(Id);

            var GetManifestIterationlColumn = dbContext.ManifestIterationListColumns.ToList().OrderBy(x => x.OderNo);
            List<ManifestIterationList> customerData = new List<ManifestIterationList>();
            if (searchValue == "" && DateRangSearchQuery == "")
            {
                var SortingOrder = string.Empty;
                if (sortColumnDirection != null)
                {
                    SortingOrder = sortColumnDirection;
                }

                customerData = dbContext.ManifestIterationList.FromSqlRaw("GET_ITERATION_SORTED_DATA @p0,@p1", parameters: new[] { getColumnName, SortingOrder }).ToList();

                //SortData according to order and column name



            }
            else
            {

                var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(searchValue);
                var SortingOrder = string.Empty;
                if (sortColumnDirection != null)
                {
                    SortingOrder = sortColumnDirection;
                }
                customerData = dbContext.ManifestIterationList.FromSqlRaw("GET_ITERATION_SORTED_DATA @p0,@p1", parameters: new[] { getColumnName, SortingOrder }).ToList();

                if (checkdigit == true)
                {
                    searchValue = searchValue.Trim();
                    var CheckProductInvoice = dbContext.ManifestIterationList.Where(p => p.ProductInvoices == searchValue || p.ProductInvoices.Contains(searchValue)).FirstOrDefault();
                    if (CheckProductInvoice == null)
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
                    customerData = customerData.Where(p => (p.Id == Convert.ToDouble(Convert.ToDecimal(searchValue == "" ? p.Id.ToString() : searchValue))
                                   || p.IterationName.Contains(searchValue == "" ? p.IterationName : searchValue) || p.ShipmentInvoice.Contains(searchValue == "" ? p.ShipmentInvoice : searchValue)
                                   || p.ProductInvoices.Contains(searchValue == "" ? p.ProductInvoices : searchValue) || p.MSRPPercentage == Convert.ToDecimal(searchValue == "" ? p.MSRPPercentage.ToString() : searchValue)
                                   || p.TotalCost == Convert.ToDecimal(searchValue == "" ? p.TotalCost.ToString() : searchValue) || p.TotalMSRP == Convert.ToDecimal(searchValue == "" ? p.TotalMSRP.ToString() : searchValue)
                                   || p.ProductTotal == Convert.ToDecimal(searchValue == "" ? p.ProductTotal.ToString() : searchValue)
                                   || p.ShipmentTotal == Convert.ToDecimal(searchValue == "" ? p.ShipmentTotal.ToString() : searchValue)
                                   || p.SpreadType == (searchValue == "" ? p.SpreadType.ToString() : searchValue.ToString()))
                                   && (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date >= (MinDate.Date == DateTime.MinValue ? (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date : MinDate.Date)
                                   && (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date <= (MaxDate.Date == DateTime.MinValue ? (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date : MaxDate.Date) && p.IterationStatus == "success").ToList();



                }
                else
                {


                    searchValue = searchValue.Trim().ToLower();
                    var SpreadCheck = string.Empty;
                    if (searchValue.ToLower() == "dl")
                    {
                        SpreadCheck = "1";

                    }
                    else if (searchValue.ToLower() == "xpo")
                    {
                        SpreadCheck = "2";

                    }
                    else if (searchValue.ToLower() == "gotrg")
                    {
                        SpreadCheck = "3";

                    }
                    else if (searchValue.ToLower() == "fq")
                    {
                        SpreadCheck = "4";

                    }
                    customerData = customerData.Where(p => (p.IterationName.ToLower().Contains(searchValue == "" ? p.IterationName : searchValue) || p.ShipmentInvoice.Contains(searchValue == "" ? p.ShipmentInvoice : searchValue)
                                    || p.ProductInvoices.Contains(searchValue == "" ? p.ProductInvoices : searchValue)
                                    || p.SpreadType == (SpreadCheck == "" ? SpreadCheck : SpreadCheck))
                                   && (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date >= (MinDate.Date == DateTime.MinValue ? (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date : MinDate.Date)
                                   && (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date <= (MaxDate.Date == DateTime.MinValue ? (Convert.ToDateTime(p.InvoiceDate.Split(",")[0])).Date : MaxDate.Date) && p.IterationStatus == "success").ToList();

                }
            }
            var data = customerData.Skip(skip).Take(pageSize).ToArray();
            List<List<string>> list1 = new List<List<string>>();

            foreach (var inc in data)
            {
                var getManifestData = dbContext.ManifestDB.Where(p => p.IterationID == inc.Id).ToList();
                List<string> list = new List<string>();
                list.Add("<input type='checkbox' class='deleteCheckbox' value='" + inc.Id + "' >");
                foreach (var columnCheck in GetManifestIterationlColumn)
                {
                    if (columnCheck.IsShow == true && columnCheck.IdentityNo == 1)
                    {
                        list.Add(inc.Id.ToString());
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 2)
                    {
                        list.Add("<a class='IterationName' href='/Manifest/Index?IterationId=" + inc.Id + "' style='font-weight:bold; cursor: pointer'>" + inc.IterationName + "</a>");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 3)
                    {
                        list.Add(inc.ShipmentInvoice);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 4)
                    {
                        list.Add(inc.ProductInvoices);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 5)
                    {
                        list.Add(string.Format("{0:c}", inc.ShipmentTotal) + "  (" + (float)Math.Round((inc.ShipmentTotal / inc.TotalCost * 100) * 100) / 100 + "%)");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 6)
                    {
                        list.Add(string.Format("{0:c}", inc.ProductTotal));
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 7)
                    {
                        list.Add(string.Format("{0:c}", inc.TotalCost));
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 8)
                    {
                        list.Add(inc.MSRPPercentage.ToString() + "%");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 9)
                    {
                        list.Add(string.Format("{0:c}", inc.TotalMSRP));
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 10)
                    {
                        if (inc.SpreadType == "1")
                        {
                            list.Add("DL");

                        }
                        else if (inc.SpreadType == "2")
                        {
                            list.Add("XPO");

                        }
                        else if (inc.SpreadType == "3")
                        {
                            list.Add("goTRG");

                        }
                        else if (inc.SpreadType == "4")
                        {
                            list.Add("FQ");

                        }
                        else
                        {
                            list.Add(inc.SpreadType);
                        }

                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 11)
                    {
                        list.Add("<button type='button' id='ProductPdf' onclick='ShowRelativeFile(" + inc.Id + ")' class='btnpdf'><i class='fa fa-download'></i></button>");

                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 14)
                    {
                        list.Add("<button type='button' class='btnpdf' onclick='DeleteIteration(" + inc.Id + ")'><i class='fa fa-trash-alt'></i></button>");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 15)
                    {
                        list.Add("" + Convert.ToDateTime(inc.CreatedTime.Split(",")[0]).ToString("yyyy/MM/dd HH:mm tt") + "");
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 16)
                    {
                        list.Add(inc.InvoiceDate);
                    }
                    else if (columnCheck.IsShow == true && columnCheck.IdentityNo == 17)
                    {
                        list.Add("" + inc.Quantity + "");
                    }
                }
                list1.Add(list);
            }
            recordsTotal = customerData.Count();
            var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };
            //Returning Json Data  
            return Ok(jsonData);

        }
        public IActionResult DeleteErrorManifest(int Id)
        {
            try
            {
                var GetRootPath = _webHostEnvironment.WebRootPath;
                var GetIteration = dbContext.ManifestIterationList.Where(p => p.Id == Id).FirstOrDefault();
                var GetManifestDb = dbContext.ManifestDB.Where(p => p.IterationID == GetIteration.Id).ToList();

                dbContext.ManifestDB.RemoveRange(GetManifestDb);
                dbContext.ManifestIterationList.Remove(GetIteration);
                dbContext.SaveChanges();
                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message });
            }
        }
        public IActionResult DeleteIteration(int Id)
        {
            try
            {
                var GetRootPath = _webHostEnvironment.WebRootPath;
                var GetIteration = dbContext.ManifestIterationList.Where(p => p.Id == Id).FirstOrDefault();
                var GetPdfFile = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == GetIteration.Id).ToList();
                var GetExcelFile = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == GetIteration.Id).ToList();
                var GetManifestDb = dbContext.ManifestDB.Where(p => p.IterationID == GetIteration.Id).ToList();
                var IterationNotification = dbContext.Notifications.Where(p => p.IterationId == GetIteration.Id).FirstOrDefault();
                dbContext.ManifestDB.RemoveRange(GetManifestDb);
                if (IterationNotification == null)
                {
                    foreach (var inc in GetPdfFile)
                    {
                        var FileName = GetRootPath + inc.PdfSource;
                        if (System.IO.File.Exists(FileName))
                        {
                            System.IO.File.Delete(FileName);
                        }
                        var getIndivisualFIle = dbContext.ManifestPdf.Where(p => p.Id == inc.Id).FirstOrDefault();
                        dbContext.ManifestPdf.Remove(getIndivisualFIle);
                    }
                    foreach (var inc in GetExcelFile)
                    {
                        var FileName = GetRootPath + inc.Excelource;
                        if (System.IO.File.Exists(FileName))
                        {
                            System.IO.File.Delete(FileName);
                        }
                        var getIndivisualFIle = dbContext.ManifestExcel.Where(p => p.Id == inc.Id).FirstOrDefault();
                        dbContext.ManifestExcel.Remove(getIndivisualFIle);
                    }
                }
                dbContext.ManifestIterationList.Remove(GetIteration);
                dbContext.SaveChanges();
                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message });
            }
        }
        public static bool CheckFileAvaialbility(int Id, int pdfType)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var Check = false;
            if (pdfType == 1)
            {
                var record = StaticdbContext.ManifestPdf.Where(p => p.PdfType == pdfType && p.ManifestIterationID == Id).FirstOrDefault();
                if (record == null)
                {
                    Check = false;
                }
                else
                {
                    Check = true;
                }
            }
            else if (pdfType == 2)
            {
                var record = StaticdbContext.ManifestPdf.Where(p => p.PdfType == pdfType && p.ManifestIterationID == Id).FirstOrDefault();
                if (record == null)
                {
                    Check = false;
                }
                else
                {
                    Check = true;
                }
            }
            else if (pdfType == 3)
            {
                var record = StaticdbContext.ManifestExcel.Where(p => p.ManifestIterationID == Id).FirstOrDefault();
                if (record == null)
                {
                    Check = false;
                }
                else
                {
                    Check = true;
                }
            }
            return Check;

        }
        //= $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        public static List<ManifestPdfList> Getpdf(int IterationId, int PdfType)
        {

            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var _accessor = new HttpContextAccessor();
            var PhysicalRoot = _accessor.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            var host = _accessor.HttpContext.Request.Host.Value;



            List<ManifestPdfList> list = new List<ManifestPdfList>();
            if (PdfType == 1 || PdfType == 2)
            {
                var record = StaticdbContext.ManifestPdf.Where(p => p.ManifestIterationID == IterationId && p.PdfType == PdfType).ToList();
                foreach (var inc in record)
                {
                    ManifestPdfList data = new ManifestPdfList();
                    data.FileNmae = inc.FileName;
                    data.viewSource = PhysicalRoot.WebRootPath + inc.PdfSource.Replace("/", "\\");
                    data.DownloadSource = PhysicalRoot.WebRootPath + inc.PdfSource.Replace("/", "\\");
                    list.Add(data);

                }
            }
            else
            {
                var record = StaticdbContext.ManifestExcel.Where(p => p.ManifestIterationID == IterationId).ToList();
                foreach (var inc in record)
                {
                    ManifestPdfList data = new ManifestPdfList();
                    data.FileNmae = inc.FileName;
                    data.viewSource = PhysicalRoot.WebRootPath + inc.Excelource.Replace("/", "\\");
                    data.DownloadSource = PhysicalRoot.WebRootPath + inc.Excelource.Replace("/", "\\");
                    list.Add(data);

                }
            }

            return list;
        }
        public async Task<IActionResult> DownloadFile(string fileSource, string filename)
        {

            var net = new WebClient();
            var data = net.DownloadData(fileSource);
            var content = new System.IO.MemoryStream(data);
            var contentType = "APPLICATION/octet-stream";
            var fileName = filename;
            return File(content, contentType, fileName);
        }
        public IActionResult DownloadBulk()
        {

            var GetIterations = dbContext.ManifestIterationList.Where(p => p.IterationStatus == "success").ToList();
            using (ZipFile zip = new ZipFile())
            {
                var randomstrinb = RandomString(4);
                zip.AlternateEncodingUsage = ZipOption.AsNecessary;

                string webRootPath = _webHostEnvironment.WebRootPath + "/Manifest/BulkDownloadSet/ManifestFiles" + randomstrinb + DateTime.Now.ToString("yyyy-MMM-dd");

                var getSouceFolder = Directory.CreateDirectory(webRootPath);

                var UniqueYears = GetIterations.Select(p => Convert.ToDateTime(p.InvoiceDate.Split(",")[0]).Date.Year).Distinct().ToList();

                foreach (var year in UniqueYears)
                {
                    var YearFoulder = Directory.CreateDirectory(getSouceFolder.FullName + "/" + year);
                    var YearRelatedIteration = GetIterations.Where(p => Convert.ToDateTime(p.InvoiceDate.Split(",")[0]).Date.Year == year).ToList();
                    if (YearRelatedIteration != null)
                    {
                        foreach (var obj in YearRelatedIteration)
                        {

                            var GetPdf = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == obj.Id).ToList();

                            var getExcel = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == obj.Id).ToList();

                            var iterationSource = Directory.CreateDirectory(YearFoulder.FullName + "/" + obj.IterationName);

                            if (GetPdf.Count != 0)
                            {
                                foreach (var pdf in GetPdf)
                                {
                                    System.IO.File.Copy(_webHostEnvironment.WebRootPath + pdf.PdfSource, iterationSource.FullName + "/" + pdf.FileName, true);
                                }
                            }
                            if (getExcel.Count != 0)
                            {
                                foreach (var excel in getExcel)
                                {
                                    System.IO.File.Copy(_webHostEnvironment.WebRootPath + excel.Excelource, iterationSource.FullName + "/" + excel.FileName, true);
                                }
                            }
                        }
                    }
                }
                zip.AddDirectory(getSouceFolder.FullName);
                string zipName = String.Format("ManifestFiles_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    zip.Save(memoryStream);
                    return File(memoryStream.ToArray(), "application/zip", zipName);
                }
            }
        }
        public IActionResult DownloadById(int Id)
        {
            var ID = Convert.ToInt32(Id);
            var GetIterations = dbContext.ManifestIterationList.Where(p => p.Id == ID).FirstOrDefault();
            using (ZipFile zip = new ZipFile())
            {
                var randomstrinb = RandomString(4);
                zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                string webRootPath = _webHostEnvironment.WebRootPath + "/Manifest/BulkDownloadSet/ManifestFiles" + randomstrinb + DateTime.Now.ToString("yyyy-MMM-dd");
                var getSouceFolder = System.IO.Directory.CreateDirectory(webRootPath);
                var shipmentPdf = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == GetIterations.Id && p.status == "success");
                var GetPdf = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == GetIterations.Id && p.status == GetIterations.IterationStatus).ToList();
                var getExcel = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == GetIterations.Id && p.status == GetIterations.IterationStatus).ToList();
                var iterationSource = System.IO.Directory.CreateDirectory(getSouceFolder.FullName + "/" + GetIterations.IterationName);

                foreach (var pdf in shipmentPdf)
                {
                    System.IO.File.Copy(_webHostEnvironment.WebRootPath + pdf.PdfSource, iterationSource.FullName + "/" + pdf.FileName, true);
                }
                foreach (var pdf in GetPdf)
                {
                    System.IO.File.Copy(_webHostEnvironment.WebRootPath + pdf.PdfSource, iterationSource.FullName + "/" + pdf.FileName, true);
                }
                foreach (var excel in getExcel)
                {
                    System.IO.File.Copy(_webHostEnvironment.WebRootPath + excel.Excelource, iterationSource.FullName + "/" + excel.FileName, true);
                }

                zip.AddDirectory(getSouceFolder.FullName);
                string zipName = String.Format("ManifestFiles_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    zip.Save(memoryStream);
                    return File(memoryStream.ToArray(), "application/zip", zipName);
                }
            }

        }
        public FileResult OpenPDF(string source)

        {
            string PDFpath = source;
            byte[] abc = System.IO.File.ReadAllBytes(PDFpath);
            System.IO.File.WriteAllBytes(PDFpath, abc);
            MemoryStream ms = new MemoryStream(abc);
            return new FileStreamResult(ms, "application/pdf");
        }
        public IActionResult UpdateManifestDBData(string SpreadType, string UpdateType, string InvoiceId, string TotalAmount, string ProductInvoice)
        {
            var Total = Convert.ToDecimal(TotalAmount);
            decimal ERPTotal = 0;
            try
            {

                if (SpreadType == "1" || SpreadType == "3")
                {
                    if (UpdateType == "1")
                    {
                        var AllManifestDB = dbContext.ManifestDB.ToList();
                        var DLManifestDB = dbContext.ManifestDB.Where(p => p.ProductInvoiceId == InvoiceId).ToList();
                        if (DLManifestDB.Count() != 0)
                        {
                            //Get Extended Retail price sume
                            foreach (var inc in DLManifestDB)
                            {
                                ERPTotal += Convert.ToDecimal(inc.ExtendedRetailPrice);
                            }
                            //UpdateManifest the ManifestDB
                            foreach (var inc in DLManifestDB)
                            {
                                var obj = dbContext.ManifestDB.Where(p => p.Id == inc.Id).FirstOrDefault();

                                var RowCost = Convert.ToDecimal(inc.ExtendedRetailPrice);
                                decimal ProductTotalCost = RowCost / ERPTotal * Total;

                                decimal TotalCost = ProductTotalCost + Convert.ToDecimal(obj.ShipmentCost);

                                obj.ProductCost = (float)Math.Round(TotalCost * 100) / 100;
                                //Get Upc Quantity
                                var TotalUpcQuantity = 0;
                                foreach (var upc in AllManifestDB)
                                {
                                    if (upc.UPC == inc.UPC)
                                    {
                                        TotalUpcQuantity += upc.Quantity;
                                    }
                                }
                                float PerUpcCost = obj.ProductCost / TotalUpcQuantity;
                                obj.PerUPCPrice = (float)Math.Round(PerUpcCost * 100) / 100;

                                decimal EPC = TotalCost * obj.Quantity;
                                obj.ExtendedPC = (float)Math.Round(EPC * 100) / 100;

                                dbContext.SaveChanges();
                            }
                        }
                        else
                        {
                            return Json(new { status = "NotFount", message = "Data Not Found Against this Invoice Id." });
                        }

                    }
                }
                else if (SpreadType == "2" || SpreadType == "4")
                {
                    if (UpdateType == "1")
                    {
                        var SId = 0;
                        var getShipmentInvoiceId = dbContext.ManifestDB.Where(p => p.ProductInvoiceId == InvoiceId).FirstOrDefault();
                        if (getShipmentInvoiceId != null)
                        {
                            SId = getShipmentInvoiceId.IterationID;
                        }


                        //Get Extended retail Price total 
                        var GetRecord = dbContext.ManifestDB.Where(p => p.IterationID == SId).ToList();
                        if (GetRecord.Count() != 0)
                        {
                            ERPTotal = Convert.ToDecimal(GetRecord.Sum(p => p.ExtendedRetailPrice));
                        }

                        //Update ManifestDBData 
                        var GetManifestProductData = dbContext.ManifestDB.Where(p => p.ProductInvoiceId == InvoiceId).ToList();
                        if (GetManifestProductData.Count() != 0)
                        {
                            foreach (var UpdateManifest in GetManifestProductData)
                            {
                                var obj = dbContext.ManifestDB.Where(p => p.Id == UpdateManifest.Id).FirstOrDefault();

                                var RowCost = Convert.ToDecimal(UpdateManifest.ExtendedRetailPrice);
                                decimal ProductTotalCost = RowCost / ERPTotal * Total;

                                decimal TotalCost = ProductTotalCost + Convert.ToDecimal(obj.ShipmentCost);

                                obj.ProductCost = (float)Math.Round(TotalCost * 100) / 100;
                                //Get Upc Quantity
                                var TotalUpcQuantity = 0;
                                foreach (var upc in GetRecord)
                                {
                                    if (upc.UPC == UpdateManifest.UPC)
                                    {
                                        TotalUpcQuantity += upc.Quantity;
                                    }
                                }
                                float PerUpcCost = obj.ProductCost / TotalUpcQuantity;
                                obj.PerUPCPrice = (float)Math.Round(PerUpcCost * 100) / 100;

                                decimal EPC = TotalCost * obj.Quantity;
                                obj.ExtendedPC = (float)Math.Round(EPC * 100) / 100;



                                dbContext.SaveChanges();
                            }
                        }
                        else
                        {
                            return Json(new { status = "NotFount", message = "Data Not Found Against this Invoice Id." });
                        }
                    }
                    else if (UpdateType == "2")
                    {
                        //Get Extended retail Price total 

                        List<ManifestDB> GetRecord = new List<ManifestDB>();
                        if (ProductInvoice == "" || ProductInvoice == null)
                        {
                            GetRecord = dbContext.ManifestDB.Where(p => p.ShipmentOnvoiceId == InvoiceId).ToList();
                        }
                        else if (ProductInvoice != "" || ProductInvoice != null)
                        {
                            var GetCompareShipmentInvoicIUd = dbContext.ManifestDB.Where(p => p.ProductInvoiceId == ProductInvoice).FirstOrDefault();
                            GetRecord = dbContext.ManifestDB.Where(p => p.ShipmentOnvoiceId == GetCompareShipmentInvoicIUd.ShipmentOnvoiceId).ToList();
                        }

                        if (GetRecord.Count() != 0)
                        {

                            ERPTotal = Convert.ToDecimal(GetRecord.Sum(p => p.ExtendedRetailPrice));

                            //Update ManifestDBData 
                            foreach (var UpdateManifest in GetRecord)
                            {
                                var obj = dbContext.ManifestDB.Where(p => p.Id == UpdateManifest.Id).FirstOrDefault();

                                var RowCost = Convert.ToDecimal(UpdateManifest.ExtendedRetailPrice);
                                decimal ShipmentTotlaCost = RowCost / ERPTotal * Total;

                                decimal TotalCost = Convert.ToDecimal(obj.ProductCost) + ShipmentTotlaCost;
                                obj.ShipmentCost = (float)Math.Round(ShipmentTotlaCost * 100) / 100;
                                obj.ProductCost = (float)Math.Round(TotalCost * 100) / 100;
                                //Get Upc Quantity
                                var TotalUpcQuantity = 0;
                                foreach (var upc in GetRecord)
                                {
                                    if (upc.UPC == UpdateManifest.UPC)
                                    {
                                        TotalUpcQuantity += upc.Quantity;
                                    }
                                }
                                float PerUpcCost = obj.ProductCost / TotalUpcQuantity;
                                obj.PerUPCPrice = (float)Math.Round(PerUpcCost * 100) / 100;

                                decimal EPC = TotalCost * obj.Quantity;
                                obj.ExtendedPC = (float)Math.Round(EPC * 100) / 100;

                                if (ProductInvoice != "" || ProductInvoice != null)
                                {
                                    obj.ShipmentOnvoiceId = InvoiceId;
                                }

                                dbContext.SaveChanges();
                            }

                        }
                        else
                        {
                            return Json(new { status = "NotFount", message = "Data Not Found Against this Invoice Id." });
                        }
                    }
                }
                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "success", message = ex.Message });
            }
        }
        public static List<ManifestColumns> GetColumns()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestColumns.ToList();
            return record;
        }
        public static List<ManifestDBColumn> GetManifestDbColumns()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestDBColumn.ToList();
            return record;
        }
        public static List<ManifestIterationListColumns> GetManifestIterationColumns()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestIterationListColumns.ToList();
            return record;
        }
        [HttpPost]
        public IActionResult CustomeManifestIterationDetailView(
            int shipInvoice, int productInvoice,
            int title, int category, int manufature,
            int model, int fucntionality,
            int condition, int upc,
            int quantity, int retailprice, int extendedRetialPrice,
            int productcoset,
            int extendpc,
            int image,
            string[] ColumsList)
        {
            try
            {

                int preferenceFirst = 1;
                foreach (var id in ColumsList)
                {
                    var Id = Convert.ToInt32(id);
                    var Column = dbContext.ManifestColumns.Find(Id);
                    Column.OderNo = preferenceFirst;
                    dbContext.SaveChanges();
                    preferenceFirst += 1;
                }



                //Save hide or show colunm
                var SInvoice = dbContext.ManifestColumns.Where(p => p.IdentityNo == 1).FirstOrDefault();
                if (SInvoice != null)
                {
                    SInvoice.IsShow = Convert.ToBoolean(shipInvoice);
                }
                var PInvoice = dbContext.ManifestColumns.Where(p => p.IdentityNo == 2).FirstOrDefault();
                if (PInvoice != null)
                {
                    PInvoice.IsShow = Convert.ToBoolean(productInvoice);
                }

                var Title = dbContext.ManifestColumns.Where(p => p.IdentityNo == 3).FirstOrDefault();
                if (Title != null)
                {
                    Title.IsShow = Convert.ToBoolean(title);
                }
                var Manufacture = dbContext.ManifestColumns.Where(p => p.IdentityNo == 4).FirstOrDefault();
                if (Manufacture != null)
                {
                    Manufacture.IsShow = Convert.ToBoolean(manufature);
                }
                var Category = dbContext.ManifestColumns.Where(p => p.IdentityNo == 5).FirstOrDefault();
                if (Category != null)
                {
                    Category.IsShow = Convert.ToBoolean(category);
                }
                var Model = dbContext.ManifestColumns.Where(p => p.IdentityNo == 6).FirstOrDefault();
                if (Model != null)
                {
                    Model.IsShow = Convert.ToBoolean(model);
                }
                var Functionality = dbContext.ManifestColumns.Where(p => p.IdentityNo == 7).FirstOrDefault();
                if (Functionality != null)
                {
                    Functionality.IsShow = Convert.ToBoolean(fucntionality);
                }
                var Condition = dbContext.ManifestColumns.Where(p => p.IdentityNo == 8).FirstOrDefault();
                if (Condition != null)
                {
                    Condition.IsShow = Convert.ToBoolean(condition);
                }

                var UPC = dbContext.ManifestColumns.Where(p => p.IdentityNo == 9).FirstOrDefault();
                if (UPC != null)
                {
                    UPC.IsShow = Convert.ToBoolean(upc);
                }
                var Quantity = dbContext.ManifestColumns.Where(p => p.IdentityNo == 10).FirstOrDefault();
                if (Quantity != null)
                {
                    Quantity.IsShow = Convert.ToBoolean(quantity);
                }
                var RetailPrice = dbContext.ManifestColumns.Where(p => p.IdentityNo == 11).FirstOrDefault();
                if (RetailPrice != null)
                {
                    RetailPrice.IsShow = Convert.ToBoolean(retailprice);
                }
                var ExtendedRetailPrice = dbContext.ManifestColumns.Where(p => p.IdentityNo == 12).FirstOrDefault();
                if (ExtendedRetailPrice != null)
                {
                    ExtendedRetailPrice.IsShow = Convert.ToBoolean(extendedRetialPrice);
                }
                var ShipmentCost = dbContext.ManifestColumns.Where(p => p.IdentityNo == 13).FirstOrDefault();

                var ProducstCost = dbContext.ManifestColumns.Where(p => p.IdentityNo == 14).FirstOrDefault();
                if (ProducstCost != null)
                {
                    ProducstCost.IsShow = Convert.ToBoolean(productcoset);
                }
                var ExtendedPC = dbContext.ManifestColumns.Where(p => p.IdentityNo == 15).FirstOrDefault();
                if (ExtendedPC != null)
                {
                    ExtendedPC.IsShow = Convert.ToBoolean(extendpc);
                }
                var Image = dbContext.ManifestColumns.Where(p => p.IdentityNo == 16).FirstOrDefault();
                if (Image != null)
                {
                    Image.IsShow = Convert.ToBoolean(image);
                }
                dbContext.SaveChanges();

                //Save Order
                var ShowPreference = 1;
                var HidePreference = dbContext.ManifestColumns.Where(p => p.IsShow == true).ToList().Count();
                foreach (var id in ColumsList)
                {
                    var Id = Convert.ToInt32(id);
                    var column = dbContext.ManifestColumns.Where(p => p.Id == Id).FirstOrDefault();
                    if (column.IsShow == true)
                    {
                        column.OderNo = ShowPreference;
                        dbContext.SaveChanges();
                        ShowPreference += 1;
                    }
                    else
                    {
                        column.OderNo = HidePreference + 1;
                        dbContext.SaveChanges();
                        HidePreference += 1;
                    }
                }
                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "error" });
            }
        }
        [HttpPost]
        public IActionResult CustomViewManifestDBColumn(
            int title, int category, int manufature,
            int model, int fucntionality,
            int condition, int upc,
            int sumOfQuantity, int averageRetailPrice,
            int averageCost, int sumOfExtendedCost,
            int averagePerUPCCost,
            int Image,
            string[] ColumsList)
        {
            try
            {
                //Save Order
                int preference = 1;
                foreach (var id in ColumsList)
                {
                    var Id = Convert.ToInt32(id);
                    var Column = dbContext.ManifestDBColumn.Find(Id);
                    Column.OderNo = preference;
                    dbContext.SaveChanges();
                    preference += 1;
                }
                //Save hide or show colunm

                var Title = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 3).FirstOrDefault();
                if (Title != null)
                {
                    Title.IsShow = Convert.ToBoolean(title);
                }
                var Manufacture = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 4).FirstOrDefault();
                if (Manufacture != null)
                {
                    Manufacture.IsShow = Convert.ToBoolean(manufature);
                }
                var Category = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 5).FirstOrDefault();
                if (Category != null)
                {
                    Category.IsShow = Convert.ToBoolean(category);
                }
                var Model = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 6).FirstOrDefault();
                if (Model != null)
                {
                    Model.IsShow = Convert.ToBoolean(model);
                }
                var Functionality = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 7).FirstOrDefault();
                if (Functionality != null)
                {
                    Functionality.IsShow = Convert.ToBoolean(fucntionality);
                }
                var Condition = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 8).FirstOrDefault();
                if (Condition != null)
                {
                    Condition.IsShow = Convert.ToBoolean(condition);
                }

                var UPC = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 9).FirstOrDefault();
                if (UPC != null)
                {
                    UPC.IsShow = Convert.ToBoolean(upc);
                }
                var SumOfQuantity = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 10).FirstOrDefault();
                if (SumOfQuantity != null)
                {
                    SumOfQuantity.IsShow = Convert.ToBoolean(sumOfQuantity);
                }
                var AverageRetailPrice = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 11).FirstOrDefault();
                if (AverageRetailPrice != null)
                {
                    AverageRetailPrice.IsShow = Convert.ToBoolean(averageRetailPrice);
                }
                var AaverageCost = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 13).FirstOrDefault();
                if (AaverageCost != null)
                {
                    AaverageCost.IsShow = Convert.ToBoolean(averageCost);
                }
                var SumofExtendedCost = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 15).FirstOrDefault();
                if (SumofExtendedCost != null)
                {
                    SumofExtendedCost.IsShow = Convert.ToBoolean(sumOfExtendedCost);
                }

                var AveragePerUPCCost = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 17).FirstOrDefault();
                if (AveragePerUPCCost != null)
                {
                    AveragePerUPCCost.IsShow = Convert.ToBoolean(averagePerUPCCost);
                }
                var image = dbContext.ManifestDBColumn.Where(p => p.IdentityNo == 18).FirstOrDefault();
                if (image != null)
                {
                    image.IsShow = Convert.ToBoolean(Image);
                }
                dbContext.SaveChanges();

                //Save Order
                var ShowPreference = 1;
                var HidePreference = dbContext.ManifestDBColumn.Where(p => p.IsShow == true).ToList().Count();
                foreach (var id in ColumsList)
                {
                    var Id = Convert.ToInt32(id);
                    var column = dbContext.ManifestDBColumn.Where(p => p.Id == Id).FirstOrDefault();
                    if (column.IsShow == true)
                    {
                        column.OderNo = ShowPreference;
                        dbContext.SaveChanges();
                        ShowPreference += 1;
                    }
                    else
                    {
                        column.OderNo = HidePreference + 1;
                        dbContext.SaveChanges();
                        HidePreference += 1;
                    }
                }
                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "error" });
            }
        }
        [HttpPost]
        public IActionResult CustomeManifestIterationListDetailView(int iterationid,
               int iterationname,
               int shippmentinvoice,
               int productinvoice,
               int shipmentCost,
               int productcost,
               int totalcosts,
               int totalmsrp,
               int msrppercentage,
               int creatingdatetime,
               int spreadtype,
               int files,
               int delete,
               string[] ColumsList,
               int invoiceDate,
               int quantity)
        {
            try
            {
                //Save Order
                int preference = 1;
                foreach (var id in ColumsList)
                {
                    var Id = Convert.ToInt32(id);
                    var Column = dbContext.ManifestIterationListColumns.Find(Id);
                    Column.OderNo = preference;
                    dbContext.SaveChanges();
                    preference += 1;
                }
                //Save hide or show colunm
                var IterationId = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 1).FirstOrDefault();
                if (IterationId != null)
                {
                    IterationId.IsShow = Convert.ToBoolean(iterationid);
                }
                var IterationName = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 2).FirstOrDefault();
                if (IterationName != null)
                {
                    IterationName.IsShow = Convert.ToBoolean(iterationname);
                }

                var ShipmentInvoice = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 3).FirstOrDefault();
                if (ShipmentInvoice != null)
                {
                    ShipmentInvoice.IsShow = Convert.ToBoolean(shippmentinvoice);
                }
                var ProductInvoice = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 4).FirstOrDefault();
                if (ProductInvoice != null)
                {
                    ProductInvoice.IsShow = Convert.ToBoolean(productinvoice);
                }
                var ShipmentCost = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 5).FirstOrDefault();
                if (ShipmentCost != null)
                {
                    ShipmentCost.IsShow = Convert.ToBoolean(shipmentCost);
                }
                var ProductCost = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 6).FirstOrDefault();
                if (ProductCost != null)
                {
                    ProductCost.IsShow = Convert.ToBoolean(productcost);
                }
                var TotalCost = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 7).FirstOrDefault();
                if (TotalCost != null)
                {
                    TotalCost.IsShow = Convert.ToBoolean(totalcosts);
                }
                var MSRPPercentage = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 8).FirstOrDefault();
                if (MSRPPercentage != null)
                {
                    MSRPPercentage.IsShow = Convert.ToBoolean(msrppercentage);
                }

                var TotalMSRP = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 9).FirstOrDefault();
                if (TotalMSRP != null)
                {
                    TotalMSRP.IsShow = Convert.ToBoolean(totalmsrp);
                }
                var SpreadType = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 10).FirstOrDefault();
                if (SpreadType != null)
                {
                    SpreadType.IsShow = Convert.ToBoolean(spreadtype);
                }
                var IterationFile = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 11).FirstOrDefault();
                if (IterationFile != null)
                {
                    IterationFile.IsShow = Convert.ToBoolean(files);
                }
                var Delete = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 14).FirstOrDefault();
                if (Delete != null)
                {
                    Delete.IsShow = Convert.ToBoolean(delete);
                }
                var CreatedDateTime = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 15).FirstOrDefault();
                if (CreatedDateTime != null)
                {
                    CreatedDateTime.IsShow = Convert.ToBoolean(creatingdatetime);
                }
                var InvoiceDate = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 16).FirstOrDefault();
                if (InvoiceDate != null)
                {
                    InvoiceDate.IsShow = Convert.ToBoolean(invoiceDate);
                }
                var Quantity = dbContext.ManifestIterationListColumns.Where(p => p.IdentityNo == 17).FirstOrDefault();
                if (InvoiceDate != null)
                {
                    Quantity.IsShow = Convert.ToBoolean(quantity);
                }
                dbContext.SaveChanges();



                //Save Order
                var ShowPreference = 1;
                var HidePreference = dbContext.ManifestIterationListColumns.Where(p => p.IsShow == true).ToList().Count();
                foreach (var id in ColumsList)
                {
                    var Id = Convert.ToInt32(id);
                    var column = dbContext.ManifestIterationListColumns.Where(p => p.Id == Id).FirstOrDefault();
                    if (column.IsShow == true)
                    {
                        column.OderNo = ShowPreference;
                        dbContext.SaveChanges();
                        ShowPreference += 1;
                    }
                    else
                    {
                        column.OderNo = HidePreference + 1;
                        dbContext.SaveChanges();
                        HidePreference += 1;
                    }
                }
                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "error" });
            }
        }
        public IActionResult ShowRelativeFile(int Id, string FileStatus)
        {

            var _accessor = new HttpContextAccessor();
            var GetIteration = dbContext.ManifestIterationList.Where(p => p.Id == Id).FirstOrDefault();
            var PhysicalRoot = _accessor.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            var host = _accessor.HttpContext.Request.Host.Value;
            var filetype = string.Empty;
            List<ManifestPdfList> list = new List<ManifestPdfList>();

            var ShipmentFile = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == Id && p.PdfType == 2 && p.status == "success").ToList();
            var ProductInvoice = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == Id && p.PdfType == 1 && p.status == GetIteration.IterationStatus).ToList();
            var ExcelManifestFile = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == Id && p.status == GetIteration.IterationStatus).ToList();
            foreach (var inc in ShipmentFile)
            {
                ManifestPdfList data = new ManifestPdfList();
                data.FileNmae = inc.FileName;
                data.viewSource = PhysicalRoot.WebRootPath + inc.PdfSource.Replace("/", "\\");
                data.DownloadSource = PhysicalRoot.WebRootPath + inc.PdfSource.Replace("/", "\\");
                data.FileMood = "pdf";
                list.Add(data);
            }
            foreach (var inc in ProductInvoice)
            {
                ManifestPdfList data = new ManifestPdfList();
                data.FileNmae = inc.FileName;
                data.viewSource = PhysicalRoot.WebRootPath + inc.PdfSource.Replace("/", "\\");
                data.DownloadSource = PhysicalRoot.WebRootPath + inc.PdfSource.Replace("/", "\\");
                data.FileMood = "pdf";
                list.Add(data);
            }
            foreach (var inc in ExcelManifestFile)
            {
                ManifestPdfList data = new ManifestPdfList();
                data.FileNmae = inc.FileName;
                data.viewSource = PhysicalRoot.WebRootPath + inc.Excelource.Replace("/", "\\");
                data.DownloadSource = PhysicalRoot.WebRootPath + inc.Excelource.Replace("/", "\\");
                data.FileMood = "excel";
                list.Add(data);
            }
            var IterationType = string.Empty;
            if (GetIteration.SpreadType == "1")
            {
                IterationType = "DL Files";
            }
            else if (GetIteration.SpreadType == "2")
            {
                IterationType = "XPO File";
            }
            else if (GetIteration.SpreadType == "3")
            {
                IterationType = "goTRG Files";
            }
            else if (GetIteration.SpreadType == "4")
            {
                IterationType = "FQ File";
            }
            else
            {
                IterationType = GetIteration.SpreadType + "Files";
            }



            return Json(new { status = "success", list = list, FileMoodtype = IterationType, FileType = filetype, IterationId = GetIteration.Id });
        }
        public IActionResult BulkDelete(string[] IterationList)
        {
            try
            {
                foreach (var item in IterationList)
                {
                    var ConvertId = Convert.ToInt32(item);
                    var GetRootPath = _webHostEnvironment.WebRootPath;
                    var GetIteration = dbContext.ManifestIterationList.Where(p => p.Id == ConvertId).FirstOrDefault();
                    var GetPdfFile = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == GetIteration.Id).ToList();
                    var GetExcelFile = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == GetIteration.Id).ToList();
                    var GetManifestDb = dbContext.ManifestDB.Where(p => p.IterationID == GetIteration.Id).ToList();

                    dbContext.ManifestDB.RemoveRange(GetManifestDb);
                    if (dbContext.Notifications.Where(p => p.IterationId == ConvertId).FirstOrDefault() == null)
                    {
                        foreach (var inc in GetPdfFile)
                        {
                            var FileName = GetRootPath + inc.PdfSource;
                            if (System.IO.File.Exists(FileName))
                            {
                                System.IO.File.Delete(FileName);
                            }
                            var getIndivisualFIle = dbContext.ManifestPdf.Where(p => p.Id == inc.Id).FirstOrDefault();
                            dbContext.ManifestPdf.Remove(getIndivisualFIle);
                        }
                        foreach (var inc in GetExcelFile)
                        {
                            var FileName = GetRootPath + inc.Excelource;
                            if (System.IO.File.Exists(FileName))
                            {
                                System.IO.File.Delete(FileName);
                            }
                            var getIndivisualFIle = dbContext.ManifestExcel.Where(p => p.Id == inc.Id).FirstOrDefault();
                            dbContext.ManifestExcel.Remove(getIndivisualFIle);
                        }

                    }

                    dbContext.ManifestIterationList.Remove(GetIteration);
                    dbContext.SaveChanges();
                }

                return Json(new { status = "success" });
            }
            catch (Exception ex)
            {
                return Json(new { status = "success", Message = ex.Message });
            }
        }

        public IActionResult GetNotifications()
        {
            var Record = dbContext.Notifications.Where(p => p.IsSeen == false).OrderByDescending(p => p.Id).ToList();
            return Json(new { status = "success", list = Record });

        }

        public IActionResult DeleteNotification()
        {

            var record = dbContext.Notifications.Where(p => p.IsSeen == false).ToList();
            if (record != null)
            {
                foreach (var inc in record)
                {
                    var obj = dbContext.Notifications.Where(p => p.Id == inc.Id).FirstOrDefault();
                    obj.IsSeen = true;
                }

                dbContext.SaveChanges();
                return Json(new { status = "success" });
            }
            else
            {
                return Json(new { status = "error" });
            }
        }

        public IActionResult SaveSettings(string quantityRelax, int Scheduledtime)
        {
            var record = dbContext.Settings.FirstOrDefault();
            if (record != null)
            {
                record.QuantityRelax = quantityRelax;
                record.ScheduleTime = Scheduledtime;
                dbContext.SaveChanges();
            }
            else
            {
                Settings obj = new Settings();
                obj.QuantityRelax = quantityRelax;
                obj.ScheduleTime = Scheduledtime;
                dbContext.Settings.Add(obj);
                dbContext.SaveChanges();
            }
            return Json(new { status = "success" });
        }
        public IActionResult GetQuantityValue()
        {
            var Record = dbContext.Settings.FirstOrDefault();
            return Json(new { status = "success", quantity = Record.QuantityRelax, ScheduleTime = Record.ScheduleTime });
        }
        public IActionResult GetRetailPrices(string UPC)
        {
            var record = dbContext.ManifestDB.Where(p => p.UPC == UPC.Trim()).ToList();

            List<dynamic> list = new List<dynamic>();
            if (record != null)
            {
                foreach (var inc in record)
                {
                    var getIterationName = dbContext.ManifestIterationList.Where(p => p.Id == inc.IterationID).FirstOrDefault();
                    list.Add(new
                    {
                        iterationName = getIterationName.IterationName,
                        invoiceDate = getIterationName.InvoiceDate,
                        retailPrice = string.Format("{0:c}", inc.RetailPrice)
                    });
                }
                return Json(new { status = "success", Data = list });
            }
            else
            {
                return Json(new { status = "error" });
            }
        }
        public IActionResult GetProductCost(string UPC)
        {
            var record = dbContext.ManifestDB.Where(p => p.UPC == UPC.Trim()).ToList();

            List<dynamic> list = new List<dynamic>();
            if (record != null)
            {
                foreach (var inc in record)
                {
                    var getIterationName = dbContext.ManifestIterationList.Where(p => p.Id == inc.IterationID).FirstOrDefault();
                    list.Add(new
                    {
                        iterationName = getIterationName.IterationName,
                        invoiceDate = getIterationName.InvoiceDate,
                        productCost = string.Format("{0:c}", inc.ProductCost)
                    });

                }
                return Json(new { status = "success", Data = list });
            }
            else
            {
                return Json(new { status = "error" });
            }
        }

        public static string GetTablePerPage(int Id)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestTableSettings.Where(p => p.Id == Id).FirstOrDefault();
            return record.RecordPerPage;
        }
        public static int GetColumnOrderNo(string ColumnNmaw)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestColumns.Where(p => p.ColumnName.ToLower() == ColumnNmaw.ToLower()).FirstOrDefault();
            return record.OderNo - 1;
        }
        public static int GetManifestDBColumnOrderNo(string ColumnNmae)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestDBColumn.Where(p => p.ColumnName.ToLower() == ColumnNmae.ToLower()).FirstOrDefault();
            return record.OderNo - 1;
        }
        public static int GetManifestIterationColumnOrderNo(string ColumnName)
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestIterationListColumns.Where(p => p.ColumnName.ToLower() == ColumnName.ToLower()).FirstOrDefault();
            return record.OderNo - 1;
        }
        public static double GetManifestQuantitySum()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            var record = StaticdbContext.ManifestDB.ToList();
            return record.Sum(p => p.Quantity);
        }
        public static decimal GetAverageRetailPriceMax()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            List<ManifestDBFiltersData> customerData = ManifestDAL.GetManifestDBData(StaticdbContext);
            var max = customerData.Max(p => p.RetailPriceAverage);

            return Convert.ToDecimal(max);
        }
        public static decimal GetAverageRetailPriceMin()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            List<ManifestDBFiltersData> customerData = ManifestDAL.GetManifestDBData(StaticdbContext); ;
            var min = customerData.Min(p => p.RetailPriceAverage);

            return Convert.ToDecimal(min);
        }
        public static decimal GetAverageCostMax()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            List<ManifestDBFiltersData> customerData = ManifestDAL.GetManifestDBData(StaticdbContext);
            var max = customerData.Max(p => p.AverageCost);

            return Convert.ToDecimal(max);
        }
        public static decimal GetAverageCostMin()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext StaticdbContext = new ApplicationDbContext(Conn);

            List<ManifestDBFiltersData> customerData = ManifestDAL.GetManifestDBData(StaticdbContext);
            var min = customerData.Min(p => p.AverageCost);

            return Convert.ToDecimal(min);
        }
        public IActionResult GetManifestDBCategories(int IterationId = 0)
        {
            List<string> list = new List<string>();
            if (IterationId == 0)
            {
                list = dbContext.ManifestDB.Select(p => p.Category).Distinct().ToList();
            }
            else
            {
                list = dbContext.ManifestDB.Where(p => p.IterationID == IterationId).Select(p => p.Category).Distinct().ToList();
            }

            return Json(new { status = "success", List = list });
        }
        public IActionResult GetManifestDBManufectures(int IterationId = 0)
        {
            List<string> list = new List<string>();
            if (IterationId == 0)
            {
                list = dbContext.ManifestDB.Select(p => p.Manufacturer).Distinct().ToList();
            }
            else
            {
                list = dbContext.ManifestDB.Where(p => p.IterationID == IterationId).Select(p => p.Manufacturer).Distinct().ToList();
            }

            return Json(new { status = "success", List = list });
        }
        public IActionResult GetImage(string upc)
        {
            var rootpath = _webHostEnvironment.WebRootPath;
            var record = dbContext.UPCScrapedData.Where(p => p.UPC == upc).FirstOrDefault();
            var ImageUrl = string.Empty;

            if (record != null)
            {
                ImageUrl = record.CoverPicture;
            }

            return Json(new { status = "success", image = ImageUrl });
        }
        public IActionResult LoadFooterData()
        {
            List<ManifestIterationFooterData> data = ManifestDAL.GetFooterData(dbContext);
            return Json(new { status = "success", footerdata = data });


        }
        [HttpPost]
        public IActionResult GetManifacturerSearchData(string SearchQuery, int Id = 0)
        {
            List<string> result = new List<string>();
            if (Id > 0)
            {
                var record = dbContext.ManifestDB.Where(p => p.IterationID == Id && p.Manufacturer.ToLower().Contains(SearchQuery.ToLower())).Select(p => p.Manufacturer).ToList().Distinct(); ;

                if (record != null)
                {
                    result.AddRange(record);
                }
            }
            else
            {
                var record = dbContext.ManifestDB.Where(p => p.Manufacturer.ToLower().Contains(SearchQuery.ToLower())).Select(p => p.Manufacturer).ToList().Distinct(); ;

                if (record != null)
                {
                    result.AddRange(record);
                }
            }

            return Json(new { status = "success", list = result });

        }
        [HttpPost]
        public IActionResult GetCategorySearchData(string SearchQuery, int Id = 0)
        {
            List<string> result = new List<string>();
            if (Id > 0)
            {
                var record = dbContext.ManifestDB.Where(p => p.IterationID == Id && p.Category.ToLower().Contains(SearchQuery.ToLower())).Select(p => p.Category).ToList().Distinct(); ;

                if (record != null)
                {
                    result.AddRange(record);
                }
            }
            else
            {
                var record = dbContext.ManifestDB.Where(p => p.Category.ToLower().Contains(SearchQuery.ToLower())).Select(p => p.Category).ToList().Distinct(); ;

                if (record != null)
                {
                    result.AddRange(record);
                }
            }
            return Json(new { status = "success", list = result });

        }
        [HttpGet]
        public IActionResult GetBarCode(string UPC)
        {
            UPCtoBarcodeHelper Obj = new UPCtoBarcodeHelper();

            var client = new RestClient("http://api.labelary.com/v1/printers/8dpmm/labels/4x3/0/");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Accept", "image/png");
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            var body = @"^XA^FX Third section with bar code.^BY3,3,250^FO120,80^BC^FD" + UPC + "^FS^XZ";
            request.AddParameter("application/x-www-form-urlencoded", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            string base64String = Convert.ToBase64String(response.RawBytes);
            //return response.Content;
            return Json(base64String);
        }
    }
}

