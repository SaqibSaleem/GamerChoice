using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/configurationsData")]
    [ApiController]
    [Obsolete]
    public class ConfigurationsController : ControllerBase
    {

        protected readonly ApplicationDbContext dbContext;
  
        public static IHostingEnvironment _environment;
        public ConfigurationsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/Presets/";
        string LogMessage = "";


        #region Configurations Data

        ConfigurationDAL configurationDAL = new ConfigurationDAL();

        [HttpPost]
        [Route("AddConfigurationData")]
        public object AddConfigurationData(ConfigurationData configurationData)
        {
            APIName = APIName + "AddConfigurationData";
            LogMessage = ConstantHelpers.AddData;
            return configurationDAL.AddOrUpdateOrDeleteConfigurationData(dbContext, configurationData, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdateConfigurationData")]
        public object UpdateConfigurationData(ConfigurationData configurationData)
        {
            APIName = APIName + "UpdateConfigurationData";
            LogMessage = ConstantHelpers.UpdateData;
            return configurationDAL.AddOrUpdateOrDeleteConfigurationData(dbContext, configurationData, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeleteConfigurationData")]
        public object DeleteConfigurationData(ConfigurationData configurationData)
        {
            APIName = APIName + "DeleteConfigurationData";
            LogMessage = ConstantHelpers.DeleteData;
            return configurationDAL.AddOrUpdateOrDeleteConfigurationData(dbContext, configurationData, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetConfigurationData")]
        public object GetConfigurationData()
        {
            try
            {
                APIName = APIName + "GetConfigurationData";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.ConfigurationData.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion

        #region Weight Units

        //WieghtUnitsDAL wieghtUnitsDAL = new WieghtUnitsDAL();

        [HttpPost]
        [Route("AddWeightUnit")]
        public object AddWeightUnit(WeightUnits weightUnits)
        {
            APIName = APIName + "AddWeightUnit";
            LogMessage = ConstantHelpers.AddData;
            return configurationDAL.AddOrUpdateOrDeleteWeightUnits(dbContext, weightUnits, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdateWeightUnit")]
        public object UpdateWeightUnit(WeightUnits weightUnits)
        {
            APIName = APIName + "UpdateWeightUnit";
            LogMessage = ConstantHelpers.UpdateData;
            return configurationDAL.AddOrUpdateOrDeleteWeightUnits(dbContext, weightUnits, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeleteWeightUnit")]
        public object DeleteWeightUnit(WeightUnits weightUnits)
        {
            try
            {
                APIName = APIName + "DeleteWeightUnit";
                LogMessage = ConstantHelpers.DeleteData;
                return configurationDAL.AddOrUpdateOrDeleteWeightUnits(dbContext, weightUnits, false, true, APIName, LogMessage);
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [HttpGet]
        [Route("GetWeightUnit")]
        public object GetWeightUnit()
        {
            try
            {
                APIName = APIName + "GetWeightUnit";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.WeightUnits.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion

        #region Package Types

        [HttpPost]
        [Route("AddPackageTypes")]
        public object AddPackageTypes(PackageTypes packageTypes)
        {
            APIName = APIName + "AddPackageTypes";
            LogMessage = ConstantHelpers.AddData;
            return configurationDAL.AddOrUpdateOrDeletePackageTypes(dbContext, packageTypes, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdatePackageTypes")]
        public object UpdatePackageTypes(PackageTypes packageTypes)
        {
            APIName = APIName + "UpdatePackageTypes";
            LogMessage = ConstantHelpers.UpdateData;
            return configurationDAL.AddOrUpdateOrDeletePackageTypes(dbContext, packageTypes, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeletePackageTypes")]
        public object DeletePackageTypes(PackageTypes packageTypes)
        {
            APIName = APIName + "DeletePackageTypes";
            LogMessage = ConstantHelpers.DeleteData;
            return configurationDAL.AddOrUpdateOrDeletePackageTypes(dbContext, packageTypes, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetPackageTypes")]
        public object GetPackageTypes()
        {
            try
            {
                APIName = APIName + "GetPackageTypes";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.PackageTypes.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion

        #region Shipping Class

        [HttpPost]
        [Route("AddShippingClass")]
        public object AddShippingClass(ShippingClass shippingClass)
        {
            APIName = APIName + "AddShippingClass";
            LogMessage = ConstantHelpers.AddData;
            return configurationDAL.AddOrUpdateOrDeleteShippingClass(dbContext, shippingClass, false, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("UpdateShippingClass")]
        public object UpdateShippingClass(ShippingClass shippingClass)
        {
            APIName = APIName + "UpdateShippingClass";
            LogMessage = ConstantHelpers.UpdateData;
            return configurationDAL.AddOrUpdateOrDeleteShippingClass(dbContext, shippingClass, true, false, APIName, LogMessage);
        }

        [HttpPost]
        [Route("DeleteShippingClass")]
        public object DeleteShippingClass(ShippingClass shippingClass)
        {
            APIName = APIName + "DeleteShippingClass";
            LogMessage = ConstantHelpers.DeleteData;
            return configurationDAL.AddOrUpdateOrDeleteShippingClass(dbContext, shippingClass, false, true, APIName, LogMessage);
        }

        [HttpGet]
        [Route("GetShippingClass")]
        public object GetShippingClass()
        {
            try
            {
                APIName = APIName + "GetShippingClass";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.ShippingClass.ToList();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        #endregion
        [HttpGet]
        [Route("GetAppVersions")]
        public object GetAppVersions()
        {
            try
            {
                APIName = APIName + "GetAppVersions";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.AppVersions.OrderByDescending(x=>x.Id).FirstOrDefault();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [HttpPost]
        [Route("AddAppVersions")]

        public object AddAppVersions(AppVersions appVersions)
        {
            try
            {
                APIName = APIName + "AddAppVersions";
                LogMessage = ConstantHelpers.AddData;

                var app = new AppVersions
                {
                    Version = appVersions.Version,
                    IsRequired = appVersions.IsRequired,
                    diawiLink = appVersions.diawiLink
                };
                dbContext.AppVersions.Add(app);
                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return "Data added successfully.";
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
