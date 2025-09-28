using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;


namespace Sku_scanning_app.Controllers
{
    [Route("api/test")]
    [ApiController]
    public class TestController : ControllerBase
    {
//        public List<BulkRestockingQuantityUpdate> BulkReviseEbayActiveListingItem(LogDetailFilters logDetailFilters)
//        {
//            try
//            {
//                APIName += "BulkReviseEbayActiveListingItem";
//                LogMessage = "Data Retrieved Successfully";
//                int FailureCount = 0;
//                string FailureLogId = "";
//                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
//                List<FixedPriceItemObj> fixedPriceItemObjList = new List<FixedPriceItemObj>();

//                List<BulkRestockingQuantityUpdate> list = new List<BulkRestockingQuantityUpdate>();
//                var EbayStores = constantHelpers.GetAllEbayStores();
//                var GET_EBAY_RESTOCKINGS_DATA_ResultForAllStores = dbContext.GET_EBAY_RESTOCKINGS_DATA_Result.FromSqlRaw("GET_EBAY_RESTOCKINGS_DATA @p0,@p1,@p2,@p3,@p4,@p5", parameters: new object[] { logDetailFilters.SearchQuery, logDetailFilters.Condition, logDetailFilters.Category, logDetailFilters.IsExcludeWarehouseQuantity, logDetailFilters.PageNumber, 500 }).ToList();
//                Guid TransactionId = Guid.NewGuid();
//                foreach (var store in EbayStores)
//                {
//                    try
//                    {
//                        var GET_EBAY_RESTOCKINGS_DATA_Result = GET_EBAY_RESTOCKINGS_DATA_ResultForAllStores.Where(x => x.Store == store.StoreName).ToList();
//                        Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();
//                        List<float?> NewPrice_List = new List<float?>();
//                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
//                        {
//                            requests = new List<UpdatePriceQuantityRequest>()
//                        };

//                        BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequestZero = new BulkUpdatePriceQuantityRequest
//                        {
//                            requests = new List<UpdatePriceQuantityRequest>()
//                        };
//                        List<ActiveListingLogs> ListactiveListingLogs = new List<ActiveListingLogs>();
//                        foreach (var item in GET_EBAY_RESTOCKINGS_DATA_Result)
//                        {
//                            try
//                            {
//                                //if (item.SKU == "0013749")
//                                {
//                                    var ReadyItem = readyItemsListingDAL.ListedItemsList(dbContext, item.SKU).Where(x => x.StoreName == store.StoreName).FirstOrDefault();
//                                    if (ReadyItem != null)
//                                    {
//                                        FixedPriceItemObj fixedPriceItemObj = new FixedPriceItemObj
//                                        {
//                                            SKU = item.SKU,
//                                            Quantity = (int)ReadyItem.WareHouseQuantity,
//                                            SkuWeightMinor = Convert.ToDouble(ReadyItem.SkuWeightMinor),
//                                            SkuWeightMajor = Convert.ToDouble(ReadyItem.SkuWeightMajor),
//                                            Title = ReadyItem.ProductName,
//                                            UPC = ReadyItem.UPC,
//                                            Condition = ReadyItem.Condition,
//                                            CategoryID = (int)ReadyItem.CategoryId,
//                                            Category = ReadyItem.Category,
//                                            StoreName = store.StoreName,
//                                            Start_Price = (double)item.CurrentPrice
//                                        };
//                                        var createInventoryItemRequest = _eBayAPIsHelper.CreateInventoryObj(fixedPriceItemObj, dbContext, store.StoreName);
//                                        if (createInventoryItemRequest != null)
//                                        {
//                                            BulkCreateInventoryItemRequest bulkCreateInventoryItemRequest = new BulkCreateInventoryItemRequest
//                                            {
//                                                createInventoryItemRequests = new List<CreateInventoryItemRequest>
//                                                {
//                                                    createInventoryItemRequest
//                                                }
//                                            };
//                                            var bulkCreateOrUpdateInventoryItem = _eBayAPIsHelper.BulkCreateOrUpdateInventoryItem(bulkCreateInventoryItemRequest, dbContext, store.AccessToken);

//                                            if (bulkCreateOrUpdateInventoryItem.responses != null)
//                                            {
//                                                BulkCreateOfferRequest bulkCreateOfferRequest = new BulkCreateOfferRequest
//                                                {
//                                                    createOfferRequests = new List<CreateOfferRequest>()
//                                                };
//                                                if (bulkCreateOrUpdateInventoryItem.responses[0].statusCode == 200)
//                                                {
//                                                    item.MaximumEbayQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, item.WareHouseQuantity, dbContext);

//                                                    UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
//                                                    {
//                                                        sku = item.SKU,
//                                                        offers = new Offer
//                                                        {
//                                                            ProductName = item.ProductName,
//                                                            UPC = item.UPC,
//                                                            Category = item.Category,
//                                                            Condition = item.Condition,
//                                                            offerId = item.OfferId,
//                                                            ItemId = item.ItemId,
//                                                            OldQuantityAvailable = (int?)item.QuantityAvailable,
//                                                            availableQuantity = item.MaximumEbayQuantity.ToString(),
//                                                            price = new Price
//                                                            {
//                                                                currency = Currency,
//                                                                value = item.CurrentPrice.ToString(),
//                                                            }
//                                                        }
//                                                    };
//                                                    bulkUpdatePriceQuantityRequest.requests.Add(updatePriceQuantityRequests);

//                                                    UpdatePriceQuantityRequest updatePriceQuantityRequestsZero = new UpdatePriceQuantityRequest
//                                                    {
//                                                        sku = item.SKU,
//                                                        offers = new Offer
//                                                        {
//                                                            ProductName = item.ProductName,
//                                                            UPC = item.UPC,
//                                                            Category = item.Category,
//                                                            Condition = item.Condition,
//                                                            offerId = item.OfferId,
//                                                            ItemId = item.ItemId,
//                                                            OldQuantityAvailable = 0,
//                                                            availableQuantity = "0",
//                                                            price = new Price
//                                                            {
//                                                                currency = Currency,
//                                                                value = item.CurrentPrice.ToString(),
//                                                            }
//                                                        }
//                                                    };
//                                                    bulkUpdatePriceQuantityRequestZero.requests.Add(updatePriceQuantityRequestsZero);

//                                                    //CreateOfferRequest createOfferRequest = new CreateOfferRequest
//                                                    //{
//                                                    //    pricingSummary = new Pricingsummary
//                                                    //    {
//                                                    //        price = new Price
//                                                    //        {
//                                                    //            value = fixedPriceItemObj.Start_Price.ToString()
//                                                    //        }
//                                                    //    },
//                                                    //    sku = fixedPriceItemObj.SKU,
//                                                    //    availableQuantity = bulkCreateInventoryItemRequest.createInventoryItemRequests[0].availability.shipToLocationAvailability.quantity,
//                                                    //    categoryId = fixedPriceItemObj.CategoryID.ToString(),
//                                                    //    Condition = fixedPriceItemObj.Condition,
//                                                    //    Category = fixedPriceItemObj.Category,
//                                                    //    ProductName = fixedPriceItemObj.Title,
//                                                    //    listingPolicies = new Listingpolicies
//                                                    //    {
//                                                    //        fulfillmentPolicyId = _eBayAPIsHelper.GetFulfillmentPolicyByName(ReadyItem.SkuShippingProfile, store.AccessToken).fulfillmentPolicyId
//                                                    //    },
//                                                    //    listingDescription = readyItemsListingDAL.ListingHtml(fixedPriceItemObj.CategoryID, fixedPriceItemObj.Condition, fixedPriceItemObj.Category, fixedPriceItemObj.Title, fixedPriceItemObj.SKU, dbContext, store.StoreName)
//                                                    //};
//                                                    //var ActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == fixedPriceItemObj.SKU).FirstOrDefault();
//                                                    //var res = _eBayAPIsHelper.UpdateOffer(createOfferRequest, store.AccessToken, ActiveListing.OfferId);
//#endregion
//                                                }
//                                                else
//                                                {
//                                                    FailureCount++;
//                                                    if (bulkCreateOrUpdateInventoryItem.responses[0].errors != null)
//                                                    {
//                                                        if (bulkCreateOrUpdateInventoryItem.responses[0].errors.Any(x => x.errorId == 25019 && x.message.Contains("ending in 12 hours")))
//                                                        {
//                                                            _eBayAPIsHelper.DeleteInventoryItem(bulkCreateInventoryItemRequest.createInventoryItemRequests[0].sku, store.AccessToken);
//                                                            RestockingRelistedItems restockingRelistedItems = new RestockingRelistedItems
//                                                            {
//                                                                SKU = fixedPriceItemObj.SKU,
//                                                                Quantity = fixedPriceItemObj.Quantity,
//                                                                Price = fixedPriceItemObj.Start_Price,
//                                                                ErrorCode = bulkCreateOrUpdateInventoryItem.responses[0].errors[0].errorId.ToString(),
//                                                                ErrorMessage = bulkCreateOrUpdateInventoryItem.responses[0].errors[0].message,
//                                                                AddedDateTime = DateTime.Now
//                                                            };

//                                                            var eF_Active_ListingDate = dbContext.EF_Active_ListingDate.Where(x => x.SKU == fixedPriceItemObj.SKU && x.Store == store.StoreName).FirstOrDefault();
//                                                            var eF_Active_Listings = dbContext.EF_Active_Listings.Where(x => x.SKU == fixedPriceItemObj.SKU && x.Store == store.StoreName).FirstOrDefault();
//                                                            dbContext.Remove(eF_Active_ListingDate);
//                                                            dbContext.Remove(eF_Active_Listings);
//                                                            dbContext.RestockingRelistedItems.Add(restockingRelistedItems);
//                                                            dbContext.SaveChanges();
//                                                            fixedPriceItemObjList.Add(fixedPriceItemObj);

//                                                            ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                            {
//                                                                SKU = item.SKU,
//                                                                ShortError = "Item Removed and Added for Relisting.",
//                                                                LongError = bulkCreateOrUpdateInventoryItem.responses[0].errors.Where(x => x.errorId == 25019).Select(x => x.message).FirstOrDefault(),
//                                                                ErrorCode = "25019",
//                                                                AddedDateTime = DateTime.Now,
//                                                                Quantity = 0,
//                                                                StoreName = store.StoreName
//                                                            };
//                                                            dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                            dbContext.SaveChanges();
//                                                            FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                            ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                                        }
//                                                        else
//                                                        {
//                                                            foreach (var e in bulkCreateOrUpdateInventoryItem.responses[0].errors)
//                                                            {
//                                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                                {
//                                                                    SKU = item.SKU,
//                                                                    ShortError = e.message,
//                                                                    LongError = e.message,
//                                                                    ErrorCode = e.errorId.ToString(),
//                                                                    AddedDateTime = DateTime.Now,
//                                                                    Quantity = 0,
//                                                                    StoreName = store.StoreName
//                                                                };
//                                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                                dbContext.SaveChanges();
//                                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                                            }
//                                                        }
//                                                    }
//                                                }
//                                            }
//                                        }
//                                        else
//                                        {
//                                            ApiLogs("eBayAPIsHelper.CreateInventoryObj", "SKU: " + item.SKU, false);
//                                        }
//                                    }
//                                    else
//                                    {
//                                        FailureCount++;
//                                        var CheckMissingDataResult = dbContext.CheckMissingDataResult.FromSqlRaw("sp_CheckMissingDataBySKU @p0", parameters: new object[] { item.SKU }).ToList();
//                                        if (CheckMissingDataResult.Count > 0)
//                                        {
//                                            string ProductName = dbContext.Logs.Where(x => x.SKU == item.SKU).OrderByDescending(x => x.Id).Select(x => x.ProductName).FirstOrDefault();
//                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].LogId))
//                                            {
//                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                {
//                                                    SKU = item.SKU,
//                                                    ProductName = ProductName,
//                                                    ShortError = "Missing Quantity",
//                                                    LongError = "Missing Quantity",
//                                                    AddedDateTime = DateTime.Now,
//                                                    Quantity = 0,
//                                                    StoreName = store.StoreName
//                                                };
//                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                dbContext.SaveChanges();
//                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                            }
//                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].FinalPrice) || CheckMissingDataResult[0].FinalPrice == "0")
//                                            {
//                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                {
//                                                    SKU = item.SKU,
//                                                    ProductName = ProductName,
//                                                    ShortError = "Missing Price",
//                                                    LongError = "Missing Price",
//                                                    AddedDateTime = DateTime.Now,
//                                                    Quantity = 0,
//                                                    StoreName = store.StoreName
//                                                };
//                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                dbContext.SaveChanges();
//                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                            }
//                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].FieldValues))
//                                            {
//                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                {
//                                                    SKU = item.SKU,
//                                                    ProductName = ProductName,
//                                                    ShortError = "Missing Specs",
//                                                    LongError = "Missing Specs",
//                                                    AddedDateTime = DateTime.Now,
//                                                    Quantity = 0,
//                                                    StoreName = store.StoreName
//                                                };
//                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                dbContext.SaveChanges();
//                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                            }
//                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].Images))
//                                            {
//                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                {
//                                                    SKU = item.SKU,
//                                                    ProductName = ProductName,
//                                                    ShortError = "Missing Images",
//                                                    LongError = "Missing Images",
//                                                    AddedDateTime = DateTime.Now,
//                                                    Quantity = 0,
//                                                    StoreName = store.StoreName
//                                                };
//                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                dbContext.SaveChanges();
//                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                            }
//                                            if (string.IsNullOrEmpty(CheckMissingDataResult[0].SkuTitle))
//                                            {
//                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                {
//                                                    SKU = item.SKU,
//                                                    ProductName = ProductName,
//                                                    ShortError = "Missing Packing Info",
//                                                    LongError = "Missing Packing Info",
//                                                    AddedDateTime = DateTime.Now,
//                                                    Quantity = 0,
//                                                    StoreName = store.StoreName
//                                                };
//                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                dbContext.SaveChanges();
//                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                            }
//                                        }
//                                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { item.UPC }).ToList();
//                                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
//                                        {
//                                            if (UPCScraped_Data[0].CategorySpecifics == null)
//                                            {
//                                                ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                {
//                                                    SKU = item.SKU,
//                                                    ProductName = item.ProductName,
//                                                    ShortError = "Missing Category Specifics",
//                                                    LongError = "Missing Category Specifics",
//                                                    AddedDateTime = DateTime.Now,
//                                                    Quantity = 0,
//                                                    StoreName = store.StoreName
//                                                };
//                                                dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                dbContext.SaveChanges();
//                                                FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                            }
//                                        }
//                                    }
//                                }
//                            }
//                            catch (Exception ex)
//                            {
//                                ApiLogs(APIName + "/GET_EBAY_RESTOCKINGS_DATA_Result Loop", ex.ToString(), false);
//                            }
//                        }

//                        if (bulkUpdatePriceQuantityRequest.requests.Count > 0)
//                        {
//                            var responseZero = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequestZero, store.AccessToken);
//                            var response = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantityRequest, store.AccessToken);
//                            foreach (var a in response)
//                            {
//                                if (a.responses.Count > 0)
//                                {
//                                    foreach (var respons in a.responses)
//                                    {
//                                        if (respons.statusCode == 200)
//                                        {
//                                            BulkRestockingQuantityUpdate obj = new BulkRestockingQuantityUpdate();
//                                            var item = bulkUpdatePriceQuantityRequest.requests.Where(x => x.offers.offerId == respons.offerId).FirstOrDefault();
//                                            pricing_Db_DAL.UpdateActiveListingItems(item.offers.ItemId, Convert.ToDouble(item.offers.price.value), Convert.ToInt32(item.offers.availableQuantity), dbContext, APIName, logDetailFilters.AddedByUserEmail, store.StoreName);
//                                            obj.category = item.offers.Category;
//                                            obj.productName = item.offers.ProductName;
//                                            obj.upc = item.offers.UPC;
//                                            obj.sku = item.sku;
//                                            obj.condition = item.offers.Condition;
//                                            obj.quantity = Convert.ToInt32(item.offers.availableQuantity);
//                                            obj.oldQuantity = item.offers.OldQuantityAvailable;
//                                            obj.StoreName = store.StoreName;
//                                            list.Add(obj);
//                                            NewPrice_List.Add((float)Convert.ToDouble(item.offers.price.value));
//                                            ApiLogs("bulkreviseebayactivelistingitem", item.sku, true);
//                                        }
//                                        else
//                                        {
//                                            FailureCount++;
//                                            if (respons.errors != null)
//                                            {
//                                                foreach (var e in respons.errors)
//                                                {
//                                                    if (e.errorId == "25604" && e.message.Contains("Offer not found"))
//                                                    {
//                                                        var ActiveItem = dbContext.EF_Active_Listings.Where(x => x.OfferId == respons.offerId).FirstOrDefault();
//                                                        _eBayAPIsHelper.DeleteInventoryItem(ActiveItem.SKU, store.AccessToken);
//                                                        var ActiveItemDate = dbContext.EF_Active_ListingDate.Where(x => x.SKU == ActiveItem.SKU && x.Store == ActiveItem.Store).FirstOrDefault();
//                                                        dbContext.EF_Active_Listings.Remove(ActiveItem);
//                                                        dbContext.EF_Active_ListingDate.Remove(ActiveItemDate);
//                                                        dbContext.SaveChanges();
//                                                    }
//                                                    ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
//                                                    {
//                                                        SKU = respons.sku,
//                                                        ShortError = e.message,
//                                                        LongError = e.message,
//                                                        ErrorCode = e.errorId.ToString(),
//                                                        AddedDateTime = DateTime.Now,
//                                                        Quantity = 0,
//                                                        StoreName = store.StoreName
//                                                    };
//                                                    dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
//                                                    dbContext.SaveChanges();
//                                                    FailureLogId += ActiveListingLogsObj.Id + ",";
//                                                    ListactiveListingLogs.Add(ActiveListingLogsObj);
//                                                }
//                                            }
//                                            ApiLogs("bulkreviseebayactivelistingitem", respons.sku, false);
//                                        }
//                                    }
//                                }
//                            }
//                        }
//                        if (fixedPriceItemObjList.Count > 0)
//                        {
//                            ReadyItemsListingController readyItemsListingController = new ReadyItemsListingController(dbContext, _environment, _HubContext);
//                            readyItemsListingController.AddItemEbayListing(fixedPriceItemObjList, true);
//                        }
//                        if (list.Count > 0)
//                        {
//                            for (int i = 0; i < list.Count; i++)
//                            {
//                                float? OldPrice = null;
//                                var pricing_DB = dbContext.Pricing_DB.Where(x => x.SKU == list[i].sku).ToList();
//                                if (pricing_DB.Count > 0)
//                                {
//                                    if (pricing_DB.Count > 1)
//                                    {
//                                        OldPrice = pricing_DB.OrderByDescending(x => x.Id).Skip(1).Take(1).Select(x => x.FinalPrice).FirstOrDefault();
//                                    }
//                                    else
//                                    {
//                                        OldPrice = pricing_DB.Select(x => x.FinalPrice).FirstOrDefault();
//                                    }
//                                }
//                                NotificationHelper notificationHelper = new NotificationHelper
//                                {
//                                    NewPrice = NewPrice_List[i],
//                                    OldPrice = OldPrice,
//                                    OldQuantity = list[i].oldQuantity,
//                                    NewQuantity = list[i].quantity,
//                                    SKU = list[i].sku,
//                                    UPC = list[i].upc,
//                                    ProductName = list[i].productName,
//                                    Condition = list[i].condition,
//                                    TransactionId = TransactionId,
//                                    Description = "Quantity has been updated from " + list[i].oldQuantity + " to " + list[i].quantity,
//                                    Action = "Quantity Update on ebay",
//                                    Date = DateTime.Now.ToString(),
//                                    AddedByUserEmail = logDetailFilters.AddedByUserEmail,
//                                    IsSuccess = true,
//                                    StoreName = store.StoreName
//                                };
//                                notificationDal.AddNotification_Helper(dbContext, notificationHelper);
//                            }
//                        }
//                        if (FailureCount > 0)
//                        {
//                            Notifications notifications = new Notifications
//                            {
//                                Detail = FailureCount + " item(s) could not Retocked.",
//                                IsSeen = false,
//                                status = "Failed",
//                                IterationId = 0,
//                                ActiveListingLogId = FailureLogId,
//                                NotificationDate = DateTime.Now
//                            };
//                            dbContext.Notifications.Add(notifications);
//                            dbContext.SaveChanges();
//                            foreach (var n in ListactiveListingLogs)
//                            {
//                                NotificationHelper notificationHelper = new NotificationHelper
//                                {
//                                    SKU = n.SKU,
//                                    ProductName = n.ProductName,
//                                    TransactionId = TransactionId,
//                                    Description = n.LongError,
//                                    Action = "Quantity Update on ebay Failed",
//                                    Date = DateTime.Now.ToString(),
//                                    AddedByUserEmail = logDetailFilters.AddedByUserEmail,
//                                    IsSuccess = false,
//                                };
//                                notificationDal.AddNotification_Helper(dbContext, notificationHelper);
//                            }
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        ApiLogs(APIName, ex.ToString(), false);
//                    }
//                }
//                return list;
//            }
//            catch (Exception ex)
//            {
//                ApiLogs(APIName, ex.ToString(), false);
//                var ListBulkRestockingQuantityUpdate = new List<BulkRestockingQuantityUpdate>();
//                return ListBulkRestockingQuantityUpdate;
//            }
//        }
//        //private IHubContext<NotificationHub> HubContext { get; set; }


        //public TestController(IHubContext<NotificationHub> hubcontext)
        //{
        //    HubContext = hubcontext;
        //}

        //NotificationHub hubObj = new NotificationHub();


        //[Route("Print")]
        //[HttpPost]
        //public async void Print()
        //{
        //    //await this.HubContext.Clients.All.SendAsync("test123", "tested", "1");
        //     hubObj.test123("hello",1);
        //    var x = 0;
        //}
    }
}
