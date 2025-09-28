using Microsoft.EntityFrameworkCore;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.AppNotificationHelpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Models.DAL
{
    public class Pricing_db_DAL
    {
        public object AddSKUPrice(Pricing_DB Pricing_DBObj, string APIName, string LogMessage, ApplicationDbContext dbContext)
        {
            try
            {
                ReturnMessage returnMessage = new ReturnMessage();
                var Pricing_Db = new Pricing_DB
                {
                    ProductName = Pricing_DBObj.ProductName,
                    UniqueID = Pricing_DBObj.UniqueID,
                    RowNumber = Pricing_DBObj.RowNumber,
                    UPC = Pricing_DBObj.UPC,
                    SKU = Pricing_DBObj.SKU,
                    Condition = Pricing_DBObj.Condition,
                    eBayVolume = Pricing_DBObj.eBayVolume,
                    FinalPrice = Pricing_DBObj.FinalPrice,
                    Profit = Pricing_DBObj.Profit,
                    DatePriced = DateTime.Now,
                    QuantityUPC = Pricing_DBObj.QuantityUPC,
                    eBayPriceUPC = Pricing_DBObj.eBayPriceUPC,
                    PercentageOfRed = Pricing_DBObj.PercentageOfRed,
                    MarketHigh = Pricing_DBObj.MarketHigh,
                    MarketLow = Pricing_DBObj.MarketLow,
                    StoreName = Pricing_DBObj.StoreName
                };
                ConstantHelpers constantHelpers = new ConstantHelpers();
                var ebaystores = constantHelpers.GetAllEbayStores();
                int count = dbContext.EF_Active_Listings.Where(a => a.SKU == Pricing_DBObj.SKU).Count();
                if (count > 0)
                {                    
                    eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();                    
                    var efactive = dbContext.EF_Active_Listings.Where(a => a.SKU == Pricing_DBObj.SKU).FirstOrDefault();
                    var token = ebaystores.Where(a => a.StoreName == Pricing_DBObj.StoreName).Select(x => x.AccessToken).FirstOrDefault();                    
                    var response = _eBayAPIsHelper.ReviseEbayActiveListingItem(efactive.ItemId, Pricing_DBObj.FinalPrice, null, token);
                    efactive.CurrentPrice = Pricing_DBObj.FinalPrice;
                    efactive.BuyItNowPrice = Pricing_DBObj.FinalPrice;
                    dbContext.EF_Active_Listings.Update(efactive);
                    dbContext.SaveChanges();
                }
                dbContext.Pricing_DB.Add(Pricing_Db);
                dbContext.SaveChanges();
                ApiLogs(APIName, LogMessage, true);
                return returnMessage.Message = "Data added successfully.";
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        public List<Pricing_db_helper> GetSKUPriceBySKU(string searchQuery, string APIName, string LogMessage, ApplicationDbContext dbContext,string eBaybaseUrl, string ebaySalesRemainderUrl, string ebayMarketRemainderUrl)
        {
            try
            {
                ReturnMessage returnMessage = new ReturnMessage();
                var PricingDbHelper_List = new List<Pricing_db_helper>();
                var Pricing_db = new Pricing_DB();
                var Pricing = dbContext.Pricing_DB.FromSqlRaw("GET_PRICING_DB_BY_SEARCH_QUERY @p0",parameters: new string[] { searchQuery }).ToList();
                foreach(var PricingObj in Pricing)
                {
                    var PricingDbHelper_Obj = new Pricing_db_helper();
                    PricingDbHelper_Obj.pricing_DB = PricingObj;

                    PricingDbHelper_Obj.eBayMarketUrl = GetEbayMarketUrl(PricingDbHelper_Obj.pricing_DB.UPC, PricingDbHelper_Obj.pricing_DB.Condition,null);
                    PricingDbHelper_Obj.eBaySalesUrl = GetEbaySalesUrl(PricingDbHelper_Obj.pricing_DB.UPC, PricingDbHelper_Obj.pricing_DB.Condition, null);
                    PricingDbHelper_List.Add(PricingDbHelper_Obj);
                }
                ApiLogs(APIName, LogMessage, true);
                return PricingDbHelper_List;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        public object GetSKUPriceHistoryBySKU(string SKU, string APIName, string LogMessage, ApplicationDbContext dbContext, string eBaybaseUrl, string ebaySalesRemainderUrl, string ebayMarketRemainderUrl)
        {
            try
            {
                ReturnMessage returnMessage = new ReturnMessage();  
                var PRICING_HISTORY = dbContext.Pricing_DB.FromSqlRaw("GET_PRICING_DB_HISTORY_BY_SKU @p0", parameters: new string[] { SKU }).ToList();
                 
                ApiLogs(APIName, LogMessage, true);
                return PRICING_HISTORY;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return null;
            }
        }
        
        public bool UpdateActiveListingItems(string ItemId, double? Price, int? Quantity, ApplicationDbContext dbContext,string APIName, string AddedByUserEmail, string StoreName)
        {
            try
            {
                var item = dbContext.EF_Active_Listings.Where(x => x.ItemId == ItemId).FirstOrDefault();
                if (item != null)
                {
                    var OldPrice = item.CurrentPrice;
                    var OldQuantity = item.Quantity;
                    if (Price != null)
                    {
                        item.CurrentPrice = Price;
                        item.BuyItNowPrice = Price;
                    }
                    item.UpdatedDateTime = DateTime.UtcNow;
                    if (Quantity != null)
                    {
                        item.QuantityAvailable += (Quantity - item.QuantityAvailable);
                        item.Quantity = Quantity + (Quantity - item.QuantityAvailable);
                    }
                    dbContext.SaveChanges();
                    NotificationDal notificationDal = new NotificationDal();
                    Guid TransactionId = Guid.NewGuid();
                    if (Price != null)
                    {
                        var Pricing = dbContext.Pricing_DB.Where(x => x.SKU == item.SKU && x.StoreName == StoreName).OrderByDescending(x => x.Id).FirstOrDefault();
                        if (Pricing != null)
                        {
                            var newPricing_db = new Pricing_DB
                            {
                                UniqueID = Pricing.UniqueID,
                                ProductName = Pricing.ProductName,
                                UPC = Pricing.UPC,
                                SKU = Pricing.SKU,
                                Condition = Pricing.Condition,
                                eBayVolume = Pricing.eBayVolume,
                                Profit = Pricing.Profit,
                                QuantityUPC = Pricing.QuantityUPC,
                                eBayPriceUPC = Pricing.eBayPriceUPC,
                                PercentageOfRed = Pricing.PercentageOfRed,
                                MarketLow = Pricing.MarketLow,
                                MarketHigh = Pricing.MarketHigh,
                                DatePriced = DateTime.UtcNow,
                                FinalPrice = (float?)Price,
                                RowNumber = null,
                                StoreName = Pricing.StoreName
                            };
                            dbContext.Pricing_DB.Add(newPricing_db);
                            dbContext.SaveChanges();

                            NotificationHelper notificationHelper = new NotificationHelper
                            {
                                OldPrice = (float?)OldPrice,
                                NewPrice = (float?)Price,
                                SKU = Pricing.SKU,
                                UPC = Pricing.UPC,
                                ProductName = Pricing.ProductName,
                                Condition = Pricing.Condition,
                                TransactionId = TransactionId,
                                Description = "Price has been updated from $" + OldPrice + " to $" + (float?)Price,
                                Action = "Price Update on ebay",
                                Date = DateTime.Now.ToString(),
                                AddedByUserEmail = AddedByUserEmail,
                                IsSuccess = true,
                                StoreName = StoreName
                            };
                            notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                        }
                        else
                        {
                            var log = dbContext.Logs.Where(x => x.SKU == item.SKU && x.IsDeleted != true).FirstOrDefault();
                            var newPricing_db = new Pricing_DB
                            {
                                UniqueID = (int)log.UniqueID,
                                ProductName = log.ProductName,
                                UPC = log.UPC,
                                SKU = item.SKU,
                                Condition = log.Condition,
                                DatePriced = DateTime.UtcNow,
                                FinalPrice = (float?)Price
                            };
                            dbContext.Pricing_DB.Add(newPricing_db);
                            dbContext.SaveChanges();

                            NotificationHelper notificationHelper = new NotificationHelper
                            {
                                NewPrice = (float?)Price,
                                SKU = log.SKU,
                                UPC = log.UPC,
                                ProductName = log.ProductName,
                                Condition = log.Condition,
                                TransactionId = TransactionId,
                                Description = "Price has been updated from $" + OldPrice + " to $" + (float?)Price,
                                Action = "Price Update on ebay",
                                Date = DateTime.Now.ToString(),
                                AddedByUserEmail = AddedByUserEmail,
                                IsSuccess = true,
                                StoreName = StoreName
                            };
                            notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                        }
                    }
                    else if(Quantity != null)
                    {
                        NotificationHelper notificationHelper = new NotificationHelper
                        {
                            NewQuantity = Quantity,
                            OldQuantity = (int)OldQuantity,
                            SKU = item.SKU,
                            ProductName = item.Title,
                            TransactionId = TransactionId,
                            Description = "Quantity has been updated from " + (int)OldQuantity + " to " + (int)Quantity,
                            Action = "Quantity Update on ebay",
                            Date = DateTime.Now.ToString(),
                            AddedByUserEmail = AddedByUserEmail,
                            IsSuccess = true,
                            StoreName = StoreName
                        };
                        notificationDal.AddNotification_Helper(dbContext, notificationHelper);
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

        public object UpdateActiveListingItemsPrices(string ItemId, double? Price, ApplicationDbContext dbContext)
        {
            try
            {
                var item = dbContext.EF_Active_Listings.Where(x => x.ItemId == ItemId).FirstOrDefault();
                if (item != null)
                {
                    var OldPrice = item.CurrentPrice;
                    if (Price != null)
                    {
                        item.CurrentPrice = Price;
                        item.BuyItNowPrice = Price;
                    }
                    item.UpdatedDateTime = DateTime.UtcNow;

                    dbContext.SaveChanges();

                    if (Price != null)
                    {
                        var Pricing = dbContext.Pricing_DB.Where(x => x.SKU == item.SKU && x.StoreName == item.Store).OrderByDescending(x => x.Id).FirstOrDefault();
                        if (Pricing != null)
                        {
                            var newPricing_db = new Pricing_DB
                            {
                                UniqueID = Pricing.UniqueID,
                                ProductName = Pricing.ProductName,
                                UPC = Pricing.UPC,
                                SKU = Pricing.SKU,
                                Condition = Pricing.Condition,
                                eBayVolume = Pricing.eBayVolume,
                                Profit = Pricing.Profit,
                                QuantityUPC = Pricing.QuantityUPC,
                                eBayPriceUPC = Pricing.eBayPriceUPC,
                                PercentageOfRed = Pricing.PercentageOfRed,
                                MarketLow = Pricing.MarketLow,
                                MarketHigh = Pricing.MarketHigh,
                                DatePriced = DateTime.UtcNow,
                                FinalPrice = (float?)Price,
                                RowNumber = null,
                                StoreName = item.Store
                            };
                            dbContext.Pricing_DB.Add(newPricing_db);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            var log = dbContext.Logs.Where(x => x.SKU == item.SKU && x.IsDeleted != true).FirstOrDefault();
                            var newPricing_db = new Pricing_DB
                            {
                                UniqueID = (int)log.UniqueID,
                                ProductName = log.ProductName,
                                UPC = log.UPC,
                                SKU = item.SKU,
                                Condition = log.Condition,
                                DatePriced = DateTime.UtcNow,
                                FinalPrice = (float?)Price,
                                StoreName = item.Store
                            };
                            dbContext.Pricing_DB.Add(newPricing_db);
                            dbContext.SaveChanges();
                        }
                    }
                }
                return item;
            }
            catch (Exception ex)
            {
                var err = ex;
                return false;
            }
        }
    }
}
