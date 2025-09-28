using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Xml2CSharp;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetMultipleItems;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
namespace Sku_scanning_app.Models.Helpers.UPCReportHelper
{
    public class UPCReportHelper
    {
        public UPCScrapedData GetUPCSpecificsForExcel(string UPC)
        {
            var APIName = "";
            try
            {
                UPCScrapedData AddUPCScrapedDataObj = new UPCScrapedData();
                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                List<ProductPoints> ProductPointsList = new List<ProductPoints>();
                if (UPC.Contains("|"))
                {

                    UPC = UPC.Split("|")[1];
                }
                var item = eBayAPIsHelperObj.FindItemByKeywords(UPC);
                if (item.Ack == "Success" && item.SearchResult.Item.Count > 0)
                {
                    var GalleryImageUrl = item.SearchResult.Item[0].GalleryURL;
                    List<string> Items = new List<string>();
                    

                    AddUPCScrapedDataObj.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;
                    AddUPCScrapedDataObj.CategoryID = Int32.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                    AddUPCScrapedDataObj.ePID = item.SearchResult.Item[0].ItemId;
                    AddUPCScrapedDataObj.UPC = UPC;
                    CategorySpecificsDAL objCategorySpecificsDAL = new CategorySpecificsDAL();
                   
                    //foreach (var Item in item.SearchResult.Item)
                    //{
                    //    Items.Add(Item.ItemId);
                    //}

                    //if (Items != null && Items.Count > 0)
                    //{
                    //    var resultingMessage = eBayAPIsHelperObj.GetMultipleItems(Items);
                    //    if (resultingMessage.Ack == "Success")
                    //    {
                    //        if (resultingMessage.Item.Count > 0)
                    //        {
                    //            var ItemImageUrl = resultingMessage.Item[0].PictureURL[0]; // if item image exist then save item image else save UPC gallery picture
                    //            if (ItemImageUrl != null)
                    //            {
                    //                GalleryImageUrl = ItemImageUrl;
                    //            }
                    //            List<ItemSpecifics> itemSpecificsList = new List<ItemSpecifics>();
                    //            List<string> Publisher_List = new List<string>();
                    //            List<int> ReleaseYear_List = new List<int>();
                    //            List<string> Platform_List = new List<string>();
                    //            List<string> Genre_List = new List<string>();
                    //            List<string> Rating_List = new List<string>();
                    //            List<string> UniqueID_List = new List<string>();
                    //            List<string> PriceChartingID_List = new List<string>();
                    //            List<string> DiscCount_List = new List<string>();


                    //            foreach (var SecondAPIItem in resultingMessage.Item)
                    //            {
                    //                ProductPoints ProductPoints = new ProductPoints();
                    //                ProductPoints.ProductID = SecondAPIItem.ItemID;
                    //                ProductPoints.ProductName = SecondAPIItem.Title;
                    //                if (SecondAPIItem.ItemSpecifics != null)
                    //                {
                    //                    var NameValueList = SecondAPIItem.ItemSpecifics.NameValueList;
                    //                    if (NameValueList != null && NameValueList.Count > 0)
                    //                    {
                    //                        foreach (var NameValue in NameValueList)
                    //                        {
                    //                            var isExist = itemSpecificsList.Where(x => x.Name == NameValue.Name).FirstOrDefault();
                    //                            if (isExist == null)
                    //                            {
                    //                                ItemSpecifics itemSpecificsObj = new ItemSpecifics();
                    //                                itemSpecificsObj.Name = NameValue.Name;
                    //                                itemSpecificsObj.Value = NameValue.Value;
                    //                                if (itemSpecificsObj != null)
                    //                                {
                    //                                    itemSpecificsList.Add(itemSpecificsObj);
                    //                                }
                    //                            }
                    //                            if (NameValue.Name == "Publisher")
                    //                            {
                    //                                Publisher_List.Add(NameValue.Value);
                    //                                ProductPoints.Publisher = NameValue.Value;
                    //                            }
                    //                            else if (NameValue.Name == "Release Year")
                    //                            {
                    //                                try
                    //                                {
                    //                                    ReleaseYear_List.Add(Int32.Parse(NameValue.Value));
                    //                                }
                    //                                catch (Exception ex)
                    //                                {
                    //                                    //var Year = DateTime.Parse(NameValue.Value).Year;
                    //                                    //ReleaseYear_List.Add(Year);
                    //                                }
                    //                                ProductPoints.ReleaseYear = NameValue.Value;
                    //                            }
                    //                            else if (NameValue.Name == "Platform")
                    //                            {
                    //                                Platform_List.Add(NameValue.Value);
                    //                                ProductPoints.Platform = NameValue.Value;
                    //                            }
                    //                            else if (NameValue.Name == "Genre")
                    //                            {
                    //                                Genre_List.Add(NameValue.Value);
                    //                                ProductPoints.Genre = NameValue.Value;
                    //                            }
                    //                            else if (NameValue.Name == "Rating")
                    //                            {
                    //                                Rating_List.Add(NameValue.Value);
                    //                                ProductPoints.Rating = NameValue.Value;
                    //                            }
                    //                            else if (NameValue.Name.Replace(" ", "").ToLower().Contains("pricecharting") == true)
                    //                            {
                    //                                PriceChartingID_List.Add(NameValue.Value.ToString());
                    //                                ProductPoints.pricecharting = NameValue.Value;
                    //                            }
                    //                            else if (NameValue.Name.Replace(" ", "").ToLower().Contains("disccount") == true) // disc count
                    //                            {
                    //                                DiscCount_List.Add(NameValue.Value.ToString());
                    //                                ProductPoints.disccount = NameValue.Value;
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //                ProductPointsList.Add(ProductPoints);
                    //                ApiLogs(APIName, "Data Found in ProductPointsList", false);
                    //            }

                    //        }
                    //    }
                    //    //var returnValue = uPCScrapedDataDAL.AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);
                    //}
                }
                ApiLogs(APIName, "ProductPointsList not Empty", false);
                return AddUPCScrapedDataObj;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                throw;
            }
            
        }

        public GetMultipleItemsResponsetest GetData(string UPC,int? RecordNo=10)
        {
            try
            {
                UPCScrapedData AddUPCScrapedDataObj = new UPCScrapedData();
                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                List<ProductPoints> ProductPointsList = new List<ProductPoints>();
                GetMultipleItemsResponsetest Obj = new GetMultipleItemsResponsetest();
                if (UPC.Contains("|"))
                {

                    UPC = UPC.Split("|")[1];
                }
                var item = eBayAPIsHelperObj.FindItemByKeywords(UPC, RecordNo);
                if (item.Ack == "Success" && item.SearchResult.Item.Count > 0)
                {
                    var GalleryImageUrl = item.SearchResult.Item[0].GalleryURL;
                    List<string> Items = new List<string>();


                    AddUPCScrapedDataObj.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;
                    AddUPCScrapedDataObj.CategoryID = Int32.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                    AddUPCScrapedDataObj.ePID = item.SearchResult.Item[0].ItemId;
                    AddUPCScrapedDataObj.UPC = UPC;
                    CategorySpecificsDAL objCategorySpecificsDAL = new CategorySpecificsDAL();

                    foreach (var Item in item.SearchResult.Item)
                    {
                        Items.Add(Item.ItemId);
                    }

                    if (Items != null && Items.Count > 0)
                    {
                        
                        Obj = eBayAPIsHelperObj.GetMultipleItem(Items);
                        if (Obj.Ack == "Success")
                        {
                            return Obj;
                        }
                        //var returnValue = uPCScrapedDataDAL.AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);
                    }
                }
                
                return Obj;
            }
            catch (Exception ex)
            {
                
                throw;
            }
        }
        public class ColumnList
        {
            public string ColumnNo { get; set; }
            public string ColumnName { get; set; }
        }

        public class ColumnNameAndValue
        {
            public string ColumnNo { get; set; }
            public string ColumnName { get; set; }

            public string ColumnValue { get; set; }
        }
    }
}
