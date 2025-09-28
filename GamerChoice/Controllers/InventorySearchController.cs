using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.Helpers.LogsHelper;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;

namespace Sku_scanning_app.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class InventorySearchController : Controller
    {

        ConstantHelpers constantHelpers = new ConstantHelpers();
        protected readonly ApplicationDbContext dbContext;
        LogsDAL logsDAL = new LogsDAL();
        public InventorySearchController(ApplicationDbContext context)
        {
            dbContext = context;
        }
        public IActionResult Index()
        {
            ViewBag.conditions = dbContext.Logs.Where(x => x.IsDeleted == false).Select(x => x.Condition).Distinct().OrderBy(x => x).ToList();
            ViewBag.LOCATION = dbContext.Logs.Where(x => x.IsDeleted == false).Select(x => x.Location).Distinct().OrderBy(x => x).ToList();
            ViewBag.category = dbContext.Logs.Where(x => x.IsDeleted == false).Select(x => x.Category).Distinct().OrderBy(x => x).ToList();
            ViewBag.plateforms = dbContext.Logs.Where(x => x.IsDeleted == false && x.Category == "Video Games").Select(x => x.Platform).Distinct().OrderBy(x => x).ToList();
            ViewBag.eBayCategories = dbContext.CategorySpecifics.OrderBy(x => x.InternalCategory).ToList();
            var datapackageconfig = dbContext.Preferences.Where(x => x.Key == "PackingConfigurations").FirstOrDefault();
            var PackingConfigurationsArray = JsonConvert.DeserializeObject<PackingConfigurations>(datapackageconfig.Value);
            ViewBag.ShippingClassdropdown = PackingConfigurationsArray.ShippingClass;
            ViewBag.PackageType = PackingConfigurationsArray.PackageTypes;
            ViewBag.Packagecategory = dbContext.PackageCategories.ToList();
            ViewBag.PackingPreset = dbContext.PackingPresets.ToList();
            TempData["Error"] = "";
            return View();
        }
        [HttpPost]
        public IActionResult Index(string category, string location, string inputfeild, string condition,string pagenum,string pagesize,string platform,string listedd, string[] reqspecifics,string orderno,string sortby,string locationtype,string ShowExcluded,string MissingPriceItems,string missingimages,string missingpackinginfo,string missingitemspecifics)
        {
            List<string> array = new List<string>();
            for (int i = 0; i < reqspecifics.Length; i++)
            {
                var name = reqspecifics[i];
                string[] word = name.Split(":");
                array.Add(word[0]);
                word[0] = "name1 = '"+word[0]+"'";
                word[1] = "and value1 = '" + word[1]+"'";
                name = word[0]+" "+word[1];
                reqspecifics[i] = name;
            }
            string requiredspecifics = "";
            for (int i = 0; i < reqspecifics.Length; i++)
            {
                if (i == 0)
                {
                    if (reqspecifics.Length == 1)
                    {
                        requiredspecifics = "where CategoryId IN (SELECT EbayCategoryID FROM CategorySpecifics WHERE InternalCategory = '" + category + "') and ((" + reqspecifics[i]+"))";
                    }
                    else
                    {
                        requiredspecifics = "where CategoryId IN (SELECT EbayCategoryID FROM CategorySpecifics WHERE InternalCategory = '" + category + "') and ((" + reqspecifics[i];
                    }
                    
                }
                else if (i == reqspecifics.Length-1)
                {
                    requiredspecifics +=") or ("+ reqspecifics[i]+"))";
                }
                else
                {
                    requiredspecifics = requiredspecifics + ") or (" + reqspecifics[i];
                }
                
            }
            var count = 1;
            var sku = "";
            var upc = "";
            var upc1 = "";
            var requiredspecificscount = array.Distinct().Count();
            var productname = "";
            if (inputfeild != null && inputfeild != "")
            {                
                var checkdigit = Microsoft.VisualBasic.Information.IsNumeric(inputfeild);
                if (checkdigit == true)
                {
                    //baker
                    string Sku_string = inputfeild;
                    if (Sku_string != null)
                    {
                        Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                        inputfeild = Sku_string;
                    }
                    //baker
                    count = dbContext.Logs.Where(a => a.SKU == inputfeild).Count();
                    if (count > 0)
                    {
                        productname = null;
                        upc = null;
                        sku = inputfeild; 
                    }
                    else
                    {
                        
                        productname = null;
                        sku = null;
                        count = dbContext.Logs.Where(a => a.UPC == inputfeild).Count();
                        if (count > 0)
                        {
                            upc = inputfeild;
                        }
                        else
                        {
                            upc1 = "000";
                            upc = null;
                        }
                    }                    
                }                
                else
                {
                    sku = null;
                    upc = null;
                    productname = inputfeild;
                }
            }
            else
            {
                sku = null;
                upc = null;
                productname = null;
            }
            if (location == "Select Location")
            {
                location = null;
            }
            if (locationtype == "ALL" || locationtype == "ALL ")
            {
                location = null;
            }
            else if (locationtype == "MAIN" || locationtype == "MAIN ")
            {
                location = null;
            }
            else if (locationtype == "PEND" || locationtype == "PEND " || locationtype == "PENDING ")
            {
                location = null;
            }
            else if (locationtype == "DEFE" || locationtype == "DEFE ")
            {
                location = null;
            }
            else if (locationtype == "MISS" || locationtype == "MISS " || locationtype == "MISSING ")
            {
                location = null;
            }
            else
            {
                
                location = locationtype;
                locationtype = "ALL";
            }
            if (ShowExcluded == "" || ShowExcluded == null)
            {
                ShowExcluded = "0";
            }
            //else
            //{
            //    ShowExcluded = "0";
            //}
            if (missingimages == "" || missingimages == null)
            {
                missingimages = "0";
            }
            //else
            //{
            //    missingimages = null;
            //}
            if (missingpackinginfo == "" || missingpackinginfo == null)
            {
                missingpackinginfo = "0";
            }
            //else
            //{
            //    missingpackinginfo = null;
            //}
            if (missingitemspecifics == "" || missingitemspecifics == null)
            {
                missingitemspecifics = "0";
            }
            //else
            //{
            //    missingitemspecifics = null;
            //}
            if (MissingPriceItems == "" || MissingPriceItems == null)
            {
                MissingPriceItems = "0";
            }
            
            //else
            //{
            //    MissingPriceItems = "0";
            //}
            if (category == "Select Category")
            {
                category = null;
            }
            if(category != "Video Games")
            {
                platform = null;
            }
            if(platform == "Select Video Games Plateforms")
            {
                platform = null;
            }
            if (condition == "Select Condition")
            {
                condition = null;
            }
            if (upc1 == "000")
            {
                var Data = "";
                return Json(Data);
            }
            else
            {
            
            LogDetailFilters LogDetailFiltersObj = new LogDetailFilters();
            LogDetailFiltersObj.Location = location;
            LogDetailFiltersObj.SKU = sku;
            LogDetailFiltersObj.requiredspecifics = requiredspecifics;
            LogDetailFiltersObj.UPC = upc;
            LogDetailFiltersObj.ProductName = productname;
            LogDetailFiltersObj.Category = category;
            LogDetailFiltersObj.Condition = condition;
            LogDetailFiltersObj.PageNumber =Convert.ToInt32(pagenum);
            LogDetailFiltersObj.PageSize =Convert.ToInt32(pagesize);
            LogDetailFiltersObj.requiredspecifics = requiredspecifics;
            LogDetailFiltersObj.requiredbit = requiredspecificscount;
            LogDetailFiltersObj.orderno = orderno;
            LogDetailFiltersObj.sortby = sortby;
            LogDetailFiltersObj.locationtype = locationtype;
            LogDetailFiltersObj.misingprice =MissingPriceItems;
            LogDetailFiltersObj.ExcludeWarehouseQuantity = ShowExcluded;
                LogDetailFiltersObj.missingimages = missingimages;
                LogDetailFiltersObj.missingpackinginfo = missingpackinginfo;
                LogDetailFiltersObj.missingitemspecifics = missingitemspecifics;
                if (listedd == "true")
            {
                listedd = "1";
            }
            else if (listedd == "false")
            {
                listedd = "0";
            }
            else 
            {
                listedd = null;
            }
            LogDetailFiltersObj.islistedSearch = listedd;//Convert.ToBoolean(listedd);
            LogDetailFiltersObj.plateform = platform;
            List<LogDetailResult> Data = logsDAL.GetLogsDetailsByFilters1(LogDetailFiltersObj, dbContext);
            string baseUrl = "https://idreamtechnology.io";
            var counter = 0;
            var Pk = dbContext.SkuPackingInfo.Where(x => Data.Select(d => d.SKU).Contains(x.SkuTitle)).ToList();
            var efactive = dbContext.EF_Active_Listings.Where(x => Data.Select(d => d.SKU).Contains(x.SKU)).ToList();
            bool islisted = false;
            foreach (var item in Data)
            {
                if (item.UnlistPrice == null)
                {
                    Data[counter].UnlistPrice = 0;
                }
                islisted = false;
                if (item.Images != null)
                {
                    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                    if (imagesArray != null && imagesArray.Count > 0)
                    {
                        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                    }
                    Data[counter].CoverPicture = item.Images;
                }
                //int countchck = efactive.Where(a => a.SKU == item.SKU).Count();
                if (efactive.Any(x=> x.SKU == item.SKU))
                {
                    islisted = true;
                }
                Data[counter].islised = islisted;
                if (item.QuantityAvailable == null)
                {
                    Data[counter].QuantityAvailable = 0;
                }
                var packing = Pk.Where(a => a.SkuTitle == item.SKU).FirstOrDefault();
                if (packing != null)
                {
                    Data[counter].weightmajor = packing.SkuWeightMajor;
                    Data[counter].weightminor = packing.SkuWeightMinor;
                    Data[counter].shippingprofile = packing.SkuShippingProfile;
                    Data[counter].skuPackageDepth = packing.SkuPackageDepth;
                    Data[counter].skuPackageLength = packing.SkuPackageLength;
                    Data[counter].SkuPackageWidth = packing.SkuPackageWidth;
                    Data[counter].SkuPackageType = packing.SkuPackageType;
                    Data[counter].SkuWeightUnit = packing.SkuWeightUnit;

 
                }
                else
                {
                    Data[counter].weightmajor = "";
                    Data[counter].weightminor = "";
                    Data[counter].shippingprofile = "";
                }
                counter++;                
            }
                return Json(Data);
            }            
        }
        [HttpPost]
        public ActionResult RequiredSpecifics(string CName)
        {
            var category = dbContext.CategorySpecifics.Where(a => a.InternalCategory == CName).Select(x => x.Fields).FirstOrDefault();
            if (category != null)
            {
                var requiredsqpeific = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(category);
                var RequiredConstraintItemsObj = requiredsqpeific.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();
                List<ItemSpecifics> categoryspecificss = new List<ItemSpecifics>();
                List<fieldslist> fields = new List<fieldslist>();
                var array = new List<fieldslist>();
                var catid = dbContext.CategorySpecifics.Where(a => a.InternalCategory == CName).Select(x => x.EbayCategoryID).FirstOrDefault();
                var upcfields = dbContext.UPCFieldsData.Where(a => a.CategoryId == catid).Select(x => x.FieldValues).Distinct().ToList();
                for (int i = 0; i < upcfields.Count; i++)
                {
                    if (upcfields[i] != null)
                    {
                        categoryspecificss = JsonConvert.DeserializeObject<List<ItemSpecifics>>(upcfields[i]);
                        fieldslist newlist = new fieldslist
                        {
                            itemspecifics = categoryspecificss
                        };
                        fields.Add(newlist);
                    }
                    else
                    {
                        fields.Add(null);
                    }
                }
                List<CategorySpecifics_Visbility> categorySpecifics_Visbilities = new List<CategorySpecifics_Visbility>();
                foreach (var Namelist1 in RequiredConstraintItemsObj.NameList)
                {
                    CategorySpecifics_Visbility categorySpecifics_Visbility = new CategorySpecifics_Visbility
                    {
                        UsageConstraint = Namelist1.Name,
                        NameList = new List<CategorySpecificsAndVisibility>()
                    };

                    for (int i = 0; i < fields.Count; i++)
                    {
                        if (fields[i] != null)
                        {
                            foreach (var item in fields[i].itemspecifics)
                            {
                                if (Namelist1.Name == item.Name)
                                {
                                    CategorySpecificsAndVisibility datavalues = new CategorySpecificsAndVisibility();
                                    datavalues.Name = item.Value;
                                    categorySpecifics_Visbility.NameList.Add(datavalues);
                                }
                            }
                        }
                    }
                    var result = categorySpecifics_Visbility.NameList.GroupBy(x => x.Name).Select(x => x.Key).ToList();
                    CategorySpecifics_Visbility categorySpecifics_Visbility1 = new CategorySpecifics_Visbility
                    {
                        UsageConstraint = Namelist1.Name,
                        NameList = new List<CategorySpecificsAndVisibility>()
                    };
                    categorySpecifics_Visbility1.UsageConstraint = categorySpecifics_Visbility.UsageConstraint;
                    for (int i = 0; i < result.Count; i++)
                    {
                        CategorySpecificsAndVisibility abc = new CategorySpecificsAndVisibility();
                        abc.Name = result[i];
                        categorySpecifics_Visbility1.NameList.Add(abc);
                    }
                    categorySpecifics_Visbilities.Add(categorySpecifics_Visbility1);
                }
                return Json(categorySpecifics_Visbilities);
            }
            else
            {
                string result = "No Result Found";
                return Json(result);
            }
            
        }
        [HttpPost]
        public ActionResult RequiredSpecificsmultiselect(string CName,string searchval)
        {
            var category = dbContext.CategorySpecifics.Where(a => a.InternalCategory == CName).Select(x => x.Fields).FirstOrDefault();
            var requiredsqpeific = JsonConvert.DeserializeObject<List<CategorySpecifics_Visbility>>(category);
            var RequiredConstraintItemsObj = requiredsqpeific.Where(x => x.UsageConstraint.ToLower() == "required").FirstOrDefault();
            var finalresults = RequiredConstraintItemsObj.NameList.Where(x => x.Name.ToLower().Contains(searchval.ToLower())).ToList();
            return Json(finalresults);
        }
    }
}
