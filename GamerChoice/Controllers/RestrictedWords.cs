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
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/restrictedWords")]
    [ApiController]
    public class RestrictedWords : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public RestrictedWords(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
        }

        string APIName = "api/restrictedWords/";
        string LogMessage = "";
        ReturnMessage returnMessage = new ReturnMessage();


        [Route("AddRestrictedWords")]
        [HttpPost]
        public object AddRestrictedWords(Models.RestrictedWordsHelper Obj)
        {
            try
            {
                APIName = APIName + "AddRestrictedWords";
                LogMessage = ConstantHelpers.AddData;
                string returnString = " Word(s) already exist in the restricted words list.";
                string wordsString = "";
                if (Obj != null && Obj.RestrictedWordList != null && Obj.RestrictedWordList.Count > 0)
                {
                    int temp = 0;
                    foreach (var RestrictedWord in Obj.RestrictedWordList)
                    {
                        var isAlreadyExist = dbContext.RestrictedWords.Where(x => x.RestrictedWord == RestrictedWord).FirstOrDefault();
                        if (isAlreadyExist == null)
                        {
                            var words = new Models.RestrictedWords
                            {
                                RestrictedWord = RestrictedWord,
                                AddedDateTime = DateTime.UtcNow
                            };
                            dbContext.RestrictedWords.Add(words);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            if (temp == 0)
                            {
                                wordsString += RestrictedWord;
                            }
                            else
                            {
                                wordsString += " , " + RestrictedWord;
                            }
                        }
                        temp++;
                    }
                }
                if (wordsString == "")
                {
                    return "Words added successfully.";
                }
                else
                {
                    return wordsString + returnString;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteRestrictedWords")]
        [HttpPost]
        public object DeleteRestrictedWords(Models.RestrictedWordsHelper Obj)
        {
            try
            {
                APIName = APIName + "DeleteRestrictedWords";
                LogMessage = ConstantHelpers.DeleteData;
                if (Obj != null && Obj.IdList != null && Obj.IdList.Count > 0)
                {
                    int temp = 0;
                    foreach (var Id in Obj.IdList)
                    {
                        var RestrictedWord = dbContext.RestrictedWords.Where(x => x.Id == Id).FirstOrDefault();
                        dbContext.RestrictedWords.Remove(RestrictedWord);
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

        [Route("GetRestrictedWords")]
        [HttpGet]
        public object GetRestrictedWords()
        {
            try
            {
                APIName = APIName + "GetRestrictedWords";
                LogMessage = ConstantHelpers.GetData;

                var data = dbContext.RestrictedWords.ToList();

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
