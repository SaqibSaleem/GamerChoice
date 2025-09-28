using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using Sku_scanning_app.Models.Helpers.EbayMappingHelper;
using Sku_scanning_app.Models.Helpers.WebScrappingHelpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Claims;
using static Sku_scanning_app.Controllers.WebScrapping;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Models.DAL
{
    public class ReadyItemsListingDAL
    {
        double priceAverageUsed = 0.00;

        protected double priceLowerBound = 0;
        protected double priceUpperBound = 0;

        protected double priceAverage = 0;
        protected double priceLowerBound1 = 0;
        protected double priceUpperBound1 = 0;

        protected double priceAverage1 = 0;
        //New
        protected double priceAverageNew = 0;
        protected double priceLowerBoundNew = double.MinValue;
        protected double priceUpperBoundNew = double.MaxValue;
        // Used
        protected double priceLowerBoundUsed = double.MinValue;
        protected double priceUpperBoundUsed = double.MaxValue;
        // New (Other)
        protected double priceAverageNewOther = 0;
        protected double priceLowerBoundNewOther = 0;
        protected double priceUpperBoundNewOther = 0;
        // Brand New
        protected double priceAverageBrandNew = 0;
        protected double priceLowerBoundBrandNew = 0;
        protected double priceUpperBoundBrandNew = 0;
        // Pre-Owned

        protected double priceAveragePreOwned = 0;
        protected double priceLowerBoundPreOwned = 0;
        protected double priceUpperBoundPreOwned = 0;

        // Refurbished
        protected double priceAverageRefurbished = 0;
        protected double priceLowerBoundRefurbished = 0;
        protected double priceUpperBoundRefurbished = 0;

        // OpenBox
        protected double priceAverageOpenBox = 0;
        protected double priceLowerBoundOpenBox = 0;
        protected double priceUpperBoundOpenBox = 0;


        // PartsOnly
        protected double priceAveragePart = 0;
        protected double priceLowerBoundPart = 0;
        protected double priceUpperBoundPart = 0;

        static Stack<string> upcStack = new Stack<string>();

        public List<GET_READY_LOGS_FOR_LISTING_Helper> ReadyItemsList(ApplicationDbContext dbContext, string SKU, bool? IsMissingPriceItems, string Store, bool? MostSelling, bool ShowExcluded = false)
        {
            string baseUrl = ConstantHelpers.BaseUrl;
            AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
            baseUrl = "https://idreamtechnology.io";
            var ReadyItemsList = new List<GET_READY_LOGS_FOR_LISTING_Helper>();
            var ItemsList = new List<GET_READY_LOGS_FOR_LISTING_Result>();

            CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
            if (IsMissingPriceItems == true)
            {
                try
                {
                    bool check = false;
                    var ItemsList1 = new List<GET_READY_LOGS_FOR_LISTING_Result>();

                    //ItemsList = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_READY_LOGS_FOR_LISTING @p0,@p1,@p2,@p3", parameters: new object[] { SKU, Store, MostSelling, ShowExcluded }).ToList();
                    ItemsList1 = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_READY_LOGS_FOR_LISTING_EXCEPT_PRICING @p0,@p1", parameters: new object[] { SKU, Store }).ToList();
                    var exludedlist = dbContext.ExcludedReadyItems.Where(a => a.SKU != null).Select(y => y.SKU).ToList();
                    foreach (var item in ItemsList1)
                    {
                        var result = exludedlist.Where(x => x == item.SKU).FirstOrDefault();
                        if (result == null)
                        {
                            ItemsList.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                }
                foreach (var temp in ItemsList)
                {
                    try
                    {
                        int requiredReCall = 0;
                        GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper
                        {
                            LogId = temp.LogId,
                            SKU = temp.SKU,
                            UPC = temp.UPC,
                            ProductName = temp.ProductName,
                            Condition = temp.Condition,
                            Location = temp.Location,
                            UniqueID = temp.UniqueID,
                            Category = temp.Category,
                            FinalPrice = temp.FinalPrice,
                            WareHouseQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, (int?)temp.WareHouseQuantity, dbContext),
                            skuPackageDepth = temp.skuPackageDepth,
                            skuPackageLength = temp.skuPackageLength,
                            SkuPackageType = temp.SkuPackageType,
                            SkuPackageWidth = temp.SkuPackageWidth,
                            SkuShippingProfile = temp.SkuShippingProfile,
                            SkuWeightMajor = temp.SkuWeightMajor,
                            SkuWeightMinor = temp.SkuWeightMinor,
                            SkuWeightUnit = temp.SkuWeightUnit,
                            ActualWareHouseQuantity = temp.WareHouseQuantity,
                            StoreName = temp.Store

                        };

                        string SplitUPC = temp.UPC;
                        string SplittedUPC = null;
                        if (SplitUPC.Contains("|"))
                        {
                            SplittedUPC = SplitUPC.Split("|")[0];
                        }
                        else
                        {
                            SplittedUPC = SplitUPC;
                        }
                        tempObj.Images = temp.Images;
                    CallAfterGetCategorySpecifics:
                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { temp.UPC }).ToList();
                        ReadyItemsList.Add(tempObj);
                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                        {
                            var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                            tempObj.CategoryId = UPCScraped_Data[0].EbayCategoryID;
                            if (categorySpecifics != null)
                            {
                                var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                                try
                                {
                                    List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                    if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                    {
                                        var FieldsList = categorySpecifics.Split("+++");
                                        if (FieldsList != null && FieldsList.Length > 0)
                                        {
                                            var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                            var ValuesList = FieldsList[0].Split(";");
                                            if (ValuesList != null && ValuesList.Length > 0)
                                            {
                                                CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                                foreach (var value in ValuesList)
                                                {
                                                    CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                                    categorySpecifics_Visbility.Name = value;
                                                    categorySpecifics_Visbility.IsVisible = true;
                                                    CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                                }
                                                CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    CategorySpecificUsageConstaintValuesList = null;
                                }
                                // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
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
                                if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                {
                                    // get the only required item specifics from the list 
                                    var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                    if (RequiredConstraintItemsObj != null)
                                    {
                                        bool? isTrue = null;
                                        foreach (var Name in RequiredConstraintItemsObj.NameList)
                                        {
                                            if (!string.IsNullOrEmpty(Name.Name))
                                            {
                                                // check for every required field if data exists in UPC fields 
                                                var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && !string.IsNullOrEmpty(x.Value)).FirstOrDefault();
                                                if (UpcFiledData == null)
                                                {
                                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                                    tempObj.CategoryId = a.CategoryId;
                                                    tempObj.Specifics = a.Specifics;
                                                    tempObj.SpecificsJson = a.SpecificsJson;
                                                    ReadyItemsList.Add(tempObj);
                                                    isTrue = false;
                                                }
                                            }
                                        }

                                        if (isTrue != false)
                                        {
                                            ItemSpecs itemSpecs = new ItemSpecs();
                                            List<NameValueList> list = new List<NameValueList>();
                                            string specs = "<ItemSpecifics>";
                                            if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                            {
                                                bool isUPC = false;
                                                foreach (var field in UPCFieldsDataList)
                                                {
                                                    if ("UPC" == field.Name)
                                                    {
                                                        isUPC = true;
                                                    }
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>" + field.Name + "</Name>";
                                                    specs += "<Value>" + field.Value + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                                if (isUPC == false)
                                                {
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>UPC</Name>";
                                                    specs += "<Value>" + tempObj.UPC + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                            }

                                            specs += "</ItemSpecifics>";
                                            tempObj.Specifics = specs;
                                            tempObj.SpecificsJson = System.Text.Json.JsonSerializer.Serialize(UPCFieldsDataList);
                                            ReadyItemsList.Add(tempObj);
                                        }
                                    }
                                    else
                                    {
                                        if (requiredReCall < 2)
                                        {
                                            requiredReCall++;
                                            int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                            var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                            goto CallAfterGetCategorySpecifics;
                                        }
                                    }
                                }
                                else
                                {
                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                    tempObj.CategoryId = a.CategoryId;
                                    tempObj.Specifics = a.Specifics;
                                    tempObj.SpecificsJson = a.SpecificsJson;
                                    ReadyItemsList.Add(tempObj);
                                }
                            }
                            else
                            {
                                if (requiredReCall < 2)
                                {
                                    requiredReCall++;
                                    int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                    var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                    goto CallAfterGetCategorySpecifics;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                    }

                }
                return ReadyItemsList;
            }
            else
            {
                try
                {
                    ItemsList = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_READY_LOGS_FOR_LISTING @p0,@p1,@p2,@p3", parameters: new object[] { SKU, Store, MostSelling, ShowExcluded }).ToList();
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                }
                foreach (var temp in ItemsList)
                {
                    try
                    {
                        int requiredReCall = 0;
                        GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper
                        {
                            LogId = temp.LogId,
                            SKU = temp.SKU,
                            UPC = temp.UPC,
                            ProductName = temp.ProductName,
                            Condition = temp.Condition,
                            Location = temp.Location,
                            UniqueID = temp.UniqueID,
                            Category = temp.Category,
                            FinalPrice = temp.FinalPrice,
                            WareHouseQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, (int?)temp.WareHouseQuantity, dbContext),
                            skuPackageDepth = temp.skuPackageDepth,
                            skuPackageLength = temp.skuPackageLength,
                            SkuPackageType = temp.SkuPackageType,
                            SkuPackageWidth = temp.SkuPackageWidth,
                            SkuShippingProfile = temp.SkuShippingProfile,
                            SkuWeightMajor = temp.SkuWeightMajor,
                            SkuWeightMinor = temp.SkuWeightMinor,
                            SkuWeightUnit = temp.SkuWeightUnit,
                            ActualWareHouseQuantity = temp.WareHouseQuantity,
                            StoreName = temp.Store
                        };

                        string SplitUPC = temp.UPC;
                        string SplittedUPC = null;
                        if (SplitUPC.Contains("|"))
                        {
                            SplittedUPC = SplitUPC.Split("|")[0];
                        }
                        else
                        {
                            SplittedUPC = SplitUPC;
                        }
                        tempObj.Images = temp.Images;
                        CallAfterGetCategorySpecifics:
                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { temp.UPC }).ToList();

                        ReadyItemsList.Add(tempObj);

                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                        {
                            var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                            tempObj.CategoryId = UPCScraped_Data[0].EbayCategoryID;
                            if (categorySpecifics != null)
                            {
                                var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                                try
                                {
                                    List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                    if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                    {
                                        var FieldsList = categorySpecifics.Split("+++");
                                        if (FieldsList != null && FieldsList.Length > 0)
                                        {
                                            var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                            var ValuesList = FieldsList[0].Split(";");
                                            if (ValuesList != null && ValuesList.Length > 0)
                                            {
                                                CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                                foreach (var value in ValuesList)
                                                {
                                                    CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                                    categorySpecifics_Visbility.Name = value;
                                                    categorySpecifics_Visbility.IsVisible = true;
                                                    CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                                }
                                                CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    CategorySpecificUsageConstaintValuesList = null;
                                }
                                // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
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
                                if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                {
                                    // get the only required item specifics from the list 
                                    var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                    if (RequiredConstraintItemsObj != null)
                                    {
                                        bool? isTrue = null;
                                        foreach (var Name in RequiredConstraintItemsObj.NameList)
                                        {
                                            if (!string.IsNullOrEmpty(Name.Name))
                                            {
                                                // check for every required field if data exists in UPC fields 
                                                var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && !string.IsNullOrEmpty(x.Value)).FirstOrDefault();
                                                if (UpcFiledData == null)
                                                {
                                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                                    tempObj.CategoryId = a.CategoryId;
                                                    tempObj.Specifics = a.Specifics;
                                                    tempObj.SpecificsJson = a.SpecificsJson;
                                                    ReadyItemsList.Add(tempObj);
                                                    isTrue = false;
                                                }
                                            }
                                        }

                                        if (isTrue != false)
                                        {
                                            ItemSpecs itemSpecs = new ItemSpecs();
                                            List<NameValueList> list = new List<NameValueList>();
                                            string specs = "<ItemSpecifics>";
                                            if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                            {
                                                bool isUPC = false;
                                                foreach (var field in UPCFieldsDataList)
                                                {
                                                    if ("UPC" == field.Name)
                                                    {
                                                        isUPC = true;
                                                    }
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>" + field.Name + "</Name>";
                                                    specs += "<Value>" + field.Value + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                                if (isUPC == false)
                                                {
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>UPC</Name>";
                                                    specs += "<Value>" + tempObj.UPC + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                            }

                                            specs += "</ItemSpecifics>";
                                            tempObj.Specifics = specs;
                                            tempObj.SpecificsJson = System.Text.Json.JsonSerializer.Serialize(UPCFieldsDataList);
                                            ReadyItemsList.Add(tempObj);
                                        }
                                    }
                                    else
                                    {
                                        if (requiredReCall < 2)
                                        {
                                            requiredReCall++;
                                            int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                            var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                            goto CallAfterGetCategorySpecifics;
                                        }
                                    }
                                }
                                else
                                {
                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                    tempObj.CategoryId = a.CategoryId;
                                    tempObj.Specifics = a.Specifics;
                                    tempObj.SpecificsJson = a.SpecificsJson;
                                    ReadyItemsList.Add(tempObj);
                                }
                            }
                            else
                            {
                                if (requiredReCall < 2)
                                {
                                    requiredReCall++;
                                    int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                    var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                    goto CallAfterGetCategorySpecifics;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                    }
                }
                return ReadyItemsList;
            }
        }


        #region Get Average Price From Scraped Data

        public MarketStatics CalculateMarketStaticsMinMaxAver(ApplicationDbContext dbContext, string upc, string UserId, bool outliersShouldApply = false,
            bool showExcluded = false, string condition = "All", int? selectedSelect = null,
            int scrapingMod = 1, string startDate = null, string endDate = null, double LowerBound = 50, double UpperBound = 50, bool WithShipping = true)
        {
            MarketStatics market = new MarketStatics();
            var maxMarketLow = 0.00;
            var maxMarketHigh = 0.00;
            var categsires = new CategorySpecifics();
            try
            {
                var productsList = new List<ScrappedProductDetail>();
                var NewproductsList = new List<ScrappedProductDetail>();

                if (scrapingMod == 1)
                {
                    //productsList = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc && !x.TotalPrice.Contains("to")).ToList();
                    productsList = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                    if(productsList.Count ==  0) 
                    {
                        productsList = GetScrappedListOfProducts(dbContext, upc);
                    }
                    var productsList12 = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();

                    ///baker
                    UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                    categsires = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();
                    var listofnegativewordsgeneral = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == "general").ToList();
                    var listofnegativewordscategory = new List<NegativeWordScrapData>();
                    if (categsires == null)
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == obj.Category).ToList();
                    }
                    else
                    {
                        listofnegativewordscategory = dbContext.NegativeWordScrapData.Where(x => x.TypeOfWord == categsires.InternalCategory).ToList();
                    }



                    foreach (var negwordg in listofnegativewordsgeneral)
                    {
                        var negtive = negwordg.NegativeWord.ToLower();

                        foreach (var item in productsList.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtive);
                            if (ok)
                            {
                                productsList.Remove(item);

                            }
                        }
                    }

                    foreach (var negwordgi in listofnegativewordscategory)
                    {
                        var negtolower = negwordgi.NegativeWord.ToLower();

                        foreach (var item in productsList.ToList())
                        {
                            var ok = item.Title.ToLower().Contains(negtolower);
                            if (ok)
                            {
                                productsList.Remove(item);

                            }
                        }
                    }
                    if (!(productsList.Count > 0))
                    {
                        productsList = productsList12;
                    }

                    ///baker
                }
                 var productsListAll = new List<ScrappedProductDetail>();

                 

                List<ScrappedProductDetail> productsListVaildTotalPrices = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> productsListVaildShippingPrices = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> _new, _used, brandNew, openBox, refurbished, preowned, parts, newOther = new List<ScrappedProductDetail>();
                bool isConditionFilterApplied = false;
            
                string ebayURL = "";
                
                 

                if (outliersShouldApply)
                {
                    productsList = ApplyOutlier(dbContext, productsList, UserId, LowerBound, UpperBound, showExcluded, WithShipping);
                    //baker
                    if (productsList.Count == 0)
                    {
                    }
                    else
                    {
                    }
                    //baker
                }
                else
                {
                    var NewList = NotApplyOutliers(dbContext, productsList, UserId, LowerBound, UpperBound, showExcluded, WithShipping);
                }
                
                if (productsList.Count > 0)
                {
                    if (WithShipping)
                    {
                        maxMarketLow = Math.Round(productsList.Min(x => Convert.ToDouble(x.TotalPrice.Replace("$", ""))), 2);
                        maxMarketHigh = Math.Round(productsList.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                    }
                    else
                    {
                        maxMarketLow = Math.Round(productsList.Min(x => Convert.ToDouble(x.Price.Replace("$", ""))), 2);
                        maxMarketHigh = Math.Round(productsList.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }

                    foreach (var item in productsList)
                    {

                        if (scrapingMod == 1)
                        {
                            if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to") && !string.IsNullOrEmpty(item.SoldDate))
                            {
                                productsListVaildTotalPrices.Add(item);
                            }
                        }
                        else
                        {
                            if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            {
                                productsListVaildTotalPrices.Add(item);
                            }
                        }

                    }
                    foreach (var item in productsList)
                    {
                        if (item.ShippingPrice.Contains('$'))
                        {
                            item.ShippingPrice = item.ShippingPrice.Remove(0, 1);
                            productsListVaildShippingPrices.Add(item);
                        }
                    }
                }
       
                List<string> errorcheckk = new List<string>();
                if (selectedSelect == 2)
                {

                    brandNew = productsListVaildTotalPrices.Where(x => (x.Condition == "Brand New" && x.Upc == upc)).ToList();
                    openBox = productsListVaildTotalPrices.Where(x => (x.Condition == "Open Box" && x.Upc == upc)).ToList();
                    refurbished = productsListVaildTotalPrices.Where(x => (x.Condition == "Refurbished" && x.Upc == upc)).ToList();
                    preowned = productsListVaildTotalPrices.Where(x => (x.Condition == "Pre-Owned" && x.Upc == upc)).ToList();
                    parts = productsListVaildTotalPrices.Where(x => (x.Condition == "Parts Only" && x.Upc == upc)).ToList();
                    newOther = productsListVaildTotalPrices.Where(x => (x.Condition == "New (Other)" && x.Upc == upc)).ToList();
                    newOther = productsListVaildTotalPrices.Where(x => (x.Condition == "New" && x.Upc == upc)).ToList();
                    newOther = productsListVaildTotalPrices.Where(x => (x.Condition == "Used" && x.Upc == upc)).ToList();
                    market.HigherPrice_New = brandNew.Count > 0 ? brandNew.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_New = brandNew.Count > 0 ? brandNew.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_New = ((double.Parse(market.HigherPrice_New.Split("$")[1]) + double.Parse(market.LowerPrice_New.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_New = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_New));
                    market.HigherPrice_NewOther = newOther.Count > 0 ? newOther.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_NewOther = newOther.Count > 0 ? newOther.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_NewOther = ((double.Parse(market.HigherPrice_NewOther.Split("$")[1]) + double.Parse(market.LowerPrice_NewOther.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_NewOther = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_NewOther));
                    market.HigherPrice_OpenBox = openBox.Count > 0 ? openBox.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_OpenBox = openBox.Count > 0 ? openBox.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_OpenBox = ((double.Parse(market.HigherPrice_OpenBox.Split("$")[1]) + double.Parse(market.HigherPrice_OpenBox.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_OpenBox = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_OpenBox));
                    market.HigherPrice_Refurbished = refurbished.Count > 0 ? refurbished.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_Refurbished = refurbished.Count > 0 ? refurbished.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_Refurbished = ((double.Parse(market.HigherPrice_Refurbished.Split("$")[1]) + double.Parse(market.LowerPrice_Refurbished.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Refurbished = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Refurbished));
                    market.HigherPrice_Used = preowned.Count > 0 ? preowned.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_Used = preowned.Count > 0 ? preowned.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_Used = ((double.Parse(market.HigherPrice_Used.Split("$")[1]) + double.Parse(market.LowerPrice_Used.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Used = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Used));
                    market.HigherPrice_Parts = parts.Count > 0 ? parts.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_Parts = parts.Count > 0 ? parts.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.PriceAverage_Parts = ((double.Parse(market.HigherPrice_Parts.Split("$")[1]) + double.Parse(market.LowerPrice_Parts.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Parts = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Parts));


                    if (isConditionFilterApplied)
                    {
                        productsListVaildTotalPrices = new List<ScrappedProductDetail>();
                    }
                    market.HigherPrice_All = productsListVaildTotalPrices.Count > 0 ? productsListVaildTotalPrices.OrderByDescending(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    market.LowerPrice_All = productsListVaildTotalPrices.Count > 0 ? productsListVaildTotalPrices.OrderBy(x => double.Parse(x.TotalPrice.Substring(1, x.TotalPrice.Length - 1))).FirstOrDefault().TotalPrice : "$0.00";
                    //market.PriceAverage_All = ((double.Parse(market.HigherPrice_All.Split("$")[1]) + double.Parse(market.LowerPrice_All.Split("$")[1])) / 2).ToString();
                    //market.PriceAverage_All = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_All));
                    market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverage);
                    if (condition != "All" && condition != "All2")
                    {
                        if (condition == "New")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNew);

                        }
                        if (condition == "Used")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageUsed);

                        }
                        if (condition == "New (Other)")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNewOther);

                        }
                        if (condition == "Brand New")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageBrandNew);

                        }
                        if (condition == "Pre-Owned")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePreOwned);

                        }

                        if (condition == "Refurbished")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageRefurbished);
                        }

                        if (condition == "Open Box")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageOpenBox);

                        }
                        if (condition == "Parts Only")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePart);

                        }
                    }
                    market.HigherPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderByDescending(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.LowerPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderBy(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.PriceAverage_Shipping_All = ((double.Parse(market.HigherPrice_Shipping_All.Split("$")[1]) + double.Parse(market.LowerPrice_Shipping_All.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Shipping_All = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Shipping_All));
                    market.TotalCount = NewproductsList.Count.ToString();
                    market.Source = NewproductsList[0].TitleLink.Contains(',') ? NewproductsList[0].TitleLink.Split(',')[1] : "";
                    market.ListingUrl = NewproductsList[0].TitleLink.Contains(',') ? NewproductsList[0].TitleLink.Split(',')[2] : "";
                    market.ActiveListing = ebayURL;
                    market.LastScrappedDate = NewproductsList[0].ScrapppedDateTime;
                    if (categsires != null)
                    {
                        market.EbayCategoty = categsires.EbayCategoryPath;
                        market.InternalCategory = categsires.InternalCategory;
                    }
                    else
                    {
                        market.EbayCategoty = "";
                        market.InternalCategory = "";
                    }
                    return market;

                }
                else
                {
                    market.HigherPrice_NewOther = "$0.00";
                    market.LowerPrice_NewOther = "$0.00";
                    market.PriceAverage_NewOther = "$0.00";
                    market.PriceAverage_NewOther = "$0.00";
                    market.HigherPrice_OpenBox = "$0.00";
                    market.LowerPrice_OpenBox = "$0.00";
                    market.PriceAverage_OpenBox = "$0.00";
                    market.HigherPrice_Refurbished = "$0.00";
                    market.LowerPrice_Refurbished = "$0.00";
                    market.PriceAverage_Refurbished = "$0.00";

                    //market.PriceAverage_Used = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Used));
                    market.HigherPrice_Parts = "$0.00";
                    market.LowerPrice_Parts = "$0.00";
                    market.PriceAverage_Parts = "$0.00";
                    market.PriceAverage_Parts = "$0.00";
                    //_new = productsListVaildTotalPrices.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                    //_used = productsListVaildTotalPrices.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)")).ToList();
                    //_new = productsListVaildTotalPrices.Where(x => x.Condition == "New" && x.Upc == upc).ToList();
                    //_used = productsListVaildTotalPrices.Where(x => x.Condition == "Used" ).ToList();
                    if (condition == "All" || condition == "Used" || condition == "New")
                    {
                        //_new = productsListVaildTotalPrices.Where(x => (x.Condition == "Brand New" || x.Condition == "Open Box" || x.Condition == "New (Other)") && x.Upc == upc).ToList();
                        //_used = productsListVaildTotalPrices.Where(x => (x.Condition != "Brand New" && x.Condition != "Open Box" && x.Condition != "New (Other)")).ToList();
                        _new = productsListVaildTotalPrices.Where(x => (x.Condition == "New" || x.Condition == "Brand New") && x.Upc == upc).ToList();
                        _used = productsListVaildTotalPrices.Where(x => (x.Condition != "New" && x.Condition != "Brand New")).ToList();

                        if (outliersShouldApply || _new.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(_new, LowerBound, UpperBound, showExcluded, "New", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                            }
                            else
                            {
                            }
                            //baker
                        }
                        if (outliersShouldApply || _used.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(_used, LowerBound, UpperBound, showExcluded, "Used", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                            }
                            else
                            {
                            }
                            //baker
                        }
                        if (_new.Count > 0)
                        {
                            market.PriceAverage_New = '$' + priceAverageNew.ToString();
                            market.HigherPrice_New = '$' + priceUpperBoundNew.ToString();
                            market.LowerPrice_New = '$' + priceLowerBoundNew.ToString();
                        }
                        else
                        {
                            market.PriceAverage_New = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_New = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_New = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (_used.Count > 0)
                        {
                            market.PriceAverage_Used = '$' + priceAverageUsed.ToString();
                            market.HigherPrice_Used = '$' + priceUpperBoundUsed.ToString();
                            market.LowerPrice_Used = '$' + priceLowerBoundUsed.ToString();
                        }
                        else
                        {
                            market.PriceAverage_Used = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_Used = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_Used = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        market.maxMarketLow = maxMarketLow.ToString();
                        market.maxMarketHigh = maxMarketHigh.ToString();
                    }
                    else
                    {


                        preowned = productsListVaildTotalPrices.Where(x => x.Condition == "Pre-Owned").ToList();
                        brandNew = productsListVaildTotalPrices.Where(x => x.Condition == "Brand New").ToList();
                        newOther = productsListVaildTotalPrices.Where(x => x.Condition == "New (Other)").ToList();
                        refurbished = productsListVaildTotalPrices.Where(x => x.Condition == "Refurbished").ToList();
                        openBox = productsListVaildTotalPrices.Where(x => x.Condition == "Open Box").ToList();
                        parts = productsListVaildTotalPrices.Where(x => x.Condition == "Parts Only").ToList();

                        if (outliersShouldApply || parts.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(parts, LowerBound, UpperBound, showExcluded, "Parts Only", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                errorcheckk.Add("Parts Only");
                            }
                            else
                            {
                            }
                            //baker
                        }


                        if (outliersShouldApply || preowned.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(preowned, LowerBound, UpperBound, showExcluded, "Pre-Owned", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                errorcheckk.Add("Pre-Owned");
                            }
                            else
                            {
                            }
                            //baker
                        }
                        if (outliersShouldApply || brandNew.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(brandNew, LowerBound, UpperBound, showExcluded, "Brand New", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                errorcheckk.Add("Brand New");
                            }
                            else
                            {
                            }
                            //baker
                        }
                        if (outliersShouldApply || newOther.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(newOther, LowerBound, UpperBound, showExcluded, "New (Other)", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                errorcheckk.Add("New (Other)");
                            }
                            else
                            {
                            }
                            //baker
                        }
                        if (outliersShouldApply || refurbished.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(refurbished, LowerBound, UpperBound, showExcluded, "Refurbished", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                errorcheckk.Add("Refurbished");
                            }
                            else
                            {
                            }
                            //baker
                        }
                        if (outliersShouldApply || openBox.Count > 0)
                        {
                            NewproductsList = ConditionApplyOutlier(openBox, LowerBound, UpperBound, showExcluded, "Open Box", WithShipping);
                            //baker
                            if (NewproductsList.Count == 0)
                            {
                                errorcheckk.Add("Open Box");
                            }
                            else
                            {
                            }
                            //baker
                        }

                        //market.PriceAverage_New = ((double.Parse(market.HigherPrice_New.Split("$")[1]) + double.Parse(market.LowerPrice_New.Split("$")[1])) / 2).ToString();

                        if (preowned.Count > 0)
                        {
                            market.PriceAverage_PreOwned = '$' + priceAveragePreOwned.ToString();
                            market.HigherPrice_PreOwned = '$' + priceUpperBoundPreOwned.ToString();
                            market.LowerPrice_PreOwned = '$' + priceLowerBoundPreOwned.ToString();
                        }
                        else
                        {
                            market.PriceAverage_PreOwned = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_PreOwned = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_PreOwned = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (refurbished.Count > 0)
                        {
                            market.PriceAverage_Refurbished = '$' + priceAverageRefurbished.ToString();
                            market.HigherPrice_Refurbished = '$' + priceUpperBoundRefurbished.ToString();
                            market.LowerPrice_Refurbished = '$' + priceLowerBoundRefurbished.ToString();
                        }
                        else
                        {
                            market.PriceAverage_Refurbished = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_Refurbished = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_Refurbished = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (openBox.Count > 0)
                        {
                            market.PriceAverage_OpenBox = '$' + priceAverageOpenBox.ToString();
                            market.HigherPrice_OpenBox = '$' + priceUpperBoundOpenBox.ToString();
                            market.LowerPrice_OpenBox = '$' + priceLowerBoundOpenBox.ToString();
                        }
                        else
                        {
                            market.PriceAverage_OpenBox = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_OpenBox = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_OpenBox = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (brandNew.Count > 0)
                        {
                            market.PriceAverage_BrandNew = '$' + priceAverageBrandNew.ToString();
                            market.HigherPrice_BrandNew = '$' + priceUpperBoundBrandNew.ToString();
                            market.LowerPrice_BrandNew = '$' + priceLowerBoundBrandNew.ToString();
                        }
                        else
                        {
                            market.PriceAverage_BrandNew = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_BrandNew = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_BrandNew = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (newOther.Count > 0)
                        {
                            market.PriceAverage_NewOther = '$' + priceAverageNewOther.ToString();
                            market.HigherPrice_NewOther = '$' + priceUpperBoundNewOther.ToString();
                            market.LowerPrice_NewOther = '$' + priceLowerBoundNewOther.ToString();
                        }
                        else
                        {
                            market.PriceAverage_NewOther = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_NewOther = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_NewOther = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        if (parts.Count > 0)
                        {
                            market.PriceAverage_Parts = '$' + priceAveragePart.ToString();
                            market.HigherPrice_Parts = '$' + priceUpperBoundPart.ToString();
                            market.LowerPrice_Parts = '$' + priceLowerBoundPart.ToString();
                        }
                        else
                        {
                            market.PriceAverage_Parts = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.HigherPrice_Parts = '$' + String.Format("{0:0.00}", "0.00".ToString());
                            market.LowerPrice_Parts = '$' + String.Format("{0:0.00}", "0.00".ToString());
                        }
                        market.maxMarketLow = maxMarketLow.ToString();
                        market.maxMarketHigh = maxMarketHigh.ToString();
                        if (showExcluded == true || condition != "All2")
                        {
                            errorcheckk.Clear();
                        }
                        else
                        {
                            if (errorcheckk.Count > 0)
                            {
                            }
                        }
                    }

                    if (isConditionFilterApplied)
                    {
                        productsListVaildTotalPrices = new List<ScrappedProductDetail>();
                    }
                    market.HigherPrice_All = '$' + priceUpperBound.ToString();
                    market.LowerPrice_All = '$' + priceLowerBound.ToString();
                    //market.PriceAverage_All = ((double.Parse(market.HigherPrice_All.Split("$")[1]) + double.Parse(market.LowerPrice_All.Split("$")[1])) / 2).ToString();
                    //market.PriceAverage_All = '$' + priceAverage.ToString();
                    market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverage);
                    if (condition != "All" && condition != "All2")
                    {
                        if (condition == "New")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNew);

                        }
                        if (condition == "Used")
                        {

                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageUsed);

                        }
                        if (condition == "New (Other)")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageNewOther);

                        }
                        if (condition == "Brand New")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageBrandNew);

                        }
                        if (condition == "Pre-Owned")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePreOwned);

                        }

                        if (condition == "Refurbished")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageRefurbished);
                        }

                        if (condition == "Open Box")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAverageOpenBox);

                        }
                        if (condition == "Parts Only")
                        {
                            market.PriceAverage_All = '$' + String.Format("{0:0.00}", priceAveragePart);

                        }
                    }

                    market.HigherPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderByDescending(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.LowerPrice_Shipping_All = productsListVaildShippingPrices.Count > 0 ? productsListVaildShippingPrices.OrderBy(x => double.Parse(x.ShippingPrice.Substring(1, x.ShippingPrice.Length - 1))).FirstOrDefault().ShippingPrice : "$0.00";
                    market.PriceAverage_Shipping_All = ((double.Parse(market.HigherPrice_Shipping_All.Split("$")[1]) + double.Parse(market.LowerPrice_Shipping_All.Split("$")[1])) / 2).ToString();
                    market.PriceAverage_Shipping_All = '$' + String.Format("{0:0.00}", double.Parse(market.PriceAverage_Shipping_All));
                    market.TotalCount = productsList.Count.ToString();
                    if (productsList.Count > 0)
                    {
                        market.Source = productsList[0].TitleLink.Contains(',') ? productsList[0].TitleLink.Split(',')[1] : "";
                        market.ListingUrl = productsList[0].TitleLink.Contains(',') ? productsList[0].TitleLink.Split(',')[2] : "";
                        market.LastScrappedDate = productsList[0].ScrapppedDateTime;
                    }
                    market.ActiveListing = ebayURL;
                    market.ConditionExclude = errorcheckk;

                    if (categsires != null)
                    {
                        market.EbayCategoty = categsires.EbayCategoryPath;
                        market.InternalCategory = categsires.InternalCategory;
                    }
                    else
                    {
                        market.EbayCategoty = "";
                        market.InternalCategory = "";
                    }
                    return market;
                }
            }

            catch (Exception e)
            {
                return market;
            }

        }

        List<ScrappedProductDetail> ConditionApplyOutlier(List<ScrappedProductDetail> list, double LowerBound, double UpperBound, bool showExcluded = false, string Condition = "All", bool WithShipping = true)
        {
            try
            {
                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listExcluded = new List<ScrappedProductDetail>();

                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    if (Condition == "New")
                    {
                        priceAverageNew = sum / list.Count;
                        priceAverageNew = Math.Round(priceAverageNew, 2);
                        priceLowerBoundNew = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundNew = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Used")
                    {
                        priceAverageUsed = sum / list.Count;
                        priceAverageUsed = Math.Round(priceAverageUsed, 2);
                        priceUpperBoundUsed = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceLowerBoundUsed = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "New (Other)")
                    {
                        priceAverageNewOther = sum / list.Count;
                        priceAverageNewOther = Math.Round(priceAverageNewOther, 2);
                        priceLowerBoundNewOther = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundNewOther = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Brand New")
                    {
                        priceAverageBrandNew = sum / list.Count;
                        priceAverageBrandNew = Math.Round(priceAverageBrandNew, 2);
                        priceLowerBoundBrandNew = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundBrandNew = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Pre-Owned")
                    {
                        priceAveragePreOwned = sum / list.Count;
                        priceAveragePreOwned = Math.Round(priceAveragePreOwned, 2);
                        priceLowerBoundPreOwned = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundPreOwned = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }

                    if (Condition == "Refurbished")
                    {
                        priceAverageRefurbished = sum / list.Count;
                        priceAverageRefurbished = Math.Round(priceAverageRefurbished, 2);
                        priceLowerBoundRefurbished = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundRefurbished = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }

                    if (Condition == "Open Box")
                    {
                        priceAverageOpenBox = sum / list.Count;
                        priceAverageOpenBox = Math.Round(priceAverageOpenBox, 2);
                        priceLowerBoundOpenBox = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundOpenBox = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                    }
                    if (Condition == "Parts Only")
                    {
                        priceAveragePart = sum / list.Count;
                        priceAveragePart = Math.Round(priceAveragePart, 2);
                        priceLowerBoundPart = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                        priceUpperBoundPart = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                    }
                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                            sum += double.Parse(item.Price.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    if (Condition == "New")
                    {
                        priceAverageNew = sum / list.Count;
                        priceAverageNew = Math.Round(priceAverageNew, 2);
                        priceLowerBoundNew = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundNew = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }
                    if (Condition == "Used")
                    {
                        priceAverageUsed = sum / list.Count;
                        priceAverageUsed = Math.Round(priceAverageUsed, 2);
                        priceUpperBoundUsed = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceLowerBoundUsed = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }
                    if (Condition == "New (Other)")
                    {
                        priceAverageNewOther = sum / list.Count;
                        priceAverageNewOther = Math.Round(priceAverageNewOther, 2);
                        priceLowerBoundNewOther = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundNewOther = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }
                    if (Condition == "Brand New")
                    {
                        priceAverageBrandNew = sum / list.Count;
                        priceAverageBrandNew = Math.Round(priceAverageBrandNew, 2);
                        priceLowerBoundBrandNew = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundBrandNew = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }
                    if (Condition == "Pre-Owned")
                    {
                        priceAveragePreOwned = sum / list.Count;
                        priceAveragePreOwned = Math.Round(priceAveragePreOwned, 2);
                        priceLowerBoundPreOwned = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundPreOwned = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }

                    if (Condition == "Refurbished")
                    {
                        priceAverageRefurbished = sum / list.Count;
                        priceAverageRefurbished = Math.Round(priceAverageRefurbished, 2);
                        priceLowerBoundRefurbished = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundRefurbished = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }

                    if (Condition == "Open Box")
                    {
                        priceAverageOpenBox = sum / list.Count;
                        priceAverageOpenBox = Math.Round(priceAverageOpenBox, 2);
                        priceLowerBoundOpenBox = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundOpenBox = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }
                    if (Condition == "Parts Only")
                    {
                        priceAveragePart = sum / list.Count;
                        priceAveragePart = Math.Round(priceAveragePart, 2);
                        priceLowerBoundPart = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                        priceUpperBoundPart = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    }
                }
                foreach (var item in list)
                {
                    listFiltered.Add(item);
                }

                if (showExcluded)
                {
                    return listExcluded;
                }

                return listFiltered;
            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();
            }
        }
        List<ScrappedProductDetail> ApplyOutlier(ApplicationDbContext dbContext, List<ScrappedProductDetail> list, string UserId, double LowerBound, double UpperBound, bool showExcluded = false, bool WithShipping = true)

        {
            try
            {
                var result = dbContext.Users_Settings.Where(c => c.UserId == UserId).FirstOrDefault();

                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listExcluded = new List<ScrappedProductDetail>();

                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    Console.WriteLine(priceAverage);
                    //priceLowerBound = Math.Round(priceAverage - (priceAverage * LowerBound / 100), 2);
                    priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);
                    //priceUpperBound = Math.Round(priceAverage + (priceAverage * UpperBound / 100), 2);
                    priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                        {
                            if ((double.Parse(item.TotalPrice.Split('$')[1]) >= priceLowerBound && double.Parse(item.TotalPrice.Split('$')[1]) <= priceUpperBound))
                            {

                                listFiltered.Add(item);
                            }
                            else
                            {
                                listExcluded.Add(item);
                            }

                        }
                    }
                    //priceLowerBound = Math.Round(list.Min(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);
                    //priceUpperBound = Math.Round(list.Max(x => Convert.ToDouble(x.TotalPrice.Split('$')[1])), 2);

                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                            sum += double.Parse(item.Price.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    //priceLowerBound = Math.Round(priceAverage - (priceAverage * LowerBound / 100), 2);
                    //priceUpperBound = Math.Round(priceAverage + (priceAverage * UpperBound / 100), 2);

                    priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);

                    priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                        {
                            if ((double.Parse(item.Price.Split('$')[1]) >= priceLowerBound && double.Parse(item.Price.Split('$')[1]) <= priceUpperBound))
                            {

                                listFiltered.Add(item);
                            }
                            else
                            {
                                listExcluded.Add(item);
                            }

                        }
                    }
                    //priceLowerBound = Math.Round(list.Min(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                    //priceUpperBound = Math.Round(list.Max(x => Convert.ToDouble(x.Price.Split('$')[1])), 2);
                }

                if (showExcluded)
                {
                    var afterfilteravg1 = listExcluded.Sum(x => double.Parse(x.TotalPrice.Split('$')[1]));
                    priceAverage = afterfilteravg1 / listExcluded.Count;
                    return listExcluded;
                }
                var afterfilteravg = listFiltered.Sum(x => double.Parse(x.TotalPrice.Split('$')[1]));
                priceAverage = afterfilteravg / listFiltered.Count;
                Console.WriteLine(priceAverage);
                return listFiltered;
            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }
        List<ScrappedProductDetail> NotApplyOutliers(ApplicationDbContext dbContext, List<ScrappedProductDetail> list, string UserId, double LowerBound, double UpperBound, bool showExcluded = false, bool WithShipping = true)
        {
            try
            {
                var result = dbContext.Users_Settings.Where(c => c.UserId == UserId).FirstOrDefault();

                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listExcluded = new List<ScrappedProductDetail>();

                double sum = 0;
                var Count = 0;
                if (WithShipping)
                {
                    foreach (var item in list)
                    {
                        if (item.TotalPrice.Contains("$") && !item.TotalPrice.Contains("to"))
                            sum += double.Parse(item.TotalPrice.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    priceLowerBound = Math.Round(priceAverage - (priceAverage * result.OutlierLow / 100), 2);
                    priceUpperBound = Math.Round(priceAverage + (priceAverage * result.OutlierHign / 100), 2);


                }
                else
                {
                    foreach (var item in list)
                    {
                        if (item.Price.Contains("$") && !item.Price.Contains("to"))
                            sum += double.Parse(item.Price.Split('$')[1]);
                        Count = Count + 1;
                    }
                    var a = Count;
                    priceAverage = sum / list.Count;
                    priceAverage = Math.Round(priceAverage, 2);
                    priceLowerBound = Math.Round(priceAverage - (priceAverage * LowerBound / 100), 2);
                    priceUpperBound = Math.Round(priceAverage + (priceAverage * UpperBound / 100), 2);

                }

                if (showExcluded)
                {
                    return listExcluded;
                }
                return listFiltered;
            }
            catch (Exception e)
            {
                return new List<ScrappedProductDetail>();

            }
        }
        #endregion

        public List<GET_READY_LOGS_FOR_LISTING_Helper> ReadyItemsReList(ApplicationDbContext dbContext, string SKU,
            bool? IsMissingPriceItems, string Store, bool? MostSelling, bool ShowExcluded = false, GeneralModel generalModel = null)
        {
            string baseUrl = ConstantHelpers.BaseUrl;
            AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
            baseUrl = "https://idreamtechnology.io";
            var ReadyItemsList = new List<GET_READY_LOGS_FOR_LISTING_Helper>();
            var ItemsList = new List<GET_READY_LOGS_FOR_LISTING_Result>();

            CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
            if (IsMissingPriceItems == false)
            {
                try
                {
                    bool check = false;
                    var ItemsList1 = new List<GET_READY_LOGS_FOR_LISTING_Result>();

                    //ItemsList = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_READY_LOGS_FOR_LISTING @p0,@p1,@p2,@p3", parameters: new object[] { SKU, Store, MostSelling, ShowExcluded }).ToList();
                    ItemsList1 = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_READY_LOGS_FOR_RE_LISTING_EXCEPT_PRICING @p0,@p1", parameters: new object[] { SKU, Store }).ToList();
                    var exludedlist = dbContext.ExcludedReadyItems.Where(a => a.SKU != null).Select(y => y.SKU).ToList();
                    foreach (var item in ItemsList1)
                    {
                        var result = exludedlist.Where(x => x == item.SKU).FirstOrDefault();
                        if (result == null)
                        {
                            ItemsList.Add(item);
                        }
                        else
                        {

                        }
                    }

                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                }
                foreach (var temp in ItemsList)
                {
                    try
                    {
                        int requiredReCall = 0;
                        GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper
                        {
                            LogId = temp.LogId,
                            SKU = temp.SKU,
                            UPC = temp.UPC,
                            ProductName = temp.ProductName,
                            Condition = temp.Condition,
                            Location = temp.Location,
                            UniqueID = temp.UniqueID,
                            Category = temp.Category,
                            FinalPrice = temp.FinalPrice,
                            WareHouseQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, (int?)temp.WareHouseQuantity, dbContext),
                            skuPackageDepth = temp.skuPackageDepth,
                            skuPackageLength = temp.skuPackageLength,
                            SkuPackageType = temp.SkuPackageType,
                            SkuPackageWidth = temp.SkuPackageWidth,
                            SkuShippingProfile = temp.SkuShippingProfile,
                            SkuWeightMajor = temp.SkuWeightMajor,
                            SkuWeightMinor = temp.SkuWeightMinor,
                            SkuWeightUnit = temp.SkuWeightUnit,
                            ActualWareHouseQuantity = temp.WareHouseQuantity,
                            StoreName = temp.Store

                        };
                        string SplitUPC = temp.UPC;
                        string SplittedUPC = null;
                        if (SplitUPC.Contains("|"))
                        {
                            SplittedUPC = SplitUPC.Split("|")[0];
                        }
                        else
                        {
                            SplittedUPC = SplitUPC;
                        }
                        tempObj.Images = temp.Images;
                    CallAfterGetCategorySpecifics:
                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { temp.UPC }).ToList();
                        ReadyItemsList.Add(tempObj);
                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                        {
                            var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                            tempObj.CategoryId = UPCScraped_Data[0].EbayCategoryID;
                            if (categorySpecifics != null)
                            {
                                var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                                try
                                {
                                    List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                    if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                    {
                                        var FieldsList = categorySpecifics.Split("+++");
                                        if (FieldsList != null && FieldsList.Length > 0)
                                        {
                                            var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                            var ValuesList = FieldsList[0].Split(";");
                                            if (ValuesList != null && ValuesList.Length > 0)
                                            {
                                                CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                                foreach (var value in ValuesList)
                                                {
                                                    CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                                    categorySpecifics_Visbility.Name = value;
                                                    categorySpecifics_Visbility.IsVisible = true;
                                                    CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                                }
                                                CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    CategorySpecificUsageConstaintValuesList = null;
                                }
                                // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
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
                                if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                {
                                    // get the only required item specifics from the list 
                                    var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                    if (RequiredConstraintItemsObj != null)
                                    {
                                        bool? isTrue = null;
                                        foreach (var Name in RequiredConstraintItemsObj.NameList)
                                        {
                                            if (!string.IsNullOrEmpty(Name.Name))
                                            {
                                                // check for every required field if data exists in UPC fields 
                                                var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && !string.IsNullOrEmpty(x.Value)).FirstOrDefault();
                                                if (UpcFiledData == null)
                                                {
                                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                                    tempObj.CategoryId = a.CategoryId;
                                                    tempObj.Specifics = a.Specifics;
                                                    tempObj.SpecificsJson = a.SpecificsJson;
                                                    ReadyItemsList.Add(tempObj);
                                                    isTrue = false;
                                                }
                                            }
                                        }

                                        if (isTrue != false)
                                        {
                                            ItemSpecs itemSpecs = new ItemSpecs();
                                            List<NameValueList> list = new List<NameValueList>();
                                            string specs = "<ItemSpecifics>";
                                            if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                            {
                                                bool isUPC = false;
                                                foreach (var field in UPCFieldsDataList)
                                                {
                                                    if ("UPC" == field.Name)
                                                    {
                                                        isUPC = true;
                                                    }
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>" + field.Name + "</Name>";
                                                    specs += "<Value>" + field.Value + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                                if (isUPC == false)
                                                {
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>UPC</Name>";
                                                    specs += "<Value>" + tempObj.UPC + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                            }

                                            specs += "</ItemSpecifics>";
                                            tempObj.Specifics = specs;
                                            tempObj.SpecificsJson = System.Text.Json.JsonSerializer.Serialize(UPCFieldsDataList);
                                            ReadyItemsList.Add(tempObj);
                                        }
                                    }
                                    else
                                    {
                                        if (requiredReCall < 2)
                                        {
                                            requiredReCall++;
                                            int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                            var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                            goto CallAfterGetCategorySpecifics;
                                        }
                                    }
                                }
                                else
                                {
                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                    tempObj.CategoryId = a.CategoryId;
                                    tempObj.Specifics = a.Specifics;
                                    tempObj.SpecificsJson = a.SpecificsJson;
                                    ReadyItemsList.Add(tempObj);
                                }
                            }
                            else
                            {
                                if (requiredReCall < 2)
                                {
                                    requiredReCall++;
                                    int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                    var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                    goto CallAfterGetCategorySpecifics;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                    }

                }
                return ReadyItemsList;
            }
            else
            {
                try
                {
                    ItemsList = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_READY_LOGS_FOR_LISTING @p0,@p1,@p2,@p3", parameters: new object[] { SKU, Store, MostSelling, ShowExcluded }).ToList();
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                }
                foreach (var temp in ItemsList)
                {
                    try
                    {
                        int requiredReCall = 0;
                        GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper
                        {
                            LogId = temp.LogId,
                            SKU = temp.SKU,
                            UPC = temp.UPC,
                            ProductName = temp.ProductName,
                            Condition = temp.Condition,
                            Location = temp.Location,
                            UniqueID = temp.UniqueID,
                            Category = temp.Category,
                            FinalPrice = temp.FinalPrice,
                            WareHouseQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, (int?)temp.WareHouseQuantity, dbContext),
                            skuPackageDepth = temp.skuPackageDepth,
                            skuPackageLength = temp.skuPackageLength,
                            SkuPackageType = temp.SkuPackageType,
                            SkuPackageWidth = temp.SkuPackageWidth,
                            SkuShippingProfile = temp.SkuShippingProfile,
                            SkuWeightMajor = temp.SkuWeightMajor,
                            SkuWeightMinor = temp.SkuWeightMinor,
                            SkuWeightUnit = temp.SkuWeightUnit,
                            ActualWareHouseQuantity = temp.WareHouseQuantity,
                            StoreName = temp.Store
                        };
                        string SplitUPC = temp.UPC;
                        string SplittedUPC = null;
                        if (SplitUPC.Contains("|"))
                        {
                            SplittedUPC = SplitUPC.Split("|")[0];
                        }
                        else
                        {
                            SplittedUPC = SplitUPC;
                        }
                        tempObj.Images = temp.Images;
                    CallAfterGetCategorySpecifics:
                        var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { temp.UPC }).ToList();
                        if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                        {
                            var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                            tempObj.CategoryId = UPCScraped_Data[0].EbayCategoryID;
                            if (categorySpecifics != null)
                            {
                                var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                                try
                                {
                                    List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                                    if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                                    {
                                        var FieldsList = categorySpecifics.Split("+++");
                                        if (FieldsList != null && FieldsList.Length > 0)
                                        {
                                            var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                            var ValuesList = FieldsList[0].Split(";");
                                            if (ValuesList != null && ValuesList.Length > 0)
                                            {
                                                CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                                CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                                foreach (var value in ValuesList)
                                                {
                                                    CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                                    categorySpecifics_Visbility.Name = value;
                                                    categorySpecifics_Visbility.IsVisible = true;
                                                    CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                                }
                                                CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    CategorySpecificUsageConstaintValuesList = null;
                                }
                                // if category specifics exist then check if item contains values for those specific which are required by eBay to list an item
                                //var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == Item.UPC).FirstOrDefault();
                                var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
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
                                if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                                {
                                    // get the only required item specifics from the list 
                                    var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                                    if (RequiredConstraintItemsObj != null)
                                    {
                                        bool? isTrue = null;
                                        foreach (var Name in RequiredConstraintItemsObj.NameList)
                                        {
                                            if (!string.IsNullOrEmpty(Name.Name))
                                            {
                                                // check for every required field if data exists in UPC fields 
                                                var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && !string.IsNullOrEmpty(x.Value)).FirstOrDefault();
                                                if (UpcFiledData == null)
                                                {
                                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                                    tempObj.CategoryId = a.CategoryId;
                                                    tempObj.Specifics = a.Specifics;
                                                    tempObj.SpecificsJson = a.SpecificsJson;
                                                    ReadyItemsList.Add(tempObj);
                                                    isTrue = false;
                                                }
                                            }
                                        }

                                        if (isTrue != false)
                                        {
                                            ItemSpecs itemSpecs = new ItemSpecs();
                                            List<NameValueList> list = new List<NameValueList>();
                                            string specs = "<ItemSpecifics>";
                                            if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                            {
                                                bool isUPC = false;
                                                foreach (var field in UPCFieldsDataList)
                                                {
                                                    if ("UPC" == field.Name)
                                                    {
                                                        isUPC = true;
                                                    }
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>" + field.Name + "</Name>";
                                                    specs += "<Value>" + field.Value + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                                if (isUPC == false)
                                                {
                                                    specs += "<NameValueList>";
                                                    specs += "<Name>UPC</Name>";
                                                    specs += "<Value>" + tempObj.UPC + "</Value>";
                                                    specs += "</NameValueList>";
                                                }
                                            }

                                            specs += "</ItemSpecifics>";
                                            tempObj.Specifics = specs;
                                            tempObj.SpecificsJson = System.Text.Json.JsonSerializer.Serialize(UPCFieldsDataList);
                                            ReadyItemsList.Add(tempObj);
                                        }
                                    }
                                    else
                                    {
                                        if (requiredReCall < 2)
                                        {
                                            requiredReCall++;
                                            int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                            var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                            goto CallAfterGetCategorySpecifics;
                                        }
                                    }
                                }
                                else
                                {
                                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                                    tempObj.CategoryId = a.CategoryId;
                                    tempObj.Specifics = a.Specifics;
                                    tempObj.SpecificsJson = a.SpecificsJson;
                                    ReadyItemsList.Add(tempObj);
                                }
                            }
                            else
                            {
                                if (requiredReCall < 2)
                                {
                                    requiredReCall++;
                                    int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                    var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ReadyItemsList", "required categorySpecifics not Found");
                                    goto CallAfterGetCategorySpecifics;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ConstantHelpers.ApiLogs("ReadyItemsListingDAL/ReadyItemsList", ex.Message, false);
                    }
                }
                return ReadyItemsList;
            }
        }

        public List<GET_READY_LOGS_FOR_LISTING_Helper> ListedItemsList(ApplicationDbContext dbContext, string SKU)
        {
            AutomatedListingHelper automatedListingHelper = new AutomatedListingHelper();
            eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
            CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();

            var ReadyItemsList = new List<GET_READY_LOGS_FOR_LISTING_Helper>();
            var ItemsList = new List<GET_READY_LOGS_FOR_LISTING_Result>();
            int requiredReCall = 0;
            int categorySpecificsReCall = 0;
            ItemsList = dbContext.GET_READY_LOGS_FOR_LISTING_Result.FromSqlRaw("GET_LISTED_LOGS_FOR_LISTING @p0", parameters: new object[] { SKU }).ToList();
            foreach (var temp in ItemsList)
            {
                GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper
                {
                    LogId = temp.LogId,
                    SKU = temp.SKU,
                    UPC = temp.UPC,
                    ProductName = temp.ProductName,
                    Condition = temp.Condition,
                    Location = temp.Location,
                    UniqueID = temp.UniqueID,
                    Category = temp.Category,
                    FinalPrice = temp.FinalPrice,
                    WareHouseQuantity = automatedListingHelper.GetEbayListingQuantityByNewQuantityRule(null, (int?)temp.WareHouseQuantity, dbContext),
                    skuPackageDepth = temp.skuPackageDepth,
                    skuPackageLength = temp.skuPackageLength,
                    SkuPackageType = temp.SkuPackageType,
                    SkuPackageWidth = temp.SkuPackageWidth,
                    SkuShippingProfile = temp.SkuShippingProfile,
                    SkuWeightMajor = temp.SkuWeightMajor,
                    SkuWeightMinor = temp.SkuWeightMinor,
                    SkuWeightUnit = temp.SkuWeightUnit,
                    ActualWareHouseQuantity = temp.WareHouseQuantity,
                    StoreName = temp.Store
                };
                tempObj.Images = temp.Images;
                string SplitUPC = temp.UPC;
                string SplittedUPC = null;
                if (SplitUPC.Contains("|"))
                {
                    SplittedUPC = SplitUPC.Split("|")[0];
                }
                else
                {
                    SplittedUPC = SplitUPC;
                }
            CallAfterGetCategorySpecifics:
                var UPCScraped_Data = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { SplitUPC }).ToList();
                if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                {
                    var categorySpecifics = UPCScraped_Data[0].CategorySpecifics;
                    tempObj.CategoryId = UPCScraped_Data[0].EbayCategoryID;
                    if (categorySpecifics != null)
                    {
                        var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                        try
                        {
                            List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                            if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                            {
                                var FieldsList = categorySpecifics.Split("+++");
                                if (FieldsList != null && FieldsList.Length > 0)
                                {
                                    var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                    var ValuesList = FieldsList[0].Split(";");
                                    if (ValuesList != null && ValuesList.Length > 0)
                                    {
                                        CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                        CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                        foreach (var value in ValuesList)
                                        {
                                            CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                            categorySpecifics_Visbility.Name = value;
                                            categorySpecifics_Visbility.IsVisible = true;
                                            CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                        }
                                        CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                    }
                                }
                            }
                            else
                            {
                                CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                            }
                        }
                        catch (Exception ex)
                        {
                            CategorySpecificUsageConstaintValuesList = null;
                        }
                        var UPCFieldsData = UPCScraped_Data[0].ItemSpecifics;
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
                        if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                        {
                            // get the only required item specifics from the list 
                            var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                            if (RequiredConstraintItemsObj != null)
                            {
                                bool? isTrue = null;
                                bool IsAddedNew = false;
                                foreach (var Name in RequiredConstraintItemsObj.NameList)
                                {
                                    if (!string.IsNullOrEmpty(Name.Name))
                                    {
                                        if (Name.Name == "Game Name")
                                        {
                                            if (UPCFieldsDataList.Select(x => x.Name == Name.Name).Count() == 0)
                                            {
                                                ItemSpecifics itemSpecifics = new ItemSpecifics
                                                {
                                                    Name = Name.Name,
                                                    Value = temp.ProductName,
                                                    IsVisible = true
                                                };
                                                UPCFieldsDataList.Add(itemSpecifics);
                                                IsAddedNew = true;
                                            }
                                        }
                                        if (Name.Name == "Platform")
                                        {
                                            if (UPCFieldsDataList.Select(x => x.Name == Name.Name).Count() == 0)
                                            {
                                                ItemSpecifics itemSpecifics = new ItemSpecifics
                                                {
                                                    Name = Name.Name,
                                                    Value = "Platform",
                                                    IsVisible = true
                                                };
                                                UPCFieldsDataList.Add(itemSpecifics);
                                                IsAddedNew = true;
                                            }
                                        }
                                        if (IsAddedNew)
                                        {
                                            var uPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == temp.UPC).FirstOrDefault();
                                            if (uPCFieldsData != null)
                                            {
                                                //UPCFieldsDataList.Distinct().ToList();
                                                uPCFieldsData.FieldValues = JsonConvert.SerializeObject(UPCFieldsDataList);
                                                dbContext.SaveChanges();
                                            }

                                            JsonConvert.SerializeObject(UPCFieldsDataList);
                                        }
                                        // check for every required field if data exists in UPC fields 
                                        var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && !string.IsNullOrEmpty(x.Value)).FirstOrDefault();
                                        if (UpcFiledData == null)
                                        {
                                            isTrue = false;
                                            goto OutOfLoop;
                                        }
                                    }
                                }
                            OutOfLoop:
                                if (isTrue != false)
                                {
                                    ItemSpecs itemSpecs = new ItemSpecs();
                                    List<NameValueList> list = new List<NameValueList>();

                                    string specs = "<ItemSpecifics>";
                                    if (UPCScraped_Data != null && UPCScraped_Data.Count > 0 && UPCScraped_Data[0] != null)
                                    {
                                        bool isUPC = false;
                                        foreach (var field in UPCFieldsDataList)
                                        {
                                            if ("UPC" == field.Name)
                                            {
                                                isUPC = true;
                                            }
                                            specs += "<NameValueList>";
                                            specs += "<Name>" + field.Name + "</Name>";
                                            specs += "<Value>" + field.Value + "</Value>";
                                            specs += "</NameValueList>";
                                        }
                                        if (isUPC == false)
                                        {
                                            specs += "<NameValueList>";
                                            specs += "<Name>UPC</Name>";
                                            specs += "<Value>" + tempObj.UPC + "</Value>";
                                            specs += "</NameValueList>";
                                        }
                                    }

                                    specs += "</ItemSpecifics>";
                                    tempObj.Specifics = specs;
                                    tempObj.SpecificsJson = System.Text.Json.JsonSerializer.Serialize(UPCFieldsDataList);
                                    ReadyItemsList.Add(tempObj);
                                }
                            }
                            else
                            {
                                if (requiredReCall < 2)
                                {
                                    requiredReCall++;
                                    int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                                    var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ListedItemsList", "required categorySpecifics not Found");
                                    goto CallAfterGetCategorySpecifics;
                                }
                            }
                        }
                        else
                        {
                            var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                            tempObj.CategoryId = a.CategoryId;
                            tempObj.Specifics = a.Specifics;
                            tempObj.SpecificsJson = a.SpecificsJson;
                            ReadyItemsList.Add(tempObj);
                        }
                    }
                    else
                    {
                        if (categorySpecificsReCall < 2)
                        {
                            categorySpecificsReCall++;
                            int CategoryId = Convert.ToInt32(UPCScraped_Data[0].EbayCategoryID);
                            var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, "ListedItemsList", "categorySpecifics Not Found");
                            goto CallAfterGetCategorySpecifics;
                        }
                    }
                }
                else
                {
                    var a = AddScrappedDataforRestocking(SplittedUPC, SplitUPC, dbContext, (int)temp.UniqueID);
                    tempObj.CategoryId = a.CategoryId;
                    tempObj.Specifics = a.Specifics;
                    tempObj.SpecificsJson = a.SpecificsJson;
                    ReadyItemsList.Add(tempObj);
                }
            }
            return ReadyItemsList;
        }

        public GET_READY_LOGS_FOR_LISTING_Helper AddScrappedDataforRestocking(string UPC, string SplitUPC, ApplicationDbContext dbContext, int UniqueID)
        {
            try
            {
                UPCScrapedDataDAL objdal = new UPCScrapedDataDAL();
                GetLogsForScanningProductHelper objhelper = new GetLogsForScanningProductHelper
                {
                    Category = null,
                    isForScrap = false,
                    ScrapPartialData = true,
                    UPC = UPC,
                    ProductName = null,
                    Condition = null
                };
                try
                {
                    var a = objdal.ScrapUPCData(objhelper, dbContext, "ListedItemsList", "Restocking Items");
                    var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UniqueId == UniqueID && x.CategoryId == a.CategoryID).FirstOrDefault();
                    if (UPCFieldsData == null)
                    {
                        UPCFieldsData objUPCFieldsData = new UPCFieldsData
                        {
                            CategoryId = Convert.ToInt32(a.CategoryID),
                            UPC = objhelper.UPC,
                            FieldValues = a.uPCFieldsData.FieldValues,
                            IsScraped = true,
                            UniqueId = UniqueID
                        };
                        dbContext.UPCFieldsData.Add(objUPCFieldsData);
                        dbContext.SaveChanges();
                    }
                    else if (a.uPCFieldsData != null)
                    {
                        UPCFieldsData.FieldValues = a.uPCFieldsData.FieldValues;
                        dbContext.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs("ReadyItemsListingDAL/AddScrappedDataforRestocking", ex.Message, false);
                }

                GET_READY_LOGS_FOR_LISTING_Helper tempObj = new GET_READY_LOGS_FOR_LISTING_Helper();
                var UPCScraped_DataNew = dbContext.ItemAndCategorySpecifics.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_CATEGORIES_SPECIFICS @p0", parameters: new[] { SplitUPC }).ToList();
                if (UPCScraped_DataNew != null && UPCScraped_DataNew.Count > 0 && UPCScraped_DataNew[0] != null)
                {
                    var categorySpecifics = UPCScraped_DataNew[0].CategorySpecifics;
                    tempObj.CategoryId = UPCScraped_DataNew[0].EbayCategoryID;
                    if (categorySpecifics != null)
                    {
                        var CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                        try
                        {
                            List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();

                            if (categorySpecifics.Contains("+++") == true || categorySpecifics.Contains("---") == true)
                            {
                                var FieldsList = categorySpecifics.Split("+++");
                                if (FieldsList != null && FieldsList.Length > 0)
                                {
                                    var CategorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                                    var ValuesList = FieldsList[0].Split(";");
                                    if (ValuesList != null && ValuesList.Length > 0)
                                    {
                                        CategorySpecificUsageConstaintValuesObj.UsageConstraint = "required";
                                        CategorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                                        foreach (var value in ValuesList)
                                        {
                                            CategorySpecificsAndVisibility categorySpecifics_Visbility = new CategorySpecificsAndVisibility();
                                            categorySpecifics_Visbility.Name = value;
                                            categorySpecifics_Visbility.IsVisible = true;
                                            CategorySpecificUsageConstaintValuesObj.NameList.Add(categorySpecifics_Visbility);
                                        }
                                        CategorySpecificUsageConstaintValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                                    }
                                }
                            }
                            else
                            {
                                CategorySpecificUsageConstaintValuesList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(categorySpecifics);
                            }
                        }
                        catch (Exception ex)
                        {
                            CategorySpecificUsageConstaintValuesList = null;
                        }
                        var UPCFieldsDataNew = UPCScraped_DataNew[0].ItemSpecifics;
                        var UPCFieldsDataList = new List<ItemSpecifics>();
                        try
                        {
                            if (UPCFieldsDataNew != null)
                            {
                                UPCFieldsDataList = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsDataNew);
                            }
                        }
                        catch (Exception ex)
                        {
                            UPCFieldsDataList = null;
                        }
                        if (UPCFieldsDataList != null && UPCFieldsDataList.Count > 0 && CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                        {
                            // get the only required item specifics from the list 
                            var RequiredConstraintItemsObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();

                            if (RequiredConstraintItemsObj != null)
                            {
                                bool? isTrue = null;
                                foreach (var Name in RequiredConstraintItemsObj.NameList)
                                {
                                    if (!string.IsNullOrEmpty(Name.Name))
                                    {
                                        // check for every required field if data exists in UPC fields 
                                        var UpcFiledData = UPCFieldsDataList.Where(x => x.Name == Name.Name && !string.IsNullOrEmpty(x.Value)).FirstOrDefault();
                                        if (UpcFiledData == null)
                                        {
                                            isTrue = false;
                                            goto OutOfLoop;
                                        }
                                    }
                                }
                            OutOfLoop:
                                if (isTrue != false)
                                {
                                    ItemSpecs itemSpecs = new ItemSpecs();
                                    List<Models.NameValueList> list = new List<Models.NameValueList>();
                                    string specs = "<ItemSpecifics>";
                                    foreach (var field in UPCFieldsDataList)
                                    {
                                        specs += "<NameValueList>";
                                        specs += "<Name>" + field.Name + "</Name>";
                                        specs += "<Value>" + field.Name + "</Value>";
                                        specs += "</NameValueList>";
                                    }
                                    specs += "</ItemSpecifics>";
                                    tempObj.Specifics = specs;
                                    tempObj.SpecificsJson = System.Text.Json.JsonSerializer.Serialize(UPCFieldsDataList);
                                }
                            }
                        }
                    }
                }
                return tempObj;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("ReadyItemsListingDAL/AddScrappedDataforRestocking", ex.Message, false);
                return new GET_READY_LOGS_FOR_LISTING_Helper();
            }
        }
        public string ListingHtml(int? CategoryId, string Condition, string Category, string ProductName, string SKU, ApplicationDbContext dbContext, string StoreName)
        {
            EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext);
            string baseUrl = "https://idreamtechnology.io";
            eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
            string EbayImagesList = "";
            string EbayCondition = "", EbayConditionDescription = "", EbayConditionDescription1 = "", EbayConditionDescription2 = "", EbayConditionDescription3 = "";
            string txt;
            try
            {
                String FilePath = "";
                if (StoreName == "GamerChoice")
                {
                    //FilePath = ConstantHelpers.BaseUrl + "/GamerChoice.html";
                    FilePath = ConstantHelpers.BaseUrl + "/MarketOverstock.html";

                }
                else if (StoreName == "MarketOverstock")
                {
                    FilePath = ConstantHelpers.BaseUrl + "/MarketOverstock.html";
                }
                else if (StoreName == "FiftyBelow")
                {
                    FilePath = ConstantHelpers.BaseUrl + "/FiftyBelow.html";
                }

                FileStream fileStream = File.OpenRead(FilePath);
                eBayMapping tempDefault_ebayMapping = new eBayMapping();
                var CategoriesData = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryId).FirstOrDefault();
                string category = "";
                if (CategoriesData != null)
                {
                    if (CategoriesData.EbayCategoryPath != null)
                    {
                        var CategoryPathList = CategoriesData.EbayCategoryPath.Split(">");
                        category = CategoryPathList[0].Trim();
                    }
                }
                var ebayMapping = new eBayMapping();

                eBayMapping ebayMapping_temp = dbContext.eBayMapping.Where(x => x.CategoryId == CategoryId && x.Condition == Condition).FirstOrDefault();
                if (ebayMapping_temp == null)
                {
                    var Default_ebayMapping = dbContext.eBayMapping.Where(x => x.Condition.ToLower() == Condition.ToLower() && x.Category.ToLower() == ConstantHelpers.ebayMappingDefaultCategory.ToLower()).FirstOrDefault();

                    var ItemConditions = eBayAPIsHelper.GetItemConditionsByCategoryId((int)CategoryId);
                    if (ItemConditions != null && ItemConditions.itemConditionPolicies != null && ItemConditions.itemConditionPolicies.Length > 0
                        && ItemConditions.itemConditionPolicies[0] != null && ItemConditions.itemConditionPolicies[0].itemConditions != null
                        && ItemConditions.itemConditionPolicies[0].itemConditions.Length > 0)
                    {
                        var itemConditions = ItemConditions.itemConditionPolicies[0].itemConditions;
                        if (Condition == "New")
                        {
                            var itemCondition = itemConditions.Where(x => x.conditionId == "1000").FirstOrDefault();
                            if (itemCondition != null)
                            {
                                ebayMapping = new eBayMapping
                                {
                                    eBayCondition = itemCondition.conditionDescription,
                                    ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                    ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                    CategoryId = (int)CategoryId,
                                    Category = Category
                                };
                            }
                        }
                        else if (Condition == "New Other")
                        {
                            var itemCondition = itemConditions.Where(x => x.conditionId == "1500").FirstOrDefault() ??
                                                itemConditions.Where(x => x.conditionId == "2750").FirstOrDefault() ??
                                                itemConditions.Where(x => x.conditionId == "3000").FirstOrDefault();
                            if (itemCondition != null)
                            {
                                ebayMapping = new eBayMapping
                                {
                                    eBayCondition = itemCondition.conditionDescription,
                                    ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                    ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                    CategoryId = (int)CategoryId,
                                    Category = Category
                                };

                            }
                        }
                        else if (Condition == "Refurbished Complete")
                        {
                            var itemCondition = itemConditions.Where(x => x.conditionId == "2750").FirstOrDefault();
                            if (itemCondition != null)
                            {
                                ebayMapping = new eBayMapping
                                {
                                    eBayCondition = itemCondition.conditionDescription,
                                    ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                    ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                    CategoryId = (int)CategoryId,
                                    Category = Category
                                };
                            }
                        }
                        else if (Condition == "Refurbished Incomplete")
                        {
                            var itemCondition = itemConditions.Where(x => x.conditionId == "4000").FirstOrDefault();
                            if (itemCondition != null)
                            {
                                ebayMapping = new eBayMapping
                                {
                                    eBayCondition = itemCondition.conditionDescription,
                                    ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                    ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                    CategoryId = (int)CategoryId,
                                    Category = Category
                                };
                            }
                        }
                        else if (Condition == "Grade A")
                        {
                            var itemCondition = itemConditions.Where(x => x.conditionId == "2500").FirstOrDefault() ??
                                                itemConditions.Where(x => x.conditionId == "2750").FirstOrDefault() ??
                                                itemConditions.Where(x => x.conditionId == "3000").FirstOrDefault();
                            if (itemCondition != null)
                            {
                                ebayMapping = new eBayMapping
                                {
                                    eBayCondition = itemCondition.conditionDescription,
                                    ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                    ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                    CategoryId = (int)CategoryId,
                                    Category = Category
                                };
                            }
                        }
                        else if (Condition == "Grade B" || Condition == "Grade C")
                        {
                            var itemCondition = itemConditions.Where(x => x.conditionId == "3000").FirstOrDefault();
                            if (itemCondition != null)
                            {
                                ebayMapping = new eBayMapping
                                {
                                    eBayCondition = itemCondition.conditionDescription,
                                    ConditionIdListing = Convert.ToDouble(itemCondition.conditionId),
                                    ConditionIdPricing = Convert.ToDouble(itemCondition.conditionId),
                                    CategoryId = (int)CategoryId,
                                    Category = Category
                                };
                            }
                        }
                        if (ebayMapping == null || (ebayMapping != null && ebayMapping.Category == null))
                        {
                            ebayMapping = Default_ebayMapping;
                        }
                        else
                        {
                            ebayMapping.Condition = Default_ebayMapping.Condition;
                            ebayMapping.ConditionDescription = Default_ebayMapping.ConditionDescription;
                            ebayMapping.Description1 = Default_ebayMapping.Description1;
                            ebayMapping.Description2 = Default_ebayMapping.Description2;
                            ebayMapping.Description3 = Default_ebayMapping.Description3;
                            var Result = EMap.AddEbayMapping(ebayMapping);
                            ebayMapping = Result;
                        }
                    }
                }
                else
                {
                    ebayMapping = ebayMapping_temp;
                }

                if (ebayMapping != null)
                {
                    EbayCondition = ebayMapping.Condition;
                    EbayConditionDescription = ebayMapping.ConditionDescription;
                    EbayConditionDescription1 = ebayMapping.Description1;
                    EbayConditionDescription2 = ebayMapping.Description2;
                    EbayConditionDescription3 = ebayMapping.Description3;
                }

                StreamReader file = new StreamReader(FilePath);
                txt = file.ReadToEnd();
                txt = txt.Replace("[Title]", ProductName.Trim());
                txt = txt.Replace("[Condition]", EbayCondition.Trim());
                txt = txt.Replace("[Description]", EbayConditionDescription.Trim());
                txt = txt.Replace("[Description1]", EbayConditionDescription1.Trim());
                txt = txt.Replace("[Description2]", EbayConditionDescription2.Trim());
                txt = txt.Replace("[Description3]", (EbayConditionDescription3 ?? "").Trim());
                txt = txt.Replace("[StoreName]", StoreName);
                var images = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SKU).Select(x => x.Images).FirstOrDefault();
                var html = "";
                var html2 = "";
                if (images != null)
                {
                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(images);
                    if (imagesArray != null && imagesArray.Count > 0)
                    {
                        if (StoreName == "GamerChoice")
                        {
                            for (int i = 0; i < imagesArray.Count; i++)
                            {
                                EbayImagesList += "<PictureURL>" + baseUrl + imagesArray[i].EditedImageUrl + "</PictureURL>";

                                html += "<div class='thumbs-row '>" +
                                            " <div class='thumb-item'>" +
                                                "<a class='thumb' href='#img" + i + "'> <img src='" + baseUrl + imagesArray[i].EditedImageUrl + "' alt=''> </a></div></div>";

                                html2 += "<img id='img" + i + "' src='" + baseUrl + imagesArray[i].EditedImageUrl + "' alt=''>";
                            }
                            html2 += "<img id='default' src='" + baseUrl + imagesArray[0].EditedImageUrl + "' alt=''>";
                        }
                        else
                        {
                            for (int i = 0; i < imagesArray.Count; i++)
                            {
                                EbayImagesList += "<PictureURL>" + baseUrl + imagesArray[i].imageUrl + "</PictureURL>";

                                html += "<div class='thumbs-row '>" +
                                            " <div class='thumb-item'>" +
                                                "<a class='thumb' href='#img" + i + "'> <img src='" + baseUrl + imagesArray[i].imageUrl + "' alt=''> </a></div></div>";

                                html2 += "<img id='img" + i + "' src='" + baseUrl + imagesArray[i].imageUrl + "' alt=''>";
                            }
                            html2 += "<img id='default' src='" + baseUrl + imagesArray[0].imageUrl + "' alt=''>";
                        }

                    }
                }
                txt = txt.Replace("[Images]", html);
                txt = txt.Replace("[Images2]", html2);
                txt = txt.Replace("<![CDATA[", "");
                txt = txt.Replace("]]>", "");
            }
            catch (Exception ex)
            {
                txt = ex.Message.ToString();
            }
            return txt;
        }

        List<ScrappedProductDetail> GetScrappedListOfProducts(ApplicationDbContext dbContext, string upc, int scrapingMod = 1, string orderPrices = "")
        {
            try
            {
                string key = "c2f1512745b1ea789c1048dc927484f9";
                //string key = "57cf05b11e86e7d42096bcd371a2a639";
                //string source = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_sadis=500&_fspt=1";
                string source = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&rt=nc&LH_BIN=1&LH_Sold=1&_ipg=400&rt=nc&_stpos=61701&_fspt=1";
                string sourceListing = $"https://www.ebay.com/sch/i.html?_from=R40&_nkw={upc}&_sacat=0&LH_TitleDesc=0&LH_PrefLoc=1&_ipg=400&LH_All=1";
                string Url = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={source}";
                string listingUrl = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={sourceListing}";
                string str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(str);
                var resultsCount = doc.DocumentNode.SelectNodes("//h1[@class=\"srp-controls__count-heading\"]");
                List<ScrappedProductDetail> list = new List<ScrappedProductDetail>();
                List<ScrappedProductDetail> listFiltered = new List<ScrappedProductDetail>();
                List<ScrappedProductDetailListing> list_listing = new List<ScrappedProductDetailListing>();
                List<ScrappedProductDetailListing> listFiltered_listing = new List<ScrappedProductDetailListing>();
                HtmlNode totalCount = null;
                foreach (var node in resultsCount)
                {
                    totalCount = node.SelectSingleNode(".//span[@class='BOLD']"); //That will get the first <h2> node
                    break;
                }

                var resultStringTotal = string.Join("", totalCount.InnerText.ToCharArray().Where(Char.IsDigit));
                int totalProductsCount = int.Parse(resultStringTotal);
                //int totalProductsCount = int.Parse(totalCount.InnerText.Replace(",", ""));
                int i = 1;
                while (totalProductsCount > 0)
                {
                    string _source = $"{source}&_pgn=" + i;
                    Url = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={_source}";
                    string _sourceListing = $"{sourceListing}&_pgn=" + i;
                    listingUrl = $"http://api.scraperapi.com/?country_code=us&api_key={key}&ultra_premium=true&&session_number=123&url={_sourceListing}";
                    str = new TimedWebClient { Timeout = 90000 }.DownloadString(scrapingMod == 1 ? Url : listingUrl);
                    doc = new HtmlDocument();
                    doc.LoadHtml(str);
                    var productsList = doc.DocumentNode.SelectNodes("//li[contains(@class,'s-item s-item__pl-on-bottom') or contains(@class,'s-item__etrs-text') or contains(@class,'s-item s-item__pl-on-bottom s-item__before-answer')]");
                    if (productsList == null)
                    {
                        return new List<ScrappedProductDetail>();
                    }
                    else
                    {
                        foreach (var item in productsList)
                        {
                            var heading = item.SelectSingleNode(".//a[@class='s-item__link']");
                            var headingLink = item.SelectSingleNode(".//a[@class='s-item__link']");
                            var imageLink = item.SelectSingleNode(".//img[@class='s-item__image-img']");
                            var price = item.SelectSingleNode(".//span[@class='s-item__price']");
                            var shippingPrice = item.SelectSingleNode(".//span[@class='s-item__shipping s-item__logisticsCost']");
                            var condition = item.SelectSingleNode(".//span[@class='SECONDARY_INFO']");
                            var soldDate = item.SelectSingleNode(".//span[@class='POSITIVE']");
                            var sellerStatus = item.SelectSingleNode(".//span[@class='s-item__etrs']");
                            var sponsored_data = item.SelectNodes(".//div[@class='s-item__detail s-item__detail--primary']");
                            var sponsored = item.SelectSingleNode(".//div[@class='s-item__detail s-item__detail--primary']");
                            //foreach (var sp in sponsored_data)
                            //{
                            //    sponsored = sp;
                            //}
                            if (scrapingMod == 1)
                            {
                                ScrappedProductDetail detail = new ScrappedProductDetail()
                                {
                                    Upc = upc,
                                    Title = heading != null ? heading.InnerText.Replace("Opens in a new window or tab", "") : "", // to replace the specific text with blank : "",
                                    TitleLink = headingLink != null ? headingLink.GetAttributeValue("href", null) + "," + source + "," + sourceListing : "",
                                    ImageLink = imageLink != null ? imageLink.GetAttributeValue("src", null) : "",
                                    Price = price != null ? price.InnerText : "",
                                    ShippingPrice = shippingPrice != null ? shippingPrice.InnerText.Split(' ')[0] : "",
                                    Condition = condition != null ? condition.InnerText : "",
                                    SoldDate = soldDate != null ? soldDate.InnerText : "",
                                    SellerStatus = sellerStatus != null ? sellerStatus.InnerText : "",
                                    UpdatedDateTime = DateTime.Now.ToString(),
                                    ScrapppedDateTime = DateTime.Now.ToString(),
                                };
                                if (detail.SellerStatus.Contains("Top"))
                                {
                                    detail.SellerStatus = "Top Rated Seller";
                                }
                                if (detail.ShippingPrice != "Free" && detail.ShippingPrice != "Shipping" && detail.ShippingPrice != "" && !detail.Price.Contains("to"))
                                {
                                    double totalPrice = double.Parse(detail.Price.Substring(1, detail.Price.Length - 2)) + double.Parse(detail.ShippingPrice.Substring(2, detail.ShippingPrice.Length - 2));
                                    detail.TotalPrice = '$' + String.Format("{0:0.00}", totalPrice);
                                }
                                else
                                {
                                    if (!detail.Price.Contains("to"))
                                    {
                                        detail.TotalPrice = detail.Price;
                                    }
                                    else
                                    {
                                        int zeroprice = 0;
                                        detail.TotalPrice = '$' + String.Format("{0:0.00}", zeroprice);
                                    }
                                }
                                //if (!string.IsNullOrEmpty(detail.SoldDate))
                                //{
                                //dbContext.ScrappedProductDetail.Add(detail);
                                //dbContext.SaveChanges();
                                // if (!sponsored.InnerText.Contains("Sponsored"))
                                // {
                                list.Add(detail);
                                //}
                                //}

                            }
                            else
                            {
                                ScrappedProductDetailListing detail = new ScrappedProductDetailListing()
                                {
                                    Upc = upc,
                                    Title = heading != null ? heading.InnerText.Replace("Opens in a new window or tab", "") : "", // to replace the specific text with blank : "",
                                    TitleLink = headingLink != null ? headingLink.GetAttributeValue("href", null) + "," + source + "," + listingUrl : "",
                                    ImageLink = imageLink != null ? imageLink.GetAttributeValue("src", null) : "",
                                    Price = price != null ? price.InnerText : "",
                                    ShippingPrice = shippingPrice != null ? shippingPrice.InnerText.Split(' ')[0] : "",
                                    Condition = condition != null ? condition.InnerText : "",
                                    SoldDate = soldDate != null ? soldDate.InnerText : "",
                                    SellerStatus = sellerStatus != null ? sellerStatus.InnerText : "",
                                    UpdatedDateTime = DateTime.Now.ToString(),
                                    ScrappedDateTime = DateTime.Now.ToString(),

                                };
                                if (detail.SellerStatus.Contains("Top"))
                                {
                                    detail.SellerStatus = "Top Rated Seller";
                                }
                                if (detail.ShippingPrice != "Free" && detail.ShippingPrice != "Shipping" && detail.ShippingPrice != "" && !detail.Price.Contains("to"))
                                {
                                    double totalPrice = double.Parse(detail.Price.Substring(1, detail.Price.Length - 2)) + double.Parse(detail.ShippingPrice.Substring(2, detail.ShippingPrice.Length - 2));
                                    detail.TotalPrice = '$' + String.Format("{0:0.00}", totalPrice);
                                }
                                else
                                {
                                    //if (!detail.Price.Contains("to"))
                                    detail.TotalPrice = detail.Price;
                                }
                                //if (!string.IsNullOrEmpty(detail.SoldDate))
                                //{
                                //dbContext.ScrappedProductDetail.Add(detail);
                                //dbContext.SaveChanges();
                                list_listing.Add(detail);
                                //}

                            }

                        }
                    }

                    totalProductsCount = totalProductsCount - 60;
                    i++;
                }
                if (scrapingMod == 1)
                {
                    List<ScrappedProductDetail> list_DB = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc && !string.IsNullOrEmpty(x.SoldDate)).ToList();
                    list.RemoveAt(0);
                    if (list_DB != null && list_DB.Count > 0)
                    {
                        DateTime maxDate = list_DB.Max(i => DateTime.Parse(i.SoldDate.Split("Sold")[1].Trim()));
                        foreach (var item in list)
                        {
                            if (!string.IsNullOrEmpty(item.SoldDate))
                            {
                                DateTime myDate = DateTime.Parse(item.SoldDate.Split("Sold")[1].Trim());
                                if (myDate > maxDate)
                                {
                                    item.ScrapppedDateTime = DateTime.Now.ToString();
                                    dbContext.ScrappedProductDetail.Add(item);
                                    dbContext.SaveChanges();
                                }
                            }
                            //else
                            //{

                            //    dbContext.ScrappedProductDetail.Add(item);
                            //    dbContext.SaveChanges();
                            //}
                            listFiltered.Add(item);
                        }
                    }
                    else
                    {
                        foreach (var item in list)
                        {
                            item.ScrapppedDateTime = DateTime.Now.ToString();
                            dbContext.ScrappedProductDetail.Add(item);
                            dbContext.SaveChanges();
                            listFiltered.Add(item);
                        }
                    }
                }
                else
                {
                    List<ScrappedProductDetailListing> list_DB = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).ToList();
                    list_listing.RemoveAt(0);
                    if (list_DB != null && list_DB.Count > 0)
                    {
                        foreach (var item in list_listing)
                        {
                            if (!string.IsNullOrEmpty(item.SoldDate))
                            {
                                DateTime myDate = DateTime.Parse(item.SoldDate.Split("Sold")[1].Trim());
                                DateTime maxDate = list_DB.Max(i => DateTime.Parse(i.SoldDate.Split("Sold")[1].Trim()));

                                if (myDate > maxDate)
                                {
                                    item.ScrappedDateTime = DateTime.Now.ToString();
                                    dbContext.ScrappedProductDetailListing.Add(item);
                                    dbContext.SaveChanges();
                                }
                            }
                            //else
                            //{

                            //    dbContext.ScrappedProductDetailListing.Add(item);
                            //    dbContext.SaveChanges();
                            //}
                            listFiltered_listing.Add(item);
                        }
                    }
                    else
                    {
                        foreach (var item in list_listing)
                        {
                            item.UpdatedDateTime = DateTime.Now.ToString();
                            dbContext.ScrappedProductDetailListing.Add(item);
                            dbContext.SaveChanges();
                            listFiltered_listing.Add(item);
                        }
                    }
                }

                ApiLogs("WebScrapping/GetScrappedListOfProducts", "Success GetScrappedListOfProducts", true);
                if (scrapingMod == 1)
                {
                    listFiltered = dbContext.ScrappedProductDetail.Where(x => x.Upc == upc).ToList();
                    foreach (var item in listFiltered)
                    {
                        item.ScrapppedDateTime = DateTime.Now.ToString();
                        dbContext.SaveChanges();
                        break;
                    }
                    return listFiltered;
                }
                else
                {
                    var listing = dbContext.ScrappedProductDetailListing.Where(x => x.Upc == upc).ToList();
                    foreach (var item in listing)
                    {
                        item.ScrappedDateTime = DateTime.Now.ToString();
                        dbContext.SaveChanges();
                        break;
                    }
                    listFiltered = listing.Select(x => new ScrappedProductDetail
                    {
                        Id = x.Id,
                        Title = x.Title,
                        TitleLink = x.TitleLink,
                        ImageLink = x.ImageLink,
                        Upc = x.Upc,
                        Price = x.Price,
                        ShippingPrice = x.ShippingPrice,
                        TotalPrice = x.TotalPrice,
                        Condition = x.Condition,
                        Location = x.Location,
                        ProductReviewsCount = x.ProductReviewsCount,
                        SoldDate = x.SoldDate,
                        UpdatedDateTime = x.UpdatedDateTime,
                        SellerStatus = x.SellerStatus,
                        ScheduleInterval = x.ScheduleInterval,
                        ScrapppedDateTime = x.ScrappedDateTime
                    }).ToList();

                    return listFiltered;
                }
            }
            catch (Exception e)
            {
                ApiLogs("WebScrapping/GetScrappedListOfProducts", e.Message, false);
                return new List<ScrappedProductDetail>();
            }
        }



    }
}
