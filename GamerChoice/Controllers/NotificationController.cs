using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.DAL;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.AppNotificationHelpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/Notification")]
    [ApiController]
    [Obsolete]
    public class NotificationController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public NotificationController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            BaseUrl = _environment.WebRootPath;
        }

        string APIName = "api/Notification/";
        string LogMessage = "";
        readonly ReturnMessage returnMessage = new ReturnMessage();
        readonly ConstantHelpers constantHelpers = new ConstantHelpers();
        
        [Route("AddNotification")]
        [HttpPost]
        public ReturnMessage AddNotification(NotificationHelper notificationHelper)
        {
            try
            {
                APIName += "AddNotification";
                //notificationDal.AddNotification_Helper(dbContext, notificationHelper);
                LogMessage = AddData;
                ApiLogs(APIName, LogMessage, true);
                returnMessage.code = 200;
                returnMessage.Message = AddData;
                return returnMessage;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                returnMessage.code = 400;
                returnMessage.Message = ex.Message;
                return returnMessage;
            }
        }

        [Route("GetNotification")]
        [HttpGet]
        public List<NotificationsList> GetNotification(string AddedByUserEmail)
        {
            try
            {
                APIName += "GetNotification";
                var list = dbContext.AppNotifications.Where(x => x.AddedByUserEmail == AddedByUserEmail).OrderByDescending(x=> x.ID).Take(200).ToList();
                var distinctTransactionsId = list.Select(x => x.TransactionId).Distinct().ToList();
                List<NotificationsList> NotificationsList = new List<NotificationsList>();
                for (int i = 0; i < distinctTransactionsId.Count; i++)
                {
                    var listdistinctTransactions = list.Where(x => x.TransactionId == distinctTransactionsId[i]).ToList();
                    if(listdistinctTransactions.Count> 1)
                    {
                        string Description = "";
                        if(listdistinctTransactions.Where(x => x.Action.Contains("Quantity")).Any())
                        {
                            Description = "Quantity of "+ listdistinctTransactions.Count + " item(s) has been updated on ebay";
                        }
                        else
                        {
                            Description = "Price of " + listdistinctTransactions.Count + " item(s) has been updated on ebay";
                        }
                        List<NotificationHelper> notificationHelper = new List<NotificationHelper>();
                        for (int j = 0; j < listdistinctTransactions.Count; j++)
                        {
                            NotificationHelper NotificationHelper = new NotificationHelper
                            {
                                ID = listdistinctTransactions[j].ID,
                                SKU = listdistinctTransactions[j].SKU,
                                UPC = listdistinctTransactions[j].UPC,
                                ProductName = listdistinctTransactions[j].ProductName,
                                OldQuantity = listdistinctTransactions[j].OldQuantity,
                                NewQuantity = listdistinctTransactions[j].NewQuantity,
                                OldPrice = listdistinctTransactions[j].OldPrice,
                                NewPrice = listdistinctTransactions[j].NewPrice,
                                Action = listdistinctTransactions[j].Action,
                                Date = listdistinctTransactions[j].Date,
                                Description = listdistinctTransactions[j].Description,
                                TimeSpent = listdistinctTransactions[j].TimeSpent,
                                TransactionId = listdistinctTransactions[j].TransactionId,
                                AddedByUserEmail = listdistinctTransactions[j].AddedByUserEmail,
                                IsSuccess = listdistinctTransactions[j].IsSuccess,
                                StoreName = listdistinctTransactions[j].StoreName
                            };
                            notificationHelper.Add(NotificationHelper);
                        }

                        NotificationsList notificationsList = new NotificationsList
                        {
                            Action = listdistinctTransactions[0].Action,
                            Date = listdistinctTransactions[0].Date,
                            Description = Description,
                            TimeSpent = listdistinctTransactions[0].TimeSpent,
                            TransactionId = listdistinctTransactions[0].TransactionId,
                            AddedByUserEmail = listdistinctTransactions[0].AddedByUserEmail,
                            NotificationHelperList = notificationHelper,
                            StoreName = listdistinctTransactions[0].StoreName
                        };
                        NotificationsList.Add(notificationsList);
                    }
                    else
                    {
                        for (int k = 0; k < listdistinctTransactions.Count; k++)
                        {
                            NotificationsList notificationsList = new NotificationsList
                            {
                                ID = listdistinctTransactions[k].ID,
                                SKU = listdistinctTransactions[k].SKU,
                                UPC = listdistinctTransactions[k].UPC,
                                ProductName = listdistinctTransactions[k].ProductName,
                                OldQuantity = listdistinctTransactions[k].OldQuantity,
                                NewQuantity = listdistinctTransactions[k].NewQuantity,
                                OldPrice = listdistinctTransactions[k].OldPrice,
                                NewPrice = listdistinctTransactions[k].NewPrice,
                                Action = listdistinctTransactions[k].Action,
                                Date = listdistinctTransactions[k].Date,
                                Description = listdistinctTransactions[k].Description,
                                TimeSpent = listdistinctTransactions[k].TimeSpent,
                                TransactionId = listdistinctTransactions[k].TransactionId,
                                AddedByUserEmail = listdistinctTransactions[k].AddedByUserEmail,
                                StoreName = listdistinctTransactions[k].StoreName,
                            };
                            NotificationsList.Add(notificationsList);
                        }
                    }
                }
                ApiLogs(APIName, GetData, true);
                return NotificationsList;
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.Message, false);
                return new List<NotificationsList>();
            }
        }
    }
}
