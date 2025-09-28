using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;

namespace Sku_scanning_app.Controllers
{
    [Route("api/pricing_db")]
    [ApiController]
    public class Pricing_DbController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        public static IHostingEnvironment _environment;

        public Pricing_DbController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            BaseUrl = environment.WebRootPath;
        }

        string APIName = "api/pricing_db/";
        string LogMessage = "";
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        ActiveListingHelper activeListingHelper = new ActiveListingHelper();
        Pricing_db_DAL Pricing_db_DAL = new Pricing_db_DAL();

        string eBaybaseUrl = ConstantHelpers.eBaybaseUrl;
        string ebaySalesRemainderUrl = ConstantHelpers.ebaySalesRemainderUrl;
        string ebayMarketRemainderUrl = ConstantHelpers.ebayMarketRemainderUrl;
        ConstantHelpers constantHelpers = new ConstantHelpers();

        [Route("AddSKUPrice")]
        [HttpPost]
        public object AddSKUPrice(Pricing_DB Pricing_DBObj)
        {
            APIName += "AddSKUPrice";
            LogMessage = AddData;
            if (!string.IsNullOrEmpty(Pricing_DBObj.StoreName))
            {
                Pricing_db_DAL.AddSKUPrice(Pricing_DBObj, APIName, LogMessage, dbContext);
            }
            else
            {
                var Stores = constantHelpers.GetAllEbayStores();
                foreach (var Store in Stores)
                {
                    Pricing_DBObj.StoreName = Store.StoreName;
                    Pricing_db_DAL.AddSKUPrice(Pricing_DBObj, APIName, LogMessage, dbContext);
                }
            }
            return "Data added successfully.";
        }

        [Route("GetSKUPriceBySKU")]
        [HttpGet]
        public object GetSKUPriceBySKU(string SKU)
        {
            APIName = APIName + "GetSKUPriceBySKU";
            LogMessage = ConstantHelpers.GetData;

            var result = Pricing_db_DAL.GetSKUPriceBySKU(SKU, APIName, LogMessage, dbContext, eBaybaseUrl, ebaySalesRemainderUrl, ebayMarketRemainderUrl);
            //if (result != null)
            //{
            //    result.eBaySalesUrl = eBaybaseUrl + result.pricing_DB.UPC + ebaySalesRemainderUrl;
            //    result.eBayMarketUrl = eBaybaseUrl + result.pricing_DB.UPC + ebayMarketRemainderUrl;
            //}
            return result;
        }

        [Route("GetSKUPriceHistoryBySKU")]
        [HttpGet]
        public object GetSKUPriceHistoryBySKU(string SKU)
        {
            APIName = APIName + "GetSKUPriceHistoryBySKU";
            LogMessage = ConstantHelpers.GetData;

            var result = Pricing_db_DAL.GetSKUPriceHistoryBySKU(SKU, APIName, LogMessage, dbContext, eBaybaseUrl, ebaySalesRemainderUrl, ebayMarketRemainderUrl);

            return result;
        }

        [Route("GetPricedAndUnpricedLogs")]
        [HttpGet]
        public object GetPricedAndUnpricedLogs(bool? IsPriced)
        {
            APIName = APIName + "GetPricedAndUnpricedLogs";
            LogMessage = GetData;

            var Pricing_db_List = new List<Pricing_db_helper>();
            if (IsPriced == true)
            {
                var Pricing_db = dbContext.Pricing_DB.FromSqlRaw("SP_GET_PRICED_LOGS").ToList();
                if (Pricing_db != null && Pricing_db.Count > 0)
                {
                    foreach (var db in Pricing_db)
                    {
                        var PricingDb = new Pricing_db_helper();
                        PricingDb.pricing_DB = db;
                        PricingDb.eBaySalesUrl = GetEbayMarketUrl(db.UPC, db.Condition);
                        PricingDb.eBayMarketUrl = GetEbaySalesUrl(db.UPC, db.Condition);
                        Pricing_db_List.Add(PricingDb);
                    }
                }
            }
            else
            {
                var logs = dbContext.Logs.FromSqlRaw("SP_GET_UNPRICED_LOGS").ToList();
                if (logs != null && logs.Count > 0)
                {
                    foreach (var log in logs)
                    {
                        var Pricing_dbObj = new Pricing_DB();
                        Pricing_dbObj.UPC = log.UPC;
                        Pricing_dbObj.SKU = log.SKU;
                        Pricing_dbObj.UniqueID = (int?)log.UniqueID;
                        Pricing_dbObj.ProductName = log.ProductName;
                        Pricing_dbObj.Condition = log.Condition;

                        var PricingDb = new Pricing_db_helper();
                        PricingDb.pricing_DB = Pricing_dbObj;
                        PricingDb.eBaySalesUrl = GetEbayMarketUrl(log.UPC, log.Condition);
                        PricingDb.eBayMarketUrl = GetEbaySalesUrl(log.UPC, log.Condition);
                        Pricing_db_List.Add(PricingDb);
                    }
                }
            }
            return Pricing_db_List;
        }

        [Route("GetLogsPricedAndUnPricedStats")]
        [HttpGet]
        public object GetLogsPricedAndUnPricedStats()
        {
            try
            {
                APIName = APIName + "GetLogsPricedAndUnPricedStats";
                LogMessage = GetData;

                var stats = dbContext.LogsPricingStats.FromSqlRaw("SP_LOGS_PRICED_AND_UNPRICED_STATS");

                ApiLogs(APIName, LogMessage, true);
                return stats;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
        [Route("findItemsByProductUPC")]
        [HttpGet]
        public object findItemsByProductUPC(string UPC)
        {
            try
            {
                APIName = APIName + "findItemsByProductUPC";
                LogMessage = GetData;
                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                var Products = eBayAPIsHelper.FindItemsByProduct(UPC);
                List<SalesResult> SalesResultList = new List<SalesResult>();
                if (Products != null && Products.ack == "Success" && Products.searchResult != null && Products.searchResult.item != null && Products.searchResult.item.Count() > 0)
                {
                    var ProductsList = Products.searchResult.item;
                    foreach (var Product in ProductsList)
                    {
                        var ShippingInfo = Product.shippingInfo;
                        var sellingStatus = Product.sellingStatus;
                        SalesResult SalesResultObj = new SalesResult();
                        SalesResultObj.ShippingCharges = (ShippingInfo != null ? (ShippingInfo.shippingServiceCost != null ? ShippingInfo.shippingServiceCost.Value : 0) : 0);
                        SalesResultObj.CurrentPrice = (ShippingInfo != null ? (sellingStatus.currentPrice != null ? sellingStatus.currentPrice.Value : 0) : 0);
                        SalesResultList.Add(SalesResultObj);
                    }
                }
                ApiLogs(APIName, LogMessage, true);
                return SalesResultList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetAndInsertEbayActiveListingInDb")]
        [HttpGet]
        public object GetAndInsertEbayActiveListingInDb()
        {
            APIName += "GetAndInsertEbayActiveListingInDb";
            LogMessage = GetData;
            activeListingHelper.GetAndInsertEbayActiveListingByMyEbaySellingAPI("App/Postman call");
            return "Data inserted successfully.";
        }

        [Route("GetEbayActiveListing")]
        [HttpPost]
        public object GetEbayActiveListing(LogDetailFilters LogDetailFiltersObj)
        {
            try
            {
                APIName += "GetEbayActiveListing";
                LogMessage = GetData;
                //GetAndInsertEbayActiveListingInDb();
                List<ActiveListingAndLogs> ActiveListingAndLogsList = new List<ActiveListingAndLogs>();
                List<ActiveListingAndLogs> active_list = new List<ActiveListingAndLogs>();
                List<ActiveListingAndLogs> ItemsList = new List<ActiveListingAndLogs>();
                int pSize = LogDetailFiltersObj.PageSize;
                if (LogDetailFiltersObj.ItemStatus.ToLower() == "all")
                {
                    LogDetailFiltersObj.PageSize /= 2;
                }
                if (LogDetailFiltersObj.ItemStatus.ToLower() == "listed" || LogDetailFiltersObj.ItemStatus.ToLower() == "all")
                {
                    active_list = dbContext.ActiveListingAndLogs.FromSqlRaw("GET_ACTIVE_LISTING @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { LogDetailFiltersObj.PageNumber, LogDetailFiltersObj.PageSize, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.SearchQuery, LogDetailFiltersObj.IsExcludeWarehouseQuantity, LogDetailFiltersObj.IsExludedTemp, LogDetailFiltersObj.Location, LogDetailFiltersObj.StoreName }).ToList();
                }
                List<ActiveListingAndLogs> tempList = new List<ActiveListingAndLogs>();
                if (LogDetailFiltersObj.ItemStatus.ToLower() == "unlisted" || LogDetailFiltersObj.ItemStatus.ToLower() == "all")
                {
                    ItemsList = dbContext.ActiveListingAndLogs.FromSqlRaw("GET_UNLISTED_ITEMS @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10", parameters: new object[] { LogDetailFiltersObj.PageNumber, LogDetailFiltersObj.PageSize, LogDetailFiltersObj.Condition, LogDetailFiltersObj.Category, LogDetailFiltersObj.SearchQuery, LogDetailFiltersObj.IsExcludeWarehouseQuantity, LogDetailFiltersObj.IsDimensionsMissing, LogDetailFiltersObj.IsImageMissing, LogDetailFiltersObj.IsExludedTemp, LogDetailFiltersObj.Location, LogDetailFiltersObj.StoreName }).ToList();

                    if (LogDetailFiltersObj.ItemStatus.ToLower() == "unlisted" && LogDetailFiltersObj.IsItemSpecificMissing == false)
                    {
                        if (ItemsList != null && ItemsList.Count > 0)
                        {
                            foreach (var Item in ItemsList)
                            {
                                var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { Item.UPC }).ToList();

                                if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                {
                                    var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                                    if (categorySpecifics != null)
                                    {
                                        var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                                        try
                                        {
                                            List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                            //var tempValuesList = new List<string>();
                                            if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                            {
                                                var FieldsList = categorySpecifics.Split("+++");
                                                if (FieldsList != null && FieldsList.Length > 0)
                                                {
                                                    var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                                    var ValuesList = FieldsList[0].Split(";");
                                                    if (ValuesList != null && ValuesList.Length > 0)
                                                    {
                                                        CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                        CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                                        foreach (var value in ValuesList)
                                                        {
                                                            CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                                            categorySpecifics_Visbility.Name = value;
                                                            categorySpecifics_Visbility.IsVisible = true;
                                                            //tempValuesList.Add(value);
                                                            CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                                        }
                                                        CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            CategorySpecificUsageConstaintValuesList = null;
                                        }
                                        // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                        //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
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
                                        if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                        {
                                            // get the only required item specifics from the list 
                                            var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                            if (RequiredConstraintItemsObj != null)
                                            {
                                                bool? temp = null;
                                                foreach (var Name in RequiredConstraintItemsObj.NameList)
                                                {
                                                    // check for every required field if data exists in UPC fields 
                                                    var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && x.Value != null).FirstOrDefault();
                                                    if (UpcFiledData == null)
                                                    {
                                                        temp = false;
                                                        goto OutOfLoop;
                                                    }
                                                }
                                            OutOfLoop:
                                                if (temp != false)
                                                {
                                                    tempList.Add(Item);
                                                }
                                            }
                                        }
                                    }
                                }

                                if (tempList.Count == pSize)
                                {
                                    break;
                                }
                            }
                            //if (tempList != null && tempList.Count < LogDetailFiltersObj.PageSize)
                            //{
                            //    LogDetailFiltersObj.PageNumber++;
                            //    goto GetDataAgain;
                            //}
                        }
                    }
                    else if (LogDetailFiltersObj.ItemStatus.ToLower() == "unlisted" && LogDetailFiltersObj.IsItemSpecificMissing == true)
                    {
                        if (ItemsList != null && ItemsList.Count > 0)
                        {
                            foreach (var Item in ItemsList)
                            {
                                var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { Item.UPC }).ToList();

                                if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                {
                                    var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                                    if (categorySpecifics != null)
                                    {
                                        var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                                        try
                                        {
                                            List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                            if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                            {
                                                var FieldsList = categorySpecifics.Split("+++");
                                                if (FieldsList != null && FieldsList.Length > 0)
                                                {
                                                    var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                                    var ValuesList = FieldsList[0].Split(";");
                                                    if (ValuesList != null && ValuesList.Length > 0)
                                                    {
                                                        CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                        CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                                        foreach (var value in ValuesList)
                                                        {
                                                            CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                                            categorySpecifics_Visbility.Name = value;
                                                            categorySpecifics_Visbility.IsVisible = true;
                                                            //tempValuesList.Add(value);
                                                            CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                                        }
                                                        CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            CategorySpecificUsageConstaintValuesList = null;
                                        }
                                        // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                        //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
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
                                        if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                        {
                                            // get the only required item specifics from the list 
                                            var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                            if (RequiredConstraintItemsObj != null)
                                            {
                                                foreach (var Name in RequiredConstraintItemsObj.NameList)
                                                {
                                                    // check for every required field if data exists in UPC fields 
                                                    var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && x.Value != null).FirstOrDefault();
                                                    if (UpcFiledData == null)
                                                    {
                                                        tempList.Add(Item);
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                tempList.Add(Item);
                                            }
                                        }
                                        else
                                        {
                                            tempList.Add(Item);
                                        }
                                    }
                                    else
                                    {
                                        tempList.Add(Item);
                                    }
                                }
                                else
                                {
                                    tempList.Add(Item);
                                }
                                if (tempList.Count == pSize)
                                {
                                    break;
                                }
                            }
                        }
                    }
                }
                if (LogDetailFiltersObj.ItemStatus.ToLower() == "all")
                {
                    ActiveListingAndLogsList.AddRange(ItemsList);
                }

                if (active_list != null && active_list.Count > 0)
                {
                    ActiveListingAndLogsList.AddRange(active_list);
                }
                //if (LogDetailFiltersObj.ItemStatus.ToLower() == "unlisted")
                //{
                if (tempList != null && tempList.Count > 0)
                {
                    ActiveListingAndLogsList.AddRange(tempList);
                }
                //}
                //else
                //{
                //    if (ItemsList != null && ItemsList.Count > 0)
                //    {
                //        ActiveListingAndLogsList.AddRange(ItemsList);
                //    }
                //}
                var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                string negativeWordsList = "";
                foreach (var negativeWord in negativeWords)
                {
                    negativeWordsList += "+-" + negativeWord;
                }

                foreach (var item in ActiveListingAndLogsList)
                {
                    if (LogDetailFiltersObj.IsExludedNegativeWords == true)
                    {
                        //item.eBaySalesUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebaySalesRemainderUrl;
                        item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                        //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                        item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                    }
                    else
                    {
                        item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                        item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                    }
                }
                return ActiveListingAndLogsList;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        [Route("ReviseEbayActiveListingItem")]
        [HttpGet]
        public object ReviseEbayActiveListingItem(string ItemId, double? Price, int? Quantity, string AddedByUserEmail, string StoreName)
        {
            APIName += "ReviseEbayActiveListingItem";
            try
            {
                var ActiveListing = new List<EF_Active_Listings>();
                string SKU = dbContext.EF_Active_Listings.Where(x => x.ItemId == ItemId).Select(x => x.SKU).FirstOrDefault();
                var eBayStores = constantHelpers.GetAllEbayStores();
                if (string.IsNullOrEmpty(StoreName))
                {
                    ActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == SKU).ToList();
                }
                else
                {
                    ActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == SKU && x.Store == StoreName).ToList();
                }

                foreach (var item in ActiveListing)
                {
                    try
                    {
                        if (item != null && !string.IsNullOrEmpty(item.ItemId))
                        {
                            var store = eBayStores.Where(x => x.StoreName == item.Store).FirstOrDefault();
                            if (store != null)
                            {
                                var updatePriceQuantityRequests = new UpdatePriceQuantityRequest();
                                if (Price != null)
                                {
                                    var response = _eBayAPIsHelper. ReviseEbayActiveListingItem(item.ItemId, Price, null, store.AccessToken);
                                    if (response.Contains("Success") == true || response.Contains("Warning"))
                                    {
                                        Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                                        pricing_Db_DAL.UpdateActiveListingItems(item.ItemId, Price, null, dbContext, APIName, AddedByUserEmail, item.Store);
                                    }
                                }
                                else
                                {
                                    var response = _eBayAPIsHelper.ReviseEbayActiveListingItem(item.ItemId, null, Quantity, store.AccessToken);
                                    if (response.Contains("Success") == true || response.Contains("Warning"))
                                    {
                                        Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
                                        pricing_Db_DAL.UpdateActiveListingItems(item.ItemId, null, Quantity, dbContext, APIName, AddedByUserEmail, item.Store);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApiLogs(APIName + "/" + item.Store, ex.Message, false);
                    }
                }
                ApiLogs(APIName, AddData, false);
                return "Data updated successfully.";
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.Message, false);
                return "Data updation failure.";
            }
        }

        [Route("GetOtherConditionPricesByUPC")]
        [HttpGet]
        public object GetOtherConditionPricesByUPC(string UPC, string StoreName)
        {
            try
            {
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                APIName += "/GetOtherConditionPricesByUPC";
                LogMessage = GetData;
                var OtherConditionPrices = dbContext.UpcOtherConditionPricing.FromSqlRaw("GET_UPC_CONDITION_PRICES @p0,@p1", parameters: new object[] { UPC, StoreName }).ToList();
                if (OtherConditionPrices != null && OtherConditionPrices.Count > 0)
                {
                    foreach (var temp in OtherConditionPrices)
                    {
                        temp.condition = uPCScrapedDataDAL.GetSkuCondition(temp.condition);
                    }
                }

                return OtherConditionPrices;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        [Route("GetOtherConditionPricesByUPC1")]
        [HttpGet]
        public object GetOtherConditionPricesByUPC1(string UPC, string StoreName)
        {
            try
            {
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                APIName += "/GetOtherConditionPricesByUPC1";
                LogMessage = GetData;
                var OtherConditionPrices = dbContext.UpcOtherConditionPricing1.FromSqlRaw("GET_UPC_CONDITION_PRICES1 @p0,@p1", parameters: new object[] { UPC, StoreName }).ToList();
                if (OtherConditionPrices != null && OtherConditionPrices.Count > 0)
                {
                    foreach (var temp in OtherConditionPrices)
                    {
                        temp.condition = uPCScrapedDataDAL.GetSkuCondition(temp.condition);
                    }
                }

                return OtherConditionPrices;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        [Route("getOrders")]
        [HttpGet]
        public object getOrders(int pageNumber)
        {
            try
            {
                //UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                //APIName += "getOrders";
                //LogMessage = GetData;
                eBaySalesOrdersDAL _eBaySalesOrdersDAL = new eBaySalesOrdersDAL();
                _eBaySalesOrdersDAL.GetOrders(dbContext, 200, pageNumber);
                //eBayAPIsHelper.GetOrders(dbContext, 200, pageNumber);
                return true;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        [Route("getOrdersMissedInSalesOrderDetails")]
        [HttpGet]
        public object getOrdersMissedInSalesOrderDetails(int pageNumber)
        {
            try
            {
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                APIName = APIName + "getOrdersMissedInSalesOrderDetails";
                LogMessage = GetData;

                //eBayAPIsHelper.getOrdersOld(dbContext, null, 200, pageNumber);
                _eBayAPIsHelper.GetOrdersMissedInSalesOrderDetails(dbContext, 200, pageNumber);

                return true;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        [Route("GetCategorySpecificsTaxonomy")]
        [HttpGet]
        public object GetCategorySpecificsTaxonomy(string CategoryId)
        {
            try
            {
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                APIName = APIName + "GetCategorySpecificsTaxonomy";
                LogMessage = GetData;

                var data = _eBayAPIsHelper.GetCategorySpecificsTaxonomy(CategoryId);

                return data;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        [Route("testingEbaySalesOrderDetails")]
        [HttpGet]
        public void testingEbaySalesOrderDetails(int SalesRecordNumber)
        {
            var items = dbContext.EbaySales.Where(x => x.SalesRecordNumber == SalesRecordNumber && x.Quantity > 1 && x.IsCancelled == false && x.IsFulFilled == false).ToList();
            if (items != null && items.Count > 0)
            {
                foreach (var item in items)
                {
                    int? quantity = item.Quantity;
                    var Logs = dbContext.UniquelogsLocations.FromSqlRaw("GET_LOGS_LOCATION_BY_SKU @p0", parameters: new[] { item.SKU }).ToList();
                    Logs = Logs.OrderBy(x => ConstantHelpers.PadNumbers(x.Location)).ToList();
                    if (Logs != null && Logs.Count > 0)
                    {
                        foreach (var Log in Logs)
                        {
                            if (quantity > 0)
                            {
                                int? LogQuantity = Log.Quantity;
                                if (LogQuantity > quantity)
                                {
                                    LogQuantity = quantity;
                                    quantity = 0;
                                }
                                else
                                {
                                    quantity = quantity - LogQuantity;
                                }
                                for (int i = 0; i < LogQuantity; i++)
                                {
                                    var salesOrder = new Models.SalesOrderDetails
                                    {
                                        SalesRecordNumber = item.SalesRecordNumber,
                                        UserId = item.UserId,
                                        BuyerFullName = item.BuyerFullName,
                                        ItemNumber = item.ItemNumber,
                                        ItemTitle = item.ItemTitle,
                                        SKU = item.SKU,
                                        UPC = item.UPC,
                                        Quantity = 1,
                                        SalePrice = item.SalePrice,
                                        ShippingAndHandling = item.ShippingAndHandling,
                                        US_TaX = item.US_TaX,
                                        TotalPrice = item.TotalPrice,
                                        PaymentMethod = item.PaymentMethod,
                                        PaidOnDate = item.PaidOnDate,
                                        SaleDate = item.SaleDate,
                                        ShippedOnDate = item.ShippedOnDate,
                                        SaleDateConverted = item.SaleDateConverted,
                                        Condition = Log.Condition,
                                        Location = Log.Location,
                                        AddedDateTime = item.AddedDateTime,
                                        NotFoundInInventory = false
                                    };
                                    dbContext.SalesOrderDetails.Add(salesOrder);
                                    dbContext.SaveChanges();

                                    var logs = dbContext.Logs.Where(x => x.Id == Log.LogId).FirstOrDefault();
                                    var logNew = new Models.Logs
                                    {
                                        LogId = logs.LogId,
                                        Print = logs.Print,
                                        ProductName = logs.ProductName,
                                        UPC = logs.UPC,
                                        Platform = logs.Platform,
                                        UniqueID = logs.UniqueID,
                                        SKU = logs.SKU.ToString(),
                                        SalePrice = null,
                                        Quantity = -1,
                                        Category = logs.Category,
                                        Condition = logs.Condition,
                                        Location = logs.Location,
                                        dateTime = DateTime.Now,
                                        TransactionType = "sold",
                                        Status = logs.Status,
                                        Note = logs.Note
                                    };
                                    dbContext.Logs.Add(logNew);
                                    dbContext.SaveChanges();

                                }
                            }
                        }
                    }

                    if (quantity > 0)
                    {
                        for (int i = 0; i < quantity; i++)
                        {
                            var salesOrder = new Models.SalesOrderDetails
                            {
                                SalesRecordNumber = item.SalesRecordNumber,
                                UserId = item.UserId,
                                BuyerFullName = item.BuyerFullName,
                                ItemNumber = item.ItemNumber,
                                ItemTitle = item.ItemTitle,
                                SKU = item.SKU,
                                UPC = item.UPC,
                                Quantity = 1,
                                SalePrice = item.SalePrice,
                                ShippingAndHandling = item.ShippingAndHandling,
                                US_TaX = item.US_TaX,
                                TotalPrice = item.TotalPrice,
                                PaymentMethod = item.PaymentMethod,
                                PaidOnDate = item.PaidOnDate,
                                SaleDate = item.SaleDate,
                                ShippedOnDate = item.ShippedOnDate,
                                SaleDateConverted = item.SaleDateConverted,
                                Condition = null,
                                Location = null,
                                AddedDateTime = item.AddedDateTime,
                                NotFoundInInventory = true
                            };
                            dbContext.SalesOrderDetails.Add(salesOrder);
                            dbContext.SaveChanges();
                        }
                    }
                }
            }
        }

        [Route("GeteBayStoresQuantities")]
        [HttpGet]
        public List<ActiveListingQuantities> GeteBayStoresQuantities(string SKU)
        {
            try
            {
                return dbContext.ActiveListingQuantities.FromSqlRaw("GeteBayStoresQuantities @p0", parameters: new[] { SKU }).ToList();
            }
            catch (Exception ex)
            {
                ApiLogs(APIName + "/GeteBayStoresQuantities", ex.Message, false);
                return new List<ActiveListingQuantities>();
            }
        }

        [Route("GeteBayStoresPrices")]
        [HttpGet]
        public List<ActiveListingPrices> GeteBayStoresPrices(string SKU)
        {
            try
            {
                return dbContext.ActiveListingPrices.FromSqlRaw("GeteBayStoresPrices @p0", parameters: new[] { SKU }).ToList();
            }
            catch (Exception ex)
            {
                ApiLogs(APIName + "/GeteBayStoresPrices", ex.Message, false);
                return new List<ActiveListingPrices>();
            }
        }


        public class SalesResult
        {
            public decimal CurrentPrice { get; set; }
            public decimal ShippingCharges { get; set; }
        }
    }
}