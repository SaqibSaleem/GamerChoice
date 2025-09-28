using Ionic.Zip;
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
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.eBayAPIsHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.Helpers.LogsHelper;

namespace Sku_scanning_app.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class ReadyItemsListingController : Controller
    {

        protected readonly ApplicationDbContext dbContext;
        private IHubContext<chathub> _HubContext;
        string APIName = "ReadyItemsListingController";
        string LogMessage = "";

        public static IHostingEnvironment _environment;
        public ReadyItemsListingController(ApplicationDbContext context, IHostingEnvironment environment, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
            _HubContext = HubContext;
        }
        public readonly IWebHostEnvironment _webHostEnvironment;
        ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
        ConstantHelpers constantHelpers = new ConstantHelpers();
        public IActionResult ReadyItemsListing()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddNegativeWords(Models.NegativeWordsHelper Obj)
        {

            APIName = APIName + "AddNegativeWords";
            LogMessage = ConstantHelpers.AddData;
            NegativeWordsDAL negativeWordsDAL = new NegativeWordsDAL();
            var str = negativeWordsDAL.AddOrUpdateNegativeWords(Obj, dbContext);
            return Json(str);
        }
        [HttpGet]
        public IActionResult DeleteNagativeWordById(int Id)
        {
            var data = dbContext.NegativeWords.Where(x => x.Id == Id).FirstOrDefault();
            dbContext.Remove(data);
            dbContext.SaveChanges();
            return Json(true);
        }
        [HttpGet]
        public ActionResult UpdateMenifestDbSwitch(bool MenifestDbSwitch)
        {
            try
            {
                APIName = APIName + "AddNegativeWords";
                LogMessage = ConstantHelpers.AddData;
                NegativeWordsDAL negativeWordsDAL = new NegativeWordsDAL();
                negativeWordsDAL.UpdateMenifestDbSwitch(MenifestDbSwitch, dbContext);
                return Json(true);
            }
            catch (Exception ex)
            {
                return Json(false);
            }
        }

        [HttpGet]
        public ActionResult GetMenifestDbSwitch()
        {
            try
            {
                var setting = dbContext.Settings.FirstOrDefault();
                return Json(setting.MenifestDbSwitch);
            }
            catch (Exception ex)
            {
                return Json(false);
            }
        }

        public IActionResult ReadyItemsListingPartialView(bool? IsMissingPriceItems, string StoreName, bool MostSelling, bool ShowExcluded)
        {
            string baseUrl = "https://idreamtechnology.io";
            var Count = 0;
            var Result = readyItemsListingDAL.ReadyItemsList(dbContext, null, IsMissingPriceItems, StoreName, MostSelling, ShowExcluded);

            var datapackageconfig = dbContext.Preferences.Where(x => x.Key == "PackingConfigurations").FirstOrDefault();
     
            var PackingConfigurationsArray = JsonConvert.DeserializeObject<PackingConfigurations>(datapackageconfig.Value);
            ViewBag.ShippingClassdropdown = PackingConfigurationsArray.ShippingClass;
            ViewBag.PackageType = PackingConfigurationsArray.PackageTypes;

            ViewBag.Packagecategory = dbContext.PackageCategories.ToList();

            ViewBag.eBayCategories = dbContext.CategorySpecifics.OrderBy(x => x.InternalCategory).ToList();
            /////
            ViewBag.PackingPreset = dbContext.PackingPresets.ToList();
            //////
            var ReadyItemsList = new List<GET_READY_LOGS_FOR_LISTING_Helper>();
            var ReadyItemsListWithErrors = new List<GetReadyLogsForListingHelperWithErrors>();
            var activeListingLogs = new List<ActiveListingLogs>();
            if (Result != null)
            {
                foreach (var item in Result)
                {
                    //try
                    //{
                        GetReadyLogsForListingHelperWithErrors Obj = new GetReadyLogsForListingHelperWithErrors
                        {
                            LogId = item.LogId,
                            SKU = item.SKU,
                            UPC = item.UPC,
                            ProductName = item.ProductName,
                            Condition = item.Condition,
                            Location = item.Location,
                            UniqueID = item.UniqueID,
                            Category = item.Category,
                            FinalPrice = item.FinalPrice,
                            WareHouseQuantity = item.WareHouseQuantity,
                            skuPackageDepth = item.skuPackageDepth,
                            skuPackageLength = item.skuPackageLength,
                            SkuPackageType = item.SkuPackageType,
                            SkuPackageWidth = item.SkuPackageWidth,
                            SkuShippingProfile = item.SkuShippingProfile,
                            SkuWeightMajor = item.SkuWeightMajor,
                            SkuWeightMinor = item.SkuWeightMinor,
                            SkuWeightUnit = item.SkuWeightUnit,
                            CategoryId = item.CategoryId,
                            Specifics = item.Specifics,
                            SpecificsJson = item.SpecificsJson,
                            ActualWareHouseQuantity = item.ActualWareHouseQuantity
                        };
                    if (item.Images !=null)
                    {
                        List<MyArray> imagesArray = new List<MyArray>();
                         imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                        if (imagesArray != null && imagesArray.Count > 0)
                        {
                            Obj.ImagesList = new List<string>();
                           // item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            foreach (var image in imagesArray)
                            {
                                Obj.ImagesList.Add(baseUrl + image.EditedImageUrl);
                            }
                        }
                        //Obj.Images = item.Images;
                        Obj.Images = baseUrl + imagesArray[0].EditedImageUrl;
                    }
                       
                        
                        if (IsMissingPriceItems != true)
                        {
                            var Errors = dbContext.ActiveListingLogs.FromSqlRaw("GetErrorsForReadyItems @p0", parameters: new object[] { item.SKU }).ToList();
                            if(Errors.Count> 0)
                            {
                                Obj.ErrorId = Errors[0].Id;
                                Count = Count + 1;
                                Obj.ErrorCount = Count;
                                if (Errors[0].LongError == null)
                                {
                                    Obj.ErrorDescription = "Unknown error occurred";
                                }
                                
                                else
                                {
                                    Obj.ErrorDescription = Errors[0].LongError;
                                }
                                
                            }
                            else
                            {
                                Obj.ErrorId = 0;
                            }
                            if (Obj.ProductName.Length > 80)
                            {
                                Obj.ErrorId = 10;
                                Obj.ErrorDescription = "Title exceeds 80 characters";
                            }

                        }
                        ReadyItemsListWithErrors.Add(Obj);
                    //}
                    //catch (Exception ex)
                    //{

                    //}
                }
            }

            return PartialView("ReadyItemsListingPartialView", ReadyItemsListWithErrors);
        }
        public IActionResult ReadyItemsListingBySKU(string SKU, string StoreName)
        {
            var ReadyItemsList = readyItemsListingDAL.ReadyItemsList(dbContext, SKU, false, StoreName, false).FirstOrDefault();
            GET_READY_LOGS_FOR_LISTING_Helper ReadyItem = new GET_READY_LOGS_FOR_LISTING_Helper();
            if (ReadyItemsList != null)
            {
                ReadyItemsList.ListingHtml = readyItemsListingDAL.ListingHtml(ReadyItemsList.CategoryId, ReadyItemsList.Condition, ReadyItemsList.Category, ReadyItemsList.ProductName, ReadyItemsList.SKU, dbContext, StoreName);
            }
            return View(ReadyItem);
        }
        public IActionResult DownloadBulkImagesBySKU(string SKU)
        {

            var capturePictureSKUs = dbContext.CapturePictureSKUs.Where(p => p.SkuTitle == SKU).FirstOrDefault();
            string baseUrl = ConstantHelpers.BaseUrl;
            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(capturePictureSKUs.Images);
            if (imagesArray != null && imagesArray.Count > 0)
            {
                using (Ionic.Zip.ZipFile zip = new Ionic.Zip.ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                    string webRootPath = baseUrl + "/ReadyForListImages/" + SKU + "-" + DateTime.Now.ToString("yyyy-MMM-dd");
                    var getSouceFolder = Directory.CreateDirectory(webRootPath);
                    int i = 1;
                    foreach (var o in imagesArray)
                    {
                        System.IO.File.Copy(baseUrl + o.EditedImageUrl, getSouceFolder + "/" + SKU + "-" + i + ".jpg", true);
                        i++;
                    }
                    zip.AddDirectory(getSouceFolder.FullName);
                    string zipName = String.Format("Images-" + SKU + "-{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        zip.Save(memoryStream);
                        return File(memoryStream.ToArray(), "application/zip", zipName);
                    }
                }
            }
            return NotFound();
        }

        #region Trading API Add Item Ebay Listing

        [HttpPost]
        public async void AddItemEbayListing(List<FixedPriceItemObj> ItemsList, string StoreName)
        {
            Task.Run(() =>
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
                                if(Counter > 0 && (Counter%100) == 0)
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

        /// <summary>
        /// List Items on eBay
        /// </summary>
        /// <param name="ItemsList"></param>
        /// <param name="IsRestockingRelisting"></param>
        [HttpPost]
        public async void AddItemEbayListingInv(List<FixedPriceItemObj> ItemsList, bool IsRestockingRelisting = false, string StoreName = null)
        {
            APIName += "AddItemEbayListing";
            await Task.Run(() =>
            {
                ActiveListingHelper activeListingHelper = new ActiveListingHelper();
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                List<FixedPriceItemObj> TryReListing = new List<FixedPriceItemObj>();
                ItemsList = ItemsList.Distinct().ToList();
                List<FixedPriceItemObj> ItemsListOriginal = new List<FixedPriceItemObj>();
                ItemsListOriginal = ItemsList;
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                ApplicationDbContext Context = new ApplicationDbContext(Conn);
                var EbayStores = new List<EbayStores>();
                if (!string.IsNullOrEmpty(StoreName))
                {
                    EbayStores = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == StoreName).ToList();
                    foreach (var item in ItemsList)
                    {
                        item.StoreName = StoreName;
                    }
                }
                else
                {
                    EbayStores = constantHelpers.GetAllEbayStores().Where(x => ItemsList.Distinct().Select(x => x.StoreName).Contains(x.StoreName)).ToList();
                }
                foreach (var store in EbayStores)
                {
                    ItemsList = new List<FixedPriceItemObj>();
                    ItemsList = ItemsListOriginal;
                    try
                    {
                        if (ItemsList != null && ItemsList.Count > 0)
                        {
                            double percentage = 0;
                            double Innerpercentage = 0;
                            var NCounter = Context.Settings.FirstOrDefault();
                            var NotifyCounter = NCounter.Notify + 1;
                            var settings = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            settings.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                            int SuccessCount = 0;
                            string SuccessLogId = "";
                            int FailureCount = 0;
                            string FailureLogId = "";
                            int TryReListingCount = 0;
                            bool IsTryReListing = false;
                        CallTryReListing:
                            decimal NumOfCalls = Math.Ceiling((decimal)ItemsList.Count / 5);
                            int Counter = 0;
                            int Skip = 0;
                            for (int k = 0; k < NumOfCalls; k++)
                            {
                                BulkCreateInventoryItemRequest bulkCreateInventoryItemRequest = new BulkCreateInventoryItemRequest
                                {
                                    createInventoryItemRequests = new List<CreateInventoryItemRequest>()
                                };
                                Counter++;
                                int Count = 0;
                                var ItemsListnew = ItemsList.Skip(Skip).Take(5).ToList();
                                for (int i = 0; i < ItemsListnew.Count; i++)
                                {
                                    Count++;
                                    if (IsRestockingRelisting)
                                    {
                                        if (store.StoreName != ItemsListnew[i].StoreName)
                                        {
                                            continue;
                                        }
                                    }
                                    var ReadyLogs = readyItemsListingDAL.ReadyItemsList(Context, ItemsListnew[i].SKU, false, store.StoreName, false).FirstOrDefault();
                                    if (ReadyLogs != null)
                                    {
                                        FixedPriceItemObj fixedPriceItemObj = new FixedPriceItemObj
                                        {
                                            SKU = ReadyLogs.SKU,
                                            Quantity = (int)ReadyLogs.WareHouseQuantity,
                                            SkuWeightMinor = Convert.ToDouble(ReadyLogs.SkuWeightMinor),
                                            SkuWeightMajor = Convert.ToDouble(ReadyLogs.SkuWeightMajor),
                                            Title = ReadyLogs.ProductName,
                                            UPC = ReadyLogs.UPC,
                                            Condition = ReadyLogs.Condition,
                                            CategoryID = (int)ReadyLogs.CategoryId,
                                            Category = ReadyLogs.Category,
                                            Start_Price = (double)ReadyLogs.FinalPrice
                                        };

                                        var createInventoryItemRequest = _eBayAPIsHelper.CreateInventoryObj(fixedPriceItemObj, Context, store.StoreName);
                                        if (createInventoryItemRequest != null)
                                        {
                                            if (createInventoryItemRequest.product.title.Length <= 80)
                                            {
                                                if(createInventoryItemRequest.product.title.ToLower().Contains("lighting"))
                                                {
                                                    if (createInventoryItemRequest.product.title.ToLower().Contains("mfi certified"))
                                                    {
                                                        bulkCreateInventoryItemRequest.createInventoryItemRequests.Add(createInventoryItemRequest);
                                                    }
                                                    else
                                                    {
                                                        FailureCount++;
                                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                        {
                                                            SKU = createInventoryItemRequest.sku,
                                                            Category = "MFi Certified",
                                                            ShortError = "MFi Certified",
                                                            LongError = "Product Title (" + createInventoryItemRequest.product.title + ") does not contains MFi Certified",
                                                            ErrorCode = "00000",
                                                            AddedDateTime = DateTime.Now,
                                                            Quantity = 0,
                                                            StoreName = store.StoreName
                                                        };
                                                        Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                        Context.SaveChanges();
                                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                                    }
                                                }
                                                else
                                                {
                                                    bulkCreateInventoryItemRequest.createInventoryItemRequests.Add(createInventoryItemRequest);
                                                }
                                            }
                                            else
                                            {
                                                FailureCount++;
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = createInventoryItemRequest.sku,
                                                    Category = "Character limit",
                                                    ShortError = "Character limit exceeded",
                                                    LongError = "Product Title length is " + createInventoryItemRequest.product.title.Length,
                                                    ErrorCode = "00000",
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                Context.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                            }
                                        }
                                        else
                                        {
                                            ConstantHelpers.ApiLogs(APIName + "/" + store.StoreName, " Not Added in List:" + ItemsList[i].SKU, false);
                                        }
                                    }
                                    if (!IsTryReListing)
                                    {
                                        Innerpercentage = Math.Round(Convert.ToDouble(Count) / Convert.ToDouble(ItemsListnew.Count) * 100) / Convert.ToDouble(NumOfCalls);
                                        _HubContext.Clients.All.SendAsync("ListAllItemOnEbayStarted", percentage + Innerpercentage, store.StoreName);
                                    }
                                }
                                if (bulkCreateInventoryItemRequest != null && bulkCreateInventoryItemRequest.createInventoryItemRequests.Count() > 0)
                                {
                                    CreateInventoryItemResponses bulkCreateOrUpdateInventoryItem = _eBayAPIsHelper.BulkCreateOrUpdateInventoryItem(bulkCreateInventoryItemRequest, Context, store.AccessToken);
                                    if (bulkCreateOrUpdateInventoryItem.responses != null && bulkCreateOrUpdateInventoryItem.responses.Count > 0)
                                    {
                                        BulkCreateOfferRequest bulkCreateOfferRequest = new BulkCreateOfferRequest
                                        {
                                            createOfferRequests = new List<CreateOfferRequest>()
                                        };
                                        foreach (var response in bulkCreateOrUpdateInventoryItem.responses)
                                        {
                                            try
                                            {
                                                if (response.statusCode == 200)
                                                {
                                                    var SuccessInventoryItem = bulkCreateInventoryItemRequest.createInventoryItemRequests.Where(x => x.sku == response.sku).FirstOrDefault();
                                                    var packingInfo = Context.SkuPackingInfo.Where(x => x.SkuTitle == SuccessInventoryItem.sku).FirstOrDefault();
                                                    CreateOfferRequest createOfferRequest = new CreateOfferRequest
                                                    {
                                                        pricingSummary = new Pricingsummary
                                                        {
                                                            price = new Price
                                                            {
                                                                value = SuccessInventoryItem.StartPrice
                                                            }
                                                        },
                                                        sku = SuccessInventoryItem.sku,
                                                        availableQuantity = SuccessInventoryItem.availability.shipToLocationAvailability.quantity,
                                                        categoryId = SuccessInventoryItem.CategoryID.ToString(),
                                                        Condition = SuccessInventoryItem.condition,
                                                        Category = SuccessInventoryItem.Category,
                                                        ProductName = SuccessInventoryItem.product.title,
                                                        listingPolicies = new Listingpolicies
                                                        {
                                                            fulfillmentPolicyId = _eBayAPIsHelper.GetFulfillmentPolicyByName(packingInfo.SkuShippingProfile, store.AccessToken).fulfillmentPolicyId
                                                        },
                                                        listingDescription = readyItemsListingDAL.ListingHtml(SuccessInventoryItem.CategoryID, SuccessInventoryItem.condition, SuccessInventoryItem.Category, SuccessInventoryItem.product.title, SuccessInventoryItem.sku, Context, store.StoreName)
                                                    };
                                                    bulkCreateOfferRequest.createOfferRequests.Add(createOfferRequest);
                                                }
                                                else
                                                {
                                                    _eBayAPIsHelper.DeleteInventoryItem(response.sku, store.AccessToken);
                                                    FailureCount++;
                                                    foreach (var error in response.errors)
                                                    {
                                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                        {
                                                            SKU = response.sku,
                                                            Category = error.category,
                                                            ShortError = error.message,
                                                            LongError = error.message,
                                                            ErrorCode = error.errorId.ToString(),
                                                            AddedDateTime = DateTime.Now,
                                                            Quantity = 0,
                                                            StoreName = store.StoreName
                                                        };
                                                        Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                        Context.SaveChanges();
                                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                ConstantHelpers.ApiLogs(APIName + "/bulkCreateOrUpdateInventoryItem/" + store.StoreName, ex.Message, false);
                                                FailureCount++;
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = response.sku,
                                                    ShortError = "Offer",
                                                    LongError = ex.Message,
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0,
                                                    StoreName = store.StoreName
                                                };
                                                Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                Context.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                            }
                                        }
                                        List<string> offerIds = new List<string>();

                                        if (bulkCreateOfferRequest.createOfferRequests.Count > 0)
                                        {
                                            BulkCreateOfferResponse tempBulkCreateOfferResponse = new BulkCreateOfferResponse
                                            {
                                                responses = new List<BulkOfferResponse>()
                                            };
                                            BulkCreateOfferResponse bulkCreateOfferResponse = _eBayAPIsHelper.BulkCreateOffer(bulkCreateOfferRequest, store);
                                            if (bulkCreateOfferResponse.responses != null)
                                            {
                                                foreach (var createOfferResponse in bulkCreateOfferResponse.responses)
                                                {
                                                    try
                                                    {
                                                        if (!string.IsNullOrEmpty(createOfferResponse.offerId))
                                                        {
                                                            offerIds.Add(createOfferResponse.offerId);
                                                            BulkOfferResponse bulkOffer = new BulkOfferResponse
                                                            {
                                                                offerId = createOfferResponse.offerId,
                                                                sku = createOfferResponse.sku
                                                            };
                                                            tempBulkCreateOfferResponse.responses.Add(bulkOffer);
                                                        }
                                                        else
                                                        {
                                                            foreach (var error in createOfferResponse.errors)
                                                            {
                                                                if (error.errorId == "25002")
                                                                {
                                                                    var InventoryOffers = _eBayAPIsHelper.GetInventoryOffers(createOfferResponse.sku, store.AccessToken);
                                                                    if (InventoryOffers != null && InventoryOffers.offers != null && InventoryOffers.offers.Count > 0)
                                                                    {
                                                                        offerIds.Add(InventoryOffers.offers[0].offerId);
                                                                        BulkOfferResponse bulkOffer = new BulkOfferResponse
                                                                        {
                                                                            offerId = InventoryOffers.offers[0].offerId,
                                                                            sku = createOfferResponse.sku
                                                                        };
                                                                        tempBulkCreateOfferResponse.responses.Add(bulkOffer);
                                                                    }
                                                                    else
                                                                    {
                                                                        FailureCount++;
                                                                        _eBayAPIsHelper.DeleteInventoryItem(createOfferResponse.sku, store.AccessToken);
                                                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                                        {
                                                                            SKU = createOfferResponse.sku,
                                                                            Category = error.category,
                                                                            ShortError = error.message,
                                                                            LongError = error.message,
                                                                            ErrorCode = error.errorId,
                                                                            AddedDateTime = DateTime.Now,
                                                                            Quantity = 0,
                                                                            StoreName = store.StoreName
                                                                        };
                                                                        Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                                        Context.SaveChanges();
                                                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    FailureCount++;
                                                                    _eBayAPIsHelper.DeleteInventoryItem(createOfferResponse.sku, store.AccessToken);
                                                                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                                    {
                                                                        SKU = createOfferResponse.sku,
                                                                        Category = error.category,
                                                                        ShortError = error.message,
                                                                        LongError = error.message,
                                                                        ErrorCode = error.errorId,
                                                                        AddedDateTime = DateTime.Now,
                                                                        Quantity = 0
                                                                    };
                                                                    Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                                    Context.SaveChanges();
                                                                    FailureLogId += ActiveListingLogsObj.Id + ",";

                                                                    if (error.parameters != null && error.parameters.Count > 0)
                                                                    {
                                                                        foreach (var parameter in error.parameters)
                                                                        {
                                                                            ActiveListingLogsObj = new ActiveListingLogs
                                                                            {
                                                                                SKU = createOfferResponse.sku,
                                                                                Category = error.category,
                                                                                ShortError = parameter.name,
                                                                                LongError = parameter.value,
                                                                                ErrorCode = error.errorId,
                                                                                AddedDateTime = DateTime.Now,
                                                                                Quantity = 0
                                                                            };
                                                                            Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                                            Context.SaveChanges();
                                                                            FailureLogId += ActiveListingLogsObj.Id + ",";
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        ConstantHelpers.ApiLogs(APIName + "/bulkCreateOfferResponse/" + store.StoreName, ex.Message, false);
                                                        FailureCount++;
                                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                        {
                                                            SKU = createOfferResponse.sku,
                                                            ShortError = "Publish",
                                                            LongError = ex.Message,
                                                            AddedDateTime = DateTime.Now,
                                                            Quantity = 0,
                                                            StoreName = store.StoreName
                                                        };
                                                        Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                        Context.SaveChanges();
                                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                                    }
                                                }
                                            }
                                            else if (bulkCreateOfferResponse.errors != null && bulkCreateOfferResponse.errors.Count > 0)
                                            {
                                                FailureCount++;
                                                string FailedSkus = "";
                                                foreach (var s in bulkCreateOfferRequest.createOfferRequests)
                                                {
                                                    FailedSkus += s.sku + ", ";
                                                }
                                                foreach (var error in bulkCreateOfferResponse.errors)
                                                {
                                                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                    {
                                                        Category = error.category,
                                                        ShortError = "SKUs: " + FailedSkus,
                                                        LongError = error.message,
                                                        ErrorCode = error.errorId,
                                                        AddedDateTime = DateTime.Now,
                                                        Quantity = 0
                                                    };
                                                    Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                    Context.SaveChanges();
                                                    FailureLogId += ActiveListingLogsObj.Id + ",";

                                                    if (error.parameters != null && error.parameters.Count > 0)
                                                    {
                                                        foreach (var parameter in error.parameters)
                                                        {
                                                            ActiveListingLogsObj = new ActiveListingLogs
                                                            {
                                                                Category = error.category,
                                                                ShortError = parameter.name,
                                                                LongError = parameter.value,
                                                                ErrorCode = error.errorId,
                                                                AddedDateTime = DateTime.Now,
                                                                Quantity = 0
                                                            };
                                                            Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                            Context.SaveChanges();
                                                            FailureLogId += ActiveListingLogsObj.Id + ",";
                                                        }
                                                    }
                                                }
                                            }
                                            if (offerIds.Count > 0)
                                            {
                                                var BulkPublishOfferResponseObj = _eBayAPIsHelper.BulkPublishOffer(offerIds, store.AccessToken);
                                                foreach (var publishOfferResponse in BulkPublishOfferResponseObj.responses)
                                                {
                                                    var sku = tempBulkCreateOfferResponse.responses.Where(x => x.offerId == publishOfferResponse.offerId).Select(x => x.sku).FirstOrDefault();
                                                    if (!string.IsNullOrEmpty(sku))
                                                    {
                                                        if (!string.IsNullOrEmpty(publishOfferResponse.listingId))
                                                        {
                                                            SuccessCount++;
                                                            var SuccessPublish = bulkCreateOfferRequest.createOfferRequests.Where(x => x.sku == sku).FirstOrDefault();
                                                            EF_Active_Listings ActiveListing = new EF_Active_Listings
                                                            {
                                                                SKU = SuccessPublish.sku,
                                                                ItemId = publishOfferResponse.listingId,
                                                                OfferId = publishOfferResponse.offerId,
                                                                Title = SuccessPublish.ProductName,
                                                                BuyItNowPrice = Convert.ToDouble(SuccessPublish.pricingSummary.price.value),
                                                                Quantity = Convert.ToDouble(SuccessPublish.availableQuantity),
                                                                CurrentPrice = Convert.ToDouble(SuccessPublish.pricingSummary.price.value),
                                                                QuantityAvailable = Convert.ToDouble(SuccessPublish.availableQuantity),
                                                                eBayUrl = "ebay.com/itm/" + publishOfferResponse.listingId,
                                                                UpdatedDateTime = DateTime.UtcNow,
                                                                Store = store.StoreName
                                                            };
                                                            activeListingHelper.AddActiveListing(ActiveListing, Context);
                                                            var eF_Active_ListingDate = Context.EF_Active_ListingDate.Where(x => x.SKU == SuccessPublish.sku && x.Store == store.StoreName).FirstOrDefault();
                                                            if (eF_Active_ListingDate == null)
                                                            {
                                                                EF_Active_ListingDate active_ListingDate = new EF_Active_ListingDate
                                                                {
                                                                    SKU = SuccessPublish.sku,
                                                                    StartDate = DateTime.UtcNow,
                                                                    Store = store.StoreName
                                                                };
                                                                Context.EF_Active_ListingDate.Add(active_ListingDate);
                                                                Context.SaveChanges();
                                                            }
                                                            ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                            {
                                                                SKU = sku,
                                                                ItemId = publishOfferResponse.listingId,
                                                                OfferId = publishOfferResponse.offerId,
                                                                ProductName = SuccessPublish.ProductName,
                                                                Quantity = Convert.ToInt32(SuccessPublish.availableQuantity),
                                                                Condition = SuccessPublish.Condition,
                                                                Category = SuccessPublish.Category,
                                                                AddedDateTime = DateTime.Now,
                                                                StoreName = store.StoreName
                                                            };
                                                            Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                            Context.SaveChanges();
                                                            SuccessLogId += ActiveListingLogsObj.Id + ",";
                                                        }
                                                        else
                                                        {
                                                            _eBayAPIsHelper.DeleteOffer(publishOfferResponse.offerId, store.AccessToken);
                                                            _eBayAPIsHelper.DeleteInventoryItem(sku, store.AccessToken);
                                                            if (publishOfferResponse.errors.Where(x => x.errorId == "25005" && x.message.Contains("The category selected is not a leaf category")).Any() == true && TryReListingCount == 0)
                                                            {
                                                                var Inv = bulkCreateInventoryItemRequest.createInventoryItemRequests.Where(x => x.sku == sku).FirstOrDefault();
                                                                var successPublish = bulkCreateOfferRequest.createOfferRequests.Where(x => x.sku == sku).FirstOrDefault();

                                                                GetLogsForScanningProductHelper getLogsForScanningProductHelper = new GetLogsForScanningProductHelper
                                                                {
                                                                    Category = null,
                                                                    isForScrap = false,
                                                                    ScrapPartialData = true,
                                                                    UPC = Inv.product.upc[0],
                                                                    ProductName = null,
                                                                    Condition = null
                                                                };

                                                                var uPCScrapedData = uPCScrapedDataDAL.ScrapUPCData(getLogsForScanningProductHelper, Context, "AddItemEbayListing", "The category selected is not a leaf category", true);
                                                                var tempfixedPriceItemObj = ItemsList.Where(x => x.SKU == Inv.sku).FirstOrDefault();
                                                                FixedPriceItemObj fixedPriceItemObj = new FixedPriceItemObj
                                                                {
                                                                    SKU = Inv.sku
                                                                };
                                                                TryReListing.Add(fixedPriceItemObj);
                                                            }
                                                            else
                                                            {
                                                                FailureCount++;
                                                                foreach (var error in publishOfferResponse.errors)
                                                                {
                                                                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                                    {
                                                                        SKU = sku,
                                                                        ShortError = error.message,
                                                                        LongError = error.message,
                                                                        ErrorCode = error.errorId.ToString(),
                                                                        AddedDateTime = DateTime.Now,
                                                                        Quantity = 0,
                                                                        StoreName = store.StoreName
                                                                    };
                                                                    Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                                    Context.SaveChanges();
                                                                    FailureLogId += ActiveListingLogsObj.Id + ",";
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (bulkCreateOrUpdateInventoryItem.errors != null)
                                        {
                                            FailureCount++;
                                            string FailedSkus = "";
                                            foreach (var s in bulkCreateInventoryItemRequest.createInventoryItemRequests)
                                            {
                                                FailedSkus += s.sku + ", ";
                                            }
                                            foreach (var error in bulkCreateOrUpdateInventoryItem.errors)
                                            {
                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                                {
                                                    SKU = FailedSkus,
                                                    Category = error.category,
                                                    ShortError = error.message,
                                                    LongError = error.longMessage ?? error.message,
                                                    ErrorCode = error.errorId.ToString(),
                                                    AddedDateTime = DateTime.Now,
                                                    Quantity = 0
                                                };
                                                Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                Context.SaveChanges();
                                                FailureLogId += ActiveListingLogsObj.Id + ",";
                                                if (error.parameters != null && error.parameters.Count > 0)
                                                {
                                                    foreach (var parameter in error.parameters)
                                                    {
                                                        ActiveListingLogsObj = new ActiveListingLogs
                                                        {
                                                            Category = error.category,
                                                            ShortError = parameter.name,
                                                            LongError = parameter.value,
                                                            ErrorCode = error.errorId.ToString(),
                                                            AddedDateTime = DateTime.Now,
                                                            Quantity = 0
                                                        };
                                                        Context.ActiveListingLogs.Add(ActiveListingLogsObj);
                                                        Context.SaveChanges();
                                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                Skip += 5;
                                if (!IsTryReListing)
                                {
                                    percentage = Math.Round(Convert.ToDouble(Counter) / Convert.ToDouble(NumOfCalls) * 100);
                                    ConstantHelpers.ApiLogs(APIName + "/AddItemEbayListing/" + store.StoreName, "Loop", true);
                                    _HubContext.Clients.All.SendAsync("ListAllItemOnEbayStarted", percentage, store.StoreName);
                                }
                            }
                            if (TryReListing.Count > 0 && TryReListingCount == 0)
                            {
                                TryReListingCount = 1;
                                ItemsList = new List<FixedPriceItemObj>();
                                ItemsList = TryReListing;
                                IsTryReListing = true;
                                goto CallTryReListing;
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
                                    StoreName = store.StoreName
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
                                    StoreName = store.StoreName
                                };
                                Context.Notifications.Add(notifications);
                                Context.SaveChanges();
                            }
                            _HubContext.Clients.All.SendAsync("ListAllItemOnEbayCompleted", percentage, store.StoreName);
                            NCounter = Context.Settings.FirstOrDefault();
                            NotifyCounter = NCounter.Notify - 1;
                            settings = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                            settings.Notify = NotifyCounter;
                            Context.SaveChanges();
                            _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                        }
                    }
                    catch (Exception ex)
                    {
                        var NCounter = Context.Settings.FirstOrDefault();
                        var NotifyCounter = NCounter.Notify - 1;
                        var rendomname = Context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                        rendomname.Notify = NotifyCounter;
                        Context.SaveChanges();
                        ConstantHelpers.ApiLogs(APIName + "/AddItemEbayListing/" + store.StoreName, ex.Message, false);
                    }
                }
            });
        }

        [HttpGet]
        public JsonResult AddItemEbayListing(string SKU, string Title, string Description, string Category, int CategoryID, double Start_Price, string Condition, int Quantity, string Image)
        {
            AddFixedPrice AddFixedPriceObj = new AddFixedPrice
            {
                SKU = SKU,
                Title = Title,
                Description = Description,
                Category = Category,
                CategoryID = CategoryID,
                Start_Price = Start_Price,
                Condition = Condition,
                Quantity = Quantity,
                Image = Image
            };

            var upc = dbContext.Logs.Where(x => x.SKU == AddFixedPriceObj.SKU).Select(x => x.UPC).FirstOrDefault();
            var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { upc }).ToList();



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
                foreach (var field in UPCFieldsDataList)
                {
                    specs += "<NameValueList>";
                    specs += "<Name>" + field.Name + "</Name>";
                    specs += "<Value>" + field.Value + "</Value>";
                    specs += "</NameValueList>";
                }
            }

            specs += "</ItemSpecifics>";
            AddFixedPriceObj.Specifics = specs;
            eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
            // var response = _eBayAPIsHelper.AddItemListing(AddFixedPriceObj, dbContext);
            return Json(true);
        }

        [HttpGet]
        public IActionResult AddNewItemPrice(string SKU, double Price, string StoreName)
        {
            APIName += "AddNewItemPrice";
            LogMessage = ConstantHelpers.AddData;
            Pricing_db_DAL Pricing_db_DAL = new Pricing_db_DAL();
            var DbPrice = dbContext.Pricing_DB.Where(x => x.SKU == SKU && x.StoreName == StoreName).FirstOrDefault();
            if (DbPrice != null)
            {
                Pricing_DB pricing_DB = new Pricing_DB
                {
                    UniqueID = DbPrice.UniqueID,
                    ProductName = DbPrice.ProductName,
                    UPC = DbPrice.UPC,
                    SKU = DbPrice.SKU,
                    Condition = DbPrice.Condition,
                    eBayVolume = DbPrice.eBayVolume,
                    FinalPrice = (float)Price,
                    Profit = DbPrice.Profit,
                    DatePriced = System.DateTime.Now,
                    QuantityUPC = DbPrice.QuantityUPC,
                    eBayPriceUPC = DbPrice.eBayPriceUPC,
                    PercentageOfRed = DbPrice.PercentageOfRed,
                    MarketLow = DbPrice.MarketLow,
                    MarketHigh = DbPrice.MarketHigh,
                    StoreName = DbPrice.StoreName
                };
                var Result = Pricing_db_DAL.AddSKUPrice(pricing_DB, APIName, LogMessage, dbContext);               
                return Json(Result);
            }
            else
            {
                Pricing_DB pricing_DB = new Pricing_DB
                {
                    SKU = SKU,
                    FinalPrice = (float?)Price,
                    StoreName = StoreName
                };
                var Result = Pricing_db_DAL.AddSKUPrice(pricing_DB, APIName, LogMessage, dbContext);
                return Json(Result);
            }
        }

        [HttpPost]
        public IActionResult UpdateItemSpecific(string json_text, string UPC, string PName, int CategoryId,int newcategoryid,string SKU,string categoryname)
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
                    var GetResult = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_NAME_IN_LOGS_ON_CONDITION @p0,@p1", parameters: new object[] { PName, SKU  }).ToList();
                    var GetData = dbContext.Logs.Where(x => x.SKU == SKU).OrderByDescending(x=>x.Id).FirstOrDefault();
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
            else {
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
            if (eF_Active_Listings.Count > 0 )
            {
                string APINameupdate = "api/UPCScrapedData/UpdateUpcFieldsDataAndScrapedData";
                skuDAL.UpdateListedItems(dbContext, eF_Active_Listings, "", APINameupdate, true);
            }
            //update in api 


            if(Result == null) {
                Obj.CategoryId = CategoryId;
                Obj.FieldValues = json_text;
                Obj.UPC = UPC;
                Obj.UniqueID = Convert.ToInt32(ResultUpcscrapdataa.UniqueID);
            } else {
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
        [HttpPost]
        public IActionResult UpdateItemSpecific1(string json_text, string UPC, string PName, int CategoryId,string SKU)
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

            if (json_text != "[]")
            {
                Result.FieldValues = json_text;
            }
            //
            dbContext.SaveChanges();

            Obj.CategoryId = (int)Result.CategoryId;
            Obj.FieldValues = Result.FieldValues;
            Obj.UPC = Result.UPC;
            Obj.UniqueID = Result.UniqueId;
            if (ResponseData != "")
            {
                return Json(ResponseData);
            }
            else
            {
                return Json(Obj);
            }
        }


        [HttpPost]
        public IActionResult GetItemSpecificFieldValue(string UPC, int CategoryId)
        {
            ItemSpecificFieldValue itemSpecificFieldValue = new ItemSpecificFieldValue();
            var ItemSpecificFieldValue = dbContext.ItemSpecificFieldValue.FromSqlRaw("GetItemSpecificFieldValue @p0,@p1", parameters: new object[] { UPC, CategoryId }).ToList();
            if(ItemSpecificFieldValue.Count > 0)
            {
                if(ItemSpecificFieldValue[0].FieldValues != null)
                {
                    itemSpecificFieldValue.FieldValues = ItemSpecificFieldValue[0].FieldValues;
                }
                if(ItemSpecificFieldValue[0].Fields != null && (ItemSpecificFieldValue[0].Fields.Contains("+++") || ItemSpecificFieldValue[0].Fields.Contains("+++")))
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
        public IActionResult GetItemSpecificFieldsbycategory(int CategoryId)
        {
            var eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryId).FirstOrDefault();
                   
                         
            if (eBayCategory != null)
            {
                if (eBayCategory.FieldValues != null)
                {
                    eBayCategory.FieldValues = eBayCategory.FieldValues;
                }
                if (eBayCategory.Fields != null && (eBayCategory.Fields.Contains("+++") || eBayCategory.Fields.Contains("+++")))
                {
                    var tempValuesList = new List<object>();
                    CategorySpecifics_Visbility categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                    var FieldsList = eBayCategory.Fields.Split("+++");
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
                    eBayCategory.Fields = JsonConvert.SerializeObject(tempValuesList);
                }
                else
                {
                    eBayCategory.Fields = eBayCategory.Fields;
                }
            }
            else
            {
                eBayCategory.Fields = "";
                eBayCategory.FieldValues = "";
            }
            return Json(eBayCategory);
        }

        [HttpGet]
        public IActionResult GetErrorsForReadyItems(string SKU)
        {
            var Errors = dbContext.ActiveListingLogs.FromSqlRaw("GetErrorsForReadyItems @p0", parameters: new object[] { SKU }).ToList();
            return Json(Errors);
        }

        [HttpPost]
        public IActionResult GetItemSpecificFieldValueForReporting(string UPC)
        {
            string FVal = "";
            var Result = dbContext.UPCFieldsData.Where(x => x.UPC == UPC).FirstOrDefault();
            if (Result != null)
            {
                FVal = Result.FieldValues;
            }
            return Json(FVal);
        }

        [HttpPost]
        public IActionResult GetEbaySalesURL(string UPC, string Condition, bool NegativeWords)
        {

            if (NegativeWords == true)
            {
                var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                string negativeWordsList = "";
                foreach (var negativeWord in negativeWords)
                {
                    negativeWordsList += "+-" + negativeWord;
                }
                var Result = ConstantHelpers.GetEbaySalesUrl(UPC, Condition, negativeWordsList);
                return Json(Result);
            }
            else
            {
                var Result = ConstantHelpers.GetEbaySalesUrl(UPC, Condition);
                return Json(Result);
            }


        }

        [HttpPost]
        public IActionResult GetEbayMarketURL(string UPC, string Condition, bool NegativeWords)
        {
            if (NegativeWords == true)
            {
                var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                string negativeWordsList = "";
                foreach (var negativeWord in negativeWords)
                {
                    negativeWordsList += "+-" + negativeWord;
                }
                var Result = ConstantHelpers.GetEbayMarketUrl(UPC, Condition, negativeWordsList);
                return Json(Result);
            }
            else
            {
                var Result = ConstantHelpers.GetEbayMarketUrl(UPC, Condition);
                return Json(Result);
            }

        }

        [HttpPost]
        public IActionResult GetImagesBySKU(string SKU)
        {
            string baseUrl = "https://idreamtechnology.io";
            var tempList = new List<GET_READY_LOGS_FOR_LISTING_Helper>();
            var Result = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU).FirstOrDefault();
            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result.Images);
            foreach (var item in imagesArray)
            {
                GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper();
                if (imagesArray != null && imagesArray.Count > 0)
                {
                    tempObj.Images = baseUrl + item.EditedImageUrl;
                }
                tempList.Add(tempObj);
            }
            return Json(tempList);
        }
        
        [HttpPost]
        public IActionResult GetUpdateImagesBySKU(string SKU, string ImagePath)
        {
            string baseUrl = "https://idreamtechnology.io";
            ImagePath = ImagePath.Replace(baseUrl, "");
            var tempList = new List<GET_READY_LOGS_FOR_LISTING_Helper>();
            List<MyArray> NewImagesArray = new List<MyArray>();
            var Result = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU).FirstOrDefault();
            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result.Images);
            foreach (var item in imagesArray)
            {
                if(ImagePath != item.EditedImageUrl)
                {
                    GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper();
                    if (imagesArray != null && imagesArray.Count > 0)
                    {
                        tempObj.Images = baseUrl + item.EditedImageUrl;
                    }
                    tempList.Add(tempObj);
                }
            }
            if (imagesArray != null && imagesArray.Count > 0)
            {
                if(imagesArray[0] != null && imagesArray[1] != null)
                {
                    //MyArray myArray0 = new MyArray
                    //{
                    //    imageUrl = imagesArray[1].imageUrl,
                    //    EditedImageUrl = imagesArray[1].EditedImageUrl
                    //};
                    //MyArray myArray1 = new MyArray
                    //{
                    //    imageUrl = imagesArray[0].imageUrl,
                    //    EditedImageUrl = imagesArray[1].EditedImageUrl
                    //};
                    NewImagesArray.Add(imagesArray[1]);
                    NewImagesArray.Add(imagesArray[0]);
                }
            }
            if(NewImagesArray.Count > 0)
            {
                Result.Images = JsonConvert.SerializeObject(NewImagesArray);
                dbContext.SaveChanges();
            }
            return Json(tempList);
        }

        [HttpGet]
        public IActionResult GetNegativeWords()
        {
            var negativeWords = dbContext.NegativeWords.ToList();
            if (negativeWords != null)
            {
                return Json(negativeWords);
            }
            else
            {
                return Json(false);
            }
        }

        [HttpPost]
        public bool ExcludeIncludeItems(List<ExcludedReadyItems> excludedItems, bool IsExclude)
        {
            if(IsExclude)
            {
                if(excludedItems.Count > 0)
                {
                    dbContext.ExcludedReadyItems.AddRange(excludedItems);
                    dbContext.SaveChanges();
                }
            }
            else
            {
                if (excludedItems.Count > 0)
                {
                    var ExcludedReadyItemsToRemove = dbContext.ExcludedReadyItems.Where(x => excludedItems.Select(e => e.SKU).Contains(x.SKU)).ToList();
                    dbContext.ExcludedReadyItems.RemoveRange(ExcludedReadyItemsToRemove);
                    dbContext.SaveChanges();
                }
            }
            return true;
        }
    
        public class Tempimagess
        {
            public string imageUrl { get; set; }

            public string EditedImageUrl { get; set; }
        }


        public void UpdateImageUrlsBySku(List<string> imglist, string sku)
        {
            var Result = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == sku).FirstOrDefault();
            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result.Images);
            List<Tempimagess> NewImagesArray = new List<Tempimagess>();
            for (int i = 0; i < imglist.Count; i++) 
            {
                foreach (var item in imagesArray)
                {
                    if(imglist[i].Contains(item.EditedImageUrl))
                    {
                        Tempimagess tempimagess = new Tempimagess();
                        var img = imglist[i].Replace("https://idreamtechnology.io", " ");
                        tempimagess.imageUrl = item.imageUrl;
                        tempimagess.EditedImageUrl = (img).Trim();
                        NewImagesArray.Add(tempimagess);
                        break;
                    }
                }

            }

            var imagesArraySeri = JsonConvert.SerializeObject(NewImagesArray);
            Result.Images = imagesArraySeri;
            dbContext.SaveChanges();
        }


        public void UpdateShipingProfileData(string SKU, string SkuWeightMajor, string SkuWeightMinor, string shippingprofile, string shippingcat, string packtype, string shippingunit, string packcat, string packlength,string packdepth,string packwidth)
        {
            var data = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SKU).FirstOrDefault();
            data.SkuShippingProfile = shippingprofile;
            data.SkuWeightMinor = SkuWeightMinor;
            data.SkuWeightMajor = SkuWeightMajor;
            data.SkuPackageType = packtype;
            data.SkuWeightUnit = shippingunit;
             
            data.SkuPackageDepth = packdepth;
            data.SkuPackageLength = packlength;
            data.SkuPackageWidth = packwidth;
            data.PackingPresetId = Convert.ToInt32(shippingcat);
            dbContext.SaveChanges();
            ///update on ebay
            var GetListing = dbContext.EF_Active_Listings.Where(x => x.SKU == data.SkuTitle).ToList();
            if (GetListing != null)
            {
                string updatepacingonebay = "api/Sku/AddSkuPackingInfo";
                SkuDAL skuDAL = new SkuDAL();
                skuDAL.UpdateListedItems(dbContext, GetListing, data.UserEmail, updatepacingonebay);
            }

           
        }
    
        public IActionResult GetPackageDetailsByCategoryId(string categoryname)
        {
            var PackingPreset = dbContext.PackingPresets.Where(x => x.Name.Trim() == categoryname.Trim()).FirstOrDefault();

            var my = "";
            return Json(PackingPreset);
        }

        public IActionResult GetPackageDetailsByPackageCategoryId(int packagecategoryId)
        {
             
            var data = dbContext.Packages.Where(x => x.PackageCategoryId == packagecategoryId).ToList();
            return Json(data);
        }
        
        public IActionResult GetPackageDetailsByPackageName(string packname)
        {
            string[] textSplit = packname.Split(',');
            var data = dbContext.Packages.Where(x => x.PackageName == textSplit[0] && x.PackageCategoryId.ToString() == textSplit[1]).FirstOrDefault();
            return Json(data);
        }

        public class skupinfo
        {
            public long? IdOfPreset { get; set; }

            public string PackName { get; set; }

            public long? PackId { get; set; }
            public DateTime? DateCreated { get; set; }
            public string SkuPackageDepth { get; set; }
            public string SkuPackageLength { get; set; }
            public string SkuPackageType { get; set; }
            public string SkuPackageTypeEnum { get; set; }
            public string SkuPackageWidth { get; set; }
            public string SkuShippingProfile { get; set; }
            public string SkuTitle { get; set; }
            public string SkuWeightMajor { get; set; }
            public string SkuWeightMinor { get; set; }
            public string SkuWeightUnit { get; set; }
        }

        public IActionResult GetSkuPackingInfo(string SKU, string skupwidth, string skupdepth, string skuplength)
        {
            skupinfo skupinfos = new skupinfo();
 
            var data = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SKU).FirstOrDefault();
            if(data != null)
            {
                skupinfos.SkuPackageDepth = data.SkuPackageDepth;
                skupinfos.SkuPackageLength = data.SkuPackageLength;
                skupinfos.SkuPackageType = data.SkuPackageType;
                skupinfos.SkuPackageWidth = data.SkuPackageWidth;
                skupinfos.SkuShippingProfile = data.SkuShippingProfile;
                skupinfos.SkuWeightMajor = data.SkuWeightMajor;
                skupinfos.SkuWeightMinor = data.SkuWeightMinor;
                skupinfos.SkuWeightUnit = data.SkuWeightUnit;
                skupinfos.IdOfPreset = data.PackingPresetId;
                var data4 = dbContext.Packages.Where(x => x.PackageDepth == data.SkuPackageDepth && x.PackageLength == data.SkuPackageLength && x.PackageWidth == data.SkuPackageWidth).FirstOrDefault();
                if (data4 != null)
                {
                    skupinfos.PackId = data4.PackageCategoryId;
                    skupinfos.PackName = data4.PackageName;
                }
                if (skupinfos.IdOfPreset == null)
                {
                    skupinfos.IdOfPreset = 0;
                }
            }
            else
            {
                skupinfos.SkuPackageDepth = "";
                skupinfos.SkuPackageLength = "";
                skupinfos.SkuPackageType = "";
                skupinfos.SkuPackageWidth = "";
                skupinfos.SkuShippingProfile = "";
                skupinfos.SkuWeightMajor = "";
                skupinfos.SkuWeightMinor = "";
                skupinfos.SkuWeightUnit = "";
                skupinfos.IdOfPreset = 0;
                //skupinfos.PackId = 0;
                //skupinfos.PackName = "";
            }


            //var data4 = dbContext.Packages.Where(x => x.PackageDepth == skupdepth && x.PackageLength == skuplength && x.PackageWidth == skupwidth).FirstOrDefault();
            // if (data4 != null)
            //{
            //    skupinfos.PackId = data4.PackageCategoryId;
            //    skupinfos.PackName = data4.PackageName;
            //}
            //if(skupinfos.IdOfPreset == null)
            //{
            //    skupinfos.IdOfPreset = 0;
            //}

            return Json(skupinfos);
        }
    }
}