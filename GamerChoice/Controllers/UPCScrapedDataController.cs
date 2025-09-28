using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.LogsHelper;

namespace Sku_scanning_app.Controllers
{
    [Route("api/UPCScrapedData")]
    [ApiController]
    [Obsolete]
    public class UPCScrapedDataController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        private readonly LogsController _logsController;
        public static IHostingEnvironment _environment;
        public UPCScrapedDataController(ApplicationDbContext context, IHostingEnvironment environment, LogsController logsController)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
            _logsController = logsController;
        }

        string APIName = "api/UPCScrapedData/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();
        ConstantHelpers constantHelpers = new ConstantHelpers();
        UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
        LogsDAL logsDAL = new LogsDAL();
        [Route("AddUPCScrapedData")]
        [HttpPost]
        public object AddUPCScrapedData(UPCScrapedDataInfo AddUPCScrapedDataObj)
        {
            APIName = APIName + "AddUPCScrapedData";
            LogMessage = ConstantHelpers.AddData;
            return uPCScrapedDataDAL.UPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext, AddUPCScrapedDataObj.ItemSpecifics);
        }

        [Route("UpdateUPCScrapedData")]
        [HttpPost]
        public object UpdateUPCScrapedData(UPCScrapedDataInfo AddUPCScrapedDataObj)
        {
            APIName = APIName + "UpdateUPCScrapedData";
            LogMessage = ConstantHelpers.UpdateData;

            return uPCScrapedDataDAL.UPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext, AddUPCScrapedDataObj.ItemSpecifics);
        }

        [Route("DeleteUPCScrapedData")]
        [HttpPost]
        public object DeleteUPCScrapedData(UPCScrapedData AddUPCScrapedDataObj)
        {
            APIName = APIName + "DeleteUPCScrapedData";
            LogMessage = ConstantHelpers.DeleteData;

            return uPCScrapedDataDAL.DeleteUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);
        }

        [Route("GetUPCScrapedData")]
        [HttpGet]
        public object GetUPCScrapedData(string UPC)
        {
            APIName += "GetUPCScrapedData";
            LogMessage = GetData;
            BaseUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
            return uPCScrapedDataDAL.GetUPCScrapedData(UPC, BaseUrl, APIName, LogMessage, dbContext);
        }

        [Route("GetScrapedDataByFilters")]
        [HttpPost]
        public object GetScrapedDataByFilters(GetLogsForScanningProductHelper Obj)
        {
            try
            {
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                APIName += "GetScrapedDataByFilters";
                LogMessage = GetData;
                var data = new List<UPCScrapedDataHelperForData>();
                var DataTotal = new List<UPCScrapedDataHelper>();
                var TotalScrappedData = new List<UPCScrapedDataHelperClass>();

                data = dbContext.UPCScrapedDataHelperForData.FromSqlRaw("SP_Get_Scrapped_Data_By_Filters @p0,@p1,@p2,@p3,@p4,@p5", new object[] { Obj.ProductName, Obj.pageSize, Obj.pageNumber, Obj.Category, Obj.UPC, Obj.Brand }).ToList();
                var TotalData = dbContext.UPCScrapedDataHelperForData.FromSqlRaw("SP_Get_Scrapped_Data_By_Filters_Total_Count_Total @p0,@p1,@p2,@p3", new object[] { Obj.ProductName, Obj.Category, Obj.UPC, Obj.Brand }).ToList();

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        UPCScrapedDataHelperClass objUPCScrapedDataHelperClass = new UPCScrapedDataHelperClass
                        {
                            Id = item.Id,
                            Link = item.Link,
                            ProductName = item.ProductName,
                            UniqueID = item.UniqueID,
                            Category = item.Category,
                            GameName = item.GameName,
                            UPC = item.UPC,
                            Platform = item.Platform,
                            Genre = item.Genre,
                            ASIN = item.ASIN,
                            ePID = item.ePID,
                            PriceChartingID = item.PriceChartingID,
                            ESRB_Rating = item.ESRB_Rating,
                            Publisher = item.Publisher,
                            ReleaseYear = item.ReleaseYear,
                            DiscCount = item.DiscCount,
                            CoverPicture = item.CoverPicture,
                            UpdatedDateTime = item.UpdatedDateTime,
                            AddedDateTime = item.AddedDateTime,
                            Total = TotalData.Count()
                        };
                        TotalScrappedData.Add(objUPCScrapedDataHelperClass);

                    }
                }
                return TotalScrappedData;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetScrapedDataForScanningProduct")]
        [HttpPost]
        public object GetScrapedDataForScanningProduct(GetLogsForScanningProductHelper Obj)
        {
            try
            {
                APIName += "GetLogsForScanningProduct";
                LogMessage = GetData;
                UPCScrapedDataDAL dal = new UPCScrapedDataDAL();
                var Result = dal.ScrapUPCData(Obj, dbContext, APIName, LogMessage);
                UPCScrapedDataDAL objdal = new UPCScrapedDataDAL();
                GetLogsForScanningProductHelper objhelper = new GetLogsForScanningProductHelper
                {
                    Category = null,
                    isForScrap = true,
                    ScrapPartialData = false,
                    UPC = Obj.UPC,
                    ProductName = null,
                    Condition = null
                };

                if (Result.uPCFieldsData == null)
                {
                    var a = objdal.ScrapUPCData(objhelper, dbContext, APIName, LogMessage);
                    var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UniqueId == Result.UniqueID && x.CategoryId == Result.CategoryID).FirstOrDefault();
                    if (UPCFieldsData == null)
                    {
                        var FieldVal = "";
                        if (a.uPCFieldsData != null)
                        {
                            if (!string.IsNullOrEmpty(a.uPCFieldsData.FieldValues))
                            {
                                FieldVal = a.uPCFieldsData.FieldValues;
                            }
                        }
                        else
                        {
                            FieldVal = null;
                            ApiLogs(APIName, "Null_FieldValues against " + objhelper.UPC + " UPC", true);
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
                            CategoryId = Convert.ToInt32(Result.CategoryID),
                            UPC = Result.UPC,
                            FieldValues = FieldVal,
                            IsScraped = true,
                            UniqueId = Convert.ToInt32(Result.UniqueID)
                        };
                        dbContext.UPCFieldsData.Add(objUPCFieldsData);
                        dbContext.SaveChanges();
                    }
                }
                var fields = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == Result.CategoryID).FirstOrDefault();
                if (fields.Fields != null && (fields.Fields.Contains("+++") || fields.Fields.Contains("+++")))
                {
                    var tempValuesList = new List<object>();
                    CategorySpecifics_Visbility categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                    var FieldsList = fields.Fields.Split("+++");
                    if (FieldsList != null && FieldsList.Length > 0)
                    {
                        categorySpecificUsageConstaintValues.UsageConstraint = "required";
                        categorySpecificUsageConstaintValues.NameList = new List<CategorySpecificsAndVisibility>();
                        var ValuesList = FieldsList[0].Split(";");
                        if (ValuesList != null && ValuesList.Length > 0)
                        {
                            foreach (var value in ValuesList)
                            {
                                CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility
                                {
                                    Name = value
                                };
                                categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                            }
                        }
                        tempValuesList.Add(categorySpecificUsageConstaintValues);
                        if (FieldsList.Length > 1)
                        {
                            categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                            FieldsList = FieldsList[1].Split("---");
                            if (FieldsList != null && FieldsList.Length > 0)
                            {
                                categorySpecificUsageConstaintValues.UsageConstraint = "recommended";
                                categorySpecificUsageConstaintValues.NameList = new List<CategorySpecificsAndVisibility>();
                                ValuesList = FieldsList[0].Split(";");
                                if (ValuesList != null && ValuesList.Length > 0)
                                {
                                    foreach (var value in ValuesList)
                                    {
                                        CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility
                                        {
                                            Name = value
                                        };
                                        categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                                    }
                                }
                                tempValuesList.Add(categorySpecificUsageConstaintValues);
                                if (FieldsList.Length > 1)
                                {
                                    categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility
                                    {
                                        UsageConstraint = "optional",
                                        NameList = new List<CategorySpecificsAndVisibility>()
                                    };
                                    ValuesList = FieldsList[1].Split(";");
                                    if (ValuesList != null && ValuesList.Length > 0)
                                    {
                                        foreach (var value in ValuesList)
                                        {
                                            CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility
                                            {
                                                Name = value
                                            };
                                            categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                                        }
                                    }
                                    tempValuesList.Add(categorySpecificUsageConstaintValues);
                                }
                            }
                        }
                    }
                    Result.ItemSpecifics = JsonConvert.SerializeObject(tempValuesList);
                }
                else
                {
                    Result.ItemSpecifics = fields.Fields;
                }
                Result.ItemSpecifics = fields.Fields;
                ApiLogs(APIName, Result.ToString(), true);
                if (Obj.IsBulkMood !=null && Obj.IsBulkMood == true)
                {
                    Helper_LogsList helper_LogsList = new Helper_LogsList();
                    helper_LogsList.PrintOnly = false;
                    helper_LogsList.LogsList = new List<Helper_Logs>();
                    Helper_Logs helper_Logs = new Helper_Logs();
                    helper_Logs.ProductName = Result.ProductName;
                    helper_Logs.SKU = Result.SKU;
                    helper_Logs.Condition = Obj.Condition;
                    helper_Logs.UniqueID = Result.UniqueID;
                    helper_Logs.Platform = Result.Platform;
                    helper_Logs.UPC = Result.UPC;
                    helper_Logs.Category = Result.Category;
                    helper_Logs.AddedByUserEmail = Obj.addedByUserEmail;
                    helper_Logs.dpi = Obj.dpi;
                    helper_LogsList.LogsList.Add(helper_Logs);
                   var res =  _logsController.AddLogForBulkScannedProduct(helper_LogsList);

                    if (!string.IsNullOrEmpty(res.ToString()))
                    {
                        LogResponseForBulkScraped response = new LogResponseForBulkScraped();
                        response.coverPhoto = Result.CoverPicture;
                        response.categoryId = (int)Result.CategoryID;
                        response.LogsData = res;
                        return response;
                    }
                }
                return Result;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                returnMessage.code = 404;
                returnMessage.Message = ex.Message.ToString();
                return returnMessage;
            }
        }
        [Route("GetBulkScrapedDataForScanningProduct")]
        [HttpPost]
        public object GetBulkScrapedDataForScanningProduct(GetUnlistItemFilters GetUnlistItemFiltersObj)
        {
            try
            {
                APIName += "GetBulkScrapedDataForScanningProduct";
                LogMessage = GetData;
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                GetUnlistItemFiltersObj.PageNumber = 1;
                GetUnlistItemFiltersObj.PageSize = 10;
            callAgain:
                var GetItems = uPCScrapedDataDAL.MissingItemsForBulk(GetUnlistItemFiltersObj, dbContext);


                if (GetItems != null && GetItems.Count > 0)
                {
                    foreach (var item in GetItems)
                    {
                        GetLogsForScanningProductHelper Obj = new GetLogsForScanningProductHelper
                        {
                            UPC = item.UPC,
                            ScrapPartialData = true,
                            isForScrap = false
                        };
                        UPCScrapedDataDAL dal = new UPCScrapedDataDAL();
                        var GetFieldValues = dal.ScrapUPCData(Obj, dbContext, APIName, LogMessage);
                        var Result = dbContext.UPCFieldsData.Where(x => x.UPC == Obj.UPC).FirstOrDefault();
                        if (GetFieldValues != null && GetFieldValues.uPCFieldsData != null && string.IsNullOrEmpty(GetFieldValues.uPCFieldsData.FieldValues) == false)
                        {
                            if (Result == null)
                            {
                                var UPC = GetFieldValues.UPC;
                                var CategoryId = GetFieldValues.CategoryID;
                                var FieldValues = GetFieldValues.uPCFieldsData.FieldValues;
                                var UniqueId = (int)GetFieldValues.UniqueID;

                                UPCFieldsData ObjUPCFieldsData = new UPCFieldsData
                                {
                                    UPC = GetFieldValues.UPC,

                                    CategoryId = GetFieldValues.CategoryID,
                                    FieldValues = GetFieldValues.uPCFieldsData.FieldValues,
                                    IsScraped = true,
                                    UniqueId = (int)GetFieldValues.UniqueID
                                };
                                dbContext.UPCFieldsData.Add(ObjUPCFieldsData);
                                dbContext.SaveChanges();
                            }
                            else
                            {
                                Result.FieldValues = GetFieldValues.uPCFieldsData.FieldValues;
                                dbContext.SaveChanges();
                            }
                        }
                        ApiLogs(APIName, LogMessage, true);
                    }

                    GetUnlistItemFiltersObj.PageNumber++;
                    goto callAgain;
                }
                return true;

            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetUpcFieldsDataByUPCandCategoryId")]
        [HttpGet]
        public object GetUpcFieldsDataByUPCandCategoryId(string UPC, int CategoryId, int UniqueID)
        {
            try
            {
                APIName = APIName + "GetUpcFieldsDataByUPCandCategoryId";
                LogMessage = GetData;

                var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UniqueId == UniqueID && x.CategoryId == CategoryId).FirstOrDefault();
                if (UPCFieldsData == null)
                {
                    List<ItemSpecifics> itemSpecifics = new List<ItemSpecifics>();
                    var eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryId).FirstOrDefault();
                    if (eBayCategory != null)
                    {
                        var tempValuesList = new List<string>();
                        if (eBayCategory.Fields == null)
                        {
                            CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
                            var eBayCategoryResponse = categorySpecificsDAL.GetCategorySpecifics(CategoryId, dbContext, APIName, LogMessage);
                            eBayCategory.Fields = eBayCategoryResponse.Fields;
                        }
                        if (eBayCategory.Fields.Contains("+++") == true || eBayCategory.Fields.Contains("---") == true)
                        {
                            var FieldsList = eBayCategory.Fields.Split("+++");
                            if (FieldsList != null && FieldsList.Length > 0)
                            {
                                var ValuesList = FieldsList[0].Split(";");
                                if (ValuesList != null && ValuesList.Length > 0)
                                {
                                    foreach (var value in ValuesList)
                                    {
                                        tempValuesList.Add(value);
                                    }
                                }
                                if (FieldsList.Length > 1)
                                {
                                    FieldsList = FieldsList[1].Split("---");
                                    if (FieldsList != null && FieldsList.Length > 0)
                                    {
                                        ValuesList = FieldsList[0].Split(";");
                                        if (ValuesList != null && ValuesList.Length > 0)
                                        {
                                            foreach (var value in ValuesList)
                                            {
                                                tempValuesList.Add(value);
                                            }
                                        }
                                        if (FieldsList.Length > 1)
                                        {
                                            ValuesList = FieldsList[1].Split(";");
                                            if (ValuesList != null && ValuesList.Length > 0)
                                            {
                                                foreach (var value in ValuesList)
                                                {
                                                    tempValuesList.Add(value);
                                                }
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        else
                        {
                            var CategorySpecificUsageConstaintValues = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(eBayCategory.Fields);
                            if (CategorySpecificUsageConstaintValues != null && CategorySpecificUsageConstaintValues.Count > 0)
                            {
                                foreach (var CategorySpecificUsageConstaintValuesObj in CategorySpecificUsageConstaintValues)
                                {
                                    if (CategorySpecificUsageConstaintValuesObj.NameList != null && CategorySpecificUsageConstaintValuesObj.NameList.Count > 0)
                                    {
                                        foreach (var value in CategorySpecificUsageConstaintValuesObj.NameList)
                                        {
                                            tempValuesList.Add(value.Name);
                                        }
                                    }
                                }
                            }
                        }
                        if (tempValuesList != null && tempValuesList.Count > 0)
                        {
                            var UPCFieldsDataDB = dbContext.UPCFieldsDataDB.Where(x => x.UniqueId == UniqueID && x.CategoryID == CategoryId && x.Scraped.ToLower() == "yes").FirstOrDefault();
                            if (UPCFieldsDataDB != null) // check if data exist in UPCFieldDataDB(impoerted excel sheet (db_other))
                            {
                                System.Reflection.PropertyInfo[] fields = UPCFieldsDataDB.GetType().GetProperties();
                                int count = 0;
                                foreach (var f in fields)
                                {
                                    if (count < tempValuesList.Count)
                                    {
                                        var ColumnName = f.Name;
                                        object ColumnValue = f.GetValue(UPCFieldsDataDB);
                                        if (ColumnValue != null)
                                        {
                                            ColumnValue = ColumnValue.ToString();
                                        }
                                        if (ColumnName.Contains("Field") == true)
                                        {
                                            ItemSpecifics itemSpecificObj = new ItemSpecifics();
                                            itemSpecificObj.Name = tempValuesList[count];
                                            itemSpecificObj.Value = ColumnValue == null ? "" : ColumnValue.ToString();
                                            itemSpecifics.Add(itemSpecificObj);
                                            count++;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (CategoryId == VideoGame_CategoryID)// if category id is video games category id then get data from 'upcscrapeddata' table and generate a json for it 
                                {
                                    var VideoGamesScrapedData = dbContext.UPCScrapedData.Where(x => x.UPC == UPC || (x.UPC.Contains("|") && x.UPC.Contains(UPC))).Select(x => new { x.GameName, x.Platform, x.Publisher, x.Genre, x.ESRB_Rating, x.ReleaseYear }).FirstOrDefault();
                                    if (VideoGamesScrapedData != null)
                                    {
                                        ItemSpecifics itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Game Name",
                                            Value = VideoGamesScrapedData.GameName
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Platform",
                                            Value = VideoGamesScrapedData.Platform
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Publisher",
                                            Value = VideoGamesScrapedData.Publisher
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Genre",
                                            Value = VideoGamesScrapedData.Genre
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Rating",
                                            Value = VideoGamesScrapedData.ESRB_Rating
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Release Year",
                                            Value = VideoGamesScrapedData.ReleaseYear == null ? "" : VideoGamesScrapedData.ReleaseYear.ToString()
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                    }
                                }

                                if (CategoryId == Controllers_CategoryID)// if category id is controllers category id then get data from 'controllers_db' table and generate a json for it 
                                {
                                    var ControllersScrapedData = dbContext.Controllers_Db.Where(x => x.UPC == UPC && Convert.ToInt32(x.UniqueID) == UniqueID).FirstOrDefault();
                                    if (ControllersScrapedData != null)
                                    {
                                        ItemSpecifics itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Brand",
                                            Value = ControllersScrapedData.Brand ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Type",
                                            Value = ControllersScrapedData.Type ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Compatible Product",
                                            Value = ControllersScrapedData.Compatible_Product ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Connectivity",
                                            Value = ControllersScrapedData.Connectivity ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Compatible Model",
                                            Value = ControllersScrapedData.Compatible_Model ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Color",
                                            Value = ControllersScrapedData.Color ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Material",
                                            Value = ControllersScrapedData.Material ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Cable Length",
                                            Value = ControllersScrapedData.Cable_Length ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "MPN",
                                            Value = ControllersScrapedData.MPN ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Model",
                                            Value = ControllersScrapedData.Model ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Features",
                                            Value = ControllersScrapedData.Features ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Wireless Range",
                                            Value = ControllersScrapedData.Wireless_Range ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Year Manufactured",
                                            Value = ControllersScrapedData.Year_Manufactured ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Bundle Description",
                                            Value = ControllersScrapedData.Bundle_Description ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Custom Bundle",
                                            Value = ControllersScrapedData.Custom_Bundle ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                        itemSpecificObj = new ItemSpecifics
                                        {
                                            Name = "Item Weight",
                                            Value = ControllersScrapedData.Item_Weight ?? ""
                                        };
                                        itemSpecifics.Add(itemSpecificObj);
                                    }
                                }
                            }
                        }
                    }
                    if (itemSpecifics != null && itemSpecifics.Count > 0)
                    {
                        string UpcItemSpecificNameAndValues = JsonConvert.SerializeObject(itemSpecifics);
                        var newData = new UPCFieldsData
                        {
                            UniqueId = UniqueID,
                            CategoryId = CategoryId,
                            UPC = UPC,
                            FieldValues = UpcItemSpecificNameAndValues
                        };
                        dbContext.UPCFieldsData.Add(newData);
                        dbContext.SaveChanges();
                    }
                    UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UniqueId == UniqueID && x.CategoryId == CategoryId).FirstOrDefault();
                }

                return UPCFieldsData;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("AddOrUpdateUpcFieldsDataByUPCandCategoryId")]
        [HttpPost]
        public object AddOrUpdateUpcFieldsDataByUPCandCategoryId(UPCFieldsData uPCFieldsDataObj)
        {
            try
            {
                APIName = APIName + "AddOrUpdateUpcFieldsDataByUPCandCategoryId";
                LogMessage = AddData;

                var UPCFieldsData = uPCScrapedDataDAL.AddOrUpdateUPCFieldsData(uPCFieldsDataObj, APIName, LogMessage, dbContext);
                return UPCFieldsData;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("AddOrUpdateUpcScrapedData")]
        [HttpPost]
        public object AddOrUpdateUpcScrapedData(UPCScrapedData UPCScrapedDataObj)
        {
            try
            {
                APIName = APIName + "AddOrUpdateUpcScrapedData";
                LogMessage = AddData;

                var returnValue = uPCScrapedDataDAL.AddOrUpdateUPCScrapedData(UPCScrapedDataObj, APIName, LogMessage, dbContext);

                return returnValue.Message;

            }

            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateUpcFieldsDataAndScrapedData")]
        [HttpPost]
        public object UpdateUpcFieldsDataAndScrapedData(UpdateUpcFieldsDataAndScrapedData UpdateUpcFieldsDataAndScrapedDataObj, string UserEmail)
        {
            try
            {
                APIName += "UpdateUpcFieldsDataAndScrapedData";
                LogMessage = AddData;
                UPCScrapedDataDAL uPCScrapedDataDAL = new UPCScrapedDataDAL();
                var ResultLogs = new Logs();
                if (UpdateUpcFieldsDataAndScrapedDataObj.CategoryId != null)
                {
                    var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == UpdateUpcFieldsDataAndScrapedDataObj.UPC && x.CategoryId == UpdateUpcFieldsDataAndScrapedDataObj.CategoryId).FirstOrDefault();
                    if (UPCFieldsData != null)
                    {
                        UPCFieldsData.UniqueId = UpdateUpcFieldsDataAndScrapedDataObj.UniqueId ?? UPCFieldsData.UniqueId;
                        UPCFieldsData.FieldValues = UpdateUpcFieldsDataAndScrapedDataObj.FieldValues ?? UPCFieldsData.FieldValues;
                        dbContext.SaveChanges();
                    }
                    else
                    {
                        UPCFieldsData Data = new UPCFieldsData
                        {
                            UniqueId = (int)UpdateUpcFieldsDataAndScrapedDataObj.UniqueId,
                            CategoryId = UpdateUpcFieldsDataAndScrapedDataObj.CategoryId,
                            UPC = UpdateUpcFieldsDataAndScrapedDataObj.UPC,
                            FieldValues = UpdateUpcFieldsDataAndScrapedDataObj.FieldValues
                        };
                        dbContext.UPCFieldsData.Add(Data);
                        dbContext.SaveChanges();
                    }
                }
                if (UpdateUpcFieldsDataAndScrapedDataObj.UpdateOnlyFieldsData != true)
                {
                    var UPCScrapedData = dbContext.UPCScrapedData.Where(x => (x.UPC == UpdateUpcFieldsDataAndScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(UpdateUpcFieldsDataAndScrapedDataObj.UPC)))).FirstOrDefault();
                    if (UPCScrapedData != null)
                    {
                        if (UpdateUpcFieldsDataAndScrapedDataObj.ProductName != UPCScrapedData.ProductName)
                        {
                            uPCScrapedDataDAL.GenerateNewLabelsForUPC(dbContext, UPCScrapedData.UPC, UpdateUpcFieldsDataAndScrapedDataObj.dpi, null, UpdateUpcFieldsDataAndScrapedDataObj.ProductName, UPCScrapedData.Category);
                        }


                        if (UpdateUpcFieldsDataAndScrapedDataObj.SKU != null && UpdateUpcFieldsDataAndScrapedDataObj.SKU != "")
                        {
                            ResultLogs = dbContext.Logs.Where(x => x.SKU == UpdateUpcFieldsDataAndScrapedDataObj.SKU).FirstOrDefault();

                        }
                        if (ResultLogs.Category == "Video Games" && (ResultLogs.Condition == "Refurbished Complete" || ResultLogs.Condition == "Refurbished Incomplete"))
                        {
                            var GetResult = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_NAME_IN_LOGS_ON_CONDITION @p0,@p1", parameters: new object[] { UpdateUpcFieldsDataAndScrapedDataObj.ProductName, UpdateUpcFieldsDataAndScrapedDataObj.SKU }).ToList();
                            var GetData = dbContext.Logs.Where(x => x.SKU == UpdateUpcFieldsDataAndScrapedDataObj.SKU).OrderByDescending(x => x.Id).FirstOrDefault();
                        }
                        else if (UpdateUpcFieldsDataAndScrapedDataObj.ProductName != UPCScrapedData.ProductName || UpdateUpcFieldsDataAndScrapedDataObj.Category != UPCScrapedData.Category)
                        {
                            var logs = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_VALUES_IN_LOGS @p0,@p1,@p2", parameters: new object[] { UpdateUpcFieldsDataAndScrapedDataObj.UPC, UpdateUpcFieldsDataAndScrapedDataObj.ProductName, UpdateUpcFieldsDataAndScrapedDataObj.Category }).ToList();
                            UPCScrapedData.ProductName = UpdateUpcFieldsDataAndScrapedDataObj.ProductName ?? UPCScrapedData.ProductName;
                        }
                        
                        UPCScrapedData.CategoryID = UpdateUpcFieldsDataAndScrapedDataObj.CategoryId ?? UPCScrapedData.CategoryID;
                        UPCScrapedData.Category = UpdateUpcFieldsDataAndScrapedDataObj.Category ?? UPCScrapedData.Category;
                        UPCScrapedData.CoverPicture = UpdateUpcFieldsDataAndScrapedDataObj.CoverPicture ?? UPCScrapedData.CoverPicture;
                        if (UPCScrapedData.Platform == null)
                        {
                            UPCScrapedData.Platform = UpdateUpcFieldsDataAndScrapedDataObj.Platform ?? UPCScrapedData.Platform;
                        }
                       
                        dbContext.SaveChanges();
                    }
                }

                var eF_Active_Listings = dbContext.EF_Active_Listings.FromSqlRaw("GetActiveSKUByUPC @p0", parameters: new object[] { UpdateUpcFieldsDataAndScrapedDataObj.UPC }).ToList();
                SkuDAL skuDAL = new SkuDAL();
                if (eF_Active_Listings.Count > 0)
                {
                    skuDAL.UpdateListedItems(dbContext, eF_Active_Listings, UserEmail, APIName, true);
                }
                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateUPCCOverPicPathAndCategoryID")]
        [HttpGet]
        public object UpdateUPCCOverPicPathAndCategoryID()
        {
            try
            {
                APIName = APIName + "UpdateUPCCOverPicPathAndCategoryID";
                LogMessage = AddData;

                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                var UPCScrapedData = dbContext.UPCScrapedData.Where(x => x.CoverPicture.Contains("ScrapedUPCImages") == false).ToList();
                if (UPCScrapedData != null && UPCScrapedData.Count > 0)
                {
                    foreach (var data in UPCScrapedData)
                    {
                        var upc = data.UPC;
                        if (upc.Contains("|"))
                        {
                            upc = upc.Replace("|", "-");
                        }
                        var CoverPicture = ConstantHelpers.DownloadImageFromURL(data.CoverPicture, "/ScrapedUPCImages/" + upc + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                        //var item = eBayAPIsHelperObj.FindItemByKeywords(data.UPC);
                        //if (item != null && item.Ack == "Success" && item.SearchResult != null && item.SearchResult.Item != null && item.SearchResult.Item.Count > 0)
                        //{
                        //    data.CategoryID = Int32.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                        //}
                        if (CoverPicture == "")
                        {
                            CoverPicture = data.CoverPicture;
                        }
                        var UPCData = dbContext.UPCScrapedData.Where(x => (x.UPC == data.UPC || (x.UPC.Contains("|") && x.UPC.Contains(data.UPC)))).FirstOrDefault();
                        UPCData.CoverPicture = CoverPicture;
                        dbContext.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        [Route("GetScrapedDataUPCAndUniqeId")]
        [HttpGet]
        public object GetScrapedDataUPCAndUniqeId(long? Id)
        {
            APIName = APIName + "GetScrapedDataUPCAndUniqeId";
            LogMessage = ConstantHelpers.GetData;
            try
            {
                var UPCScrapedData = dbContext.UPCScrapedData.OrderByDescending(x => x.Id).Select(x => new { x.UPC, x.UniqueID }).ToList();
                ApiLogs(APIName, LogMessage, true);
                return UPCScrapedData;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }


        [Route("PrintLabelsWithMobile")]
        [HttpPost]
        public object PrintLabelsWithMobile(SKUs_List SKUs)
        {
            APIName = APIName + "PrintLabelsWithMobile";
            LogMessage = ConstantHelpers.GetData;
            try
            {
                SKU_scannedProductLabels sKU_ScannedProductLabels = new SKU_scannedProductLabels();
                var ScannedProductsLabels = new List<ScannedProductsLabels>();
                var SKUsListString = "";
                if (SKUs != null && SKUs.SKUsList != null && SKUs.SKUsList.Count > 0)
                {
                    //for(int i=0; i < SKUs.SKUsList.Count;i++)
                    //{
                    //    SKUsListString += SKUs.SKUsList[i];
                    //    if(i+1 != SKUs.SKUsList.Count)
                    //    {
                    //        SKUsListString += ",";
                    //    }
                    //}
                    SKUsListString = string.Join(",", SKUs.SKUsList);
                    ScannedProductsLabels = sKU_ScannedProductLabels.PrintLabelsHelper(SKUsListString, dbContext, SKUs.dpi);
                }
                ApiLogs(APIName, LogMessage, true);
                return ScannedProductsLabels;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        public class SKUs_List
        {
            public List<string> SKUsList { get; set; }
            public int dpi { get; set; }
        }

    }
}