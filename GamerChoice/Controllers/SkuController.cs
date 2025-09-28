using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using static Sku_scanning_app.Models.Helpers.SkuHelpers;
using Nancy.Json;
using System.IO;
using Sku_scanning_app.Models.Helpers;
using Microsoft.AspNetCore.SignalR;

namespace Sku_scanning_app.Controllers
{
    [Route("api/Sku")]
    [ApiController]
    [Obsolete]
    public class SkuController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        private IHubContext<chathub> _HubContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public SkuController(ApplicationDbContext context, IHostingEnvironment environment, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
            _HubContext = HubContext;
        }
        string APIName = "api/Sku/";
        string LogMessage = "";
        #region SKUs

        SkuDAL skuDAL = new SkuDAL();
        [HttpPost]
        [Route("AddSku")]
        public object AddSku(SkuAndSkuImages skuObj)
        {
            APIName += "AddSku";
            var SKU = skuDAL.AddOrUpdateOrDeleteSku(dbContext, skuObj, false, null, APIName);
            return SKU;
        }

        [HttpPost]
        [Route("UpdateSku")]
        public object UpdateSku(SkuAndSkuImages skuObj)
        {
            APIName += "UpdateSku";

            var SKU = skuDAL.AddOrUpdateOrDeleteSku(dbContext, skuObj, true, null, APIName);
            return SKU;
        }

        [HttpPost]
        [Route("DeleteSku")]
        public object DeleteSku(SkuAndSkuImages skuObj)
        {
            APIName += "DeleteSku";

            var SKU = skuDAL.AddOrUpdateOrDeleteSku(dbContext, skuObj, false, true, APIName);
            return SKU;
        }

        [HttpGet]
        [Route("GetSkus")]
        public object GetSkus(string SkuTitle, int PageNumber, int PageSize)
        {
            try
            {
                APIName = APIName + "GetSkus";
                LogMessage = "Data Retrieved Successfully";

                var CapturePictureSKUsList = new object();
                if (SkuTitle != null)
                {
                    CapturePictureSKUsList = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == SkuTitle).FirstOrDefault();
                }
                else
                {
                    CapturePictureSKUsList = dbContext.CapturePictureSKUs.Where(x=>x.SkuTitle != null).OrderByDescending(x => x.Id).Skip((PageNumber - 1) * PageSize).Take(PageSize).ToList();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return CapturePictureSKUsList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        

        [HttpGet]
        [Route("GetSkuImages")]
        public object GetSkuImages()
        {
            try
            {
                APIName = APIName + "GetSkuImages";
                LogMessage = "Data Retrieved Successfully";
                var SKUs = dbContext.CapturePictureSKUs.ToList();
                List<Models.Helpers.SkuHelpers.SKUs> SKUs_List = new List<Models.Helpers.SkuHelpers.SKUs>();
                var environment = _environment;
                var baseUrl = Request.Host.Value;
                var Scheme = Request.Scheme;
                var completeUrl = Scheme + "://" + baseUrl;
                var httpRequestFeature = Request.HttpContext.Features.Get<IHttpRequestFeature>();
                var z = httpRequestFeature.RawTarget;
                if (SKUs.Count > 0)
                {
                    foreach (var SKU in SKUs)
                    {
                        Models.Helpers.SkuHelpers.SKUs SKUs_obj = new Models.Helpers.SkuHelpers.SKUs();
                        SKUs_obj.SkuTitle = SKU.SkuTitle;
                        List<string> SkuImages = new List<string>();
                        if (SKU != null && SKU.Images != null)
                        {
                            SKUs_obj.SkuImages = new List<string>();
                            var Images = JsonSerializer.Deserialize<List<SkuImages>>(SKU.Images);
                            foreach (var image in Images)
                            {
                                if (image.EditedImageUrl != null)
                                {
                                    SKUs_obj.SkuImages.Add(completeUrl + image.EditedImageUrl);
                                }
                                else
                                {
                                    SKUs_obj.SkuImages.Add(completeUrl + image.imageUrl);
                                }
                            }
                        }
                        SKUs_List.Add(SKUs_obj);
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                return SKUs_List;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        [HttpGet]
        [Route("GetSkuImagesAndCorrectData")]
        public object GetSkuImagesAndCorrectData()
        {
            try
            {
                APIName = APIName + "GetSkuImagesAndCorrectData";
                LogMessage = "Data Retrieved Successfully";

                var SKUs = dbContext.CapturePictureSKUs.ToList();
                List<Models.Helpers.SkuHelpers.SKUs> SKUs_List = new List<Models.Helpers.SkuHelpers.SKUs>();

                if (SKUs.Count > 0)
                {
                    foreach (var SKU in SKUs)
                    {
                        Models.Helpers.SkuHelpers.SKUs SKUs_obj = new Models.Helpers.SkuHelpers.SKUs();
                        SKUs_obj.SkuTitle = SKU.SkuTitle;
                        List<string> SkuImages = new List<string>();
                        if (SKU != null && SKU.Images != null)
                        {
                            var IsNull = false;
                            //SKUs_obj.SkuImages = new List<string>();
                            var Images = JsonSerializer.Deserialize<List<SkuImages>>(SKU.Images);
                            foreach (var image in Images)
                            {
                                if (image.EditedImageUrl == null)
                                {
                                    IsNull = true;
                                    image.imageUrl = image.imageUrl.Replace("SKUImages", "SKUImagesEdited");
                                    image.EditedImageUrl = image.imageUrl;
                                }
                                //SKUs_obj.SkuImages.Add(image.EditedImageUrl);
                            }
                            if (IsNull == true)
                            {
                                var json = new JavaScriptSerializer().Serialize(Images);
                                json = json.Replace("editedImageUrl", "EditedImageUrl");
                                SKU.Images = json;
                                dbContext.SaveChanges();
                                IsNull = false;
                            }
                        }
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);

                return SKUs_List;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }

        #endregion

        #region

        [HttpPost]
        [Route("AddSkuPackingInfo")]
        public object AddSkuPackingInfo(SkuPackingInfo SkuPackingInfoObj)
        {
            APIName = APIName + "AddSkuPackingInfo";

            var SKU = skuDAL.AddOrUpdateOrDeleteSkuPackingInfo(dbContext, SkuPackingInfoObj, false, null, APIName);
            return SKU;
        }

        [HttpPost]
        [Route("UpdateSkuPackingInfo")]
        public object UpdateSkuPackingInfo(SkuPackingInfo SkuPackingInfoObj)
        {
            APIName = APIName + "UpdateSkuPackingInfo";

            var SKU = skuDAL.AddOrUpdateOrDeleteSkuPackingInfo(dbContext, SkuPackingInfoObj, true, null, APIName);
            _HubContext.Clients.All.SendAsync("GeneralNotofocations");
            return SKU;
        }

        [HttpPost]
        [Route("DeleteSkuPackingInfo")]
        public object DeleteSkuPackingInfo(SkuPackingInfo SkuPackingInfoObj)
        {
            APIName = APIName + "DeleteSkuPackingInfo";

            var SKU = skuDAL.AddOrUpdateOrDeleteSkuPackingInfo(dbContext, SkuPackingInfoObj, false, true, APIName);
            return SKU;
        }

        [HttpGet]
        [Route("GetSkuPackingInfo")]
        public object GetSkuPackingInfo(string SkuTitle, int PageNumber, int PageSize)
        {
            try
            {
                APIName = APIName + "GetSkuPackingInfo";
                LogMessage = "Data Retrieved Successfully.";
                var SkuPackingInfoList = new object();

                if (SkuTitle != null)
                {
                    SkuPackingInfoList =  dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SkuTitle).FirstOrDefault();
                }
                else
                {
                    SkuPackingInfoList = dbContext.SkuPackingInfo.OrderByDescending(x => x.Id).Skip((PageNumber - 1) * PageSize).Take(PageSize).ToList();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return SkuPackingInfoList;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }
        #endregion
    }
}
