using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ImagesJson;


namespace Sku_scanning_app.Models.DAL.DecreasePricingItems
{
    public class DecreasePriceDAL
    {
        public List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper> DecreasePriceList(ApplicationDbContext dbContext, DecreasePriceFilter decreasePriceFilter)
        {
            AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
            string baseUrl = "https://idreamtechnology.io";
            var ReadyItemsList = new List<GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper>();
            if (string.IsNullOrEmpty(decreasePriceFilter.SearchValue))
            {
                decreasePriceFilter.SearchValue = null;
            }
            try
            {
                var ItemsList = dbContext.GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Result.FromSqlRaw("GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8", parameters: new object[] { decreasePriceFilter.DaysNo, decreasePriceFilter.SearchValue, decreasePriceFilter.Index, decreasePriceFilter.Value, decreasePriceFilter.Percentage, decreasePriceFilter.IsChecked, decreasePriceFilter.StoreName, decreasePriceFilter.MinPrice, decreasePriceFilter.MaxPrice }).ToList();
                foreach (var temp in ItemsList)
                {
                    DateTime EndDate = DateTime.Now;
                    DateTime CurrentDate = DateTime.Now;
                    var StartDAte = EndDate.Subtract(TimeSpan.FromDays(decreasePriceFilter.DaysNo));
                    if (temp.SoldDate > StartDAte && temp.SoldDate < CurrentDate)
                    {}
                    else
                    {
                        GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper tempObj = new GET_READY_LISTING_ITEMS_FOR_PRICE_CHANGE_Helper
                        {
                            SKU = temp.SKU,
                            UPC = temp.UPC,
                            ProductName = temp.Title,
                            Condition = temp.Condition,
                            Location = temp.Location,
                            UniqueID = temp.UniqueID,
                            Category = temp.Category,
                            CurrentPrice = temp.CurrentPrice,
                            ItemId = temp.ItemId,
                            StartDate = dbContext.EF_Active_Listings.FirstOrDefault(ef=>ef.ItemId == temp.ItemId)?.StartDate,
                            LastSoldDAte = temp.LastSoldDAte,
                            LastPriceChangeDate = temp.LastPriceChangeDate,
                            eBayUrl = "https://" + temp.eBayUrl,
                            WareHouseQuantity = (int)automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, (int?)temp.WareHouseQuantity, dbContext),
                            OfferId = temp.OfferId,
                            ActualWareHouseQuantity = temp.WareHouseQuantity,
                            EstimatedPrice = Convert.ToDouble(temp.EstimatedPrice),
                            PriceDifference = Convert.ToDouble(temp.PriceDifference),
                            StoreName = decreasePriceFilter.StoreName
                        };

                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(temp.Images);
                        if (imagesArray != null && imagesArray.Count > 0)
                        {
                            tempObj.ImagesList = new List<string>();
                            temp.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            foreach (var image in imagesArray)
                            {
                                tempObj.ImagesList.Add(baseUrl + image.EditedImageUrl);
                            }
                        }
                        tempObj.Images = temp.Images;
                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { temp.UPC }).ToList();
                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                        {
                            tempObj.CategoryId = UPCScraped_Data[0].EbayCategoryID;
                            ReadyItemsList.Add(tempObj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("DecreasePriceDAL/DecreasePriceList", ex.Message,false);
            }
            
            return ReadyItemsList;
        }
    }
}
