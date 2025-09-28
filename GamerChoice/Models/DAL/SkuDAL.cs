
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsRequestHelpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsHelper;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.AddFixedPriceItemHelper;
using static Sku_scanning_app.Models.Helpers.SkuHelpers;

namespace Sku_scanning_app.Models.DAL
{
    public class SkuDAL
    {
        string LogMessage = "";

        ReturnMessage returnMessage = new ReturnMessage();
        eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
        ConstantHelpers constantHelpers = new ConstantHelpers();

        ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
        public object AddOrUpdateOrDeleteSku(ApplicationDbContext dbContext, SkuAndSkuImages skuObj, bool IsUpdated, bool? IsDeleted, string APIName)
        {
            try
            {
                Guid TransactionId = Guid.NewGuid();
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();
                if (IsDeleted != true)
                {
                    if (IsUpdated != true)
                    {
                        var sku = dbContext.CapturePictureSKUs.Where(x => x.SkuTitle == skuObj.SkuTitle).FirstOrDefault();
                        if (sku != null)
                        {
                            IsUpdated = true;
                            skuObj.Id = sku.Id;
                        }
                    }
                    long Id = 0;
                    if (IsUpdated != true)
                    {
                        skuObj.DateCreated ??= DateTime.UtcNow;

                        var sku = new CapturePictureSKUs
                        {
                            DateCreated = skuObj.DateCreated,
                            SkuTitle = skuObj.SkuTitle,
                            UserName = skuObj.UserName,
                            UserEmail = skuObj.UserEmail,
                            Images = skuObj.SkuImagesList
                        };
                        dbContext.CapturePictureSKUs.Add(sku);
                        dbContext.SaveChanges();
                        Id = sku.Id;
                        LogMessage = "Data added successfully.";
                    }
                    else // update
                    {
                        var sku = dbContext.CapturePictureSKUs.Where(x => x.Id == skuObj.Id).FirstOrDefault();
                        sku.DateCreated = skuObj.DateCreated ?? sku.DateCreated;
                        sku.SkuTitle = skuObj.SkuTitle ?? sku.SkuTitle;
                        sku.UserEmail = skuObj.UserEmail ?? sku.UserEmail;
                        sku.UserName = skuObj.UserName ?? sku.UserName;
                        sku.Images = skuObj.SkuImagesList ?? sku.Images;
                        dbContext.SaveChanges();
                        Id = skuObj.Id;
                        var GetListings = dbContext.EF_Active_Listings.Where(x => x.SKU == skuObj.SkuTitle).ToList();
                        var eBayStores = constantHelpers.GetAllEbayStores();
                        foreach (var GetListing in GetListings)
                        {
                            if (GetListing != null)
                            {
                                var Store = eBayStores.Where(x => x.StoreName == GetListing.Store).FirstOrDefault();
                                if (Store != null)
                                {
                                    var LogsData = dbContext.InventoryUpdateData.FromSqlRaw("SP_INVERTORY_UPDATE_DATA @p0,@p1", parameters: new object[] { skuObj.SkuTitle, Store.StoreName }).ToList();
                                    if (LogsData.Count > 0)
                                    {
                                        FixedPriceItemObj fixedPriceItemObj = new FixedPriceItemObj
                                        {
                                            SKU = GetListing.SKU,
                                            Quantity = (int)LogsData[0].Quantity,
                                            SkuWeightMinor = Convert.ToDouble(LogsData[0].SkuWeightMinor),
                                            SkuWeightMajor = Convert.ToDouble(LogsData[0].SkuWeightMajor),
                                            Title = GetListing.Title,
                                            UPC = LogsData[0].UPC,
                                            Condition = LogsData[0].Condition,
                                            CategoryID = (int)LogsData[0].CategoryId,
                                            Category = LogsData[0].Category,
                                            Start_Price = (double)LogsData[0].FinalPrice
                                        };
                                        GET_READY_LOGS_FOR_LISTING_Helper gET_READY_LOGS_FOR_LISTING_Helper = new GET_READY_LOGS_FOR_LISTING_Helper();                                        
                                        var ReadyLogsForListing = readyItemsListingDAL.ListedItemsList(dbContext, GetListing.SKU).Where(x => x.StoreName == Store.StoreName).FirstOrDefault();
                                        if (ReadyLogsForListing != null)
                                        {
                                            var ActiveListing = GetListings.Where(x => x.SKU == ReadyLogsForListing.SKU && x.Store == Store.StoreName).FirstOrDefault();
                                            //if(ActiveListing != null)
                                            {
                                                ReadyLogsForListing.ItemId = ActiveListing.ItemId;
                                            }

                                            ReadyLogsForListing.ListingHtml = readyItemsListingDAL.ListingHtml(ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, ReadyLogsForListing.ProductName, ReadyLogsForListing.SKU, dbContext, Store.StoreName);
                                            if (ReadyLogsForListing.WareHouseQuantity == 0)
                                            {
                                                ReadyLogsForListing.WareHouseQuantity = 1;
                                            var responseResult = _eBayAPIsHelper.ReviseFixedPriceItem(ReadyLogsForListing, dbContext, Store);
                                                ReadyLogsForListing.WareHouseQuantity = 0;
                                            }
                                            var response = _eBayAPIsHelper.ReviseFixedPriceItem(ReadyLogsForListing, dbContext, Store);
                                            if (response != null && response.status == true)
                                            {
                                                AppNotifications appNote = new AppNotifications
                                                {
                                                    SKU = GetListing.SKU,
                                                    UPC = LogsData[0].UPC,
                                                    ProductName = GetListing.Title,
                                                    Date = Convert.ToString(DateTime.Now),
                                                    Action = "Item Images are Updated Successfully",
                                                    AddedByUserEmail = skuObj.UserEmail,
                                                    TransactionId = TransactionId,
                                                    IsSuccess = true,
                                                    StoreName = Store.StoreName
                                                };
                                                dbContext.AppNotifications.Add(appNote);

                                                Notifications notifications = new Notifications
                                                {
                                                    Detail = " Item Images are Updated Successfully",
                                                    IsSeen = false,
                                                    status = "Success",
                                                    IterationId = 0,
                                                    UpdateImageandPacking = GetListing.SKU,
                                                    NotificationDate = DateTime.Now,
                                                    StoreName = Store.StoreName
                                                };
                                                dbContext.Notifications.Add(notifications);
                                                dbContext.SaveChanges();
                                                LogMessage = "Item Images are Updated successfully";
                                                ApiLogs(APIName, LogMessage, true);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    ApiLogs(APIName, LogMessage, true);
                                }
                            }
                        }
                        LogMessage = "Data Updated successfully.";
                    }

                    SkuAndSkuImages SkuAndSkuImagesObj = new SkuAndSkuImages();
                    var Sku = dbContext.CapturePictureSKUs.Where(x => x.Id == Id).FirstOrDefault();
                    SkuAndSkuImagesObj.Id = Sku.Id;
                    SkuAndSkuImagesObj.DateCreated = Sku.DateCreated;
                    SkuAndSkuImagesObj.SkuTitle = Sku.SkuTitle;
                    SkuAndSkuImagesObj.UserName = Sku.UserName;
                    SkuAndSkuImagesObj.UserEmail = Sku.UserEmail;
                    SkuAndSkuImagesObj.SkuImagesList = Sku.Images;
                    ApiLogs(APIName, LogMessage, true);
                    return SkuAndSkuImagesObj;
                }
                else // delete
                {
                    var sku = dbContext.CapturePictureSKUs.Where(x => x.Id == skuObj.Id).FirstOrDefault();
                    dbContext.CapturePictureSKUs.Remove(sku);
                    dbContext.SaveChanges();

                    ApiLogs(APIName, "Data deleted Successfully", true);

                    return true;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        ////////
        public object UpdateSkuTitle(ApplicationDbContext dbContext, List<listedSkuTitle> skuObj, string APIName)
        {
            try
            {
                eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
                ReadyItemsListingDAL readyItemsListingDAL = new ReadyItemsListingDAL();

                var eBayStores = constantHelpers.GetAllEbayStores();
                foreach (var GetListing in skuObj)
                {
                    if (GetListing != null)
                    {
                        var Store = eBayStores.Where(x => x.StoreName == GetListing.Store).FirstOrDefault();
                        GET_READY_LOGS_FOR_LISTING_Helper gET_READY_LOGS_FOR_LISTING_Helper = new GET_READY_LOGS_FOR_LISTING_Helper();
                        var ReadyLogsForListing = readyItemsListingDAL.ListedItemsList(dbContext, GetListing.SKU).FirstOrDefault();
                        if (ReadyLogsForListing != null)
                        {
                            ReadyLogsForListing.ItemId = GetListing.ItemId;

                            ReadyLogsForListing.ListingHtml = readyItemsListingDAL.ListingHtml(ReadyLogsForListing.CategoryId, ReadyLogsForListing.Condition, ReadyLogsForListing.Category, ReadyLogsForListing.ProductName, ReadyLogsForListing.SKU, dbContext, Store.StoreName);
                            var response = _eBayAPIsHelper.ReviseFixedPriceItem(ReadyLogsForListing, dbContext, Store);
                            if (response != null && response.status == true)
                            {
                                Notifications notifications = new Notifications
                                {
                                    Detail = " Item Title are Updated Successfully",
                                    IsSeen = false,
                                    status = "Success",
                                    IterationId = 0,
                                    UpdateImageandPacking = GetListing.SKU,
                                    NotificationDate = DateTime.Now,
                                    StoreName = Store.StoreName
                                };
                                dbContext.Notifications.Add(notifications);
                                dbContext.SaveChanges();
                                LogMessage = "Item Title are Updated successfully";
                                ApiLogs(APIName, LogMessage, true);
                            }
                        }
                    }
                }
                LogMessage = "Data Updated successfully.";


                SkuAndSkuImages listedSkuTitle = new SkuAndSkuImages();

                ApiLogs(APIName, LogMessage, true);
                return listedSkuTitle;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        public object AddOrUpdateOrDeleteSkuPackingInfo(ApplicationDbContext dbContext, SkuPackingInfo SkuPackingInfoObj, bool? IsUpdated, bool? IsDeleted, string APIName)
        {
            try
            {
                if (IsDeleted != true)
                {
                    var Id = 0;
                    var SkuPackingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SkuPackingInfoObj.SkuTitle).FirstOrDefault();
                    if (SkuPackingInfo == null)
                    {
                        if (SkuPackingInfoObj.SkuPackageType == "PackageThickEnvelope")
                        {
                            SkuPackingInfoObj.SkuPackageTypeEnum = "PACKAGE_THICK_ENVELOPE";
                        }
                        SkuPackingInfoObj.DateCreated ??= DateTime.UtcNow;
                        var PackingInfo = new SkuPackingInfo
                        {
                            DateCreated = SkuPackingInfoObj.DateCreated,
                            SkuPackageDepth = SkuPackingInfoObj.SkuPackageDepth,
                            SkuPackageLength = SkuPackingInfoObj.SkuPackageLength,
                            SkuPackageType = SkuPackingInfoObj.SkuPackageType,
                            SkuPackageWidth = SkuPackingInfoObj.SkuPackageWidth,
                            SkuShippingProfile = SkuPackingInfoObj.SkuShippingProfile,
                            SkuTitle = SkuPackingInfoObj.SkuTitle,
                            SkuWeightMajor = SkuPackingInfoObj.SkuWeightMajor,
                            SkuWeightMinor = SkuPackingInfoObj.SkuWeightMinor,
                            SkuWeightUnit = SkuPackingInfoObj.SkuWeightUnit,
                            UserEmail = SkuPackingInfoObj.UserEmail,
                            SkuPackageTypeEnum = SkuPackingInfoObj.SkuPackageTypeEnum,
                            Username = SkuPackingInfoObj.Username,
                            PackingPresetId = SkuPackingInfoObj.PackingPresetId
                        };
                        dbContext.SkuPackingInfo.Add(PackingInfo);
                        dbContext.SaveChanges();
                        Id = PackingInfo.Id;
                        LogMessage = "Data Added successfully";
                        ApiLogs(APIName, LogMessage, true);
                    }
                    else
                    {
                        var PackageInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == SkuPackingInfoObj.SkuTitle).FirstOrDefault();
                        PackageInfo.DateCreated = SkuPackingInfoObj.DateCreated ?? PackageInfo.DateCreated;
                        PackageInfo.SkuPackageDepth = SkuPackingInfoObj.SkuPackageDepth ?? PackageInfo.SkuPackageDepth;
                        PackageInfo.SkuPackageLength = SkuPackingInfoObj.SkuPackageLength ?? PackageInfo.SkuPackageLength;
                        PackageInfo.SkuPackageType = SkuPackingInfoObj.SkuPackageType ?? PackageInfo.SkuPackageType;
                        PackageInfo.SkuPackageWidth = SkuPackingInfoObj.SkuPackageWidth ?? PackageInfo.SkuPackageWidth;
                        PackageInfo.SkuShippingProfile = SkuPackingInfoObj.SkuShippingProfile ?? PackageInfo.SkuShippingProfile;
                        PackageInfo.SkuTitle = SkuPackingInfoObj.SkuTitle ?? PackageInfo.SkuTitle;
                        PackageInfo.SkuWeightMajor = SkuPackingInfoObj.SkuWeightMajor ?? PackageInfo.SkuWeightMajor;
                        PackageInfo.SkuWeightMinor = SkuPackingInfoObj.SkuWeightMinor ?? PackageInfo.SkuWeightMinor;
                        PackageInfo.SkuWeightUnit = SkuPackingInfoObj.SkuWeightUnit ?? PackageInfo.SkuWeightUnit;
                        PackageInfo.UserEmail = SkuPackingInfoObj.UserEmail ?? PackageInfo.UserEmail;
                        PackageInfo.Username = SkuPackingInfoObj.Username ?? PackageInfo.Username;
                        PackageInfo.PackingPresetId = SkuPackingInfoObj.PackingPresetId ?? PackageInfo.PackingPresetId;
                        if (PackageInfo.SkuPackageType == "PackageThickEnvelope")
                        {
                            PackageInfo.SkuPackageTypeEnum = "PACKAGE_THICK_ENVELOPE";
                        }
                        dbContext.SaveChanges();
                        Id = PackageInfo.Id;

                        var GetListing = dbContext.EF_Active_Listings.Where(x => x.SKU == SkuPackingInfo.SkuTitle).ToList();
                        if (GetListing != null)
                        {
                            UpdateListedItems(dbContext, GetListing, SkuPackingInfoObj.UserEmail, APIName);
                        }
                    }
                    return dbContext.SkuPackingInfo.Where(x => x.Id == Id).FirstOrDefault();
                }
                else
                {
                    var PackingInfo = dbContext.SkuPackingInfo.Where(x => x.Id == SkuPackingInfoObj.Id).FirstOrDefault();
                    if (PackingInfo != null)
                    {
                        dbContext.SkuPackingInfo.Remove(PackingInfo);
                        dbContext.SaveChanges();
                        LogMessage = "Data Deleted successfully";
                        ApiLogs(APIName, LogMessage, true);
                        return "Deleted successfully";
                    }
                    else
                    {
                        LogMessage = "Invalid Id.";
                        ApiLogs(APIName, LogMessage, true);
                        return "Invalid Id.";
                    }
                }
            }
            catch (Exception ex)
            {
                ApiLogs(APIName, ex.ToString(), false);
                return ex.ToString();
            }
        }
        public void UpdateListedItems(ApplicationDbContext dbContext, List<EF_Active_Listings> GetListings, string UserEmail, string APIName, bool UpdateOffer = false)
        {
            var eBayStores = constantHelpers.GetAllEbayStores();
            string SuccessLogId = "";
            int SuccessCount = 0;
            string FailureLogId = "";
            int FailureCount = 0;
            foreach (var GetListing in GetListings)
            {
                try
                {
                    //if(GetListing.SKU == "0014183")
                    {
                        var Store = eBayStores.Where(x => x.StoreName == GetListing.Store).FirstOrDefault();
                        if (Store != null)
                        {
                            var ListedItems = readyItemsListingDAL.ListedItemsList(dbContext, GetListing.SKU).Where(x => x.StoreName == GetListing.Store).FirstOrDefault();
                            if (ListedItems != null)
                            {
                                ListedItems.ItemId = GetListing.ItemId;
                                ListedItems.ListingHtml = readyItemsListingDAL.ListingHtml(ListedItems.CategoryId, ListedItems.Condition, ListedItems.Category, ListedItems.ProductName, ListedItems.SKU, dbContext, Store.StoreName);
                                var WareHouseQuantityCheck = ListedItems.WareHouseQuantity;
                                AddItemListingResponse response = new AddItemListingResponse();
                                if (WareHouseQuantityCheck == 0)
                                {
                                    ListedItems.WareHouseQuantity = 1;
                                    var responseResult = _eBayAPIsHelper.ReviseFixedPriceItem(ListedItems, dbContext, Store);
                                    ListedItems.WareHouseQuantity = 0;
                                    response = _eBayAPIsHelper.ReviseFixedPriceItem(ListedItems, dbContext, Store);

                                }
                                else
                                {
                                    response = _eBayAPIsHelper.ReviseFixedPriceItem(ListedItems, dbContext, Store);

                                }
                                //if (WareHouseQuantityCheck == 0)
                                //{
                                //}
                                if (response != null && response.status == true)
                                {
                                    SuccessLogId += response.Id + ",";
                                    SuccessCount++;
                                }
                                else
                                {
                                    FailureLogId += response.Id + ",";
                                    FailureCount++;
                                }
                            }
                            else
                            {
                                FailureCount++;
                                string ShortErrorDetail = "";
                                var CheckMissingDataResult = dbContext.CheckMissingDataResult.FromSqlRaw("sp_CheckMissingDataBySKU @p0", parameters: new object[] { GetListing.SKU }).ToList();
                                if (CheckMissingDataResult.Count > 0)
                                {
                                    string ProductName = dbContext.Logs.Where(x => x.SKU == GetListing.SKU).OrderByDescending(x => x.Id).Select(x => x.ProductName).FirstOrDefault();
                                    if (string.IsNullOrEmpty(CheckMissingDataResult[0].LogId))
                                    {
                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                        {
                                            SKU = GetListing.SKU,
                                            ProductName = ProductName,
                                            ShortError = "Missing Quantity",
                                            LongError = "Missing Quantity",
                                            AddedDateTime = DateTime.Now,
                                            Quantity = 0
                                        };
                                        ShortErrorDetail = ActiveListingLogsObj.ShortError;
                                        dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                        dbContext.SaveChanges();
                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                    }
                                    if (string.IsNullOrEmpty(CheckMissingDataResult[0].FinalPrice) || CheckMissingDataResult[0].FinalPrice == "0")
                                    {
                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                        {
                                            SKU = GetListing.SKU,
                                            ProductName = ProductName,
                                            ShortError = "Missing Price",
                                            LongError = "Missing Price",
                                            AddedDateTime = DateTime.Now,
                                            Quantity = 0
                                        };
                                        ShortErrorDetail = ActiveListingLogsObj.ShortError;
                                        dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                        dbContext.SaveChanges();
                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                    }
                                    if (string.IsNullOrEmpty(CheckMissingDataResult[0].FieldValues))
                                    {
                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                        {
                                            SKU = GetListing.SKU,
                                            ProductName = ProductName,
                                            ShortError = "Missing Specs",
                                            LongError = "Missing Specs",
                                            AddedDateTime = DateTime.Now,
                                            Quantity = 0
                                        };
                                        ShortErrorDetail = ActiveListingLogsObj.ShortError;
                                        dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                        dbContext.SaveChanges();
                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                    }
                                    if (string.IsNullOrEmpty(CheckMissingDataResult[0].Images))
                                    {
                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                        {
                                            SKU = GetListing.SKU,
                                            ProductName = ProductName,
                                            ShortError = "Missing Images",
                                            LongError = "Missing Images",
                                            AddedDateTime = DateTime.Now,
                                            Quantity = 0
                                        };
                                        ShortErrorDetail = ActiveListingLogsObj.ShortError;
                                        dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                        dbContext.SaveChanges();
                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                    }
                                    if (string.IsNullOrEmpty(CheckMissingDataResult[0].SkuTitle))
                                    {
                                        ActiveListingLogs ActiveListingLogsObj = new ActiveListingLogs
                                        {
                                            SKU = GetListing.SKU,
                                            ProductName = ProductName,
                                            ShortError = "Missing Packing Info",
                                            LongError = "Missing Packing Info",
                                            AddedDateTime = DateTime.Now,
                                            Quantity = 0
                                        };
                                        ShortErrorDetail = ActiveListingLogsObj.ShortError;
                                        dbContext.ActiveListingLogs.Add(ActiveListingLogsObj);
                                        dbContext.SaveChanges();
                                        FailureLogId += ActiveListingLogsObj.Id + ",";
                                    }
                                }
                            }
                        }
                        else
                        {
                            ApiLogs(APIName + "/UpdateInventory", "SKU: " + GetListing.SKU + " No StoreFound", false);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ApiLogs(APIName + "/UpdateInventory", "SKU: " + GetListing.SKU + " " + ex.ToString(), false);
                }
            }
            if (SuccessCount > 0)
            {
                Notifications notifications = new Notifications
                {
                    Detail = SuccessCount + " Item (s) Data Updated Successfully",
                    IsSeen = false,
                    status = "Success",
                    IterationId = 0,
                    //UpdateImageandPacking = GetListing.SKU,
                    NotificationDate = DateTime.Now,
                    ActiveListingLogId = SuccessLogId
                };
                dbContext.Notifications.Add(notifications);
                dbContext.SaveChanges();
                LogMessage = "Data Updated successfully";
                ApiLogs(APIName, LogMessage, true);
            }
            if (FailureCount > 0)
            {
                Notifications notifications = new Notifications
                {
                    Detail = FailureCount + " Item (s) Data Not Updated",
                    IsSeen = false,
                    status = "Failed",
                    IterationId = 0,
                    NotificationDate = DateTime.Now,
                    ActiveListingLogId = FailureLogId
                };
                dbContext.Notifications.Add(notifications);
                dbContext.SaveChanges();
                LogMessage = FailureCount + " Item (s) Data Not Updated";
                ApiLogs(APIName, LogMessage, true);
            }
        }
    }
}