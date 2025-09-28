using Microsoft.Extensions.Configuration;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetMyEbaySellings;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetSellerListingResponse;

namespace Sku_scanning_app.Models.DAL
{
    public class ActiveListingHelper
    {
        readonly ConstantHelpers constantHelpers = new ConstantHelpers();
        readonly eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();

        public void AddActiveListing(EF_Active_Listings activeListingsObj, ApplicationDbContext dbContext)
        {
            try
            {
                var ActiveListing = dbContext.EF_Active_Listings.Where(x => x.ItemId == activeListingsObj.ItemId).FirstOrDefault();
                if (ActiveListing != null)
                {
                    dbContext.EF_Active_Listings.Add(activeListingsObj);
                    dbContext.SaveChanges();
                }
                else
                {
                    ActiveListing = new EF_Active_Listings
                    {
                        Title = activeListingsObj.Title,
                        BuyItNowPrice = activeListingsObj.BuyItNowPrice,
                        Quantity = activeListingsObj.Quantity,
                        CurrentPrice = activeListingsObj.CurrentPrice,
                        QuantityAvailable = activeListingsObj.QuantityAvailable,
                        StartDate = activeListingsObj.StartDate,
                        eBayUrl = activeListingsObj.eBayUrl,
                        UpdatedDateTime = activeListingsObj.UpdatedDateTime,
                        SKU = activeListingsObj.SKU,
                        ItemId = activeListingsObj.ItemId,
                        OfferId = activeListingsObj.OfferId,
                        AddedDateTime = DateTime.UtcNow,
                        Store = activeListingsObj.Store,
                        CategoryId = activeListingsObj.CategoryId,
                        UpdateOnEbayCheck = 0
                    };
                    dbContext.EF_Active_Listings.Add(ActiveListing);
                    dbContext.SaveChanges();
                    var id = ActiveListing.Id;
                }
            }
            catch (Exception ex)
            {
                var err = ex;
            }
        }

        #region OLD
        [Obsolete]
        public void GetAndInsertEbayActiveListingByGetSellerListAPI(ApplicationDbContext dbContext, string CallingPoint)
        {
            ActiveListingHelper activeListingHelper = new ActiveListingHelper();
            eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
            ConstantHelpers constantHelpers = new ConstantHelpers();
            ConstantHelpers.ApiLogs("GetAndInsertEbayActiveListingByGetSellerListAPI", CallingPoint, true);
            int PageNumber = 0;
            DateTime CurrentDateTime = DateTime.Now;
            DateTime FromDateTime = DateTime.Now.AddDays(-120);
            string ToDate = CurrentDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            string FromDate = FromDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        RecursiveCall:
            PageNumber += 1;
            GetSellerListResponse response = eBayAPIsHelper.GetSellersList(PageNumber.ToString(), FromDate, ToDate);
            if (response != null && response.Ack == "Success")
            {
                if (response.ItemArray != null && response.ItemArray.Item != null && response.ItemArray.Item.Count > 0)
                {
                    foreach (var item in response.ItemArray.Item)
                    {
                        EF_Active_Listings active_Listings = new EF_Active_Listings();
                        active_Listings.ItemId = item.ItemID.ToString();
                        active_Listings.SKU = item.SKU.ToString();
                        active_Listings.SKU = constantHelpers.GetSevenDigitSkuString(active_Listings.SKU.ToString());
                        active_Listings.Title = item.Title;
                        active_Listings.Quantity = item.Quantity;
                        if (item.SellingStatus != null)
                        {
                            active_Listings.QuantityAvailable = item.Quantity - item.SellingStatus.QuantitySold;
                            if (item.SellingStatus.CurrentPrice != null)
                            {
                                active_Listings.CurrentPrice = item.SellingStatus.CurrentPrice.Text;
                                active_Listings.BuyItNowPrice = item.SellingStatus.CurrentPrice.Text;
                            }
                        }
                        if (item.ListingDetails != null)
                        {
                            active_Listings.StartDate = item.ListingDetails.StartTime;
                            active_Listings.eBayUrl = item.ListingDetails.ViewItemURL;
                        }
                        active_Listings.AddedDateTime = DateTime.Now;

                        activeListingHelper.AddActiveListing(active_Listings, dbContext);
                    }
                }
                if (response.PaginationResult != null && response.PaginationResult.TotalNumberOfPages != null)
                {
                    if (PageNumber < response.PaginationResult.TotalNumberOfPages - 1)
                    {
                        goto RecursiveCall;
                    }
                }
            }
        }
        [Obsolete]
        public void GetAndInsertEbayActiveListingByMyEbaySellingAPIOld(ApplicationDbContext dbContext, string CallingPoint, int? totalCount = null)
        {
            try
            {
                ActiveListingHelper activeListingHelper = new ActiveListingHelper();
                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                ConstantHelpers constantHelpers = new ConstantHelpers();

                var listing = dbContext.EF_Active_Listings.ToList();
                dbContext.EF_Active_Listings.RemoveRange(listing);
                dbContext.SaveChanges();

                ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", CallingPoint, true);

                int PageNumber = 1;
                int totalPages = 0;
                int totalEntries = 0;
                do
                {
                    GetMyeBaySellingResponse response = eBayAPIsHelper.GetMyEbaySellings(PageNumber.ToString());
                    if (response != null && response.Ack == "Success")
                    {
                        if (response.ActiveList != null && response.ActiveList.PaginationResult != null)
                        {
                            totalPages = response.ActiveList.PaginationResult.TotalNumberOfPages;
                            totalEntries = response.ActiveList.PaginationResult.TotalNumberOfEntries;
                        }
                        if (totalCount != null)
                        {
                            if (totalEntries == totalCount)
                            {
                                goto GetOutOfLoopWithoutGettingData;
                            }
                        }
                        if (response.ActiveList != null && response.ActiveList.ItemArray != null && response.ActiveList.ItemArray.Length > 0)
                        {
                            foreach (var item in response.ActiveList.ItemArray)
                            {
                                EF_Active_Listings active_Listings = new EF_Active_Listings();
                                active_Listings.ItemId = item.ItemID.ToString();
                                active_Listings.SKU = item.SKU.ToString();
                                active_Listings.SKU = constantHelpers.GetSevenDigitSkuString(active_Listings.SKU.ToString());
                                active_Listings.Title = item.Title;
                                active_Listings.Quantity = item.Quantity;
                                if (item.SellingStatus != null)
                                {
                                    active_Listings.QuantityAvailable = item.Quantity - item.SellingStatus.QuantitySold;
                                    if (item.SellingStatus.CurrentPrice != null)
                                    {
                                        active_Listings.CurrentPrice = (double)item.SellingStatus.CurrentPrice.Value;
                                        active_Listings.BuyItNowPrice = (double)item.SellingStatus.CurrentPrice.Value;
                                    }
                                }
                                if (item.ListingDetails != null)
                                {
                                    active_Listings.StartDate = item.ListingDetails.StartTime;
                                    active_Listings.eBayUrl = item.ListingDetails.ViewItemURL;
                                }
                                active_Listings.AddedDateTime = DateTime.Now;

                                activeListingHelper.AddActiveListing(active_Listings, dbContext);
                            }
                        }
                        if (totalCount != null)
                        {
                            if (totalEntries != totalCount)
                            {
                                goto GetOutOfLoopWithoutGettingData;
                            }
                        }
                    }
                    PageNumber += 1;
                } while (PageNumber <= totalPages);
            GetOutOfLoopWithoutGettingData:
                var x = 0;
            }
            catch (Exception ex)
            {
                ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", ex.ToString(), true);
            }
        }

        public void GetAndInsertEbayActiveListingByMyEbaySellingAPI(string CallingPoint)
        {
            try
            {
                ActiveListingHelper activeListingHelper = new ActiveListingHelper();
                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                ConstantHelpers constantHelpers = new ConstantHelpers();
                List<AddefListingItems> AddefListingItemsList = new List<AddefListingItems>();
                string consString = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                var EbayStores = constantHelpers.GetAllEbayStores();
                foreach (var Store in EbayStores)
                {
                    ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", CallingPoint, true);
                    int PageNumber = 1;
                    int totalPages = 0;
                    int totalEntries = 0;
                    do
                    {
                        GetMyeBaySellingResponse response = eBayAPIsHelper.GetMyEbaySellings(PageNumber.ToString(), Store.AccessToken);
                        if (response != null && response.Ack == "Success")
                        {
                            if (response.ActiveList != null && response.ActiveList.PaginationResult != null)
                            {
                                totalPages = response.ActiveList.PaginationResult.TotalNumberOfPages;
                                totalEntries = response.ActiveList.PaginationResult.TotalNumberOfEntries;
                            }
                            if (response.ActiveList != null && response.ActiveList.ItemArray != null && response.ActiveList.ItemArray.Length > 0)
                            {
                                foreach (var item in response.ActiveList.ItemArray)
                                {
                                    if(constantHelpers.GetSevenDigitSkuString(item.SKU.ToString()) == "0014739")
                                    {

                                    }
                                    double? QuantityAvailable = 0;
                                    double? Price = null;
                                    if (item.SellingStatus != null)
                                    {
                                        QuantityAvailable = item.Quantity - item.SellingStatus.QuantitySold;
                                        if (item.SellingStatus.CurrentPrice != null)
                                        {
                                            Price = (double)item.SellingStatus.CurrentPrice.Value;
                                            Price = (double)item.SellingStatus.CurrentPrice.Value;
                                        }
                                    }
                                    var categoryid = item.ListingDetails.ViewItemURLForNaturalSearch.Split('&');
                                    var resultStringCategory = "";
                                    if (categoryid[1].Contains("category="))
                                    {
                                         resultStringCategory = string.Join("", categoryid[1].ToCharArray().Where(Char.IsDigit));
                                    }
                                    else
                                    {
                                        var catindex =  Array.FindIndex(categoryid, s => s.Equals("category="));
                                         resultStringCategory = string.Join("", categoryid[catindex].ToCharArray().Where(Char.IsDigit));
                                    }
                                    AddefListingItems addefListingItems = new AddefListingItems
                                    {
                                        ItemId = item.ItemID.ToString(),
                                        OfferId = null,
                                        SKU = constantHelpers.GetSevenDigitSkuString(item.SKU.ToString()),
                                        Title = item.Title,
                                        Quantity = item.Quantity,
                                        QuantityAvailable = QuantityAvailable,
                                        CurrentPrice = Price,
                                        BuyItNowPrice = Price,
                                        Store = Store.StoreName,
                                        eBayUrl = "ebay.com/itm/" + item.ItemID,
                                        CategoryId = Convert.ToInt32(resultStringCategory)

                                    };
                                    if (item.ListingDetails != null)
                                    {
                                        addefListingItems.StartDate = item.ListingDetails.StartTime;
                                    }

                                    AddefListingItemsList.Add(addefListingItems);
                                }
                            }
                        }
                        PageNumber += 1;
                    } while (PageNumber <= totalPages);
                    if (AddefListingItemsList.Count > 0)
                    {
                        ListToDataTableConverter converter = new ListToDataTableConverter();
                        DataTable dteF_Active_Listings = converter.ToDataTable(AddefListingItemsList);
                        using SqlConnection con = new SqlConnection(consString);
                        using SqlCommand cmd = new SqlCommand("INSERT_ACTIVE_LISTING_WITH_DATA_TABLE");
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.Parameters.AddWithValue("@ActiveListingTableType", dteF_Active_Listings);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", ex.ToString(), true);
            }
        }
        [Obsolete]
        public int? GetTotalActiveListingMyEbaySellingAPI()
        {
            try
            {
                ActiveListingHelper activeListingHelper = new ActiveListingHelper();
                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
                ConstantHelpers constantHelpers = new ConstantHelpers();
                ApiLogs("GetTotalActiveListingMyEbaySellingAPI", "", true);

                int PageNumber = 1;
                int totalEntries = 0;
                GetMyeBaySellingResponse response = eBayAPIsHelper.GetMyEbaySellings(PageNumber.ToString());
                if (response != null && response.Ack == "Success")
                {
                    if (response.ActiveList != null && response.ActiveList.PaginationResult != null)
                    {
                        totalEntries = response.ActiveList.PaginationResult.TotalNumberOfEntries;
                    }
                }
                return totalEntries;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", ex.ToString(), true);
                return null;
            }
        }
        #endregion

        [Obsolete]
        public void GetAndInsertEbayActiveListingByMyEbaySellingAPINew(string CallingPoint)
        {
            try
            {
                var env = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("environmentSettings")["environment"];
                if (env == prodEnvironment)
                {
                    ActiveListingHelper activeListingHelper = new ActiveListingHelper();
                    string consString = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    DataTable ActiveListingsDataTable = new DataTable();

                    ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", CallingPoint, true);
                    var EbayStores = constantHelpers.GetAllEbayStores();
                    foreach (var Store in EbayStores)
                    {
                        List<AddefListingItems> ListeF_Active_Listings = new List<AddefListingItems>();
                        int offset = 0;
                        string Next = null;
                        double Quantity = 0;
                        do
                        {
                            InventoryItems response = _eBayAPIsHelper.GetInventoryItems(100, offset, Store.AccessToken);
                            if (response != null)
                            {
                                Next = response.next;
                                if (response.inventoryItems != null && response.inventoryItems.Count > 0)
                                {
                                    for (int i = 0; i < response.inventoryItems.Count; i++)
                                    {
                                        var InventoryOffers = _eBayAPIsHelper.GetInventoryOffers(response.inventoryItems[i].sku, Store.AccessToken);
                                        if (InventoryOffers != null && InventoryOffers.offers != null && InventoryOffers.offers.Count > 0)
                                        {
                                            if (InventoryOffers != null && !string.IsNullOrEmpty(InventoryOffers.offers[0].listing.listingId) && InventoryOffers.offers[0].status == "PUBLISHED")
                                            {
                                                if (InventoryOffers.offers[0].listing.listingStatus == "OUT_OF_STOCK")
                                                {
                                                    Quantity = 0;
                                                }
                                                else if (!string.IsNullOrEmpty(InventoryOffers.offers[0].availableQuantity))
                                                {
                                                    Quantity = Convert.ToDouble(InventoryOffers.offers[0].availableQuantity);
                                                }
                                                else
                                                {
                                                    if (response.inventoryItems[i].availability != null && response.inventoryItems[i].availability.shipToLocationAvailability != null)
                                                    {
                                                        Quantity = Convert.ToDouble(response.inventoryItems[i].availability.shipToLocationAvailability.quantity);
                                                    }
                                                    else
                                                    {
                                                        Quantity = 0;
                                                    }
                                                }
                                                try
                                                {
                                                    if (response.inventoryItems[i].product != null)
                                                    {
                                                        AddefListingItems eF_Active_Listings = new AddefListingItems
                                                        {
                                                            ItemId = InventoryOffers.offers[0].listing.listingId,
                                                            SKU = InventoryOffers.offers[0].sku,
                                                            Title = response.inventoryItems[i].product.title,
                                                            Quantity = Quantity,
                                                            QuantityAvailable = Quantity,
                                                            CurrentPrice = Convert.ToDouble(InventoryOffers.offers[0].pricingSummary.price.value),
                                                            BuyItNowPrice = Convert.ToDouble(InventoryOffers.offers[0].pricingSummary.price.value),
                                                            eBayUrl = "ebay.com/itm/" + InventoryOffers.offers[0].listing.listingId,
                                                            OfferId = InventoryOffers.offers[0].offerId,
                                                            Store = Store.StoreName
                                                        };
                                                        if (!ListeF_Active_Listings.Where(x => x.SKU == eF_Active_Listings.SKU).Any())
                                                        {
                                                            ListeF_Active_Listings.Add(eF_Active_Listings);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        var Inv = _eBayAPIsHelper.GetInventoryItemBySKU(response.inventoryItems[i].sku, Store.AccessToken);
                                                        AddefListingItems eF_Active_Listings = new AddefListingItems
                                                        {
                                                            ItemId = InventoryOffers.offers[0].listing.listingId,
                                                            SKU = InventoryOffers.offers[0].sku,
                                                            Title = Inv.product.title,
                                                            Quantity = Quantity,
                                                            QuantityAvailable = Quantity,
                                                            CurrentPrice = Convert.ToDouble(InventoryOffers.offers[0].pricingSummary.price.value),
                                                            BuyItNowPrice = Convert.ToDouble(InventoryOffers.offers[0].pricingSummary.price.value),
                                                            eBayUrl = "ebay.com/itm/" + InventoryOffers.offers[0].listing.listingId,
                                                            OfferId = InventoryOffers.offers[0].offerId,
                                                            Store = Store.StoreName
                                                        };
                                                        if (!ListeF_Active_Listings.Where(x => x.SKU == eF_Active_Listings.SKU).Any())
                                                        {
                                                            ListeF_Active_Listings.Add(eF_Active_Listings);
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    ApiLogs("ActiveListingFailed", "GetInventoryOffers SKU: " + response.inventoryItems[i].sku, false);
                                                    ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", ex.ToString(), false);
                                                }
                                            }
                                            else if (InventoryOffers != null && !string.IsNullOrEmpty(InventoryOffers.offers[0].listing.listingId) && InventoryOffers.offers[0].status == "UNPUBLISHED")
                                            {
                                                List<string> offerIds = new List<string>
                                            {
                                                InventoryOffers.offers[0].offerId
                                            };
                                                var BulkPublishOfferResponseObj = _eBayAPIsHelper.BulkPublishOffer(offerIds, Store.AccessToken);
                                                if (!string.IsNullOrEmpty(BulkPublishOfferResponseObj.responses[0].listingId))
                                                {
                                                    ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", "PUBLISHED from ActiveListingHelper, SKU: " + response.inventoryItems[i].sku + ", OfferId: " + InventoryOffers.offers[0].offerId + ", ListingId: " + InventoryOffers.offers[0].listing.listingId, false);
                                                    if (InventoryOffers.offers[0].listing.listingStatus == "OUT_OF_STOCK")
                                                    {
                                                        Quantity = 0;
                                                    }
                                                    else if (!string.IsNullOrEmpty(InventoryOffers.offers[0].availableQuantity))
                                                    {
                                                        Quantity = Convert.ToDouble(InventoryOffers.offers[0].availableQuantity);
                                                    }
                                                    else
                                                    {
                                                        if (response.inventoryItems[i].availability != null && response.inventoryItems[i].availability.shipToLocationAvailability != null)
                                                        {
                                                            Quantity = Convert.ToDouble(response.inventoryItems[i].availability.shipToLocationAvailability.quantity);
                                                        }
                                                        else
                                                        {
                                                            Quantity = 0;
                                                        }
                                                    }
                                                    try
                                                    {
                                                        AddefListingItems eF_Active_Listings = new AddefListingItems
                                                        {
                                                            ItemId = BulkPublishOfferResponseObj.responses[0].listingId,
                                                            SKU = InventoryOffers.offers[0].sku,
                                                            Title = response.inventoryItems[i].product.title,
                                                            Quantity = Quantity,
                                                            QuantityAvailable = Quantity,
                                                            CurrentPrice = Convert.ToDouble(InventoryOffers.offers[0].pricingSummary.price.value),
                                                            BuyItNowPrice = Convert.ToDouble(InventoryOffers.offers[0].pricingSummary.price.value),
                                                            eBayUrl = "ebay.com/itm/" + InventoryOffers.offers[0].listing.listingId,
                                                            OfferId = InventoryOffers.offers[0].offerId,
                                                            Store = Store.StoreName
                                                        };
                                                        if (!ListeF_Active_Listings.Where(x => x.SKU == eF_Active_Listings.SKU).Any())
                                                        {
                                                            ListeF_Active_Listings.Add(eF_Active_Listings);
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        ApiLogs("ActiveListingFailed", "BulkPublishOffer SKU: " + response.inventoryItems[i].sku, false);
                                                        ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", ex.ToString(), false);
                                                    }
                                                }
                                                else
                                                {
                                                    ApiLogs("ActiveListingFailed", "Unable to PUBLISH, SKU: " + response.inventoryItems[i].sku + ", OfferId: " + InventoryOffers.offers[0].offerId + ", ListingId: " + InventoryOffers.offers[0].listing.listingId, false);
                                                    _eBayAPIsHelper.DeleteInventoryItem(response.inventoryItems[i].sku, Store.AccessToken);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            ApiLogs("ActiveListingFailed", "SKU: " + response.inventoryItems[i].sku + " No Offer Found", false);
                                            _eBayAPIsHelper.DeleteInventoryItem(response.inventoryItems[i].sku, Store.AccessToken);
                                        }
                                    }
                                }
                            }
                            offset += 100;
                        } while (!string.IsNullOrEmpty(Next));

                        if (ListeF_Active_Listings.Count > 0)
                        {
                            ListToDataTableConverter converter = new ListToDataTableConverter();
                            DataTable dteF_Active_Listings = converter.ToDataTable(ListeF_Active_Listings);
                            using SqlConnection con = new SqlConnection(consString);
                            using SqlCommand cmd = new SqlCommand("INSERT_ACTIVE_LISTING_WITH_DATA_TABLE");
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Connection = con;
                            cmd.Parameters.AddWithValue("@ActiveListingTableType", dteF_Active_Listings);
                            //cmd.Parameters.AddWithValue("@StoreName", Store.StoreName);
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                            ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", "Get Active Listing Success", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ApiLogs("GetAndInsertEbayActiveListingByMyEbaySellingAPI", ex.ToString(), false);
            }
        }

        public class AddefListingItems
        {
            public string ItemId { get; set; }
            public string OfferId { get; set; }
            public string SKU { get; set; }
            public string Title { get; set; }
            public double? Quantity { get; set; }
            public double? QuantityAvailable { get; set; }
            public double? CurrentPrice { get; set; }
            public double? BuyItNowPrice { get; set; }
            public string eBayUrl { get; set; }
            public string Store { get; set; }
            public DateTime StartDate { get; set; }
            public int CategoryId { get; set; }
        }

        /// <summary>
        /// Get Client Alerts for each eBay Store And Update Quantity on Other eBaySotres then Call getOrders
        /// </summary>
        /// <param name="dbContext"></param>
        public void GetClientAlerts(ApplicationDbContext dbContext)
        {
            var eBayStores = constantHelpers.GetAllEbayStores();
            bool GetOrders = false;
            foreach (var store in eBayStores)
            {
                try
                {
                    BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantityRequest = new BulkUpdatePriceQuantityRequest
                    {
                        requests = new List<UpdatePriceQuantityRequest>()
                    };
                    var UserAlertsResponse = _eBayAPIsHelper.GetUserAlertsRequest(store);
                    if (UserAlertsResponse != null)
                    {
                        if (UserAlertsResponse.Ack == "Success")
                        {
                            if (UserAlertsResponse.ClientAlerts != null && UserAlertsResponse.ClientAlerts.ClientAlertEvent != null && UserAlertsResponse.ClientAlerts.ClientAlertEvent.Count > 0)
                            {
                                foreach (var alert in UserAlertsResponse.ClientAlerts.ClientAlertEvent)
                                {
                                    if (alert.EventType == "FixedPriceTransaction" && alert.FixedPriceTransaction.EventType == "FixedPriceTransaction")
                                    {
                                        var activelistingCurrentStore = dbContext.EF_Active_Listings.Where(x => x.ItemId == alert.FixedPriceTransaction.ItemID).FirstOrDefault();
                                        if (activelistingCurrentStore != null)
                                        {
                                            var activelistingOtherStore = dbContext.EF_Active_Listings.Where(x => x.SKU == activelistingCurrentStore.SKU && x.ItemId != activelistingCurrentStore.ItemId).ToList();
                                            if (activelistingOtherStore.Count > 0)
                                            {
                                                foreach (var activeItem in activelistingOtherStore)
                                                {
                                                    UpdatePriceQuantityRequest updatePriceQuantityRequests = new UpdatePriceQuantityRequest
                                                    {
                                                        offers = new Offer
                                                        {
                                                            ItemId = activeItem.ItemId,
                                                            availableQuantity = ((int)activeItem.Quantity - alert.FixedPriceTransaction.Transaction[0].QuantitySold).ToString(),
                                                            price = new Price
                                                            {
                                                                currency = Currency,
                                                                value = null
                                                            }
                                                        },
                                                        StoreName = activeItem.Store
                                                    };
                                                    bulkUpdatePriceQuantityRequest.requests.Add(updatePriceQuantityRequests);
                                                }
                                            }
                                        }
                                    }
                                }
                                try
                                {
                                    if (bulkUpdatePriceQuantityRequest != null && bulkUpdatePriceQuantityRequest.requests != null && bulkUpdatePriceQuantityRequest.requests.Count > 0)
                                    {
                                        var OtherStores = eBayStores.Where(x => x.StoreName != store.StoreName).ToList();
                                        if (OtherStores.Count > 0)
                                        {
                                            foreach (var oStore in OtherStores)
                                            {
                                                BulkUpdatePriceQuantityRequest bulkUpdatePriceQuantity = new BulkUpdatePriceQuantityRequest
                                                {
                                                    requests = new List<UpdatePriceQuantityRequest>()
                                                };
                                                bulkUpdatePriceQuantity.requests = bulkUpdatePriceQuantityRequest.requests.Where(x => x.StoreName == oStore.StoreName).ToList();
                                                if (bulkUpdatePriceQuantity != null && bulkUpdatePriceQuantity.requests.Count > 0)
                                                {
                                                    GetOrders = true;
                                                    var UpdatePriceQuantityResponses = _eBayAPIsHelper.BulkUpdatePriceQuantity(bulkUpdatePriceQuantity, store.AccessToken);
                                                    if (UpdatePriceQuantityResponses != null && UpdatePriceQuantityResponses.Count > 0)
                                                    {
                                                        foreach (var response in UpdatePriceQuantityResponses)
                                                        {
                                                            if (response.responses != null && response.responses.Count > 0)
                                                            {
                                                                foreach (var r in response.responses)
                                                                {
                                                                    if (r.statusCode != 200 && r.errors != null && r.errors.Count > 0)
                                                                    {
                                                                        foreach (var e in r.errors)
                                                                        {
                                                                            ApiLogs("GetClientAlerts/BulkUpdatePriceQuantity/" + r.sku, e.message, false);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ApiLogs("GetClientAlerts/bulkUpdatePriceQuantityRequest", ex.Message, false);
                                }
                            }

                            // Update EbayStore's SessionData
                            var ebaystore = dbContext.EbayStores.Where(x => x.Id == store.Id).FirstOrDefault();
                            ebaystore.SessionData = UserAlertsResponse.SessionData;
                            dbContext.SaveChanges();
                        }
                        else if (UserAlertsResponse.Errors != null && UserAlertsResponse.Errors.Count > 0)
                        {
                            foreach (var e in UserAlertsResponse.Errors)
                            {
                                ApiLogs("GetClientAlerts", e.LongMessage, false);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ApiLogs("GetClientAlerts", ex.Message, false);
                }
            }
            // If Got new notification then Ebay Selling
            if (GetOrders)
            {
                _eBayAPIsHelper.GetOrders(dbContext);
            }
        }
    }
}