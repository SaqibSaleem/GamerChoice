using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
namespace Sku_scanning_app.Controllers.ItemListingAPI
{
    [Route("api/ItemsListing")]
    [ApiController]
    public class ItemsListingController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        public static IHostingEnvironment _environment;

        public ItemsListingController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            ConstantHelpers.BaseUrl = environment.WebRootPath;
        }
        string APIName = "api/ItemsListing/";
        readonly ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();

        string eBaybaseUrl = ConstantHelpers.eBaybaseUrl;
        //string ebaySalesRemainderUrl = ConstantHelpers.ebaySalesRemainderUrl;
        //string ebayMarketRemainderUrl = ConstantHelpers.ebayMarketRemainderUrl;


        [Route("GetEbayMissingItemListing")]
        [HttpPost]
        public object GetEbayMissingItemListing(GetUnlistItemFilters GetUnlistItemFiltersObj)
        {
            try
            {
                APIName = APIName + "GetEbayMissingItemListing";

                //GetAndInsertEbayActiveListingInDb();

                List<MissingItemListing> ActiveListingAndLogsList = new List<MissingItemListing>();
                List<MissingItemListing> active_list = new List<MissingItemListing>();
                List<MissingItemListing> ItemsList = new List<MissingItemListing>();
                List<MissingItemListing> tempList = new List<MissingItemListing>();
                int pSize = GetUnlistItemFiltersObj.PageSize;
                List<MissingItemListingAppend> lst = new List<MissingItemListingAppend>();

                ItemsList = dbContext.MissingItemListing.FromSqlRaw("GET_MISSING_UNLISTED_ITEMS @p0,@p1,@p2,@p3,@p4,@p5,@p6", parameters: new object[] { GetUnlistItemFiltersObj.PageNumber, GetUnlistItemFiltersObj.PageSize, GetUnlistItemFiltersObj.SearchQuery, GetUnlistItemFiltersObj.IsExcludeWarehouseQuantity, GetUnlistItemFiltersObj.searchSKU, GetUnlistItemFiltersObj.IsTemp, GetUnlistItemFiltersObj.StoreName }).ToList();

                if (ItemsList != null && ItemsList.Count > 0)
                {
                    foreach (var Item in ItemsList)
                    {
                        active_list.Add(Item);

                        if (tempList.Count == pSize)
                        {
                            break;
                        }
                    }
                }

                var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                string negativeWordsList = "";
                foreach (var negativeWord in negativeWords)
                {
                    negativeWordsList += "+-" + negativeWord;
                }

                foreach (var item in active_list)
                {
                    if (GetUnlistItemFiltersObj.IsExludedNegativeWords == true)
                    {
                        item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                        item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                    }
                    else
                    {
                        item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                        item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                    }
                }
                var EbayCounter = dbContext.MissingItemListingCount.FromSqlRaw("GET_MISSING_UNLISTED_ITEMS_COUNTER @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetUnlistItemFiltersObj.SearchQuery, GetUnlistItemFiltersObj.IsExcludeWarehouseQuantity, GetUnlistItemFiltersObj.searchSKU, GetUnlistItemFiltersObj.IsTemp, GetUnlistItemFiltersObj.StoreName }).ToList();
                int Counter = 0;
                if (EbayCounter.Count > 0)
                {
                    Counter = EbayCounter[0].UnListedCount;
                }
                if (active_list != null)
                {
                    foreach (var item in active_list)
                    {
                        MissingItemListingAppend Obj = new MissingItemListingAppend
                        {
                            SKU = null,
                            ebayCategoryID = item.ebayCategoryId,
                            location = item.location,
                            ProductName = item.ProductName,
                            Category = item.Category,
                            UniqueID = item.UniqueID,
                            UPC = item.UPC,
                            Condition = item.Condition,
                            Platform = item.Platform,
                            LogId = item.LogId,
                            WareHouseQuantity = item.WareHouseQuantity,
                            ListingId = item.ListingId,
                            ItemId = item.ItemId,
                            ListingSKU = item.ListingSKU,
                            SkuTitle = item.SkuTitle,
                            Images = item.Images,
                            FieldValues = item.FieldValues,
                            ItemSpecUPC = item.ItemSpecUPC,
                            FinalPrice = item.FinalPrice,
                            PricingSKU = item.PricingSKU,
                            ScrapperUPC = item.ScrappedUPC,
                            eBaySalesUrl = item.eBaySalesUrl,
                            eBayMarketUrl = item.eBayMarketUrl,
                            ActiveListingCount = item.ActiveListingCount,
                            UnListedCounter = item.UnListedCounter,
                            TotalCount = Counter,
                            LogsSKU = item.SKU,
                            UnlistPrice = item.UnlistPrice,
                            StoreName = item.StoreName,
                            CategoryId = Convert.ToInt32(item.ebayCategoryId)
                        };
                        lst.Add(Obj);
                    }
                }
                return lst;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        [Route("ReadyItemsListing")]
        [HttpGet]
        public object ReadyItemsListing(string SKU, string StoreName, bool IsExludedNegativeWords = false)
        {
          //  List<MissingItemListingAppend> lst = new List<MissingItemListingAppend>();
            List<GetReadyLogsForListingHelperWithErrors> lst = new List<GetReadyLogsForListingHelperWithErrors>();
            string baseUrl = "https://idreamtechnology.io";

            if (StoreName !=null)
            {
                var ReadyItemsList = readyItemsListingDAL.ReadyItemsList(dbContext, SKU, false, StoreName, false);
                int Counter = ReadyItemsList.Count();

                if (ReadyItemsList != null && Counter>0)
                {
                   // var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                    foreach (var item in ReadyItemsList)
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
                                ActualWareHouseQuantity = item.ActualWareHouseQuantity,
                                StoreName = item.StoreName,
                                Platform = item.Platform,
                              
                            };
                        Obj.Images = item.Images;
                        Obj.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                          Obj.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                        //if (item.Images != null)
                        //{
                        //    List<MyArray> imagesArray = new List<MyArray>();
                        //    imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                        //    if (imagesArray != null && imagesArray.Count > 0)
                        //    {
                        //        Obj.ImagesList = new List<string>();
                        //        // item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                        //        foreach (var image in imagesArray)
                        //        {
                        //            Obj.ImagesList.Add(baseUrl + image.EditedImageUrl);
                        //        }
                        //    }
                        //    //Obj.Images = item.Images;
                        //    Obj.Images = baseUrl + imagesArray[0].EditedImageUrl;
                        //}
                        lst.Add(Obj);
                        //}
                        //catch (Exception ex)
                        //{

                        //}

                        //MissingItemListingAppend Obj = new MissingItemListingAppend
                        //{
                        //    SKU = null,
                        //    LogsSKU = item.SKU,
                        //    ebayCategoryID = (int)item.CategoryId,
                        //    location = item.Location,
                        //    ProductName = item.ProductName,
                        //    UniqueID = item.UniqueID,
                        //    UPC = item.UPC,
                        //    Condition = item.Condition,
                        //    Platform = item.Platform,
                        //    Category = item.Category,
                        //    LogId = Convert.ToInt32(item.LogId),
                        //    WareHouseQuantity = item.WareHouseQuantity,
                        //    ListingId = null,
                        //    ItemId = null,
                        //    ListingSKU = null,
                        //    SkuTitle = null,
                        //    Images = item.Images,
                        //    FieldValues = item.SpecificsJson,
                        //    ItemSpecUPC = Convert.ToString(item.itemSpecifics),
                        //    FinalPrice = item.FinalPrice,
                        //    PricingSKU = item.SKU,
                        //    CategoryId = Convert.ToInt32(item.CategoryId),
                        //    ScrapperUPC = item.UPC,
                        //    TotalCount = Counter,
                        //    StoreName = item.StoreName,
                        //    UnlistPrice = (decimal)item.FinalPrice
                        //};
                        //string negativeWordsList = "";
                        //foreach (var negativeWord in negativeWords)
                        //{
                        //    negativeWordsList += "+-" + negativeWord;
                        //}
                        //if (IsExludedNegativeWords == true)
                        //{
                        //    Obj.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                        //    Obj.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                        //}
                        //else
                        //{
                        //    Obj.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                        //    Obj.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                        //}



                    }
                }
           
            }
            return lst;
        }
    }
}
