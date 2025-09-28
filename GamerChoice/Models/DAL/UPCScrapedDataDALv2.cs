using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;

namespace Sku_scanning_app.Models.DAL
{
    public class UPCScrapedDataDALv2

    {
        //ReturnMessage returnMessage = new ReturnMessage();
        public UPCScrapedDataInfo ScrapUPCData(GetLogsForScanningProductHelperV2 Obj, ApplicationDbContext dbContext, string APIName, string LogMessage, bool IgnoreCategory = false)
        {

            UPCScrapedDataInfo uPCScrapedDataInfo = new UPCScrapedDataInfo();
            Controllers_Db Controllers_Db_data = null;
            var data = dbContext.UPCScrapedData.Where(x => (x.UPC == Obj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(Obj.UPC)))).FirstOrDefault();
            if (data == null || Obj.isForScrap == true || Obj.isForPartialScrap == true)
            {
                var setting = dbContext.Settings.Select(x => x.MenifestDbSwitch).FirstOrDefault();
                string productName = null;
                if (setting != null && setting == true)
                {
                    var Result = dbContext.ManifestDB.Where(x => x.UPC == Obj.UPC).FirstOrDefault();
                    if (Result != null)
                    {
                        if (Result.NewProductTitle != null)
                        {
                            productName = Result.NewProductTitle;
                        }
                        else
                        {
                            productName = Result.Title;
                        }
                    }
                }
                if (data == null && Obj.isForScrap ==false)
                {
                    Controllers_Db_data = new Controllers_Db();
                    Controllers_Db_data = dbContext.Controllers_Db.Where(x => x.UPC == Obj.UPC).FirstOrDefault();
                    if (Controllers_Db_data != null)
                    {
                        data = new UPCScrapedData
                        {
                            ProductName = Controllers_Db_data.Product_Name,
                            UniqueID = Convert.ToDouble(Controllers_Db_data.UniqueID),
                            UPC = Controllers_Db_data.UPC,
                            CategoryID = Controllers_CategoryID,
                            Category = Controllers_Category
                        };
                    }
                }
                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                if (Obj.UPC.Contains("|"))
                {

                    Obj.UPC = Obj.UPC.Split("|")[1];
                }
                var item = eBayAPIsHelperObj.FindItemByKeywords(Obj.UPC);
                UPCFieldsData UPCFieldsDataObj = new UPCFieldsData();
                if (item.Ack == "Success" && item.SearchResult.Item.Count > 0)
                {
                    var GalleryImageUrl = item.SearchResult.Item[0].GalleryURL;
                    List<string> Items = new List<string>();
                    UPCScrapedData AddUPCScrapedDataObj = new UPCScrapedData();
                    UPCScrapedDataDAL scrapedDataDAL = new UPCScrapedDataDAL();

                    if (data != null && (data.CategoryID == null || IgnoreCategory == true))
                    {
                        AddUPCScrapedDataObj.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;
                        AddUPCScrapedDataObj.CategoryID = int.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                        AddUPCScrapedDataObj.UPC = Obj.UPC;
                        //UPCScrapedDataDAL scrapedDataDAL = new UPCScrapedDataDAL();
                        var returnValue = scrapedDataDAL.AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);

                        CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
                        categorySpecificsDAL.GetCategorySpecifics((int)AddUPCScrapedDataObj.CategoryID, dbContext, APIName, LogMessage);
                        goto OutOfScrapingv2;
                    }
                    if (data != null && Obj.isForScrap != true && Controllers_Db_data != null && data.CoverPicture == null)
                    {
                        Items.Add(item.SearchResult.Item[0].ItemId);
                        goto Controllers_Db_data_scrappingv2;
                    }
                    AddUPCScrapedDataObj.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;
                    AddUPCScrapedDataObj.CategoryID = Int32.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                    AddUPCScrapedDataObj.ePID = item.SearchResult.Item[0].ItemId;
                    AddUPCScrapedDataObj.UPC = Obj.UPC;

                    foreach (var Item in item.SearchResult.Item)
                    {
                        Items.Add(Item.ItemId);
                    }
                Controllers_Db_data_scrappingv2:
                    if (Items != null && Items.Count > 0)
                    {
                        var resultingMessage = eBayAPIsHelperObj.GetMultipleItems(Items);
                        if (resultingMessage.Ack == "Success")
                        {
                            if (resultingMessage.Item.Count > 0)
                            {
                                if (data != null && Obj.isForScrap != true && Controllers_Db_data != null && data.CoverPicture == null)
                                {
                                    data.CoverPicture = resultingMessage.Item[0].PictureURL[0];
                                    goto OutOfScrapingv2;
                                }
                                var ItemImageUrl = resultingMessage.Item[0].PictureURL[0]; // if item image exist then save item image else save UPC gallery picture
                                if (ItemImageUrl != null)
                                {
                                    GalleryImageUrl = ItemImageUrl;
                                }
                                List<ItemSpecifics> itemSpecificsList = new List<ItemSpecifics>();
                                List<string> Publisher_List = new List<string>();
                                List<int> ReleaseYear_List = new List<int>();
                                List<string> Platform_List = new List<string>();
                                List<string> Genre_List = new List<string>();
                                List<string> Rating_List = new List<string>();
                                List<string> UniqueID_List = new List<string>();
                                List<string> PriceChartingID_List = new List<string>();
                                List<string> DiscCount_List = new List<string>();
                                List<ProductPoints> ProductPointsList = new List<ProductPoints>();

                                foreach (var SecondAPIItem in resultingMessage.Item)
                                {
                                    ProductPoints ProductPoints = new ProductPoints();
                                    ProductPoints.ProductID = SecondAPIItem.ItemID;
                                    ProductPoints.ProductName = SecondAPIItem.Title;
                                    if (SecondAPIItem.ItemSpecifics != null)
                                    {
                                        var NameValueList = SecondAPIItem.ItemSpecifics.NameValueList;
                                        if (NameValueList != null && NameValueList.Count > 0)
                                        {
                                            foreach (var NameValue in NameValueList)
                                            {
                                                var isExist = itemSpecificsList.Where(x => x.Name == NameValue.Name).FirstOrDefault();
                                                if (isExist == null)
                                                {
                                                    ItemSpecifics itemSpecificsObj = new ItemSpecifics();
                                                    itemSpecificsObj.Name = NameValue.Name;
                                                    itemSpecificsObj.Value = NameValue.Value;
                                                    if (itemSpecificsObj != null)
                                                    {
                                                        itemSpecificsList.Add(itemSpecificsObj);
                                                    }
                                                }
                                                if (NameValue.Name == "Publisher")
                                                {
                                                    Publisher_List.Add(NameValue.Value);
                                                    ProductPoints.Publisher = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Release Year")
                                                {
                                                    try
                                                    {
                                                        ReleaseYear_List.Add(Int32.Parse(NameValue.Value));
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        //var Year = DateTime.Parse(NameValue.Value).Year;
                                                        //ReleaseYear_List.Add(Year);
                                                    }
                                                    ProductPoints.ReleaseYear = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Platform")
                                                {
                                                    Platform_List.Add(NameValue.Value);
                                                    ProductPoints.Platform = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Genre")
                                                {
                                                    Genre_List.Add(NameValue.Value);
                                                    ProductPoints.Genre = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Rating")
                                                {
                                                    Rating_List.Add(NameValue.Value);
                                                    ProductPoints.Rating = NameValue.Value;
                                                }
                                                else if (NameValue.Name.Replace(" ", "").ToLower().Contains("pricecharting") == true)
                                                {
                                                    PriceChartingID_List.Add(NameValue.Value.ToString());
                                                    ProductPoints.pricecharting = NameValue.Value;
                                                }
                                                else if (NameValue.Name.Replace(" ", "").ToLower().Contains("disccount") == true) // disc count
                                                {
                                                    DiscCount_List.Add(NameValue.Value.ToString());
                                                    ProductPoints.disccount = NameValue.Value;
                                                }
                                            }
                                        }
                                    }
                                    ProductPointsList.Add(ProductPoints);
                                }
                                if (Publisher_List != null && Publisher_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.Publisher = Publisher_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (ReleaseYear_List != null && ReleaseYear_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.ReleaseYear = ReleaseYear_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (Platform_List != null && Platform_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.Platform = Platform_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                    ProductPointsList.Where(x => x.Platform == AddUPCScrapedDataObj.Platform).ToList().ForEach(x => x.Point += 1);
                                }
                                if (Genre_List != null && Genre_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.Genre = Genre_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (Rating_List != null && Rating_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.ESRB_Rating = Rating_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (PriceChartingID_List != null && PriceChartingID_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.PriceChartingID = PriceChartingID_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (DiscCount_List != null && DiscCount_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.DiscCount = DiscCount_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (ProductPointsList != null && ProductPointsList.Count > 0)
                                {
                                    if (Obj.isForPartialScrap != true || (data != null && data.ProductName == null))
                                    {
                                        //  UPCScrapedDataDAL scrapedDataDAL = new UPCScrapedDataDAL();
                                        AddUPCScrapedDataObj.ProductName = scrapedDataDAL.GetProductNameByOldAlgo(ProductPointsList, dbContext);
                                    }
                                }
                               // UPCFieldsData UPCFieldsDataObj = new UPCFieldsData();
                                if (Obj.isForPartialScrap == true)
                                {
                                    UPCFieldsDataObj = new UPCFieldsData
                                    {
                                        UPC = AddUPCScrapedDataObj.UPC,
                                        CategoryId = AddUPCScrapedDataObj.CategoryID,
                                        IsScraped = true,
                                        FieldValues = JsonConvert.SerializeObject(itemSpecificsList)
                                    };
                                    if (AddUPCScrapedDataObj.UniqueID == null)
                                    {
                                        if (data == null || (data != null && data.UniqueID == null))
                                        {
                                            int UniqueID;
                                            var SKUdb_UniqueID = dbContext.SKUDb.Select(x => x.UniqueId).Max() + 1;
                                            var UPCScrapedData_UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max() + 1;
                                            if (SKUdb_UniqueID > UPCScrapedData_UniqueID)
                                            {
                                                UniqueID = (int)SKUdb_UniqueID;
                                            }
                                            else
                                            {
                                                UniqueID = (int)UPCScrapedData_UniqueID;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = UniqueID;
                                        }
                                        else
                                        {
                                           // UPCScrapedDataDAL scrapedDataDAL = new UPCScrapedDataDAL();
                                            var returnData = scrapedDataDAL.CheckUPCandUniqueIdDuplicationInUpcScrapedData(dbContext, data.UPC, data.UniqueID);
                                            if (returnData != null && returnData.code != null && returnData.code != 200)
                                            {
                                                //return returnData.Message;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = data.UniqueID;
                                        }
                                    }
                                    UPCFieldsDataObj.UniqueId = (int)AddUPCScrapedDataObj.UniqueID;

                                    //uPCScrapedDataDAL.AddOrUpdateUPCFieldsData(UPCFieldsDataObj, APIName, LogMessage, dbContext);
                                    //return UPCFieldsDataObj;

                                    var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == UPCFieldsDataObj.UPC && x.CategoryId == UPCFieldsDataObj.CategoryId).FirstOrDefault();
                                    if (UPCFieldsData != null)
                                    {
                                        List<ItemSpecifics> NewList = new List<ItemSpecifics>();
                                        if (UPCFieldsData.FieldValues == null)
                                        {
                                            var NewItemSpecificsListJson = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsDataObj.FieldValues);

                                            foreach (var itemSpecific in NewItemSpecificsListJson)
                                            {
                                                if (itemSpecific.Value.ToLower() == "n/a")
                                                {
                                                    itemSpecific.Value = "";
                                                }
                                                NewList.Add(itemSpecific);
                                            }
                                        }
                                        else
                                        {
                                            var OldItemSpecificsListJson = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData.FieldValues);
                                            var NewItemSpecificsListJson = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsDataObj.FieldValues);

                                            foreach (var itemSpecific in NewItemSpecificsListJson)
                                            {
                                                var tempOldItemSpecific = OldItemSpecificsListJson.Where(x => x.Name == itemSpecific.Name).FirstOrDefault();
                                                if (tempOldItemSpecific == null)
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(itemSpecific);
                                                }
                                                else if (string.IsNullOrEmpty(tempOldItemSpecific.Value))
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(itemSpecific);
                                                }
                                                else
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(tempOldItemSpecific);
                                                }
                                            }
                                            foreach (var itemSpecific in OldItemSpecificsListJson)
                                            {
                                                var tempNewListItemSpecific = NewList.Where(x => x.Name == itemSpecific.Name).FirstOrDefault();
                                                if (tempNewListItemSpecific == null)
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(itemSpecific);
                                                }
                                            }
                                        }

                                        UPCFieldsDataObj.FieldValues = JsonConvert.SerializeObject(NewList);
                                    }
                                    //else
                                    //{
                                    //    UPCFieldsDataObj.FieldValues = JsonConvert.SerializeObject(UPCFieldsData);
                                    //}

                                    uPCScrapedDataInfo.uPCFieldsData = UPCFieldsDataObj;

                                }
                                if (Obj.isForScrap == true || data ==null)
                                {
                                    string UpcItemSpecificNameAndValues = JsonConvert.SerializeObject(itemSpecificsList);
                                    UPCFieldsDataObj = new UPCFieldsData
                                    {
                                        UPC = AddUPCScrapedDataObj.UPC,
                                        CategoryId = AddUPCScrapedDataObj.CategoryID,
                                        FieldValues = UpcItemSpecificNameAndValues,
                                        IsScraped = true
                                    };
                                    if (AddUPCScrapedDataObj.UniqueID == null)
                                    {
                                        if (data == null || (data != null && data.UniqueID == null))
                                        {
                                            int UniqueID;
                                            var SKUdb_UniqueID = dbContext.SKUDb.Select(x => x.UniqueId).Max() + 1;
                                            var UPCScrapedData_UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max() + 1;
                                            if (SKUdb_UniqueID > UPCScrapedData_UniqueID)
                                            {
                                                UniqueID = (int)SKUdb_UniqueID;
                                            }
                                            else
                                            {
                                                UniqueID = (int)UPCScrapedData_UniqueID;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = UniqueID;
                                        }
                                        else
                                        {
                                            // UPCScrapedDataDAL scrapedDataDAL = new UPCScrapedDataDAL();
                                            var returnData = scrapedDataDAL.CheckUPCandUniqueIdDuplicationInUpcScrapedData(dbContext, data.UPC, data.UniqueID);
                                            if (returnData != null && returnData.code != null && returnData.code != 200)
                                            {
                                                //return returnData.Message;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = data.UniqueID;
                                        }
                                    }
                                    UPCFieldsDataObj.UniqueId = (int)AddUPCScrapedDataObj.UniqueID;
                                    //AddUPCScrapedDataObj.ProductName = item.SearchResult.Item[0].Title;
                                    if (data != null && data.CoverPicture == null && !File.Exists(BaseUrl + data.CoverPicture))
                                    {
                                        AddUPCScrapedDataObj.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                                    }
                                    //else
                                    //{
                                    //    AddUPCScrapedDataObj.CoverPicture = data.CoverPicture;
                                    //}
                                    //uPCScrapedDataDAL.AddOrUpdateUPCFieldsData(UPCFieldsDataObj, APIName, LogMessage, dbContext);
                                    //return UPCFieldsDataObj;
                                    uPCScrapedDataInfo.uPCFieldsData = UPCFieldsDataObj;

                                }
                                if (data == null)
                                {
                                    // UPCScrapedDataDAL scrapedDataDAL = new UPCScrapedDataDAL();
                                    scrapedDataDAL.AddOrUpdateUPCFieldsData(UPCFieldsDataObj, APIName, LogMessage, dbContext);
                                }
                                CategorySpecifics categorySpecificsObj = new CategorySpecifics
                                {
                                    EbayCategoryID = AddUPCScrapedDataObj.CategoryID,
                                    InternalCategory = AddUPCScrapedDataObj.Category
                                };
                                if (data != null && data.CoverPicture == null)
                                {
                                    data.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                                }

                                scrapedDataDAL.AddOrUpdateCategorySpecifics(categorySpecificsObj, dbContext);
                            }
                        }
                        data = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                        if (data == null)
                        {
                            if (productName != null)
                            {
                                AddUPCScrapedDataObj.ProductName = productName;
                            }
                            //AddUPCScrapedDataObj.ProductName = item.SearchResult.Item[0].Title;
                            AddUPCScrapedDataObj.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                            var returnValue =scrapedDataDAL.AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);

                            if (returnValue != null && returnValue != null && returnValue.code != 200)
                            {
                                //return returnValue.Message;
                            }
                            data = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                        }
                        else if (data != null && Obj.isForScrap == true) // in full scrapping we will return scraped name and cover picture 
                        {
                            data.ProductName = AddUPCScrapedDataObj.ProductName;
                            if (!File.Exists(BaseUrl + data.CoverPicture))
                            {
                                data.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                            }
                        }
                        else if (data.ProductName == null)
                        {
                            data.ProductName = AddUPCScrapedDataObj.ProductName;
                        }
                        else if (data.CoverPicture == null || !File.Exists(BaseUrl + data.CoverPicture))
                        {
                            data.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                        }
                    }
                }
                else
                {
                    ApiLogs(APIName, "item.ack_failure against " + Obj.UPC + " UPC", true);
                }
               // UPCFieldsDataObj
                var UPCFieldsDataResult = dbContext.UPCFieldsData.Where(x => x.UniqueId == data.UniqueID && x.CategoryId == data.CategoryID).FirstOrDefault();
                if (UPCFieldsDataResult == null)
                {
                    var FieldVal = "";
                   // UPCFieldsDataObj
                    if (UPCFieldsDataObj != null)
                    {
                        if (!string.IsNullOrEmpty(uPCScrapedDataInfo.uPCFieldsData.FieldValues))
                        {
                            FieldVal = uPCScrapedDataInfo.uPCFieldsData.FieldValues;
                        }
                    }
                    else
                    {
                        FieldVal = null;
                        ApiLogs(APIName, "Null_FieldValues against " + Obj.UPC + " UPC", true);
                    }

                    //if (!string.IsNullOrEmpty(a.uPCFieldsData.FieldValues))
                    //{
                    //    FieldVal = a.uPCFieldsData.FieldValues;
                    //}
                    //else
                    //{
                    //    FieldVal = null;
                    //    ApiLogs(APIName, "Null_FieldValues against " + objhelper.UPC + " UPC", true);
                    //}
                    UPCFieldsData objUPCFieldsData = new UPCFieldsData
                    {
                        CategoryId = Convert.ToInt32(data.CategoryID),
                        UPC = data.UPC,
                        FieldValues = FieldVal,
                        IsScraped = true,
                        UniqueId = Convert.ToInt32(data.UniqueID)
                    };
                    dbContext.UPCFieldsData.Add(objUPCFieldsData);
                    dbContext.SaveChanges();
                }
            }
        OutOfScrapingv2:
            if (data != null)
            {
                

                if (Obj.IsExludedNegativeWords == true)
                {
                    var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                    string negativeWordsList = "";
                    foreach (var negativeWord in negativeWords)
                    {
                        negativeWordsList += "+-" + negativeWord;
                    }
                    uPCScrapedDataInfo.eBaySalesUrl = GetEbaySalesUrl(Obj.UPC, Obj.BulkModeCondition, negativeWordsList);
                    uPCScrapedDataInfo.eBayMarketUrl = GetEbayMarketUrl(Obj.UPC, Obj.BulkModeCondition, negativeWordsList);
                    // User Conditions
                    uPCScrapedDataInfo.eBayMarketUrlUsed = GetEbayMarketUrl(Obj.UPC, "Used", negativeWordsList);
                    uPCScrapedDataInfo.eBaySalesUrlUsed = GetEbaySalesUrl(Obj.UPC, "Used", negativeWordsList);
                }
                else
                {
                    uPCScrapedDataInfo.eBayMarketUrl = GetEbayMarketUrl(Obj.UPC, Obj.BulkModeCondition);
                    uPCScrapedDataInfo.eBaySalesUrl = GetEbaySalesUrl(Obj.UPC, Obj.BulkModeCondition, null);
                    // User Conditions
                    uPCScrapedDataInfo.eBayMarketUrlUsed = GetEbayMarketUrl(Obj.UPC, "Used");
                    uPCScrapedDataInfo.eBaySalesUrlUsed = GetEbaySalesUrl(Obj.UPC, "Used");
                }

                //if (data.CoverPicture != null  && data.CoverPicture.Contains("/ScrapedUPCImages/") == false && Obj.isForPartialScrap != true)
                //{
                //    var CoverPicture = "";
                //    if (!File.Exists(BaseUrl + data.CoverPicture))
                //    {
                //        CoverPicture = DownloadImageFromURL(data.CoverPicture, "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");

                //    }

                //    if (CoverPicture != "" && CoverPicture != null)
                //    {
                //        data.CoverPicture = CoverPicture;
                //        //dbContext.SaveChanges();
                //    }
                //}
                if (data.UniqueID != null && Obj.BulkModeCondition != null)
                {
                    UPCScrapedDataDAL dAL = new UPCScrapedDataDAL();
                    uPCScrapedDataInfo.SKU = dAL.GetLogsSku(data.UPC, (int?)data.UniqueID, Obj.BulkModeCondition, dbContext, "UPCScrapedDataInfov2");
                }
                uPCScrapedDataInfo.Id = data.Id;
                uPCScrapedDataInfo.ProductName = data.ProductName;
                uPCScrapedDataInfo.UniqueID = data.UniqueID;
                uPCScrapedDataInfo.Category = data.Category;
                uPCScrapedDataInfo.CategoryID = data.CategoryID;
                uPCScrapedDataInfo.GameName = data.GameName;
                uPCScrapedDataInfo.UPC = data.UPC;
                uPCScrapedDataInfo.Platform = data.Platform;
                uPCScrapedDataInfo.Genre = data.Genre;
                uPCScrapedDataInfo.ASIN = data.ASIN;
                uPCScrapedDataInfo.ePID = data.ePID;
                uPCScrapedDataInfo.PriceChartingID = data.PriceChartingID;
                uPCScrapedDataInfo.ESRB_Rating = data.ESRB_Rating;
                uPCScrapedDataInfo.Publisher = data.Publisher;
                uPCScrapedDataInfo.ReleaseYear = data.ReleaseYear;
                uPCScrapedDataInfo.DiscCount = data.DiscCount;
                uPCScrapedDataInfo.CoverPicture = data.CoverPicture;
                uPCScrapedDataInfo.IsCoverPictureShow = data.IsCoverPictureShow;
                uPCScrapedDataInfo.Isverified = data.Isverified;
            }
            return uPCScrapedDataInfo;
        }
    }
}
