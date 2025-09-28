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
using Sku_scanning_app.Models.Helpers.ShippingHelper;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.EbayOrderLabelPrintHelper;
using System.Net;

namespace Sku_scanning_app.Controllers.Shippment
{
    public class TestPrintLabel : Controller
    {
        public IActionResult Index()
        {
            LabelPrintHelper labelPrintHelperObj = new LabelPrintHelper();
            var printLabel = labelPrintHelperObj.LabelPrint();
            LabelDownload labelDownloadObj = new LabelDownload();
            labelDownloadObj.pdf = printLabel.label_download.pdf;
            string path = labelDownloadObj.pdf;
            List<LabelDownload> lst = new List<LabelDownload>();
            lst.Add(labelDownloadObj);
            string fileName ="Label "+ System.DateTime.Now.ToString("yyyyMMddHHmmssms");
            using (var client = new WebClient())
            {
                client.DownloadFile(path, fileName);
            }


            return View(lst);
        }
    }
}
