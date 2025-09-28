using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/Presets")]
    [ApiController]
    [Obsolete]
    public class PresetsController : ControllerBase
    {
        ReturnMessage returnMessage = new ReturnMessage();
   
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public PresetsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/Presets/";
        string LogMessage = "";

        PackingPresetsDAL packingPresetsDAL = new PackingPresetsDAL();

        #region Packing Preset 

        [HttpPost]
        [Route("AddPackingPreset")]
        public object AddPackingPreset(PackingPresets packingPresets)
        {
            APIName = APIName + "AddPackingPreset";
            LogMessage = ConstantHelpers.AddData;
            return packingPresetsDAL.AddOrUpdateOrDeletePackingPresets(dbContext, packingPresets, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdatePackingPreset")]
        public object UpdatePackingPreset(PackingPresets packingPresets)
        {
            APIName = APIName + "UpdatePackingPreset";
            LogMessage = ConstantHelpers.UpdateData;
            return packingPresetsDAL.AddOrUpdateOrDeletePackingPresets(dbContext, packingPresets, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeletePackingPreset")]
        public object DeletePackingPreset(PackingPresets packingPresets)
        {
            APIName = APIName + "DeletePackingPreset";
            LogMessage = ConstantHelpers.DeleteData;
            return packingPresetsDAL.AddOrUpdateOrDeletePackingPresets(dbContext, packingPresets, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetPackingPresets")]
        public object GetPackingPresets()
        {
            try
            {
                APIName = APIName + "GetPackingPresets";
                LogMessage = ConstantHelpers.GetData;
                var PackingPreset = dbContext.PackingPresets.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return PackingPreset;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [HttpGet]
        [Route("AddAndGetPackingPresetCategories")]
        public object AddAndGetPackingPresetCategories()
        {
            try
            {
                APIName = APIName + "AddAndGetPackingPresetCategories";
                LogMessage = ConstantHelpers.GetData;
                var Categories =  dbContext.Categories.FromSqlRaw("ADD_AND_GET_CATEGORIES").ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Categories;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        #endregion

        #region Settings

        [HttpPost]
        [Route("AddSettings")]
        public object AddSettings(Settings settings)
        {
            APIName = APIName + "AddSettings";
            LogMessage = ConstantHelpers.AddData;
            return packingPresetsDAL.AddOrUpdateOrDeleteSettings(dbContext, settings, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdateSettings")]
        public object UpdateSettings(Settings settings)
        {
            APIName = APIName + "UpdateSettings";
            LogMessage = ConstantHelpers.UpdateData;
            return packingPresetsDAL.AddOrUpdateOrDeleteSettings(dbContext, settings, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeleteSettings")]
        public object DeleteSettings(Settings settings)
        {
            APIName = APIName + "DeleteSettings";
            LogMessage = ConstantHelpers.DeleteData;
            return packingPresetsDAL.AddOrUpdateOrDeleteSettings(dbContext, settings, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetSettings")]
        public object GetSettings()
        {
            try
            {
                APIName = APIName + "GetSettings";
                LogMessage = ConstantHelpers.GetData;
                var Settings = dbContext.Settings.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return Settings;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion

        #region Grid Preset

        [HttpPost]
        [Route("AddGridPreset")]
        public object AddGridPreset(GridPreset gridPreset)
        {
            APIName = APIName + "AddGridPreset";
            LogMessage = ConstantHelpers.AddData;
            return packingPresetsDAL.AddOrUpdateOrDeleteGridPreset(dbContext, gridPreset, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdateGridPreset")]
        public object UpdateGridPreset(GridPreset gridPreset)
        {
            APIName = APIName + "UpdateGridPreset";
            LogMessage = ConstantHelpers.UpdateData;
            return packingPresetsDAL.AddOrUpdateOrDeleteGridPreset(dbContext, gridPreset, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeleteGridPreset")]
        public object DeleteGridPreset(GridPreset gridPreset)
        {
            APIName = APIName + "DeleteGridPreset";
            LogMessage = ConstantHelpers.DeleteData;
            return packingPresetsDAL.AddOrUpdateOrDeleteGridPreset(dbContext, gridPreset, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetGridPreset")]
        public object GetGridPreset()
        {
            try
            {
                APIName = APIName + "GetGridPreset";
                LogMessage = ConstantHelpers.GetData;
                var GridPresets = dbContext.GridPreset.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return GridPresets;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion

        #region Active/Filter/SkuActive Preset

        [HttpPost]
        [Route("AddFilter")]
        public object AddPreset(Filters activePresets)
        {
            APIName = APIName + "AddFilter";
            LogMessage = ConstantHelpers.AddData;
            return packingPresetsDAL.AddOrUpdateOrDeletePreset(dbContext, activePresets, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdateFilter")]
        public object UpdatePreset(Filters activePresets)
        {
            APIName = APIName + "UpdateFilter";
            LogMessage = ConstantHelpers.UpdateData;
            return packingPresetsDAL.AddOrUpdateOrDeletePreset(dbContext, activePresets, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeleteFilter")]
        public object DeletePreset(Filters activePresets)
        {
            try
            {
                APIName = APIName + "DeleteFilter";
                LogMessage = ConstantHelpers.DeleteData;
                List<Filters> ActivePresetsData = new List<Filters>();
                if (activePresets.PresetType == "Active")
                {
                    ActivePresetsData = dbContext.Filters.Where(x => x.PresetType == activePresets.PresetType).ToList();
                }
                else if (activePresets.PresetType == "Filter")
                {
                    ActivePresetsData = dbContext.Filters.Where(x => x.FilterTitle == activePresets.FilterTitle).ToList();
                }
                else // (type == "Image")
                {
                    if (activePresets.Image == null)
                    {
                        ActivePresetsData = dbContext.Filters.Where(x => x.Sku == activePresets.Sku).ToList();
                    }
                    else
                    {
                        ActivePresetsData = dbContext.Filters.Where(x => x.Sku == activePresets.Sku && x.Image == activePresets.Image).ToList();
                    }
                }
                if (ActivePresetsData != null && ActivePresetsData.Count > 0)
                {
                    foreach (var data in ActivePresetsData)
                    {
                        dbContext.Remove(data);
                    }
                    dbContext.SaveChanges();

                    returnMessage.Message = "Data Deleted Successfully";
                }
                else
                {
                    returnMessage.Message = "No Record Esists.";
                }
                returnMessage.Message = "Data Deleted Successfully";
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [HttpGet]
        [Route("GetFilters")]
        public object GetFilters(string type, string sku, string image)
        {
            try
            {
                APIName = APIName + "GetFilters";
                LogMessage = ConstantHelpers.GetData;
                var filters = new object();
                //return dbContext.ActivePresets.Where(x=>x.PresetType == type).ToList();
                if (type == "Active")
                {
                    filters = dbContext.Filters.Where(x => x.PresetType == type).FirstOrDefault();
                }
                else if (type == "Filter")
                {
                    filters = dbContext.Filters.Where(x => x.PresetType == type).ToList();
                }
                else // (type == "Image")
                {
                    filters = dbContext.Filters.Where(x => x.Sku == sku && x.Image == image).FirstOrDefault();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return filters;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion
    }
}
