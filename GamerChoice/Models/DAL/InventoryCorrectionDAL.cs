using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace Sku_scanning_app.Models.DAL
{
    public class InventoryCorrectionDAL
    {
        public object AddInventoryCorrection(Helper_InventoryCorrection obj, ApplicationDbContext dbContext, string Sku_string, string APIName, string LogMessage, bool? IsUpdated = null)
        {
            var logs = dbContext.Logs.Where(x => x.SKU == Sku_string && x.IsDeleted != true && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C")).FirstOrDefault();
            if (logs != null)
            {
                obj.ProductName = logs.ProductName;
                obj.Condition = logs.Condition;
                obj.LogId = (int)logs.Id;
                long inventoryCorrectionID = 0;

                if (IsUpdated != true)
                {
                    var Log = dbContext.Logs.Where(x => x.SKU == Sku_string && x.IsDeleted != true && x.Location == obj.Location && (x.Condition == "New Other" || x.Condition == "New" || x.Condition == "Refurbished Complete" || x.Condition == "Refurbished Incomplete" || x.Condition == "Grade A" || x.Condition == "Grade B" || x.Condition == "Grade C")).FirstOrDefault();
                    if (Log != null)
                    {
                        // if location of logs in same as passed in parameter then update  log quantity (+1)
                        if (obj.IsAdded == true)
                        {
                            Log.Quantity += 1;
                        }
                        if (obj.IsMissing == true)
                        {
                            Log.Quantity -= 1;
                        }
                        obj.LogId = (int)Log.Id; // setting log id to insert data in inventory correction
                        dbContext.SaveChanges();
                    }
                    else  // insert new entry in logs table for the given location with quantiy 1
                    {
                        var Newlog = new Models.Logs
                        {
                            LogId = dbContext.Logs.Select(x => x.LogId).Max() + 1, // max log id + 1
                            Print = logs.Print,
                            ProductName = logs.ProductName,
                            UPC = logs.UPC,
                            Platform = logs.Platform,
                            UniqueID = logs.UniqueID,
                            SKU = logs.SKU,
                            SalePrice = logs.SalePrice,
                            Quantity = 1, // quantity 1
                            Category = logs.Category,
                            Condition = logs.Condition,
                            Location = obj.Location, // current location
                            dateTime = DateTime.UtcNow,
                            TransactionType = logs.TransactionType,
                            Status = logs.Status,
                            Note = logs.Note
                        };
                        dbContext.Logs.Add(Newlog);
                        dbContext.SaveChanges();
                        obj.LogId = (int)Newlog.Id; // setting log id to insert data in inventory correction
                    }
                }

                var inventoryCorrection = new Models.InventoryCorrection
                {
                    SKU = Sku_string,
                    LogId = obj.LogId,
                    Location = obj.Location,
                    Condition = obj.Condition,
                    ProductName = obj.ProductName,
                    IsAdded = obj.IsAdded,
                    UserEmail = obj.UserEmail,
                    Username = obj.Username,
                    IsMissing = obj.IsMissing
                };
                dbContext.InventoryCorrection.Add(inventoryCorrection);
                dbContext.SaveChanges();
                inventoryCorrectionID = inventoryCorrection.Id;
                if (/*obj.IsAdded == true && */IsUpdated != true)
                {
                    var inv = dbContext.InventoryCorrection.Where(x => x.Id == inventoryCorrection.Id).FirstOrDefault();
                    inv.IsProcessed = true;
                    inv.IsDone = true;
                    dbContext.SaveChanges();
                }
                
                return dbContext.InventoryCorrection.Where(x => x.Id == inventoryCorrectionID).FirstOrDefault();
            }
            else
            {
                ReturnMessage returnMessage = new ReturnMessage();
                ConstantHelpers.ApiLogs(APIName, "Invalid SKU.", true);
                return returnMessage;
            }
            //return logs;
        }
    }
}
