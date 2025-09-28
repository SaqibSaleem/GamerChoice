using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System.Linq;

namespace Sku_scanning_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;

        public static IHostingEnvironment _environment;
        public InventoryController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        ConstantHelpers constantHelpers = new ConstantHelpers();

        [Route("GetInventoryItems")]
        [HttpGet]
        public InventoryItems GetInventoryItems(int limit, int offset, string StoreName)
        {
            var EbayStores = constantHelpers.GetAllEbayStores().Where(x=> x.StoreName == StoreName).FirstOrDefault();
            var inventoryItems = _eBayAPIsHelper.GetInventoryItems(limit, offset, EbayStores.AccessToken);
            return inventoryItems;
        }

        [Route("GetInventoryItemBySKU")]
        [HttpGet]
        public InventoryItem GetInventoryItemBySKU(string SKU, string StoreName)
        {
            var EbayStores = constantHelpers.GetAllEbayStores().Where(x => x.StoreName == StoreName).FirstOrDefault();
            var inventoryItem = _eBayAPIsHelper.GetInventoryItemBySKU(SKU, EbayStores.AccessToken);
            return inventoryItem;
        }
        
        [Route("BulkMigrateListing")]
        [HttpPost]
        public string BulkMigrateListing(int PageNumber, int PageSize)
        {
            var efActiveListingAll = dbContext.EF_Active_Listings.Where(x=> string.IsNullOrEmpty(x.OfferId)).OrderByDescending(x=> x.Id).Select(x => x.ItemId).ToList();
            int Total = efActiveListingAll.Count;
            int Remaining = 0;
            int Success = 0;
            int Fail = 0;
            do
            {
                var eF_Active_Listings = efActiveListingAll.Skip(Remaining).Take(PageSize).ToList();
                var response = _eBayAPIsHelper.BulkMigrateListing(eF_Active_Listings);
                foreach (var e in response.responses)
                {
                    if (e.statusCode == "200")
                    {
                        foreach (var Inv in e.inventoryItems)
                        {
                            var eF_Active_Listing = dbContext.EF_Active_Listings.Where(x => x.ItemId == e.listingId).FirstOrDefault();
                            if (eF_Active_Listing != null)
                            {
                                eF_Active_Listing.OfferId = Inv.offerId;
                                dbContext.SaveChanges();
                                Success++;
                            }
                            else
                            {
                                Fail++;
                            }
                        }
                    }
                    else
                    {
                        Fail++;
                    }
                }
                Remaining += 5;
            } while (Remaining < Total);
            return "Success: " + Success + ", Fail: " + Fail;
        }
        [Route("AddOfferIds")]
        [HttpGet]
        public string AddOfferIds()
        {
            var TokenObj = _eBayAPIsHelper.RefreshEbayToken(ConstantHelpers.RefreshToken);
            var TempSkus = dbContext.TempSkus.OrderBy(x=> x.Id).ToList();
            foreach (var tempsku  in TempSkus)
            {
                var response = _eBayAPIsHelper.GetInventoryOffers(tempsku.SKU, TokenObj.access_token);
                if (response.offers != null)
                {
                    var eF_Active_Listing = dbContext.EF_Active_Listings.Where(x => x.ItemId == response.offers[0].listing.listingId && x.SKU == response.offers[0].sku).FirstOrDefault();
                    if (eF_Active_Listing != null)
                    {
                        eF_Active_Listing.OfferId = response.offers[0].offerId;
                        dbContext.SaveChanges();
                        var TempSkusRemove = dbContext.TempSkus.Where(x => x.SKU == response.offers[0].sku).FirstOrDefault();
                        dbContext.Remove(TempSkusRemove);
                        dbContext.SaveChanges();
                    }
                }
            }

            return "Success";
        }
    }
}
