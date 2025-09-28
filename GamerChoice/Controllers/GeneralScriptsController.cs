using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ImagesJson;

namespace Sku_scanning_app.Controllers
{
    [Route("api/GeneralScripts")]
    [ApiController]
    public class GeneralScriptsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        public static IHostingEnvironment _environment;
        string APIName = "GeneralScripts";
        public GeneralScriptsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        ConstantHelpers constantHelpers = new ConstantHelpers();

        [Route("ResetSKUImagesPath")]
        [HttpGet]
        public string ResetSKUImagesPath()
        {
            APIName += "/ResetSKUImagesPath";
            string baseUrl = ConstantHelpers.BaseUrl;
            var SKUImages = dbContext.CapturePictureSKUs.ToList();
            foreach (var I in SKUImages)
            {
                try
                {
                    //if (I.SkuTitle == "0010924")
                    {
                        List<string> RawImages = new List<string>();
                        string root = "";
                        if (I.Images.Contains("FireStoreDbImages"))
                        {
                            root = baseUrl + "\\FireStoreDbImages\\" + I.SkuTitle + "\\SKUImages";
                            DirectoryInfo d = new DirectoryInfo(root);
                            FileInfo[] Files = d.GetFiles().OrderBy(f => f.CreationTime).ToArray();
                            if (Files != null)
                            {
                                foreach (var file in Files)
                                {
                                    RawImages.Add("/FireStoreDbImages/" + I.SkuTitle + "/SKUImages/" + file.Name);
                                }
                            }
                        }
                        else
                        {
                            root = baseUrl + "\\Images\\" + I.SkuTitle;
                            // Get all subdirectories
                            //var subdirectoryEntries = Directory.GetDirectories(root);
                            var di = new DirectoryInfo(root);
                            var subdirectoryEntries = di.EnumerateDirectories()
                                                .OrderBy(d => d.CreationTime)
                                                .ToList();
                            //var paths = GetSubDirectories(I.SkuTitle, baseUrl);
                            new List<string>();
                            if (subdirectoryEntries != null)
                            {
                                int Count = 0;
                                foreach (var path in subdirectoryEntries)
                                {
                                    if (path.FullName.Contains(I.SkuTitle + "\\" + I.SkuTitle))
                                    {
                                        DirectoryInfo d = new DirectoryInfo(path.FullName);
                                        FileInfo[] Files = d.GetFiles(); //Getting All files
                                        if (Files != null)
                                        {
                                            Count++;
                                            RawImages.Add("/Images/" + I.SkuTitle + "/" + I.SkuTitle + "-" + Count + "/" + Files[0].Name);
                                        }
                                    }
                                }
                            }
                        }
                        if (RawImages.Count > 0)
                        {
                            int EditedmageCount = 0;
                            //var capturePictureSKUs = dbContext.CapturePictureSKUs.Where(x=> x.SkuTitle == I.SkuTitle).FirstOrDefault();
                            var capturePictureSKUs = SKUImages.Where(x => x.SkuTitle == I.SkuTitle).FirstOrDefault();
                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(capturePictureSKUs.Images);
                            foreach (var o in imagesArray)
                            {
                                if (RawImages[EditedmageCount] != null)// && o.imageUrl.Contains("Edited"))
                                {
                                    o.imageUrl = RawImages[EditedmageCount];
                                }
                                EditedmageCount++;
                            }
                            capturePictureSKUs.Images = JsonConvert.SerializeObject(imagesArray);
                            dbContext.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs(APIName, "capturePictureSKU: " + I.SkuTitle + " Error: " + ex.Message, false);
                }
            }
            return "Test";
        }


        [Route("DeleteAllListedItemsByStoreName")]
        [HttpGet]
        public string DeleteAllListedItemsByStoreName(string StoreName)
        {
            var store = dbContext.EbayStores.Where(x => x.StoreName == StoreName).FirstOrDefault();
            if (store != null)
            {
                var ActiveListings = dbContext.EF_Active_Listings.Where(x => x.Store == StoreName && !string.IsNullOrEmpty(x.OfferId)).ToList();
                var ActiveListingDates = dbContext.EF_Active_ListingDate.Where(x => x.Store == StoreName).ToList();
                if (ActiveListings.Count > 0)
                {
                    foreach (var Item in ActiveListings)
                    {
                        _eBayAPIsHelper.DeleteInventoryItem(Item.SKU, store.AccessToken);
                    }
                    dbContext.EF_Active_Listings.RemoveRange(ActiveListings);
                    dbContext.EF_Active_ListingDate.RemoveRange(ActiveListingDates);
                    dbContext.SaveChanges();
                    return ActiveListings.Count + " Item(s) Deleted";
                }
                else
                {
                    return "Listing Not Found.";
                }
            }
            else
            {
                return "Store Not Found.";
            }
        }

        [Route("Base64Encode")]
        [HttpGet]
        public string Base64Encode(string plainText)
        {
            return constantHelpers.Base64Encode(plainText);
        }

        [Route("Base64Decode")]
        [HttpGet]
        public string Base64Decode(string base64EncodedData)
        {
            return constantHelpers.Base64Decode(base64EncodedData);
        }

        [Route("GeteBayStoresLinks")]
        [HttpGet]
        public List<ActiveListingLinks> GeteBayStoresLinks(string SKU)
        {
            try
            {
                List<ActiveListingLinks> activeListingLinks = new List<ActiveListingLinks>();
                var ActiveListing = dbContext.EF_Active_Listings.Where(x => x.SKU == SKU).ToList();
                foreach (var item in ActiveListing)
                {
                    ActiveListingLinks activeListingLink = new ActiveListingLinks
                    {
                        Store = item.Store,
                        SKU = item.SKU,
                        eBayUrl = item.eBayUrl
                    };
                    activeListingLinks.Add(activeListingLink);
                }
                return activeListingLinks;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName + "/GeteBayStoresLinks", ex.Message, false);
                return new List<ActiveListingLinks>();
            }
        }

        [Route("GeteBayStoresAccessToken")]
        [HttpGet]
        public string GeteBayStoresAccessToken()
        {
            var EbayStores = dbContext.EbayStores.Where(x => x.IsActive == true).ToList();
            foreach (var store in EbayStores)
            {
                //if (store.AccessToken_Expiry < DateTime.Now.AddMinutes(20))
                {
                    var RefreshTokenResponse = _eBayAPIsHelper.RefreshAccessToken(store);
                    if (RefreshTokenResponse != null)
                    {
                        store.AccessToken = RefreshTokenResponse.access_token;
                        store.AccessToken_Expiry = DateTime.Now.AddSeconds(RefreshTokenResponse.expires_in);
                        dbContext.SaveChanges();
                    }
                }
            }
            return "Access Token has been updated";
        }

        [Route("UpdateExcessQuantityListedOneBay")]
        [HttpGet]
        public void UpdateExcessQuantityListedOneBay()
        {
            _eBayAPIsHelper.UpdateExcessQuantityListedOneBay(dbContext);
        }
        
        [Route("UpdateTitleFromManifestDB")]
        [HttpGet]
        public void UpdateTitleFromManifestDB()
        {
            ManifestDAL manifestDAL = new ManifestDAL();
            manifestDAL.UpdateTitleFromManifestDB(dbContext);
        }

        [Route("UpdateOffersHTML")]
        [HttpGet]
        public string UpdateOffersHTML()
        {
            APIName += "UpdateOffersHTML";
            ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
            var ActiveListing = dbContext.EF_Active_Listings.ToList();
            var Stores = constantHelpers.GetAllEbayStores().ToList();
            int SuccessCount = 0;
            int FailCount = 0;
            foreach (var store in Stores)
            {
                foreach (var item in ActiveListing)
                {
                    //if(item.SKU == "0014111")
                    {
                        try
                        {
                            var offer = _eBayAPIsHelper.GetInventoryOffer(item.OfferId, store.AccessToken);
                            if (offer != null && (string.IsNullOrEmpty(offer.listingDescription) || offer.listingDescription.Contains("Empty path name is not legal")))
                            {
                                var PackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == item.SKU).FirstOrDefault();
                                var log = dbContext.Logs.Where(x => x.SKU == item.SKU).OrderByDescending(x => x.Id).FirstOrDefault();
                                var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { log.UPC }).ToList();
                                if (PackingInfo != null && log != null && UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                {
                                    CreateOfferRequest createOfferRequest = new CreateOfferRequest
                                    {
                                        pricingSummary = new Pricingsummary
                                        {
                                            price = new Price
                                            {
                                                value = item.BuyItNowPrice.ToString()
                                            }
                                        },
                                        sku = item.SKU,
                                        availableQuantity = item.Quantity.ToString(),
                                        categoryId = UPCScraped_Data[0].EbayCategoryID.ToString(),
                                        Condition = log.Condition,
                                        Category = log.Category,
                                        ProductName = item.Title,
                                        listingPolicies = new Listingpolicies
                                        {
                                            fulfillmentPolicyId = _eBayAPIsHelper.GetFulfillmentPolicyByName(PackingInfo.SkuShippingProfile, store.AccessToken).fulfillmentPolicyId
                                        },
                                        listingDescription = readyItemsListingDAL.ListingHtml(UPCScraped_Data[0].EbayCategoryID, log.Condition, log.Category, item.Title, item.SKU, dbContext, store.StoreName)
                                    };
                                    var res = _eBayAPIsHelper.UpdateOffer(createOfferRequest, store.AccessToken, item.OfferId);
                                    ConstantHelpers.ApiLogs(APIName, "HTML Updated: " + item.SKU, true);
                                    SuccessCount++;
                                }
                                else
                                {
                                    ConstantHelpers.ApiLogs(APIName + "/Data Missing", "HTML Not Updated: " + item.SKU, false);
                                    FailCount++;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            FailCount++;
                            ConstantHelpers.ApiLogs(APIName, "HTML Not Updated: " + item.SKU + " Error: " + ex.Message, false);
                        }
                    }
                }
            }

            return  "Success: " + SuccessCount + "/ Fail: "+ FailCount;
        }
    }
}
