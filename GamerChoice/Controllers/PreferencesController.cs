using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.Helpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/Preferences")]
    [ApiController]
    [Obsolete]
    public class PreferencesController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public PreferencesController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/Preferences/";
        string LogMessage = "";


        [Route("AddOrUpdatePreferences")]
        [HttpPost]
        public object AddOrUpdatePreferences(Preferences preferencesObj)
        {
            try
            {
                APIName = APIName + "AddOrUpdatePreferences";
                var preference = dbContext.Preferences.Where(x => x.Key == preferencesObj.Key).FirstOrDefault();
                if (preference == null)
                {
                    var data = new Preferences()
                    {
                        Key = preferencesObj.Key,
                        Value = preferencesObj.Value
                    };
                    dbContext.Preferences.Add(data);
                    LogMessage = ConstantHelpers.AddData;
                }
                else
                {
                    LogMessage = ConstantHelpers.UpdateData;
                    preference.Key = preferencesObj.Key;
                    preference.Value = preferencesObj.Value;
                }
                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return dbContext.Preferences.Where(x => x.Key == preferencesObj.Key).FirstOrDefault();

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [HttpGet]
        [Route("GetPreferencesByKey")]
        public object GetPreferences(string Key)
        {
            try
            {
                APIName = APIName + "GetPreferencesByKey";
                LogMessage = ConstantHelpers.GetData;
                var data = dbContext.Preferences.Where(x => x.Key == Key).FirstOrDefault();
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
    }
}
