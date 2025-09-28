using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Sku_scanning_app.Data;
using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.EbayMappingHelper;
 
using Microsoft.AspNetCore.Authorization;
 
using Microsoft.EntityFrameworkCore;
using static Sku_scanning_app.Models.Helpers.EbayMappingHelper.AddEbayMappingHelper;
 

namespace Sku_scanning_app.Controllers.EbayMapping
{
    [Authorize(Policy = "AdminPolicy")]
    [Obsolete]
    public class EbayMappingWeb : Controller
    {
        protected readonly ApplicationDbContext dbContext;

        public static IHostingEnvironment _environment;

        public EbayMappingWeb(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult DeleteEbayMapping(int? Id)
        {
            try
            {

                var ebayMapping = dbContext.eBayMapping.Where(x => x.Id == Id).FirstOrDefault();
                dbContext.eBayMapping.Remove(ebayMapping);
                dbContext.SaveChanges();
                var GetData = dbContext.eBayMapping.OrderByDescending(x => x.Category == "Default").ThenByDescending(x => x.Id).ToList();
                return PartialView("_EbayMapping", GetData);
            }
            catch (Exception ex)
            {
                return Json(ex);
            }
        }
        public IActionResult GetDate()
        {
            //var ebayMapping = dbContext.eBayMapping.OrderByDescending(x=>x.Id).ThenBy(x=>x.Category == "Default").ToList();
            var ebayMapping = dbContext.eBayMapping.OrderByDescending(x => x.Category == "Default").ThenByDescending(x => x.Id).ToList();
            return PartialView("_EbayMapping", ebayMapping);
        }
        public IActionResult AddRecord()
        {
            var CategorySpecifics = dbContext.CategorySpecifics.OrderBy(s=>s.InternalCategory).ToList();
            var EbayCondition = dbContext.eBayMapping.Where(x => x.eBayCondition != null).Select(x=>x.eBayCondition).Distinct().ToList();
            var EbayListiingId = dbContext.eBayMapping.Where(x => x.ConditionIdListing != null).Select(x => x.ConditionIdListing).Distinct().ToList();
            var PricingId = dbContext.eBayMapping.Where(x => x.ConditionIdPricing != null).Select(x => x.ConditionIdPricing).Distinct().ToList();

            AddEbayMappingHelper addEbayMappingHelper = new AddEbayMappingHelper();
           
            addEbayMappingHelper.CategorySpecifics = new List<Models.CategorySpecifics>();
            addEbayMappingHelper.CategorySpecifics.AddRange(CategorySpecifics);

            addEbayMappingHelper.eBayCondition = new List<string>();
            addEbayMappingHelper.eBayCondition.AddRange(EbayCondition);

            addEbayMappingHelper.ConditionIdListing = new List<double?>();
            addEbayMappingHelper.ConditionIdListing.AddRange(EbayListiingId);

            addEbayMappingHelper.ConditionIdPricing = new List<double?>();
            addEbayMappingHelper.ConditionIdPricing.AddRange(PricingId);

            //var C = dbContext.AddEbayMappingHelper.FromSql("EXECUTE dbo.GetRecordForEbayMapping").ToList();

            return View(addEbayMappingHelper);
             
        }
        [HttpPost]
        public IActionResult AddEbayMapping(Models.eBayMapping eBayMappingObj)
        {
                EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext );
                var Result = EMap.AddEbayMapping(eBayMappingObj);
                return RedirectToAction("Index", "EbayMappingWeb");
           
        }
        public IActionResult EditMappingRecord(int? Id)
        {
            var CategorySpecifics = dbContext.CategorySpecifics.Where(x=>x.InternalCategory != null).OrderBy(x=>x.InternalCategory).ToList();
           
            var EbayCondition = dbContext.eBayMapping.Where(x => x.eBayCondition != null).Select(x => x.eBayCondition).Distinct().ToList();
            var EbayListiingId = dbContext.eBayMapping.Where(x => x.ConditionIdListing != null).Select(x => x.ConditionIdListing).Distinct().ToList();
            var PricingId = dbContext.eBayMapping.Where(x => x.ConditionIdPricing != null).Select(x => x.ConditionIdPricing).Distinct().ToList();
            EditMappingHelper editMappingHelper = new EditMappingHelper();
            //foreach (var item in CategorySpecifics)
            //{
            editMappingHelper.Specifics = new List<Models.CategorySpecifics>();
            editMappingHelper.Specifics.AddRange(CategorySpecifics);
            //}
            var GetData = dbContext.eBayMapping.Where(x => x.Id == Id).FirstOrDefault();
            editMappingHelper.mapping = GetData;

            editMappingHelper.eBayCondition = new List<string>();
            editMappingHelper.eBayCondition.AddRange(EbayCondition);

            editMappingHelper.ConditionIdListing = new List<double?>();
            editMappingHelper.ConditionIdListing.AddRange(EbayListiingId);

            editMappingHelper.ConditionIdPricing = new List<double?>();
            editMappingHelper.ConditionIdPricing.AddRange(PricingId);
            return View(editMappingHelper);

        }
        [HttpPost]
        public IActionResult UpdateEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext );
            var Result = EMap.UpdateEbayMapping(eBayMappingObj);
            return RedirectToAction("Index", "EbayMappingWeb");
        }   

        public IActionResult DuplicateMappingRecord(int? Id,int? Error=0)
        {
            var CategorySpecifics = dbContext.CategorySpecifics.Where(x => x.InternalCategory != null).OrderBy(x => x.InternalCategory).ToList();
            var EbayCondition = dbContext.eBayMapping.Where(x => x.eBayCondition != null).Select(x => x.eBayCondition).Distinct().ToList();
            var EbayListiingId = dbContext.eBayMapping.Where(x => x.ConditionIdListing != null).Select(x => x.ConditionIdListing).Distinct().ToList();
            var PricingId = dbContext.eBayMapping.Where(x => x.ConditionIdPricing != null).Select(x => x.ConditionIdPricing).Distinct().ToList();
            EditMappingHelper editMappingHelper = new EditMappingHelper();
            //foreach (var item in CategorySpecifics)
            //{
            editMappingHelper.Specifics = new List<Models.CategorySpecifics>();
            editMappingHelper.Specifics.AddRange(CategorySpecifics);
            //}
            var GetData = dbContext.eBayMapping.Where(x => x.Id == Id).FirstOrDefault();
            editMappingHelper.mapping = GetData;

            editMappingHelper.eBayCondition = new List<string>();
            editMappingHelper.eBayCondition.AddRange(EbayCondition);

            editMappingHelper.ConditionIdListing = new List<double?>();
            editMappingHelper.ConditionIdListing.AddRange(EbayListiingId);

            editMappingHelper.ConditionIdPricing = new List<double?>();
            editMappingHelper.ConditionIdPricing.AddRange(PricingId);
            ViewBag.Error = Error;
            return View(editMappingHelper);

        }
        [HttpPost]
        public IActionResult DuplicateEbayMapping(Models.eBayMapping eBayMappingObj)
        {
            EbayMappingFunctions EMap = new EbayMappingFunctions(dbContext );
            var Result = EMap.DuplicateEbayMapping(eBayMappingObj);
            if (Result == null)
            {
                
                return RedirectToAction("DuplicateMappingRecord", "EbayMappingWeb", new { Id = eBayMappingObj.Id, Error = 1} );
            }
            else
            {
                return RedirectToAction("Index", "EbayMappingWeb");
            }
            

        }

        public IActionResult DefaultValue(string Category, string Condition)
        {
            //var ebayMapping = dbContext.eBayMapping.OrderByDescending(x=>x.Id).ThenBy(x=>x.Category == "Default").ToList();
            var ebayMapping = dbContext.eBayMapping.Where(x=>x.Category == Category && x.Condition == Condition).FirstOrDefault();
            return Json(ebayMapping);
        }

        
    }
}
