using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class CategorySpecificsDAL
    {
        eBayAPIsHelper eBayAPIsHelper = new eBayAPIsHelper();
        public CategorySpecifics GetCategorySpecifics(int CategoryID, ApplicationDbContext dbContext, string APIName, string LogMessage)
        {
            try
            {
                bool ScrapNewCategories = false;
                var eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryID).FirstOrDefault();
                if (eBayCategory == null || (eBayCategory != null && eBayCategory.Fields == null))
                {
                    ScrapNewCategories = true;
                }
                else if (eBayCategory.Fields != null)
                {
                    if (eBayCategory.Fields.Contains("+++") == true || eBayCategory.Fields.Contains("---") == true)
                    {
                        var tempValuesList = new List<object>();
                        CategorySpecifics_Visbility categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                        var FieldsList = eBayCategory.Fields.Split("+++");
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
                        var CategorySpecificNameAndValues = JsonConvert.SerializeObject(tempValuesList);

                        eBayCategory.Fields = CategorySpecificNameAndValues;

                        dbContext.SaveChanges();

                    }
                    else
                    {
                        var eBayCategoryList = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(eBayCategory.Fields);
                        if (eBayCategoryList != null && eBayCategoryList.Count > 0)
                        {
                            foreach (var categoryObj in eBayCategoryList)
                            {
                                if (categoryObj.NameList.Any(x => string.IsNullOrEmpty(x.Name)))
                                {
                                    ScrapNewCategories = true;
                                }
                                if (ScrapNewCategories)
                                {
                                    break;
                                }
                            }
                            if(!eBayCategoryList.Where(x=> x.UsageConstraint == "required").Any())
                            {
                                ScrapNewCategories = true;
                            }
                        }
                    }
                }
                if (ScrapNewCategories)
                {
                    var CategorySpecifics = eBayAPIsHelper.TestGetCategorySpecifics(CategoryID.ToString());
                    List<CategorySpecificNameValues> CategorySpecificNameValuesList = new List<CategorySpecificNameValues>();
                    
                    if (CategorySpecifics.aspects != null)
                    {
                        foreach (var nameRecommendation in CategorySpecifics.aspects)
                        {
                            if(nameRecommendation.aspectConstraint.aspectRequired)
                            {
                                nameRecommendation.aspectConstraint.aspectUsage = "REQUIRED";
                            }
                            CategorySpecificNameValues CategorySpecificNameValuesObj = new CategorySpecificNameValues
                            {
                                UsageConstraint = nameRecommendation.aspectConstraint.aspectUsage,
                                Name = nameRecommendation.localizedAspectName
                            };
                            CategorySpecificNameValuesList.Add(CategorySpecificNameValuesObj);
                        }
                    }
                   
                    CategorySpecificNameValuesList = CategorySpecificNameValuesList.OrderBy(x => x.UsageConstraint).ToList();
                    List<CategorySpecifics_Visbility> CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                    CategorySpecifics_Visbility categorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility
                    {
                        UsageConstraint = CategorySpecificNameValuesList[0].UsageConstraint,
                        NameList = new List<CategorySpecificsAndVisibility>()
                    };
                    foreach (var CategorySpecificNameValues in CategorySpecificNameValuesList)
                    {
                        if (categorySpecificUsageConstaintValuesObj.UsageConstraint != CategorySpecificNameValues.UsageConstraint)
                        {
                            CategorySpecificUsageConstaintValuesList.Add(categorySpecificUsageConstaintValuesObj);
                            categorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility
                            {
                                UsageConstraint = CategorySpecificNameValues.UsageConstraint,
                                NameList = new List<CategorySpecificsAndVisibility>()
                            };
                        }
                        CategorySpecificsAndVisibility obj = new CategorySpecificsAndVisibility
                        {
                            Name = CategorySpecificNameValues.Name,
                            IsVisible = true
                        };
                        categorySpecificUsageConstaintValuesObj.NameList.Add(obj);
                    }
                    if (categorySpecificUsageConstaintValuesObj != null)
                    {
                        CategorySpecificUsageConstaintValuesList.Add(categorySpecificUsageConstaintValuesObj);
                    }

                    //string CategorySpecificNameAndValues = JsonConvert.SerializeObject(CategorySpecificUsageConstaintValuesList);
                    string CategorySpecificNameAndValues = "";

                    // sorting data 1) required 2) recommended 3)optional (required in App side)

                    var tempValuesList = new List<object>();
                    if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                    {
                        var CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();
                        if (CategorySpecificUsageConstaintValuesObj != null)
                        {
                            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                        }
                        CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "recommended").FirstOrDefault();
                        if (CategorySpecificUsageConstaintValuesObj != null)
                        {
                            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                        }
                        CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "optional").FirstOrDefault();
                        if (CategorySpecificUsageConstaintValuesObj != null)
                        {
                            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                        }
                    }
                    CategorySpecificNameAndValues = JsonConvert.SerializeObject(tempValuesList);

                    if (eBayCategory != null)
                    {
                        eBayCategory.Fields = CategorySpecificNameAndValues;
                        dbContext.SaveChanges();
                    }
                    else
                    {
                        var categorySpecific = new CategorySpecifics
                        {
                            EbayCategoryID = CategoryID,
                            Fields = CategorySpecificNameAndValues
                        };
                        dbContext.CategorySpecifics.Add(categorySpecific);
                        dbContext.SaveChanges();
                    }
                    eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryID).FirstOrDefault();
                }

                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                return eBayCategory;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

        public CategorySpecifics TaxonomyItemSpecifics(int CategoryID, ApplicationDbContext dbContext, string APIName, string LogMessage)
        {
            try
            {
                var eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryID).FirstOrDefault();
                if (eBayCategory == null || (eBayCategory != null && eBayCategory.Fields == null))
                {
                    var CategorySpecifics = eBayAPIsHelper.TestGetCategorySpecifics(CategoryID.ToString());
                    List<CategorySpecificNameValues> CategorySpecificNameValuesList = new List<CategorySpecificNameValues>();
                    //if (CategorySpecifics.aspects.Count > 0 )
                    //{
                    if (CategorySpecifics.aspects != null)
                    {
                        foreach (var nameRecommendation in CategorySpecifics.aspects)
                        {
                            
                            CategorySpecificNameValues CategorySpecificNameValuesObj = new CategorySpecificNameValues();
                            CategorySpecificNameValuesObj.UsageConstraint = nameRecommendation.aspectConstraint.aspectUsage;
                            CategorySpecificNameValuesObj.Name = nameRecommendation.localizedAspectName;
                            CategorySpecificNameValuesList.Add(CategorySpecificNameValuesObj);
                        }
                    }
                    //}
                    CategorySpecificNameValuesList = CategorySpecificNameValuesList.OrderBy(x => x.UsageConstraint).ToList();
                    List<CategorySpecifics_Visbility> CategorySpecificUsageConstaintValuesList = new List<CategorySpecifics_Visbility>();
                    CategorySpecifics_Visbility categorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                    categorySpecificUsageConstaintValuesObj.UsageConstraint = CategorySpecificNameValuesList[0].UsageConstraint;
                    categorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                    foreach (var CategorySpecificNameValues in CategorySpecificNameValuesList)
                    {
                        if (categorySpecificUsageConstaintValuesObj.UsageConstraint != CategorySpecificNameValues.UsageConstraint)
                        {
                            CategorySpecificUsageConstaintValuesList.Add(categorySpecificUsageConstaintValuesObj);
                            categorySpecificUsageConstaintValuesObj = new CategorySpecifics_Visbility();
                            categorySpecificUsageConstaintValuesObj.UsageConstraint = CategorySpecificNameValues.UsageConstraint;
                            categorySpecificUsageConstaintValuesObj.NameList = new List<CategorySpecificsAndVisibility>();
                        }
                        CategorySpecificsAndVisibility obj = new CategorySpecificsAndVisibility();
                        obj.Name = CategorySpecificNameValues.Name;
                        obj.IsVisible = true;
                        categorySpecificUsageConstaintValuesObj.NameList.Add(obj);
                    }
                    if (categorySpecificUsageConstaintValuesObj != null)
                    {
                        CategorySpecificUsageConstaintValuesList.Add(categorySpecificUsageConstaintValuesObj);
                    }

                    //string CategorySpecificNameAndValues = JsonConvert.SerializeObject(CategorySpecificUsageConstaintValuesList);
                    string CategorySpecificNameAndValues = "";

                    // sorting data 1) required 2) recommended 3)optional (required in App side)

                    var tempValuesList = new List<object>();
                    if (CategorySpecificUsageConstaintValuesList != null && CategorySpecificUsageConstaintValuesList.Count > 0)
                    {
                        var CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();
                        if (CategorySpecificUsageConstaintValuesObj != null)
                        {
                            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                        }
                        CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "recommended").FirstOrDefault();
                        if (CategorySpecificUsageConstaintValuesObj != null)
                        {
                            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                        }
                        CategorySpecificUsageConstaintValuesObj = CategorySpecificUsageConstaintValuesList.Where(x => x.UsageConstraint.ToLower() == "optional").FirstOrDefault();
                        if (CategorySpecificUsageConstaintValuesObj != null)
                        {
                            tempValuesList.Add(CategorySpecificUsageConstaintValuesObj);
                        }
                    }
                    CategorySpecificNameAndValues = JsonConvert.SerializeObject(tempValuesList);

                    if (eBayCategory != null)
                    {
                        eBayCategory.Fields = CategorySpecificNameAndValues;
                        dbContext.SaveChanges();
                    }
                    else
                    {
                        var categorySpecific = new CategorySpecifics
                        {
                            EbayCategoryID = CategoryID,
                            Fields = CategorySpecificNameAndValues
                        };
                        dbContext.CategorySpecifics.Add(categorySpecific);
                        dbContext.SaveChanges();
                    }
                    eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == CategoryID).FirstOrDefault();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                if (eBayCategory.Fields.Contains("+++") == true || eBayCategory.Fields.Contains("---") == true)
                {
                    var tempValuesList = new List<object>();
                    CategorySpecifics_Visbility categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                    var FieldsList = eBayCategory.Fields.Split("+++");
                    if (FieldsList != null && FieldsList.Length > 0)
                    {
                        categorySpecificUsageConstaintValues.UsageConstraint = "required";
                        categorySpecificUsageConstaintValues.NameList = new List<CategorySpecificsAndVisibility>();
                        var ValuesList = FieldsList[0].Split(";");
                        if (ValuesList != null && ValuesList.Length > 0)
                        {
                            foreach (var value in ValuesList)
                            {
                                CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility();
                                categorySpecificsAndVisibilityObj.Name = value;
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
                                        CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility();
                                        categorySpecificsAndVisibilityObj.Name = value;
                                        categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                                    }
                                }
                                tempValuesList.Add(categorySpecificUsageConstaintValues);
                                if (FieldsList.Length > 1)
                                {
                                    categorySpecificUsageConstaintValues = new CategorySpecifics_Visbility();
                                    categorySpecificUsageConstaintValues.UsageConstraint = "optional";
                                    categorySpecificUsageConstaintValues.NameList = new List<CategorySpecificsAndVisibility>();
                                    ValuesList = FieldsList[1].Split(";");
                                    if (ValuesList != null && ValuesList.Length > 0)
                                    {
                                        foreach (var value in ValuesList)
                                        {
                                            CategorySpecificsAndVisibility categorySpecificsAndVisibilityObj = new CategorySpecificsAndVisibility();
                                            categorySpecificsAndVisibilityObj.Name = value;
                                            categorySpecificUsageConstaintValues.NameList.Add(categorySpecificsAndVisibilityObj);
                                        }
                                    }
                                    tempValuesList.Add(categorySpecificUsageConstaintValues);
                                }
                            }
                        }
                    }
                    var CategorySpecificNameAndValues = JsonConvert.SerializeObject(tempValuesList);

                    eBayCategory.Fields = CategorySpecificNameAndValues;

                    dbContext.SaveChanges();

                }
                return eBayCategory;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return null;
            }
        }

    }
}
