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
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.UPCReportHelper;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.ReportingData;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using static Sku_scanning_app.Models.Helpers.UPCReportHelper.UPCReportHelper;
using static Sku_scanning_app.Models.Helpers.LogsHelper;

namespace Sku_scanning_app.Controllers.UPCReport
{
    public class UPCReportController : Controller
    {
        protected readonly ApplicationDbContext dbContext;
        public readonly IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;
        public UPCReportController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {

            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext;
        }
        string APIName = "api/UPCScrapedData/";
        string LogMessage = "";
        public IActionResult Index()
        {
            return View();
        }
        public object GetReport(string UPCList,int? RecordNo=10)
        {
            APIName += "GetDataForExcelReportReport";
            var LogMessage = "";
            try
            {
                
                UPCReportHelper ObjUPCReportHelper = new UPCReportHelper();
                if (!string.IsNullOrEmpty(UPCList))
                {
                    var arrUPC = UPCList.Split(",");
                    if (arrUPC.Length > 0)
                    {

                        var workbook = new XLWorkbook();
                        foreach (var item in arrUPC)
                        {
                            CategorySpecifics Specifics = new CategorySpecifics();
                            List<ColumnList> lst = new List<ColumnList>();
                           
                            List<string> TitleList = new List<string>();
                            var Resut = ObjUPCReportHelper.GetUPCSpecificsForExcel(item);
                            if (Resut != null)
                            {
                                CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
                                Specifics= categorySpecificsDAL.TaxonomyItemSpecifics(Convert.ToInt32(Resut.CategoryID), dbContext, APIName, LogMessage);
                                if (Specifics== null)
                                {
                                    GetLogsForScanningProductHelper Obj = new GetLogsForScanningProductHelper();
                                    UPCScrapedDataDAL dal = new UPCScrapedDataDAL();
                                    dal.ScrapUPCData(Obj, dbContext, APIName, LogMessage);
                                    Specifics = categorySpecificsDAL.TaxonomyItemSpecifics(Convert.ToInt32(Resut.CategoryID), dbContext, APIName, LogMessage);
                                }
                                var SpecificsArray = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(Specifics.Fields);
                                workbook.AddWorksheet(item);
                                var ws = workbook.Worksheet(item);
                                int row = 1;
                                int nexttorow = row;
                                char ch='C';
                                //char alphabet
                                ws.Cell('A' + row.ToString()).Value = "ItemId";
                                ws.Cell('B' + row.ToString()).Value = "Title";
                                foreach (var itemSpecificsArray in SpecificsArray)
                                {
                                    foreach (var itemNameList in itemSpecificsArray.NameList)
                                    {
                                        ws.Cell(ch + row.ToString()).Value = itemNameList.Name.ToString();
                                        ColumnList ObjColumnList = new ColumnList();
                                        ObjColumnList.ColumnNo = ch.ToString();
                                        ObjColumnList.ColumnName = itemNameList.Name.ToString();
                                        lst.Add(ObjColumnList);
                                        ch++;
                                        if (ch == 'Z')
                                        {
                                            break;
                                        }
                                    }
                                   
                                }
                                var Result = ObjUPCReportHelper.GetData(item, RecordNo);
                                if (Result != null)
                                {
                                    List<ColumnNameAndValue> columnNameAndValues = new List<ColumnNameAndValue>();
                                    foreach (var itemResult in Result.Item)
                                    {
                                        
                                        row++;
                                        ws.Cell('A' + row.ToString()).Value =" "+Convert.ToString(itemResult.ItemID)+" ";
                                        ws.Cell('B' + row.ToString()).Value = itemResult.Title.ToString();
                                        //
                                        TitleList.Add(itemResult.Title.ToString());
                                       
                                        //
                                        if (itemResult.ItemSpecifics != null)
                                        {
                                            foreach (var nameValue in itemResult.ItemSpecifics.NameValueList)
                                            {
                                                foreach (var itemlst in lst)
                                                {
                                                    var stringData = "";
                                                    if (nameValue.Name == itemlst.ColumnName)
                                                    {
                                                        foreach (var GetResult in nameValue.Value)
                                                        {
                                                            if (nameValue.Value.Count > 1)
                                                            {
                                                                //stringData += stringData + "\"" + GetResult + "\"" + " " + ",";
                                                                stringData +=  "\"" + GetResult + "\"" + " " + ",";

                                                            }
                                                            else
                                                            {
                                                                stringData += stringData + GetResult + ",";
                                                            }

                                                        }
                                                        if (stringData.Contains(","))
                                                        {
                                                            stringData = stringData.Remove(stringData.Length - 1);
                                                        }
                                                        ws.Cell(Convert.ToChar(itemlst.ColumnNo) + row.ToString()).Value = stringData;
                                                        ////
                                                        ColumnNameAndValue nameAndValue = new ColumnNameAndValue();

                                                        nameAndValue.ColumnNo = itemlst.ColumnNo;
                                                        nameAndValue.ColumnName = nameValue.Name;
                                                        nameAndValue.ColumnValue = stringData;
                                                        columnNameAndValues.Add(nameAndValue);
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        nexttorow = row + 3;
                                    }

                                    var most = TitleList.GroupBy(i => i).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();
                                    ws.Cell('B' + nexttorow.ToString()).Value = most.ToString();
                                    var groupedvaluecolumn = columnNameAndValues.GroupBy(x => x.ColumnName).ToList();
                                   
                                    foreach (var itemgrouped in groupedvaluecolumn)
                                    {
                                        
                                        var x1 = itemgrouped.GroupBy(i => i.ColumnValue).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();
                                         
                                            var x = itemgrouped.GroupBy(c => c.ColumnValue).Where(g => g.Skip(0).Any()).SelectMany(c => c).First();
                                            foreach (var itemlst in lst)
                                            {

                                                if (x.ColumnName == itemlst.ColumnName)
                                                {
                                                    ws.Cell(Convert.ToChar(itemlst.ColumnNo) + nexttorow.ToString()).Value = x1.ToString();
                                                    break;
                                                }
                                            }
                                        
                                       //         var q = from c in itemgrouped
                                       //         group c by c.ColumnValue into g
                                       //         where g.Skip(1).Any()
                                       //         from c in g
                                       //         select c;
                                       //var most11 = q.GroupBy(i => i.ColumnValue).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();

                                        //foreach (var futhercheck in itemgrouped)
                                        //{
                                        //    var most11 = futhercheck.ColumnValue.GroupBy(i => i).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();

                                        //}
                                        // ws.Cell(Convert.ToChar(itemlst.ColumnNo) + nexttorow.ToString()).Value = most11;

                                    }
                                }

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
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return false;
            }
            
        }
        //Save Excel Sheet
        private string WriteFile(byte[] contractByte)
        {
            try
            {
                var RendomName = "UPCReport";
                //string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //string savePath = downloadsPath +  "EbaySalesSheet" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx";
                //string savePath = _webHostEnvironment.WebRootPath + + nid + "_" + "REDF Contract_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
                string webRootPath = _webHostEnvironment.WebRootPath + "/UPCExcelReport/"+RendomName+" " + DateTime.Now.ToString("yyyy-MMM-dd") + ".xlsx";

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
        // Download Excel File
        public async Task<FileResult> DownloadFile()
        {
            var fileSource = TempData["filepath"].ToString();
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
