using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.SignalR;

namespace Sku_scanning_app.Models.Helpers.EbayMappingHelper
{
    //[Obsolete]
    public class EbayMappingFunctions
    {
        protected readonly ApplicationDbContext dbContext;
        private IHubContext<chathub> _HubContext;
        public EbayMappingFunctions(ApplicationDbContext context)
        {
            dbContext = context;
        }

        public EbayMappingFunctions(ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _HubContext = HubContext;
        }

        public Models.eBayMapping AddEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            try
            {
                var ebayMapping = new Models.eBayMapping
                {
                    Category = eBayMappingObj.Category,
                    CategoryId = eBayMappingObj.CategoryId,
                    Condition = eBayMappingObj.Condition,
                    eBayCondition = eBayMappingObj.eBayCondition,
                    ConditionIdListing = eBayMappingObj.ConditionIdListing,
                    ConditionIdPricing = eBayMappingObj.ConditionIdPricing,
                    ConditionDescription = eBayMappingObj.ConditionDescription,
                    Description1 = eBayMappingObj.Description1,
                    Description2 = eBayMappingObj.Description2,
                    Description3 = eBayMappingObj.Description3,
                    eBayConditionEnum = GetConditionEnum((int)eBayMappingObj.ConditionIdListing)
                };
                dbContext.eBayMapping.Add(ebayMapping);
                dbContext.SaveChanges();
                var Id = ebayMapping.Id;
                return dbContext.eBayMapping.Where(x => x.Id == Id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                //return ex.ToString();
                return null;
            }
        }

        public async Task UpdateEbayMapping(eBayMapping eBayMappingObj)
        {
            try
            {
                string APIName = "UpdateEbayMapping";
                SkuDAL skuDAL = new SkuDAL();
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
                ConstantHelpers constantHelpers = new ConstantHelpers();
                var ebayMapping = dbContext.eBayMapping.Where(x => x.Id == eBayMappingObj.Id).FirstOrDefault();
                if (ebayMapping != null)
                {
                    ebayMapping.Category = eBayMappingObj.Category;
                    ebayMapping.Condition = eBayMappingObj.Condition;
                    ebayMapping.eBayCondition = eBayMappingObj.eBayCondition;
                    ebayMapping.ConditionIdListing = eBayMappingObj.ConditionIdListing;
                    ebayMapping.ConditionIdPricing = eBayMappingObj.ConditionIdPricing;
                    ebayMapping.ConditionDescription = eBayMappingObj.ConditionDescription;
                    ebayMapping.Description1 = eBayMappingObj.Description1;
                    ebayMapping.Description2 = eBayMappingObj.Description2;
                    ebayMapping.Description3 = eBayMappingObj.Description3;
                    ebayMapping.eBayConditionEnum = GetConditionEnum((int)eBayMappingObj.ConditionIdListing);
                    dbContext.SaveChanges();

                    await Task.Run(() =>
                    {
                        try
                        {
                            var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                            ApplicationDbContext Context = new ApplicationDbContext(Conn);
                            var Counter = 1;
                            double TotalPercentage = 0;
                            var eBayStores = constantHelpers.GetAllEbayStores();
                            var LogsData = Context.eBayMappingUpdateData.FromSqlRaw("SP_eBay_Mapping_UPDATE_DATA @p0,@p1", parameters: new object[] { eBayMappingObj.Category, ebayMapping.Condition }).ToList();
                            var TotalRecord = LogsData.Count();
                            if (LogsData != null)
                            {
                                foreach (var item in LogsData)
                                {
                                    TotalPercentage = Math.Round(Convert.ToDouble(Counter) / TotalRecord * 100);
                                    var GetListings = Context.EF_Active_Listings.Where(x => x.SKU == item.SKU).ToList();
                                    if (GetListings != null)
                                    {
                                        string updatepacingonebay = "api/Sku/AddSkuPackingInfo";
                                        SkuDAL skuDAL = new SkuDAL();
                                        skuDAL.UpdateListedItems(Context, GetListings,"", updatepacingonebay);
                                    }

                                    //foreach (var GetListing in GetListings)
                                    //{

                                    //    if (GetListing != null)
                                    //    {
                                    //        var store = eBayStores.Where(x => x.StoreName == GetListing.Store).FirstOrDefault();
                                    //        double WeightToPass = 0;
                                    //        var ListedItems = readyItemsListingDAL.ListedItemsList(Context, GetListing.SKU).Where(x => x.StoreName == store.StoreName).FirstOrDefault();
                                    //        if (ListedItems != null)
                                    //        {
                                    //            ListedItems.ItemId = GetListing.ItemId;
                                    //            var response = _eBayAPIsHelper.ReviseFixedPriceItem(ListedItems, Context, store);
                                    //            if (response != null && response.status == true)
                                    //            {
                                    //                ApiLogs(APIName + "/" + store.StoreName, "Item Updated: " + ListedItems.SKU, true);
                                    //            }
                                    //            else
                                    //            {
                                    //                ApiLogs(APIName + "/" + store.StoreName, "Item Updated: " + ListedItems.SKU, false);
                                    //            }
                                    //            ApiLogs(APIName + "/" + store.StoreName, "Data Updated Successfully against " + ListedItems.SKU + "", true);
                                    //        }
                                    //    }
                                    //}

                                    //Notifications notifications = new Notifications
                                    //{
                                    //    Detail = "item(s) Mapping are Updated Successfully on Ebay",
                                    //    IsSeen = false,
                                    //    status = "Success",
                                    //    IterationId = 0,
                                    //    NotificationDate = DateTime.Now,
                                    //};
                                    //Context.Notifications.Add(notifications);
                                    //Context.SaveChanges();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string APIName = "UpdateEbayMapping";
                            ApiLogs(APIName, "Failed  " + ex.ToString() + "", true);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                var CNCounter = dbContext.Settings.FirstOrDefault();
                var CNotifyCounter = CNCounter.Notify - 1;
                var Crendomname = dbContext.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                Crendomname.Notify = CNotifyCounter;
                dbContext.SaveChanges();
                _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                string APIName = "UpdateEbayMapping";
                ApiLogs(APIName, "Failed  " + ex.ToString() + "", true);
            }
        }

        public object DeleteEbayMapping(eBayMapping eBayMappingObj)
        {
            try
            {
                var ebayMapping = dbContext.eBayMapping.Where(x => x.Id == eBayMappingObj.Id).FirstOrDefault();
                dbContext.eBayMapping.Remove(ebayMapping);
                dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public object GetEbayMapping()
        {
            try
            {
                var ebayMapping = dbContext.eBayMapping.ToList();
                return ebayMapping;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public object GetEbayListingQuantityByQuantityRule(string sku)
        {
            try
            {
                AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
                var Quantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(sku, null, dbContext);
                return Quantity;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        [HttpPost]
        public object DuplicateEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            try
            {
                var Result = dbContext.eBayMapping.Where(x => x.Category == eBayMappingObj.Category && x.Condition == eBayMappingObj.Condition
                && x.eBayCondition == eBayMappingObj.eBayCondition && x.ConditionIdListing == eBayMappingObj.ConditionIdListing &&
                x.ConditionIdPricing == eBayMappingObj.ConditionIdPricing && x.ConditionDescription == eBayMappingObj.ConditionDescription &&
                x.Description1 == eBayMappingObj.Description1 && x.Description2 == eBayMappingObj.Description2 && x.Description3 == eBayMappingObj.Description3).FirstOrDefault();
                if (Result == null)
                {
                    var ebayMapping = new Models.eBayMapping
                    {
                        Category = eBayMappingObj.Category,
                        Condition = eBayMappingObj.Condition,
                        eBayCondition = eBayMappingObj.eBayCondition,
                        ConditionIdListing = eBayMappingObj.ConditionIdListing,
                        ConditionIdPricing = eBayMappingObj.ConditionIdPricing,
                        ConditionDescription = eBayMappingObj.ConditionDescription,
                        Description1 = eBayMappingObj.Description1,
                        Description2 = eBayMappingObj.Description2,
                        Description3 = eBayMappingObj.Description3,
                        eBayConditionEnum = GetConditionEnum((int)eBayMappingObj.ConditionIdListing)
                    };

                    dbContext.eBayMapping.Add(ebayMapping);
                    dbContext.SaveChanges();
                    var Id = ebayMapping.Id;
                    return dbContext.eBayMapping.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public string GetConditionEnum(int ConditionId)
        {
            string ConditionEnum = null;
            if (ConditionId == 1000)
            {
                ConditionEnum = "NEW";
            }
            if (ConditionId == 1500)
            {
                ConditionEnum = "NEW_OTHER";
            }
            if (ConditionId == 1750)
            {
                ConditionEnum = "NEW_WITH_DEFECTS";
            }
            if (ConditionId == 2000)
            {
                ConditionEnum = "CERTIFIED_REFURBISHED";
            }
            if (ConditionId == 2010)
            {
                ConditionEnum = "EXCELLENT_REFURBISHED";
            }
            if (ConditionId == 2020)
            {
                ConditionEnum = "VERY_GOOD_REFURBISHED";
            }
            if (ConditionId == 2030)
            {
                ConditionEnum = "GOOD_REFURBISHED";
            }
            if (ConditionId == 2500)
            {
                ConditionEnum = "SELLER_REFURBISHED";
            }
            if (ConditionId == 2750)
            {
                ConditionEnum = "LIKE_NEW";
            }
            if (ConditionId == 3000)
            {
                ConditionEnum = "USED_EXCELLENT";
            }
            if (ConditionId == 4000)
            {
                ConditionEnum = "USED_VERY_GOOD";
            }
            if (ConditionId == 5000)
            {
                ConditionEnum = "USED_GOOD";
            }
            if (ConditionId == 6000)
            {
                ConditionEnum = "USED_ACCEPTABLE";
            }
            if (ConditionId == 7000)
            {
                ConditionEnum = "FOR_PARTS_OR_NOT_WORKING";
            }

            return ConditionEnum;
        }
    }
}