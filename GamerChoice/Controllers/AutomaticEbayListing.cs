using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetSellerListingResponse;

namespace Sku_scanning_app.Controllers
{
    [Route("api/AutomaticEbayListing")]
    [ApiController]
    public class AutomaticEbayListing : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;

        public static IHostingEnvironment _environment;
        public AutomaticEbayListing(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        ConstantHelpers constantHelpers = new ConstantHelpers();
        ActiveListingHelper ActiveListingHelper = new ActiveListingHelper();
        string APIName = "api/AutomaticEbayListing/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();

        [Route("OLDGetItemsReadyForListing")]
        [HttpGet]
        public object OLDGetItemsReadyForListing()
        {
            try
            {
                APIName = APIName + "OLDGetItemsReadyForListing";
                LogMessage = GetData;
                //string UPC = "";
                //var ItemsList = dbContext.UPCScrapedData.ToList();
                var ItemsList = dbContext.Logs.Where(x => x.TransactionType == "Scanned Product" || x.TransactionType == "Inventory Add").ToList();
                var ReadyItemsList = new List<Logs>();
                if (ItemsList != null && ItemsList.Count > 0)
                {
                    foreach (var Item in ItemsList)
                    {
                        bool? IsItemSpecificAdded = null;
                        string SKU;
                        // check if item is processed from restocking and NewLogId is assigned to SKU which means item is not in temp location 
                        var Restocking = dbContext.ReStockings.Where(x => x.LogsKey == Item.Id && x.NewLogId != null  /*x.UPC == Item.UPC && x.SKU == Item.SKU*/).FirstOrDefault();
                        if (Restocking != null)
                        {
                            SKU = Restocking.SKU;
                            // check if logs price exist for the SKU
                            var Price = dbContext.Pricing_DB.Where(x => x.SKU == Item.SKU).OrderByDescending(x => x.Id).FirstOrDefault();
                            if (Price != null && Price.FinalPrice != null)
                            {
                                // check if images exist for the SKU
                                var SkuPictures = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU && x.Images != null).FirstOrDefault();
                                if (SkuPictures != null)
                                {
                                    // check if dimension(Sku packing info) exist for the SKU
                                    var SkuDimensions = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SKU).FirstOrDefault();
                                    if (SkuDimensions != null)
                                    {
                                        var UPCScrapedData = dbContext.UPCScrapedData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                        // check if category specific exists for the category of this UPC
                                        var categorySpecifics = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == UPCScrapedData.CategoryID).FirstOrDefault();

                                        if (categorySpecifics != null && categorySpecifics.Fields != null)
                                        {
                                            //var CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecificUsageConstaintValues>>(categorySpecifics.Fields);
                                            var CategorySpecificUsageConstaintValuesList = new List<CategorySpecificUsageConstaintValues>();
                                            try
                                            {
                                                List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                                //var tempValuesList = new List<string>();
                                                if (categorySpecifics.Fields.Contains("+++") == true || categorySpecifics.Fields.Contains("---") == true)
                                                {
                                                    var FieldsList = categorySpecifics.Fields.Split("+++");
                                                    if (FieldsList != null && FieldsList.Length > 0)
                                                    {
                                                        var CategorySpecificUsageConstaintValuesObj = new CategorySpecificUsageConstaintValues();
                                                        var ValuesList = FieldsList[0].Split(";");
                                                        if (ValuesList != null && ValuesList.Length > 0)
                                                        {
                                                            CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                            CategorySpecificUsageConstaintValuesObj.NameList = new List<string>();
                                                            foreach (var value in ValuesList)
                                                            {
                                                                //tempValuesList.Add(value);
                                                                CategorySpecificUsageConstaintValuesObj.NameList.Add(value);
                                                            }
                                                            CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecificUsageConstaintValues>>(categorySpecifics.Fields);
                                                    //if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                                    //{
                                                    //    foreach (var CategorySpecificUsageConstaintValuesObj in CategorySpecificUsageConstaintValuesList)
                                                    //    {
                                                    //        if (CategorySpecificUsageConstaintValuesObj.NameList != null && CategorySpecificUsageConstaintValuesObj.NameList.Count > 0)
                                                    //        {
                                                    //            foreach (var value in CategorySpecificUsageConstaintValuesObj.NameList)
                                                    //            {
                                                    //                tempValuesList.Add(value);
                                                    //            }
                                                    //        }
                                                    //    }
                                                    //}
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                CategorySpecificUsageConstaintValuesList = null;
                                            }
                                            // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                            var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                            if (UPCFieldsData != null && UPCFieldsData.FieldValues != null)
                                            {
                                                var UPCFieldsDataList = new List<ItemSpecifics>();
                                                try
                                                {
                                                    UPCFieldsDataList = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData.FieldValues);
                                                }
                                                catch (Exception ex)
                                                {
                                                    UPCFieldsDataList = null;
                                                }
                                                if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                                {
                                                    // get the only required item specifics from the list 
                                                    var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                                    if (RequiredConstraintItemsObj != null)
                                                    {
                                                        foreach (var Name in RequiredConstraintItemsObj.NameList)
                                                        {
                                                            // check for every required field if data exists in UPC fields 
                                                            var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name && x.Value != null).FirstOrDefault();
                                                            if (UpcFiledData == null)
                                                            {
                                                                IsItemSpecificAdded = false;
                                                                goto OutOfLoop;
                                                            }
                                                        }
                                                    OutOfLoop:
                                                        if (IsItemSpecificAdded != false)
                                                        {
                                                            IsItemSpecificAdded = true;
                                                            ReadyItemsList.Add(Item);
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
                return ReadyItemsList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("OLDGetItemsMissingDetailsForListing")]
        [HttpGet]
        public object OLDGetItemsMissingDetailsForListing2(int pageNumber, int pageSize, bool? InTempLocation, bool? PriceAdded, bool? PicturesAdded, bool? DimensionsAdded, bool? CategorySpecificsAdded, bool? ItemSpecificsAdded)
        {
            try
            {
                APIName = APIName + "OLDGetItemsMissingDetailsForListing2";
                LogMessage = GetData;
                //string UPC = "";
                //var ItemsList = dbContext.UPCScrapedData.ToList();
                var ItemsList = dbContext.Logs.Where(x => x.TransactionType == "Scanned Product").Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();
                var MissingItemsList = new List<MissingItemDetails>();
                if (ItemsList != null && ItemsList.Count > 0)
                {
                    foreach (var Item in ItemsList)
                    {
                        var MissingItemObj = new MissingItemDetails();
                        //var logsData = dbContext.Logs.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                        //string SKU = logsData != null ? logsData.SKU : "";
                        bool IsInTempLocation = true, IsPriceAdded = false, IsSkuPictureAdded = false, IsDimensionsAdded = false, IsCategorySpecificAdded = false, IsItemSpecificAdded = false;
                        // check if item is processed from restocking and NewLogId is assigned to SKU which means item is not in temp location 
                        var Restocking = dbContext.ReStockings.Where(x => x.LogsKey == Item.Id && x.NewLogId != null  /*x.UPC == Item.UPC && x.SKU == Item.SKU*/).FirstOrDefault();
                        if (Restocking != null)
                        {
                            IsInTempLocation = false;
                        }
                        // check if logs price exist for the SKU
                        var Price = dbContext.Pricing_DB.Where(x => x.SKU == Item.SKU).OrderByDescending(x => x.Id).FirstOrDefault();
                        if (Price != null && Price.FinalPrice != null)
                        {
                            IsPriceAdded = true;
                        }
                        // check if images exist for the SKU
                        var SkuPictures = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == Item.SKU && x.Images != null).FirstOrDefault();
                        if (SkuPictures != null)
                        {
                            IsSkuPictureAdded = true;
                        }
                        // check if dimension(Sku packing info) exist for the SKU
                        var SkuDimensions = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == Item.SKU).FirstOrDefault();
                        if (SkuDimensions != null)
                        {
                            IsDimensionsAdded = true;
                        }
                        var UPCScrapedData = dbContext.UPCScrapedData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                        if (UPCScrapedData != null)
                        {
                            MissingItemObj.CategoryID = UPCScrapedData.CategoryID;
                            // check if category specific exists for the category of this UPC
                            var categorySpecifics = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == UPCScrapedData.CategoryID).FirstOrDefault();
                            if (categorySpecifics != null && categorySpecifics.Fields != null)
                            {
                                IsCategorySpecificAdded = true;
                                var CategorySpecificUsageConstaintValuesList = new List<CategorySpecificUsageConstaintValues>();
                                try
                                {
                                    List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                    //var tempValuesList = new List<string>();
                                    if (categorySpecifics.Fields.Contains("+++") == true || categorySpecifics.Fields.Contains("---") == true)
                                    {
                                        var FieldsList = categorySpecifics.Fields.Split("+++");
                                        if (FieldsList != null && FieldsList.Length > 0)
                                        {
                                            var CategorySpecificUsageConstaintValuesObj = new CategorySpecificUsageConstaintValues();
                                            var ValuesList = FieldsList[0].Split(";");
                                            if (ValuesList != null && ValuesList.Length > 0)
                                            {
                                                CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                CategorySpecificUsageConstaintValuesObj.NameList = new List<string>();
                                                foreach (var value in ValuesList)
                                                {
                                                    //tempValuesList.Add(value);
                                                    CategorySpecificUsageConstaintValuesObj.NameList.Add(value);
                                                }
                                                CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecificUsageConstaintValues>>(categorySpecifics.Fields);

                                    }
                                }
                                catch (Exception ex)
                                {
                                    CategorySpecificUsageConstaintValuesList = null;
                                }
                                // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                var UPCFieldsDataList = new List<ItemSpecifics>();
                                try
                                {
                                    if (UPCFieldsData != null && UPCFieldsData.FieldValues != null)
                                    {
                                        UPCFieldsDataList = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData.FieldValues);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    UPCFieldsDataList = null;
                                }
                                if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                {
                                    // get the only required item specifics from the list 
                                    var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                    if (RequiredConstraintItemsObj != null)
                                    {
                                        bool? temp = null;
                                        foreach (var Name in RequiredConstraintItemsObj.NameList)
                                        {
                                            // check for every required field if data exists in UPC fields 
                                            var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name && x.Value != null).FirstOrDefault();
                                            if (UpcFiledData == null)
                                            {
                                                temp = false;
                                                goto OutOfLoop;
                                            }
                                        }
                                    OutOfLoop:
                                        if (temp != false)
                                        {
                                            IsItemSpecificAdded = true;
                                        }
                                    }
                                }
                            }
                        }
                        if (IsInTempLocation != true || IsPriceAdded != true || IsSkuPictureAdded != true || IsDimensionsAdded != true || IsCategorySpecificAdded != true || IsItemSpecificAdded != true)
                        {
                            MissingItemObj.IsInTempLocation = IsInTempLocation;
                            MissingItemObj.IsPriceAdded = IsPriceAdded;
                            MissingItemObj.IsSkuPictureAdded = IsSkuPictureAdded;
                            MissingItemObj.IsDimensionsAdded = IsDimensionsAdded;
                            MissingItemObj.IsCategorySpecificAdded = IsCategorySpecificAdded;
                            MissingItemObj.IsItemSpecificAdded = IsItemSpecificAdded;
                            MissingItemObj.LogsData = Item;
                            MissingItemsList.Add(MissingItemObj);
                        }
                    }
                    MissingItemsList.Where(x => x.IsSkuPictureAdded == (PicturesAdded ?? x.IsSkuPictureAdded)
                                               && x.IsPriceAdded == (PriceAdded ?? x.IsPriceAdded)
                                               && x.IsDimensionsAdded == (DimensionsAdded ?? x.IsDimensionsAdded)
                                               && x.IsCategorySpecificAdded == (CategorySpecificsAdded ?? x.IsCategorySpecificAdded)
                                               && x.IsItemSpecificAdded == (ItemSpecificsAdded ?? x.IsItemSpecificAdded)
                                               && x.IsInTempLocation == (InTempLocation ?? x.IsInTempLocation)
                                               );
                }
                return MissingItemsList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("GetItemsMissingDetailsForListing")]
        [HttpGet]
        public object GetItemsMissingDetailsForListing(long? LogId, bool? InTempLocation, bool? PriceAdded, bool? PicturesAdded, bool? DimensionsAdded, bool? CategorySpecificsAdded, bool? ItemSpecificsAdded)
        {
            try
            {
                APIName = APIName + "GetItemsMissingDetailsForListing";
                LogMessage = GetData;
                int pageNumber = 0;
                int pageSize = 10;
                //string UPC = "";
                //var ItemsList = dbContext.UPCScrapedData.ToList();
                var MissingItemsList = new List<MissingItemDetails>();

                do
                {
                    pageNumber++;
                    var ItemsList = dbContext.MissingDetailsLogs.FromSqlRaw("GET_MISSING_DETAILS_LOGS_FOR_LISTING @p0,@p1,@p2", parameters: new object[] { pageNumber, pageSize, LogId }).ToList();

                    if (ItemsList != null && ItemsList.Count > 0)
                    {
                        foreach (var Item in ItemsList)
                        {
                            var MissingItemObj = new MissingItemDetails();
                            bool IsCategorySpecificAdded = false, IsItemSpecificAdded = false;
                            MissingItemObj.IsInTempLocation = Item.LogsKey == null ? true : false;
                            MissingItemObj.IsPriceAdded = Item.PricingId == null ? false : true;
                            MissingItemObj.IsSkuPictureAdded = Item.PictureId == null ? false : true;
                            MissingItemObj.IsDimensionsAdded = Item.dimensionId == null ? false : true;
                            var UPCScrapedData = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { Item.UPC }).ToList();

                            if (UPCScrapedData != null && UPCScrapedData.Count > 0 && UPCScrapedData[0] != null)
                            {
                                MissingItemObj.CategoryID = UPCScrapedData[0].EbayCategoryID;
                                // check if category specific exists for the category of this UPC
                                //var categorySpecifics = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == UPCScrapedData.CategoryID).FirstOrDefault();
                                var categorySpecifics = UPCScrapedData[0].CategorySpecifics;
                                if (categorySpecifics != null)
                                {
                                    IsCategorySpecificAdded = true;
                                    var CategorySpecificUsageConstaintValuesList = new List<CategorySpecificUsageConstaintValues>();
                                    try
                                    {
                                        List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                        //var tempValuesList = new List<string>();
                                        if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                        {
                                            var FieldsList = categorySpecifics.Split("+++");
                                            if (FieldsList != null && FieldsList.Length > 0)
                                            {
                                                var CategorySpecificUsageConstaintValuesObj = new CategorySpecificUsageConstaintValues();
                                                var ValuesList = FieldsList[0].Split(";");
                                                if (ValuesList != null && ValuesList.Length > 0)
                                                {
                                                    CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                    CategorySpecificUsageConstaintValuesObj.NameList = new List<string>();
                                                    foreach (var value in ValuesList)
                                                    {
                                                        //tempValuesList.Add(value);
                                                        CategorySpecificUsageConstaintValuesObj.NameList.Add(value);
                                                    }
                                                    CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecificUsageConstaintValues>>(categorySpecifics);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        CategorySpecificUsageConstaintValuesList = null;
                                    }
                                    // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                    //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                    var UPCFieldsData = UPCScrapedData[0].ItemSpecifics;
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
                                    if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                    {
                                        // get the only required item specifics from the list 
                                        var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                        if (RequiredConstraintItemsObj != null)
                                        {
                                            bool? temp = null;
                                            foreach (var Name in RequiredConstraintItemsObj.NameList)
                                            {
                                                // check for every required field if data exists in UPC fields 
                                                var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name && x.Value != null).FirstOrDefault();
                                                if (UpcFiledData == null)
                                                {
                                                    temp = false;
                                                    goto OutOfLoop;
                                                }
                                            }
                                        OutOfLoop:
                                            if (temp != false)
                                            {
                                                IsItemSpecificAdded = true;
                                            }
                                        }
                                    }
                                }
                            }
                            MissingItemObj.IsItemSpecificAdded = IsItemSpecificAdded;
                            MissingItemObj.IsCategorySpecificAdded = IsCategorySpecificAdded;
                            if (MissingItemObj.IsInTempLocation == true || MissingItemObj.IsPriceAdded != true || MissingItemObj.IsSkuPictureAdded != true || MissingItemObj.IsDimensionsAdded != true || MissingItemObj.IsCategorySpecificAdded != true || MissingItemObj.IsItemSpecificAdded != true)
                            {
                                Logs log = new Logs();
                                log.Id = Item.LogId;
                                log.UPC = Item.UPC;
                                log.SKU = Item.SKU;
                                log.Condition = Item.Condition;
                                log.UniqueID = Item.UniqueID;
                                log.ProductName = Item.ProductName;
                                log.Category = Item.Category;
                                MissingItemObj.LogsData = log;
                                MissingItemsList.Add(MissingItemObj);
                            }
                        }
                        MissingItemsList = MissingItemsList.Where(x => x.IsSkuPictureAdded == (PicturesAdded ?? x.IsSkuPictureAdded)
                                                   && x.IsPriceAdded == (PriceAdded ?? x.IsPriceAdded)
                                                   && x.IsDimensionsAdded == (DimensionsAdded ?? x.IsDimensionsAdded)
                                                   && x.IsCategorySpecificAdded == (CategorySpecificsAdded ?? x.IsCategorySpecificAdded)
                                                   && x.IsItemSpecificAdded == (ItemSpecificsAdded ?? x.IsItemSpecificAdded)
                                                   && x.IsInTempLocation == (InTempLocation ?? x.IsInTempLocation)
                                                   ).ToList();
                    }
                    else
                    {
                        return MissingItemsList;
                    }

                } while (MissingItemsList != null && MissingItemsList.Count < pageSize);
                return MissingItemsList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetItemsReadyForListing")]
        [HttpGet]
        public object GetItemsReadyForListing(long? LogId)
        {
            try
            {
                APIName = APIName + "GetItemsReadyForListing";
                LogMessage = GetData;
                int pageNumber = 1;
                int pageSize = 10;
                var ReadyItemsList = new List<Logs>();
                //string UPC = ""; 
                do
                {
                    var ItemsList = dbContext.MissingDetailsLogs.FromSqlRaw("GET_READY_LOGS_FOR_LISTING @p0,@p1,@p2", parameters: new object[] { pageNumber, pageSize, LogId }).ToList();
                    if (ItemsList != null && ItemsList.Count > 0)
                    {
                        foreach (var Item in ItemsList)
                        {
                            bool? IsItemSpecificAdded = null;
                            string SKU;

                            var UPCScrapedData = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { Item.UPC }).ToList();

                            if (UPCScrapedData != null && UPCScrapedData.Count > 0 && UPCScrapedData[0] != null)
                            {
                                // check if category specific exists for the category of this UPC
                                //var categorySpecifics = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == UPCScrapedData.CategoryID).FirstOrDefault();
                                var categorySpecifics = UPCScrapedData[0].CategorySpecifics;
                                if (categorySpecifics != null)
                                {
                                    var CategorySpecificUsageConstaintValuesList = new List<CategorySpecificUsageConstaintValues>();
                                    try
                                    {
                                        List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                        //var tempValuesList = new List<string>();
                                        if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                        {
                                            var FieldsList = categorySpecifics.Split("+++");
                                            if (FieldsList != null && FieldsList.Length > 0)
                                            {
                                                var CategorySpecificUsageConstaintValuesObj = new CategorySpecificUsageConstaintValues();
                                                var ValuesList = FieldsList[0].Split(";");
                                                if (ValuesList != null && ValuesList.Length > 0)
                                                {
                                                    CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                    CategorySpecificUsageConstaintValuesObj.NameList = new List<string>();
                                                    foreach (var value in ValuesList)
                                                    {
                                                        //tempValuesList.Add(value);
                                                        CategorySpecificUsageConstaintValuesObj.NameList.Add(value);
                                                    }
                                                    CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecificUsageConstaintValues>>(categorySpecifics);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        CategorySpecificUsageConstaintValuesList = null;
                                    }
                                    // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                    //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                    var UPCFieldsData = UPCScrapedData[0].ItemSpecifics;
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
                                    if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                    {
                                        // get the only required item specifics from the list 
                                        var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                        if (RequiredConstraintItemsObj != null)
                                        {
                                            bool? temp = null;
                                            foreach (var Name in RequiredConstraintItemsObj.NameList)
                                            {
                                                // check for every required field if data exists in UPC fields 
                                                var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name && x.Value != null).FirstOrDefault();
                                                if (UpcFiledData == null)
                                                {
                                                    temp = false;
                                                    goto OutOfLoop;
                                                }
                                            }
                                        OutOfLoop:
                                            if (temp != false)
                                            {
                                                Logs log = new Logs();
                                                log.Id = Item.LogId;
                                                log.UPC = Item.UPC;
                                                log.SKU = Item.SKU;
                                                log.Condition = Item.Condition;
                                                log.UniqueID = Item.UniqueID;
                                                log.ProductName = Item.ProductName;
                                                log.Category = Item.Category;
                                                ReadyItemsList.Add(log);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        return ReadyItemsList;
                    }
                } while (ReadyItemsList.Count < pageSize);
                return ReadyItemsList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
