using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Nancy.Json;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.DAL.DecreasePricingItems;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using static Sku_scanning_app.Models.DAL.RestockingDAL;
using static Sku_scanning_app.Models.Helpers.AppNotificationHelpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;

namespace Sku_scanning_app.Controllers.DecreaseItemAPI
{
    [Route("api/DecreaseItemAPI")]
    [ApiController]
    public class DecreaseItemAPIController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;

        public DecreaseItemAPIController(ApplicationDbContext context)
        {
            dbContext = context;
        }
        string APIName = "api/DecreaseItemAPI/";

        [Route("GetPriceDecreaseItems")]
        [HttpGet]
        public object GetPriceDecreaseItems(DecreasePriceFilter decreasePriceFilter)
        {
            APIName += "GetPriceDecreaseItems";
            try
            {
                decreasePriceFilter.Index = "0";
                decreasePriceFilter.Value = "desc";
                List<PriceDecreaseAPIClassHelper> ActiveListingAndLogsList = new List<PriceDecreaseAPIClassHelper>();
                var ReadyItemsList = new List<PriceDecreaseAPIClassHelper>();
                DecreasePriceDAL ObjDecreasePriceDAL = new DecreasePriceDAL();
                var Result = ObjDecreasePriceDAL.DecreasePriceList(dbContext, decreasePriceFilter);
                if (Result != null)
                {
                    foreach (var item in Result)
                    {
                        PriceDecreaseAPIClassHelper Obj = new PriceDecreaseAPIClassHelper
                        {
                            Id = item.Id,
                            ItemId = item.ItemId,
                            SKU = item.SKU,
                            Title = item.ProductName,
                            BuyItNowPrice = item.CurrentPrice,
                            Quantity = item.WareHouseQuantity,
                            CurrentPrice = item.CurrentPrice,
                            OfferId = item.OfferId,
                            StartDate = item.StartDate,
                            AddedDateTime = null,
                            UpdatedDateTime = null,
                            eBayUrl = item.eBayUrl,
                            logsSKU = item.SKU,
                            Category = item.Category,
                            UPC = item.UPC,
                            ProductName = item.ProductName,
                            Condition = item.Condition,
                            Platform = item.Platform,
                            LogId = item.Id,
                            UniqueID = item.UniqueID,
                            SkuTitle = item.SKUTitle,
                            SkuPackingInfoSku = null,
                            WareHouseQuantity = item.ActualWareHouseQuantity,
                            InternalCategory = item.Category,
                            UnListedCount = 0,
                            ActiveListingCount = Result.Count(),
                            location = item.Location,
                            UnlistPrice = null
                        };
                        var EbayMarket = GetEbayMarketUrl(item.UPC, item.Condition);
                        if (EbayMarket != null)
                        {
                            Obj.eBayMarketUrl = EbayMarket;
                        }
                        var EbaySales = GetEbaySalesUrl(item.UPC, item.Condition, null);
                        if (EbaySales != null)
                        {
                            Obj.eBaySalesUrl = EbaySales;
                        }
                        var CatId = dbContext.UPCFieldsData.Where(x => x.UPC == item.UPC).Select(x => x.CategoryId).FirstOrDefault();
                        if (CatId != null)
                        {
                            Obj.EbayCategoryID = CatId;
                        }

                        if (Obj.CurrentPrice <= decreasePriceFilter.FloorPrice)
                        {
                            Obj.EstimatedPrice = (double)Obj.CurrentPrice;
                            Obj.PriceDifference = 0.00;
                        }
                        else
                        {
                            if (item.EstimatedPrice < decreasePriceFilter.FloorPrice)
                            {
                                Obj.EstimatedPrice = decreasePriceFilter.FloorPrice;
                            }
                            else
                            {
                                Obj.EstimatedPrice = item.EstimatedPrice;
                            }
                            Obj.PriceDifference = (double)item.PriceDifference;
                        }
                        var ImageResult = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == item.SKU).Select(x => x.Images).FirstOrDefault();
                        Obj.Images = ImageResult;
                        ReadyItemsList.Add(Obj);
                    }
                }
                return ReadyItemsList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }
        [Route("UpdateBulkPrices")]
        [HttpPost]
        public object UpdateBulkPrices(UpdatePriceList_List ItemsList)
        {
            try
            {
                APIName += "UpdateBulkPrices";
                //LogMessage = "api Bulk Revise Ebay Active Listing Item Prices Update Successfully";
                var Counter = 1;
                var TotalRecord = ItemsList.ItemsList.Count();

                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                Pricing_db_DAL pricing_Db_DAL = new Pricing_db_DAL();

                List<float?> NewPrice_List = new List<float?>();
                int SuccessCount = 0;
                string SuccessLogSKU = "";

                int FailureCount = 0;
                string FailureLogSKU = "";
                Guid TransactionId = Guid.NewGuid();
                var token = eBayAPIsHelper.RefreshEbayToken(ConstantHelpers.RefreshToken);
                string RefreshToken = token.access_token;

                if (ItemsList.ItemsList.Count > 0 && ItemsList != null)
                {
                    foreach (var item in ItemsList.ItemsList)
                    {

                        UpdatePriceQuantityRequest obj = new UpdatePriceQuantityRequest
                        {
                            sku = item.SKU,
                            offers = new Offer
                            {
                                offerId = item.OfferId,
                                price = new Price
                                {
                                    value = Convert.ToString(item.StartPrice),
                                    currency = Currency
                                }
                            }
                        };

                        BulkUpdatePriceQuantityRequest lst = new BulkUpdatePriceQuantityRequest
                        {
                            requests = new List<UpdatePriceQuantityRequest>
                            {
                                obj
                            }
                        };
                        var response = eBayAPIsHelper.BulkUpdatePriceQuantity(lst, RefreshToken);
                        if (response != null)
                        {
                            if (response[0].responses[0].statusCode == 200)
                            {
                                var Result = pricing_Db_DAL.UpdateActiveListingItemsPrices(item.ItemId, item.StartPrice, dbContext);
                                AppNotifications appNote = new AppNotifications
                                {
                                    SKU = item.SKU,
                                    UPC = item.UPC,
                                    ProductName = item.ProductName,
                                    Date = Convert.ToString(System.DateTime.Now),
                                    Action = "Item Price is updated",
                                    NewPrice = (float)item.StartPrice,
                                    OldPrice = (float)item.OldPrice,
                                    TransactionId = TransactionId,
                                    IsSuccess = true,
                                    AddedByUserEmail = item.UserEmail
                                };
                                dbContext.AppNotifications.Add(appNote);
                                dbContext.SaveChanges();
                                SuccessCount++;
                                SuccessLogSKU += item.SKU + ",";
                            }
                            else
                            {
                                AppNotifications appNote = new AppNotifications
                                {
                                    SKU = item.SKU,
                                    UPC = item.UPC,
                                    ProductName = item.ProductName,
                                    Date = Convert.ToString(System.DateTime.Now),
                                    Action = "Item Price is updated",
                                    NewPrice = (float)item.StartPrice,
                                    OldPrice = (float)item.OldPrice,
                                    TransactionId = TransactionId,
                                    IsSuccess = false,
                                    AddedByUserEmail = item.UserEmail
                                };
                                dbContext.AppNotifications.Add(appNote);
                                dbContext.SaveChanges();
                                FailureCount++;
                                FailureLogSKU += item.SKU + ",";
                            }
                            Counter++;
                        }
                    }
                    if (SuccessCount > 0)
                    {
                        Notifications notifications = new Notifications();
                        notifications.Detail = SuccessCount + " item(s) Prices are Updated Successfully";
                        notifications.IsSeen = false;
                        notifications.status = "Success";
                        notifications.IterationId = 0;
                        notifications.UpdatedPriceSKU = SuccessLogSKU;
                        notifications.NotificationDate = DateTime.Now;
                        dbContext.Notifications.Add(notifications);
                        dbContext.SaveChanges();
                    }
                    if (FailureCount > 0)
                    {
                        Notifications notifications = new Notifications();
                        notifications.Detail = FailureCount + " item(s) Prices are not Updated.";
                        notifications.IsSeen = false;
                        notifications.status = "Failed";
                        notifications.IterationId = 0;
                        notifications.UpdatedPriceSKU = FailureLogSKU;
                        notifications.NotificationDate = DateTime.Now;
                        dbContext.Notifications.Add(notifications);
                        dbContext.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return ex;
            }
        }
    }
}
