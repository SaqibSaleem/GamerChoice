using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using Sku_scanning_app.Models.DAL;

namespace Sku_scanning_app.Controllers
{
    [Route("api/CategoriesSpecificList")]
    [ApiController]
    [Obsolete]
    public class CategorySpecificsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;

        public static IHostingEnvironment _environment;
        public CategorySpecificsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/CategoriesSpecificList/";
        string LogMessage = "";
        string UserToken = "AgAAAA**AQAAAA**aAAAAA**3DZKYQ**nY+sHZ2PrBmdj6wVnY+sEZ2PrA2dj6AEloekD5GAoQidj6x9nY+seQ**khMGAA**AAMAAA**rpvtHXCcdOQ0qOq7pqQMcQSVNstfgRWv/RaflqNbcU+QmqSXYsvfERcOe4J4igSUutPIYBP+1fclyO60Q37rLvyV5fZolPtEw9h0gP4+b2CEV7tZHzdaZB20JCQGDIl6JUuGJy7Yc79Ucgf3poqJHmJBrc+5xN9uASAlBty1pfSaZGddPV+YYrjE7CIFokV6SCywGJ28SJqCSgopI5vWd3IO3xqdZdbUWjOTY9CFlul+bwtP8sx9+1q2HnucsjyM9+SFveyXRaT/kd74FUzrfHhX/Ly3bptLl1D79AvCKVI+2LzA3+vK7GMs0SpPwWbwKSJlLP54/HMhtm6cB8CGw9zZEz2zpKd42fb8Oe7C2R/1u7EQQ4lIiaCkmfR98uK7V/wG9BO4zJs1LpSZJBaUN5VEbIryboZQkvZ/9JHpR6WMg3rPafNqX+LUWx71UgZRfGUtKJoQfc8v+dapjH96JPTA0ogbWMkKWDAY9t/PbLTHeurOeEyOFS/Wj6x51C9gNhPwfxdeGiOkhSPUFkfrzKbjNfKIjO87tJh8DvqRduSCkq7HAM6h0iN5B9AVb0TWNis/xo5a0Dq+axdqwvX40MvuAKiMVhtvhrlHZNJVC6hCjPGXJ860f9O9gJ8aPgnSWXsaiJhJdTPBBuTtEdr7Z0qho1uuo1GyawpK1WQg2SXptNKWXV+DuqijwzpQAw8vDqjKJPSvYBeGl6+91d6eJe2MDSo06xz57cBkZXb4giJdid50eBAwuJpKAQwrQUNA";
        string ResponseSuccess = "{\"status\": \"1\", \"message\": \"success\"}";
        [Route("GetCategoriesSpecificList")]
        [HttpGet]
        public object GetCategoriesSpecificList(int CategoryID)
        { 
                APIName = APIName + "GetCategoriesSpecificList";
                LogMessage = ConstantHelpers.GetData;
                eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();

                CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
                return categorySpecificsDAL.TaxonomyItemSpecifics(CategoryID, dbContext, APIName, LogMessage);
                //var eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryID).FirstOrDefault();
                //if (eBayCategory == null)
                //{
                //    var CategorySpecifics = eBayAPIsHelper.GetCategorySpecifics(CategoryID.ToString());
                //    List<CategorySpecificNameValues> CategorySpecificNameValuesList = new List<CategorySpecificNameValues>();
                //    if (CategorySpecifics.Ack == "Success")
                //    {
                //        if (CategorySpecifics.Recommendations != null && CategorySpecifics.Recommendations.NameRecommendation != null && CategorySpecifics.Recommendations.NameRecommendation.Count > 0)
                //        {
                //            foreach (var nameRecommendation in CategorySpecifics.Recommendations.NameRecommendation)
                //            {
                //                CategorySpecificNameValues CategorySpecificNameValuesObj = new CategorySpecificNameValues();
                //                CategorySpecificNameValuesObj.UsageConstraint = nameRecommendation.ValidationRules.UsageConstraint;
                //                CategorySpecificNameValuesObj.Name = nameRecommendation.Name;
                //                CategorySpecificNameValuesList.Add(CategorySpecificNameValuesObj);
                //            }
                //        }
                //    }
                //    CategorySpecificNameValuesList = CategorySpecificNameValuesList.OrderBy(x => x.UsageConstraint).ToList();
                //    List<CategorySpecificUsageConstaintValues> CategorySpecificUsageConstaintValuesList = new List<CategorySpecificUsageConstaintValues>();
                //    CategorySpecificUsageConstaintValues categorySpecificUsageConstaintValuesObj = new CategorySpecificUsageConstaintValues();
                //    categorySpecificUsageConstaintValuesObj.UsageConstraint = CategorySpecificNameValuesList[0].UsageConstraint;
                //    categorySpecificUsageConstaintValuesObj.NameList = new List<string>();
                //    foreach (var CategorySpecificNameValues in CategorySpecificNameValuesList)
                //    {
                //        if (categorySpecificUsageConstaintValuesObj.UsageConstraint != CategorySpecificNameValues.UsageConstraint)
                //        {
                //            CategorySpecificUsageConstaintValuesList.Add(categorySpecificUsageConstaintValuesObj);
                //            categorySpecificUsageConstaintValuesObj = new CategorySpecificUsageConstaintValues();
                //            categorySpecificUsageConstaintValuesObj.UsageConstraint = CategorySpecificNameValues.UsageConstraint;
                //            categorySpecificUsageConstaintValuesObj.NameList = new List<string>();
                //        }
                //        categorySpecificUsageConstaintValuesObj.NameList.Add(CategorySpecificNameValues.Name);
                //    }
                //    if (categorySpecificUsageConstaintValuesObj != null)
                //    {
                //        CategorySpecificUsageConstaintValuesList.Add(categorySpecificUsageConstaintValuesObj);
                //    }

                //    //string CategorySpecificNameAndValues = JsonConvert.SerializeObject(CategorySpecificUsageConstaintValuesList);
                //    string CategorySpecificNameAndValues = "";

                //    // sorting data 1) required 2) recommended 3)optional (required in App side)

                //    var tempValuesList = new List<object>();
                //    if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                //    {
                //        var CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();
                //        if (CategorySpecificUsageConstaintValuesObj != null)
                //        {
                //            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                //        }
                //        CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "recommended").FirstOrDefault();
                //        if (CategorySpecificUsageConstaintValuesObj != null)
                //        {
                //            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                //        }
                //        CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "optional").FirstOrDefault();
                //        if (CategorySpecificUsageConstaintValuesObj != null)
                //        {
                //            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                //        }
                //    }
                //    CategorySpecificNameAndValues = JsonConvert.SerializeObject(tempValuesList);

                //    if (eBayCategory != null)
                //    {
                //        eBayCategory.Fields = CategorySpecificNameAndValues;
                //        dbContext.SaveChanges();
                //    }
                //    else
                //    {
                //        var categorySpecific = new CategorySpecifics
                //        {
                //            EbayCategoryID = CategoryID,
                //            Fields = CategorySpecificNameAndValues
                //        };
                //        dbContext.CategorySpecifics.Add(categorySpecific);
                //        dbContext.SaveChanges();
                //    }
                //    eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryID).FirstOrDefault();
                //}
                //ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                //if (eBayCategory.Fields.Contains("+++") == true || eBayCategory.Fields.Contains("---") == true)
                //{
                //    var tempValuesList = new List<object>();
                //    CategorySpecificUsageConstaintValues categorySpecificUsageConstaintValues = new CategorySpecificUsageConstaintValues();
                //    var FieldsList = eBayCategory.Fields.Split("+++");
                //    if (FieldsList != null && FieldsList.Length > 0)
                //    {
                //        categorySpecificUsageConstaintValues.UsageConstraint = "required";
                //        categorySpecificUsageConstaintValues.NameList = new List<string>();
                //        var ValuesList = FieldsList[0].Split(";");
                //        if (ValuesList != null && ValuesList.Length > 0)
                //        {
                //            foreach (var value in ValuesList)
                //            {
                //                categorySpecificUsageConstaintValues.NameList.Add(value);
                //            }
                //        }
                //        tempValuesList.Add(categorySpecificUsageConstaintValues);
                //        if (FieldsList.Length > 1)
                //        {
                //            categorySpecificUsageConstaintValues = new CategorySpecificUsageConstaintValues();
                //            FieldsList = FieldsList[1].Split("---");
                //            if (FieldsList != null && FieldsList.Length > 0)
                //            {
                //                categorySpecificUsageConstaintValues.UsageConstraint = "recommended";
                //                categorySpecificUsageConstaintValues.NameList = new List<string>();
                //                ValuesList = FieldsList[0].Split(";");
                //                if (ValuesList != null && ValuesList.Length > 0)
                //                {
                //                    foreach (var value in ValuesList)
                //                    {
                //                        categorySpecificUsageConstaintValues.NameList.Add(value);
                //                    }
                //                }
                //                tempValuesList.Add(categorySpecificUsageConstaintValues);
                //                if(FieldsList.Length > 1)
                //                {
                //                    categorySpecificUsageConstaintValues = new CategorySpecificUsageConstaintValues();
                //                    categorySpecificUsageConstaintValues.UsageConstraint = "optional";
                //                    categorySpecificUsageConstaintValues.NameList = new List<string>();
                //                    ValuesList = FieldsList[1].Split(";");
                //                    if (ValuesList != null && ValuesList.Length > 0)
                //                    {
                //                        foreach (var value in ValuesList)
                //                        {
                //                            categorySpecificUsageConstaintValues.NameList.Add(value);
                //                        }
                //                    }
                //                    tempValuesList.Add(categorySpecificUsageConstaintValues);
                //                }
                //            }

                //        }
                //    }
                //    var CategorySpecificNameAndValues = JsonConvert.SerializeObject(tempValuesList);

                //    eBayCategory.Fields = CategorySpecificNameAndValues;
                //}
                //return eBayCategory;
          
        }

        [Route("GetDbCategoriesSpecificsList")]
        [HttpGet]
        public object GetDbCategoriesSpecificsList()
        {
            try
            {
                APIName = APIName + "GetDbCategoriesSpecificsList";
                LogMessage = ConstantHelpers.GetData;

                var eBayCategories = dbContext.CategorySpecifics.OrderBy(x=>x.InternalCategory).ToList();

                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return eBayCategories;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        } 
        
        [Route("UpdateCategoriesSpecificsByCategoryID")]
        [HttpPost]
        public object UpdateCategoriesSpecificsByCategoryID(CategorySpecifics categorySpecifics)
        {
            try
            {
                APIName = APIName + "UpdateCategoriesSpecificsByCategoryID";
                LogMessage = ConstantHelpers.GetData;

                var eBayCategories = dbContext.CategorySpecifics.Where(x=>x.EbayCategoryID == categorySpecifics.EbayCategoryID).FirstOrDefault();
                if(eBayCategories != null)
                {
                    eBayCategories.Fields = categorySpecifics.Fields;
                    dbContext.SaveChanges();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }


        [Route("UpdateInvoiceDates")]
        [HttpGet]
        public object UpdateQuery()
        {
            
            var Iteration = dbContext.ManifestIterationList.Where(p => p.IterationStatus == "success").ToList();
            foreach(var inc in Iteration)
            {
                var GetIteration = dbContext.ManifestIterationList.Where(p => p.Id == inc.Id).FirstOrDefault();
                var ManifestDbResult = dbContext.ManifestDB.Where(p => p.IterationID == inc.Id).ToList();
                var SumQuantity = ManifestDbResult.Sum(p => p.Quantity);
                GetIteration.Quantity =SumQuantity;
                dbContext.SaveChanges();
            }
            
            //string webRootPath = _environment.WebRootPath;
                

                //foreach (var inc in Iteration)
                //{
                //  string datelist = string.Empty;
                //    var signleIteration = dbContext.ManifestIterationList.Where(p => p.Id == inc.Id).FirstOrDefault();
                //    var ProductPdf = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == signleIteration.Id && p.PdfType == 1).ToList();
                //    var InvoiceDate = string.Empty;
                //    foreach (var obj in ProductPdf)
                //    {
                       
                //       var file = webRootPath + obj.PdfSource;
                //        var fileInfo =ManifestController.GetProductInfoes(file, webRootPath, "");
                //        var fileSplit = fileInfo.Split("|");
                  
                //        if (datelist == "")
                //        {
                //            datelist = fileSplit[5];
                //        }
                //        else
                //        {
                //            datelist = datelist + "," + fileSplit[5];
                //        }
                    
                        
                //    }
                //    signleIteration.InvoiceDate = datelist;
                //    dbContext.SaveChanges();

                //}
            return ResponseSuccess;
        }


        // Taxonomy Test Item Specific API
        [Route("TaxonomyItemSpecifics")]
        [HttpGet]
        public object TaxonomyItemSpecifics(int CategoryID)
        {
            APIName = APIName + "TaxonomyItemSpecifics";
            LogMessage = ConstantHelpers.GetData;
            eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();

            CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
            return categorySpecificsDAL.TaxonomyItemSpecifics(CategoryID, dbContext, APIName, LogMessage);
           
        }
    }
}
