using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.EBaySaleOrderHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sku_scanning_app.Models.DAL
{
    public class eBaySalesOrdersDAL
    {
        ConstantHelpers _constantHelpers = new ConstantHelpers();
        string APIName = "eBaySalesOrdersDAL";
        public void GetOrders(ApplicationDbContext dbContext, int limit, int offset)
        {
            APIName += "/GetOrders";
            eBayAPIsHelper _eBayAPIsHelper = new eBayAPIsHelper();
            ConstantHelpers.ApiLogs(APIName, "Get Orders Job Started", true);
            var EbayStores = _constantHelpers.GetAllEbayStores();
            var chkOrderIdList = new List<string>();
            foreach (var store in EbayStores)
            {
                try
                {
                    var UnshippedItems = _eBayAPIsHelper.EbayGetCompletedOrders(limit, offset, "FULFILLED", "TAX_BREAKDOWN", store.AccessToken);
                    if (UnshippedItems.orders.Count > 0)
                    {
                        EbayCompletedDetails salesOrderDetailsObj = new EbayCompletedDetails();
                        List<EbaySales> lst = new List<EbaySales>();
                        List<OrdersList> ordersList = new List<OrdersList>();
                        foreach (var item in UnshippedItems.orders)
                        {
                            try
                            {
                                if (item.lineItems.Count > 0)
                                {
                                    foreach (var LineItem in item.lineItems)
                                    {
                                        try
                                        {
                                            double US_TaX = 0;
                                            bool IsCancelled = false;
                                            bool IsFulFilled = false;
                                            if (item.pricingSummary.tax != null)
                                            {
                                                US_TaX = Convert.ToDouble(item.pricingSummary.tax.value);
                                            }
                                            if (item.cancelStatus != null && item.cancelStatus.cancelState == "CANCELED")
                                            {
                                                IsCancelled = true;
                                            }
                                            if (item.orderFulfillmentStatus == "FULFILLED")
                                            {
                                                IsFulFilled = true;
                                            }
                                            OrdersList order = new OrdersList
                                            {
                                                SalesRecordNumber = Convert.ToInt32(item.salesRecordReference),
                                                UserId = item.buyer.username,
                                                SKU = LineItem.sku,
                                                BuyerFullName = item.fulfillmentStartInstructions[0].shippingStep.shipTo.fullName,
                                                ItemNumber = LineItem.legacyItemId,
                                                ItemTitle = LineItem.title,
                                                Quantity = LineItem.quantity,
                                                SalePrice = Convert.ToDouble(LineItem.lineItemCost.value),
                                                PaymentMethod = item.paymentSummary.payments[0].paymentMethod,
                                                TotalPrice = Convert.ToDouble(LineItem.total.value),
                                                IsProcessed = true,
                                                US_TaX = US_TaX,
                                                AddedDateTime = DateTime.Now,
                                                SaleDate = item.creationDate,
                                                lineItemId = LineItem.lineItemId,
                                                OrderId = item.orderId,
                                                ShippedOnDate = LineItem.lineItemFulfillmentInstructions != null ? LineItem.lineItemFulfillmentInstructions.shipByDate : DateTime.Now,
                                                IsFulFilled = IsFulFilled,
                                                IsCancelled = IsCancelled,
                                                StoreName = store.StoreName,
                                                Address = JsonConvert.SerializeObject(item.fulfillmentStartInstructions[0].shippingStep.shipTo.contactAddress),
                                                ShippingService = item.fulfillmentStartInstructions[0].shippingStep.shippingServiceCode,
                                                ShippingCost = Convert.ToDouble(item.pricingSummary.deliveryCost.value),
                                                PhoneNo = item.fulfillmentStartInstructions[0].shippingStep.shipTo.primaryPhone.phoneNumber,
                                            };
                                            ordersList.Add(order);
                                        }
                                        catch (Exception ex)
                                        {
                                            ConstantHelpers.ApiLogs(APIName + "/item.lineItems", ex.Message, false);
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ConstantHelpers.ApiLogs(APIName + "UnshippedItems.orders", ex.Message, false);
                            }
                        }

                        if (ordersList.Count > 0)
                        {
                            var eBaySales = dbContext.EbaySales.Take(1000).OrderByDescending(x => x.Id).ToList();
                            var NewOrdersToProcess = ordersList.Where(x => !eBaySales.Select(e => e.OrderId).Contains(x.OrderId)).ToList();
                            var ActiveListings = dbContext.EF_Active_Listings.Where(x => NewOrdersToProcess.Select(s => s.SKU).Contains(x.SKU)).ToList();
                            foreach (var Order in NewOrdersToProcess)
                            {
                                try
                                {
                                     
                                    var log = dbContext.Logs.Where(x => x.SKU == Order.SKU).FirstOrDefault();

                                    //Get Location where Quantity is greather than 0
                                    var LogsLocationBySKU = dbContext.GetLogsLocationBySKU.FromSqlRaw("sPGetLogsLocationBySKU @p0", parameters: new[] { Order.SKU }).ToList();
                                    bool IsMissing = false;
                                    bool NotFoundInInventory = false;
                                    bool IsProcessed = false;
                                    string UPC = null;
                                    string Condition = null;
                                    string Location = null;
                                    if (LogsLocationBySKU.Count == 0)
                                    {
                                        NotFoundInInventory = true;
                                        IsProcessed = true;
                                        UPC = log.UPC;
                                        Condition = log.Condition;
                                        Location = null;
                                        IsProcessed = true;
                                    }
                                    else
                                    {
                                        NotFoundInInventory = false;
                                        UPC = LogsLocationBySKU[0].UPC;
                                        Condition = LogsLocationBySKU[0].Condition;
                                        Location = LogsLocationBySKU[0].Location;
                                    }

                                    EbaySales ebaySale = new EbaySales
                                    {
                                        SalesRecordNumber = Order.SalesRecordNumber,
                                        UserId = Order.UserId,
                                        BuyerFullName = Order.BuyerFullName,
                                        BuyerEmail = Order.BuyerEmail,
                                        ItemNumber = Order.ItemNumber,
                                        ItemTitle = Order.ItemTitle,
                                        SKU = Order.SKU,
                                        UPC = UPC,
                                        Quantity = Order.Quantity,
                                        SalePrice = Order.SalePrice,
                                        US_TaX = Order.US_TaX,
                                        TotalPrice = Order.TotalPrice,
                                        PaymentMethod = Order.PaymentMethod,
                                        SaleDate = Order.SaleDate,
                                        PaidOnDate = DateTime.UtcNow,
                                        ShippedOnDate = Order.ShippedOnDate,
                                        Condition = Condition,
                                        Location = Location,
                                        AddedDateTime = DateTime.UtcNow,
                                        legacyOrderId = null,
                                        OrderId = Order.OrderId,
                                        IsCancelled = Order.IsCancelled,
                                        IsFulFilled = Order.IsFulFilled,
                                        lineItemId = Order.lineItemId,
                                        IsProcessed = IsProcessed,
                                        IsMissing = IsMissing,
                                        StoreName = store.StoreName,
                                        Address = Order.Address,
                                        ShippingService = Order.ShippingService,
                                        ShippingCost = Order.ShippingCost
                                    };
                                    dbContext.EbaySales.Add(ebaySale);
                                    dbContext.SaveChanges();

                                    //IF Order Is not Cancelled then entry in SalesOrderDetails, Logs & Update EF_Active_Listings
                                    if (!Order.IsCancelled)
                                    {
                                        for (int i = 0; i < Order.Quantity; i++)
                                        {
                                            try
                                            {
                                                // Minus 1 Quantity from EF_Active_Listings
                                                var ActiveListing = ActiveListings.Where(x => x.SKU == Order.SKU).FirstOrDefault();
                                                if (ActiveListing != null && ActiveListing.Quantity > 0)
                                                {
                                                    ActiveListing.Quantity--;
                                                    ActiveListing.QuantityAvailable--;
                                                }
                                                //Get Location where Quantity is greather than 0
                                                LogsLocationBySKU = dbContext.GetLogsLocationBySKU.FromSqlRaw("sPGetLogsLocationBySKU @p0", parameters: new[] { Order.SKU }).ToList();
                                                int NewLogId = (int)dbContext.Logs.Max(x => x.LogId) + 1;
                                                if (LogsLocationBySKU.Count == 0)
                                                {
                                                    NotFoundInInventory = true;
                                                    IsProcessed = true;
                                                    UPC = log.UPC;
                                                    Condition = log.Condition;
                                                    Location = null;
                                                    IsProcessed = true;

                                                }
                                                else
                                                {
                                                    NotFoundInInventory = false;
                                                    UPC = LogsLocationBySKU[0].UPC;
                                                    Condition = LogsLocationBySKU[0].Condition;
                                                    Location = LogsLocationBySKU[0].Location;
                                                }

                                                var salesOrderDetails = new SalesOrderDetails
                                                {
                                                    SalesRecordNumber = Order.SalesRecordNumber,
                                                    UserId = Order.UserId,
                                                    BuyerFullName = Order.BuyerFullName,
                                                    ItemNumber = Order.ItemNumber,
                                                    ItemTitle = Order.ItemTitle,
                                                    SKU = Order.SKU,
                                                    UPC = ebaySale.UPC,
                                                    Quantity = 1,
                                                    SalePrice = Order.SalePrice / Order.Quantity,
                                                    US_TaX = Order.US_TaX / Order.Quantity,
                                                    TotalPrice = Order.TotalPrice / Order.Quantity,
                                                    PaymentMethod = Order.PaymentMethod,
                                                    SaleDate = Order.SaleDate,
                                                    PaidOnDate = null,
                                                    ShippedOnDate = Order.ShippedOnDate,
                                                    Condition = Condition,
                                                    Location = Location,
                                                    AddedDateTime = DateTime.UtcNow,
                                                    NotFoundInInventory = NotFoundInInventory,
                                                    EbaySalesId = ebaySale.Id,
                                                    StoreName = store.StoreName,
                                                    ShippingAndHandling = 0,
                                                    SaleDateConverted = null,
                                                    IsMissing = IsMissing,
                                                    IsProcessed = IsProcessed,
                                                    Address = Order.Address,
                                                    IslabelPrint = false,
                                                    ShippingService = Order.ShippingService,
                                                    ShippingCost = Order.ShippingCost,
                                                    PhoneNo = Order.PhoneNo
                                                };
                                                
                                                var Check = NewOrdersToProcess.Where(x => x.OrderId == Order.OrderId).ToList();
                                                if (Order.Quantity>1 || Check.Count>1)
                                                {
                                                    salesOrderDetails.IsCombined = true;
                                                }
                                                dbContext.SalesOrderDetails.Add(salesOrderDetails);
                                                chkOrderIdList.Add(Order.OrderId);
                                                if (LogsLocationBySKU.Count > 0)
                                                {
                                                    var logNew = new Logs
                                                    {
                                                        LogId = NewLogId,
                                                        Print = null,
                                                        ProductName = log.ProductName,
                                                        UPC = ebaySale.UPC,
                                                        Platform = log.Platform,
                                                        UniqueID = log.UniqueID,
                                                        SKU = Order.SKU,
                                                        SalePrice = null,
                                                        Quantity = -1,
                                                        Category = log.Category,
                                                        Condition = Condition,
                                                        Location = Location,
                                                        dateTime = DateTime.Now,
                                                        TransactionType = "sold",
                                                        Status = log.Status,
                                                        Note = log.Note,
                                                        EbaySalesId = ebaySale.Id
                                                    };
                                                    dbContext.Logs.Add(logNew);
                                                }
                                                dbContext.SaveChanges();
                                            }
                                            catch (Exception ex)
                                            {
                                                ConstantHelpers.ApiLogs("/NewOrdersToProcess/Order.Quantity" + Order.OrderId, ex.Message, false);
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ConstantHelpers.ApiLogs("/NewOrdersToProcess/" + Order.OrderId, ex.Message, false);
                                }
                            }

                            var OldOrdersToProcess = ordersList.Where(x => eBaySales.Select(e => e.OrderId).Contains(x.OrderId)).ToList();
                            foreach (var Order in OldOrdersToProcess)
                            {
                                try
                                {
                                    if (Order.IsCancelled)
                                    {
                                        var CancelledeBaySales = dbContext.EbaySales.Where(x => x.OrderId == Order.OrderId && x.IsCancelled == false).ToList();
                                        foreach (var CancelledeBaySale in CancelledeBaySales)
                                        {
                                            try
                                            {
                                                CancelledeBaySale.IsCancelled = true;
                                                var SalesToRemove = dbContext.SalesOrderDetails.Where(x => x.EbaySalesId == CancelledeBaySale.Id).ToList();
                                                if (SalesToRemove!= null && SalesToRemove.Count>0)
                                                {
                                                    foreach (var item in SalesToRemove)
                                                    {
                                                        var GetData = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                                        if (GetData!=null)
                                                        {
                                                            GetData.IsCancel = true;
                                                            dbContext.SaveChanges();
                                                            
                                                        }
                                                        

                                                    }
                                                }
                                                var DataForCancelOrder = SalesToRemove.Where(x => x.LabelURL == null).ToList();
                                                if (DataForCancelOrder!=null && DataForCancelOrder.Count>0)
                                                {
                                                    dbContext.SalesOrderDetails.RemoveRange(DataForCancelOrder);
                                                }
                                                
                                                var logsToReverse = dbContext.Logs.Where(x => x.EbaySalesId == CancelledeBaySale.Id).ToList();
                                                foreach (var log in logsToReverse)
                                                {
                                                    try
                                                    {
                                                        int NewLogId = (int)dbContext.Logs.Max(x => x.LogId) + 1;
                                                        var logReverse = new Logs
                                                        {
                                                            LogId = NewLogId,
                                                            Print = log.Print,
                                                            ProductName = log.ProductName,
                                                            UPC = log.UPC,
                                                            Platform = log.Platform,
                                                            UniqueID = log.UniqueID,
                                                            SKU = log.SKU,
                                                            SalePrice = log.SalePrice,
                                                            Quantity = 1,
                                                            Category = log.Category,
                                                            Condition = log.Condition,
                                                            Location = log.Location,
                                                            dateTime = DateTime.Now,
                                                            TransactionType = "Order Cancelled",
                                                            Status = log.Status,
                                                            Note = log.Note,
                                                            AddedDateTime = DateTime.Now,
                                                            UpdateDateTime = null,
                                                            Price = log.Price,
                                                            AddedByUserEmail = log.AddedByUserEmail,
                                                            IsDeleted = false,
                                                            EbaySalesId = CancelledeBaySale.Id
                                                        };
                                                        dbContext.Logs.Add(logReverse);
                                                        dbContext.SaveChanges();
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        ConstantHelpers.ApiLogs(APIName + "/CancelledeBaySales/logsToReverse" + CancelledeBaySale.OrderId, ex.Message, false);
                                                    }
                                                }
                                                dbContext.SaveChanges();
                                            }
                                            catch (Exception ex)
                                            {
                                                ConstantHelpers.ApiLogs(APIName + "/CancelledeBaySales" + CancelledeBaySale.OrderId, ex.Message, false);
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ConstantHelpers.ApiLogs(APIName + "/OldOrdersToProcess/" + Order.OrderId, ex.Message, false);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs(APIName, ex.Message, true);
                }
            }
            ConstantHelpers.ApiLogs(APIName, "Get Orders Job Completed", true);
        }

        public void UpdatePickingLocations(ApplicationDbContext dbContext)
        {
            ConstantHelpers.ApiLogs(APIName, "Update Picking Locations Started", true);
            var Nlogs = dbContext.GetLogsQuantityByLocationLessThanOne.FromSqlRaw("GetLogsQuantityByLocationLessThanOne").ToList();
            if (Nlogs.Count > 0)
            {
                foreach (var l in Nlogs)
                {
                    l.Quantity = -l.Quantity;
                    for (int i = 0; i < l.Quantity; i++)
                    {
                        var eBaySale = dbContext.EbaySales.Where(x => x.SKU == l.SKU && x.Location == l.Location && x.Quantity == 1).OrderByDescending(x => x.Id).FirstOrDefault();
                        if (eBaySale != null)
                        {
                            var LogsLocationBySKU = dbContext.GetLogsLocationBySKU.FromSqlRaw("sPGetLogsLocationBySKU @p0", parameters: new[] { eBaySale.SKU }).ToList();
                            if (LogsLocationBySKU.Count > 0)
                            {
                                var logsLocationBySKU = LogsLocationBySKU.FirstOrDefault();
                                eBaySale.Location = logsLocationBySKU.Location;
                                var salesOrderDetail = dbContext.SalesOrderDetails.Where(x => x.EbaySalesId == eBaySale.Id).OrderByDescending(x => x.Id).FirstOrDefault();
                                if (salesOrderDetail != null)
                                {
                                    salesOrderDetail.Location = logsLocationBySKU.Location;
                                }
                                var log = dbContext.Logs.Where(x => x.EbaySalesId == eBaySale.Id).OrderByDescending(x => x.Id).FirstOrDefault();
                                if (log != null)
                                {
                                    log.Location = logsLocationBySKU.Location;
                                }
                                dbContext.SaveChanges();
                            }
                        }
                    }
                }
            }
            ConstantHelpers.ApiLogs(APIName, "Update Picking Locations Completed", true);
        }
    }
}
