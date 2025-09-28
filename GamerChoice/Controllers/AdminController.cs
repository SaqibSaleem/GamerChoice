using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Sku_scanning_app.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace Sku_scanning_app.Controllers
{

    [Authorize(Policy = "AdminPolicy")]
    public class AdminController : Controller
    {
        public static ApplicationDbContext dbContext;
        public readonly IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;

        public AdminController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext;


        }

        [Authorize(Roles = "admin")]
        public IActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        public IActionResult SystemConfiguration()
        {
            return View();
        }
        [Authorize(Roles = "admin")]
        public IActionResult Notifications()
        {
            ViewBag.PerPageLength = GetNotifcationTablePerPage("Notifcation Table");
            return View();
        }

        public IActionResult GetNotification()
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

            //Paging Size (10,20,50,100)  
            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var GetTableRecord = dbContext.ManifestTableSettings.Where(p => p.TableName == "Notifcation Table").FirstOrDefault();
            if (GetTableRecord != null)
            {
                GetTableRecord.RecordPerPage = length;
                dbContext.SaveChanges();
            }
            // Getting all Customer data  

            //Paging   
            var customerData = (from tempcustomer in dbContext.Notifications.OrderByDescending(x => x.Id)
                                select tempcustomer);
            var data = customerData.Skip(skip).Take(pageSize).ToArray();
            List<List<string>> list1 = new List<List<string>>();

            foreach (var inc in data)
            {
                List<string> list = new List<string>();
                if (inc.IterationId == 0 && inc.UpdatedPriceSKU == null && inc.TransactionId == null)
                {
                    if(string.IsNullOrEmpty(inc.StoreName))
                    {
                        inc.StoreName = "";
                    }
                    //List<string> list = new List<string>();
                    list.Add("" + inc.Detail + (inc.ActiveListingLogId != null ? "<br> <button onclick='ViewDetails(\"" + inc.ActiveListingLogId + "\")' data-ActiveListingLogId = " + inc.ActiveListingLogId + " class='ViewDetailsBtn' style='border-radius: 30px;border-color: white;color: white;background: blue;'> ViewDetails </button>" : ""));
                    list.Add(inc.NotificationDate.ToString("dd-MM-yyyy hh:mm tt"));
                    list.Add(inc.status);
                    list.Add("<a style='backgroung:none; border:none' class='btnpdf' href=/EbaySales/DownloadFile?fileSource=" + inc.EbayFilePath + "&ActiveListingLogId=" + inc.ActiveListingLogId + "><i class='fa fa-download'></a>");
                    list.Add("<button type='button' class='btnpdf' onclick='Delete(" + inc.Id + ")'><i class='fa fa-trash-alt'></i></button>");
                    list.Add(inc.StoreName);
                }
                else if (inc.IterationId == 0 && inc.ActiveListingLogId == null && inc.TransactionId == null)
                {
                    list.Add("" + inc.Detail + (inc.UpdatedPriceSKU != null ? "<br> <button onclick='ViewPriceDetails(\"" + inc.UpdatedPriceSKU + "\")' data-ActiveListingLogId = " + inc.ActiveListingLogId + " class='ViewDetailsBtn' style='border-radius: 30px;border-color: white;color: white;background: blue;'> ViewDetails </button>" : ""));
                    list.Add(inc.NotificationDate.ToString("dd-MM-yyyy hh:mm tt"));
                    list.Add(inc.status);
                    list.Add("<a disabled style='backgroung:none; border:none' class='btnpdf' href='#' ><i class='fa fa-download'></a>");
                    list.Add("<button type='button' class='btnpdf' onclick='Delete(" + inc.Id + ")'><i class='fa fa-trash-alt'></i></button>");
                    list.Add(inc.StoreName);
                }
                else if (inc.TransactionId != null)
                {
                    if (inc.status == "Success")
                    {
                        list.Add("" + inc.Detail + "<br> <button onclick='LabelPrintSuccess(\"" + inc.TransactionId + "\")' class='ViewDetailsBtn' style='border-radius: 30px;border-color: white;color: white;background: blue;'> ViewDetails </button>");
                    }
                    else
                    {
                        list.Add("" + inc.Detail + "<br> <button onclick='LabelPrintError(\"" + inc.TransactionId + "\")' class='ViewDetailsBtn' style='border-radius: 30px;border-color: white;color: white;background: blue;'> ViewDetails </button>");
                    }
                    
                    list.Add(inc.NotificationDate.ToString("dd-MM-yyyy hh:mm tt"));
                    list.Add(inc.status);
                    if (inc.status == "Success")
                    {
                        list.Add("<button type='button'style='backgroung:none; border:none' class='btnpdf'><i class='fa fa-download'></button>");
                    }
                    list.Add("<button type='button' class='btnpdf' onclick='Delete(" + inc.Id + ")'><i class='fa fa-trash-alt'></i></button>");
                    list.Add(inc.StoreName);
                }
                else 
                {
                    list.Add(inc.Detail);
                    list.Add(inc.NotificationDate.ToString("dd-MM-yyyy hh:mm tt"));
                    list.Add(inc.status);
                    if (inc.status == "Success" || inc.status == "Failed")
                    {
                        list.Add("<button type='button'style='backgroung:none; border:none' class='btnpdf'' onclick='ShowRelativeFile(" + inc.IterationId + ")'><i class='fa fa-download'></button>");
                    }
                    list.Add("<button type='button' class='btnpdf' onclick='Delete(" + inc.Id + ")'><i class='fa fa-trash-alt'></i></button>");
                    list.Add(inc.StoreName);
                }

                list1.Add(list);
            }
            //total number of rows count   
            recordsTotal = customerData.Count();
            var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = list1 };

            //Returning Json Data  
            return Ok(jsonData);

        }

        public IActionResult DeleteNotification(int Id)
        {
            var GetResult = AdminDAL.DeleteNotificationDAL(Id, dbContext, _webHostEnvironment);
            if (GetResult == 1)
            {
                return Json(new { status = "success" });
            }
            else
            {
                return Json(new { status = "error" });
            }

        }
        public static string GetNotifcationTablePerPage(string TableName)
        {
            var record = dbContext.ManifestTableSettings.Where(p => p.TableName == TableName).FirstOrDefault();
            return record.RecordPerPage;
        }
        [HttpPost]
        public JsonResult ShowListingItemsLogs(string Id)
        {
            List<ActiveListingLogs> activeListingLogsList = new List<ActiveListingLogs>();
            string[] IdsList = Id.Split(',');
            foreach (string NewId in IdsList)
            {
                if (!string.IsNullOrEmpty(NewId))
                {
                    int IntegerId = Convert.ToInt32(NewId);
                    var record = dbContext.ActiveListingLogs.Where(p => p.Id == IntegerId).FirstOrDefault();

                    activeListingLogsList.Add(record);
                }
            }
            return Json(activeListingLogsList);
        }
        public IActionResult ShowRelativeFile(int Id, string FileStatus)
        {

            var _accessor = new HttpContextAccessor();

            var PhysicalRoot = _accessor.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            var host = _accessor.HttpContext.Request.Host.Value;
            var filetype = string.Empty;
            List<ManifestPdfList> list = new List<ManifestPdfList>();

            var ShipmentFile = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == Id && p.PdfType == 2 && p.status == "success").ToList();
            var ProductInvoice = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == Id && p.PdfType == 1).ToList();
            var ExcelManifestFile = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == Id).ToList();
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
            IterationType = "Iteration Files";

            return Json(new { status = "success", list = list, FileMoodtype = IterationType, FileType = filetype, IterationId = Id });
        }
        [HttpPost]
        public JsonResult ShowUpdatedPriceItems(string Id)
        {
            List<AppNotifications> Obj = new List<AppNotifications>();
            string[] SKUList = Id.Split(',');
            foreach (string NewSKU in SKUList)
            {
                if (!string.IsNullOrEmpty(NewSKU))
                {
                    
                    var record = dbContext.AppNotifications.Where(p => p.SKU == NewSKU && p.OldQuantity == null && p.NewQuantity == null).OrderByDescending(x=>x.Date).FirstOrDefault();

                    Obj.Add(record);
                }
            }
            return Json(Obj);
        }
        [HttpPost]
        public JsonResult LabelPrintSuccess(string TransId)
        {
            List<AppNotifications> Obj = new List<AppNotifications>();
            var record = dbContext.AppNotifications.Where(p => p.TransactionId.ToString() == TransId && p.IsSuccess == true).ToList();
            return Json(record);
        }
        [HttpPost]
        public JsonResult LabelPrintError(string TransId)
        {
            List<AppNotifications> Obj = new List<AppNotifications>();
            var record = dbContext.AppNotifications.Where(p => p.TransactionId.ToString() == TransId && p.IsSuccess == false).ToList();
            return Json(record);
        }
    }


}
