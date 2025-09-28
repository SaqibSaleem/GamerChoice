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
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/NegativeWords")]
    [ApiController]
    public class NegativeWords : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public NegativeWords(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
        }

        string APIName = "api/NegativeWords/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();


        [Route("AddNegativeWords")]
        [HttpPost]
        public string AddNegativeWords(Models.NegativeWordsHelper Obj)
        {

            APIName = APIName + "AddNegativeWords";
            LogMessage = ConstantHelpers.AddData;
            NegativeWordsDAL negativeWordsDAL = new NegativeWordsDAL();
            return negativeWordsDAL.AddOrUpdateNegativeWords(Obj, dbContext);
        }

        [Route("UpdateMenifestDbSwitch")]
        [HttpGet]
        public string UpdateMenifestDbSwitch(bool MenifestDbSwitch)
        {
            try
            {
                APIName = APIName + "AddNegativeWords";
                LogMessage = ConstantHelpers.AddData;
                NegativeWordsDAL negativeWordsDAL = new NegativeWordsDAL();
                negativeWordsDAL.UpdateMenifestDbSwitch(MenifestDbSwitch, dbContext);
                return "Updated Successfully";
            }
            catch(Exception ex)
            {
                return ex.ToString();
            }
        }
        
        [Route("GetMenifestDbSwitch")]
        [HttpGet]
        public object GetMenifestDbSwitch()
        {
            try
            {
                var data= dbContext.Settings.FirstOrDefault();
                return data;
            }
            catch(Exception ex)
            {
                return ex.ToString();
            }
        }

        [Route("DeleteNegativeWords")]
        [HttpPost]
        public object DeleteNegativeWords(Models.NegativeWordsHelper Obj)
        {
            try
            {
                APIName = APIName + "DeleteNegativeWords";
                LogMessage = ConstantHelpers.DeleteData;
                if (Obj != null && Obj.IdList != null && Obj.IdList.Count > 0)
                {
                    int temp = 0;
                    foreach (var Id in Obj.IdList)
                    {
                        var NegativeWords = dbContext.NegativeWords.Where(x => x.Id == Id).FirstOrDefault();
                        dbContext.NegativeWords.Remove(NegativeWords);
                        dbContext.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetNegativeWords")]
        [HttpGet]
        public object GetNegativeWords()
        {
            try
            {
                APIName = APIName + "GetNegativeWords";
                LogMessage = ConstantHelpers.GetData;

                var data = dbContext.NegativeWords.ToList();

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
