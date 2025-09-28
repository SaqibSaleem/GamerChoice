using Sku_scanning_app.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.AppNotificationHelpers;

namespace Sku_scanning_app.Models.DAL
{
    public class NotificationDal
    {
        public bool AddNotification_Helper(ApplicationDbContext dbContext, NotificationHelper notificationHelper)
        {
            try
            {
                var appNotifications = new AppNotifications
                {
                    UPC = notificationHelper.UPC,
                    SKU = notificationHelper.SKU,
                    ProductName = notificationHelper.ProductName,
                    Date = notificationHelper.Date,
                    Condition = notificationHelper.Condition,
                    OldQuantity = notificationHelper.OldQuantity,
                    NewQuantity = notificationHelper.NewQuantity,
                    OldPrice = notificationHelper.OldPrice,
                    NewPrice = notificationHelper.NewPrice,
                    Action = notificationHelper.Action,
                    Description = notificationHelper.Description,
                    TimeSpent = notificationHelper.TimeSpent,
                    AddedByUserEmail = notificationHelper.AddedByUserEmail,
                    TransactionId = notificationHelper.TransactionId,
                    IsSuccess = notificationHelper.IsSuccess,
                    StoreName = notificationHelper.StoreName
                };
                dbContext.AppNotifications.Add(appNotifications);
                dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
