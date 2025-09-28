using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Sku_scanning_app.Data;
using System.Net;
using Microsoft.Win32.TaskScheduler;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Reflection;
using static Sku_scanning_app.Models.Helpers.eBayAPIsHelper;

namespace Sku_scanning_app.Models.Helpers
{
    public class ConstantHelpers
    {
        public static string BaseUrl = null;
 
        public readonly static string devEnvironment = "dev";
        public readonly static string prodEnvironment = "prod"; 
 
        public static string DeleteData = "Data Deleted Successfully";
        public static string AddData = "Data Added Successfully";
        public static string UpdateData = "Data Updated Successfully";
        public static string GetData = "Data Retrieved Successfully.";
        public static int VideoGame_CategoryID = 139973;
        public static int Controllers_CategoryID = 117042;
        public readonly static string ebayMappingDefaultCategory = "Default";
        public readonly static string RefreshToken = "Client refresh Token";
        public static string Controllers_Category = "Controllers & Attachments";

        public static string EbayGetOrderDetailClientPath = "https://api.ebay.com/sell/fulfillment/v1/order?orderfulfillmentstatus=NOT_STARTED&fieldGroups=TAX_BREAKDOWN&limit=10&offset=0";
        public static string ShipEngineLabelPrint = "https://api.shipengine.com/v1/labels";

        public static string eBaybaseUrl = "https://www.ebay.com/sch/i.html?_nkw=";
        public static string ebaySalesRemainderUrl = "ebaySalesRemainderUrl";
        public static string ebayMarketRemainderUrl = "ebayMarketRemainderUrl";
        public static string TansactionType_BulkInventoryRemove = "Bulk inventory remove";

        public static string listingDuration = "GTC";
        public static string fulfillmentPolicyId = "Free First Class Policy";
        public static string paymentPolicyId = "72244421011";
        public static string returnPolicyId = "137280943011";
        public static string marketplaceId = "EBAY_US";
        public static string merchantLocationKey = "US_61705";
        public static string[] LengthUnitOfMeasureEnum = { "INCH", "FEET", "CENTIMETER", "METER" };
        public static string WeightUnit = "POUND";
        public static string ListingType = "FIXED_PRICE";
        public static string Currency = "USD";
        //Production Carriers Id's
        public static string[] ServiceTypes = { "se-2181513", "se-2181520" };
        // SandBox Carriers Id's
        //public static string[] ServiceTypes = { "se-1161572", "se-1161573" };


        public static string GetEbaySalesUrl(string UPC,string Condition,string NegativeWords = null)
        {
            string url = "";
            if (Condition == null || Condition == "New" || Condition == "New Other")
            {
                Condition = "3";
            }
            else
            {
                Condition = "4";
            }
            if (NegativeWords == null)
            {
                url = eBaybaseUrl + UPC + ebaySalesRemainderUrl + Condition + "&_sop=15";
            }
            else
            {
                url = eBaybaseUrl + UPC + NegativeWords + ebaySalesRemainderUrl + Condition + "&_sop=15";
            }
            return url;
        } 
        public static string GetEbayMarketUrl(string UPC, string Condition, string NegativeWords = null)
        {
            if (Condition == null || Condition == "New" || Condition == "New Other")
            {
                Condition = "3";
            }
            else
            {
                Condition = "4";
            }
            string url;
            if (NegativeWords == null)
            {
                url = eBaybaseUrl + UPC + ebayMarketRemainderUrl + Condition + "&_sop=13";
                //url = "https://www.ebay.com/sch/i.html?_nkw="+UPC+"&LH_TitleDesc=0&LH_BIN=1&LH_Sold=1&LH_PrefLoc=1&_sop=13&rt=nc&LH_ItemCondition=4%7C3";
                //url = eBaybaseUrl + UPC + ebayMarketRemainderUrl + Condition + "&_sop=13";
            }
            else
            {
                url = eBaybaseUrl + UPC + NegativeWords + ebayMarketRemainderUrl + Condition + "&_sop=13";
            }
            //url = eBaybaseUrl + UPC + ebayMarketRemainderUrl + Condition + "&_sop=13";
            return url;
        }

        public static string GetClientPath(int limit, int offset)
        {
            string str = "https://api.ebay.com/sell/fulfillment/v1/order?orderfulfillmentstatus=NOT_STARTED&fieldGroups=TAX_BREAKDOWN&limit=" + limit + "&offset=" + offset + "";
            return str;
        }
        public static string GetCompletedOrderPath(int limit, int offset)
        {
            string str = "https://api.ebay.com/sell/fulfillment/v1/order?orderfulfillmentstatus=FULFILLED&fieldGroups=TAX_BREAKDOWN&limit=" + limit + "&offset=" + offset + "";
            return str;
        }
        public static string GetCancelledOrders()
        {
            DateTime[] last7Days = Enumerable.Range(0, 10)
            .Select(i => DateTime.Now.Date.AddDays(-i))
            .ToArray();
            var pDate = "";
            foreach (var day in last7Days)
            {
                pDate = ($"{day:yyyy-MM-dd}T03:00:00.000Z.");
            }
            DateTime[] CurrentDay = Enumerable.Range(0, 1)
            .Select(i => DateTime.Now.Date.AddDays(-i))
            .ToArray();
            var cDate = "";
            foreach (var day in CurrentDay)
            {
                cDate = ($"{day:yyyy-MM-dd}T03:00:00.000Z.");
            }

            string str = "https://api.ebay.com/post-order/v2/cancellation/search?creation_date_range_from=" + pDate + "&creation_date_range_to=" + cDate + "";
            return str;
        }
        public static string EbayCancelQtyUpdate()
        {

            string str = "https://api.ebay.com/ws/api.dll";
            return str;
        }

        public static string eBay_Refresh_token = "";
        public readonly IConfiguration Configuration;


        public class ReturnMessage
        {
            public string Message { get; set; }
            public int? code { get; set; }
            //public object data { get; set; }
        }

        //public static string PadNumbers(string input)
        //{
        //    var x = Regex.Replace(input, "[0-9]+", match => match.Value.PadLeft(10, '0'));
        //    return x;
        //}
        public static string PadNumbers(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }
            else
            {
                var x = Regex.Replace(input, "[0-9]+", match => match.Value.PadLeft(10, '0'));
                return x;
            }
        }

        public static void ApiLogs(string API, string Message, bool result)
        {
            try
            {
                if (BaseUrl != null)
                {
                    string date = DateTime.Now.ToString("dd-MM-yyyy");
                    var filePath = BaseUrl + "/ApiLogs/" + date + "_Logs.txt";

                    if (!File.Exists(filePath))
                    {
                        using (var file = File.Create(filePath)) ;
                    }
                    if (File.Exists(filePath))
                    {
                        FileInfo fi = new FileInfo(filePath);
                        if (fi.Exists)
                        {
                            // Get file size
                            long size = fi.Length;
                            if (size > 1000000000)
                            {
                                return;
                            }
                        }
                    }
                    string Log = "";
                    string dateTime = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss.fff tt");
                    string Heading = "=============  Date Time : " + dateTime + " ================ \n";
                    string ApiPath = "API : " + API + "\n";
                    string Result = "Result : " + (result == true ? "Success" : "Failure") + "\n";
                    string message = (result == true ? "Return Message: " : "Exception: ");
                    message = message + Message + "\n";

                    //string message = "";
                    //if (result == false)
                    //{
                    //    message = "Exception: " + Message + "\n";
                    //}

                    Log = Log + Heading + ApiPath + Result + message + "\n";
                    using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.WriteLine(Log);
                    }
                }
            }
            catch (Exception ex)
            {
                var err = ex;
            }
        }

        public void DeleteWeekOlderAPILogs()
        {
            if (BaseUrl != null)
            {
                string root = BaseUrl + "/ApiLogs";
                DirectoryInfo d = new DirectoryInfo(root);
                FileInfo[] Files = d.GetFiles().OrderBy(f => f.CreationTime).ToArray();
                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if(file.Exists && file.CreationTime < DateTime.Now.AddDays(-7))
                        {
                            file.Delete();
                        }
                    }
                }
            }
        }
        enum FilterPresetType
        {
            Active,
            Filter,
            Image
        }
        public class ResponseData
        {
            public int Code { get; set; }
            public string message { get; set; }
            public object data { get; set; }
        }

        public string GetSevenDigitSkuString(string sku)
        {
            if (sku != null)
            {
                if (sku.Length < 7)
                {
                    int currnetLenght = sku.Length;
                    int RemainingLength = 7 - currnetLenght;
                    for (int i = 0; i < RemainingLength; i++)
                    {
                        sku = 0 + sku;
                    }
                }
            }
            return sku;
        }

        public static string DownloadImageFromURL(string url, string path)
        {
            using (WebClient client = new WebClient())
            {
                try
                {
                    client.DownloadFile(new Uri(url), BaseUrl + path);
                    // OR 
                    //client.DownloadFileAsync(new Uri(url), @"c:\temp\image35.png");
                    return path;
                }
                catch (Exception ex)
                {
                    return "";
                }
            }
        }

        public void ScheduleTask()
        {
            using (TaskService ts = new TaskService())
            {
                // Create a new task definition and assign properties
                TaskDefinition td = ts.NewTask();
                td.RegistrationInfo.Description = "Does something";

                // Add a trigger that, starting tomorrow, will fire every other week on Monday
                // and Saturday and repeat every 10 minutes for the following 11 hours
                WeeklyTrigger wt = new WeeklyTrigger();
                wt.StartBoundary = DateTime.Today.AddDays(1);
                wt.DaysOfWeek = DaysOfTheWeek.Monday | DaysOfTheWeek.Saturday;
                wt.WeeksInterval = 2;
                wt.Repetition.Duration = TimeSpan.FromHours(11);
                wt.Repetition.Interval = TimeSpan.FromMinutes(10);
                td.Triggers.Add(wt);

                // Create an action that will launch Notepad whenever the trigger fires
                td.Actions.Add(new ExecAction("notepad.exe", "c:\\test.log", null));

                // Register the task in the root folder
                ts.RootFolder.RegisterTaskDefinition("Test", td);
            }
        }
        //public void Connection(IServiceCollection service)
        //{
        //    string conString = Microsoft
        //    .Extensions
        //    .Configuration
        //    .ConfigurationExtensions
        //    .GetConnectionString(this.Configuration, "DefaultConnection");

        //}

        public dynamic GetEbayUrls(dynamic item, bool? IsExludedNegativeWords, ApplicationDbContext dbContext)
        {
            var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
            string negativeWordsList = "";
            foreach (var negativeWord in negativeWords)
            {
                negativeWordsList += "+-" + negativeWord;
            }
            if (IsExludedNegativeWords == true)
            {
                item.eBaySalesUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebaySalesRemainderUrl;
                item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
            }
            else
            {
                item.eBaySalesUrl = eBaybaseUrl + item.UPC + ebaySalesRemainderUrl;
                item.eBayMarketUrl = eBaybaseUrl + item.UPC + ebayMarketRemainderUrl;
            }
            return item;
        }
        public class ListToDataTableConverter
        {
            public DataTable ToDataTable<T>(List<T> items)
            {
                DataTable dataTable = new DataTable(typeof(T).Name);
                //Get all the properties
                PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (PropertyInfo prop in Props)
                {
                    //Setting column names as Property names
                    dataTable.Columns.Add(prop.Name);
                }
                foreach (T item in items)
                {
                    var values = new object[Props.Length];
                    for (int i = 0; i < Props.Length; i++)
                    {
                        //inserting property values to datatable rows
                        values[i] = Props[i].GetValue(item, null);
                    }
                    dataTable.Rows.Add(values);
                }
                //put a breakpoint here and check datatable
                return dataTable;
            }
        }
        /// <summary>
        /// Get All Active EbayStores
        /// </summary>
        /// <returns>EbayStores List</returns>
        public List<EbayStores> GetAllEbayStores()
        {
            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
            ApplicationDbContext dbContext = new ApplicationDbContext(Conn);
            var EbayStores = dbContext.EbayStores.Where(x => x.IsActive == true).ToList();
            return EbayStores;
        }
        /// <summary>
        /// Encode String to Base64
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns>Base64String</returns>

        public string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        /// <summary>
        /// Decode Base64 to String 
        /// </summary>
        /// <param name="base64EncodedData"></param>
        /// <returns>String</returns>
        public string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
    }
}
