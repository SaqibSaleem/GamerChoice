// Shahbaz_branch
﻿using SkuScanningApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sku_scanning_app.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;
using System.Text.RegularExpressions;
using System.Data;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using Microsoft.AspNetCore.Hosting;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using Quartz;

namespace Sku_scanning_app.Models.JobSchedular
{
    //public class ScheduleAddJob
    //{ 
    //    public void AddJob(ApplicationDbContext dbContext, int limit = 100, int offset = 0, string orderfulfillmentstatus = "NOT_STARTED", string fieldGroups = "TAX_BREAKDOWN", string token = "")
    //    {
    //        try
    //        {

    //            eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
    //            var UnshippedItems = eBayAPIsHelperObj.EbayGetOrders(limit, offset, orderfulfillmentstatus, fieldGroups, token);
    //            SalesOrderDetails salesOrderDetailsObj = new SalesOrderDetails();
    //            List<SaleOrderHelperClass> lst = new List<SaleOrderHelperClass>();
    //            if (UnshippedItems.orders.Count > 0)
    //            {
    //                //orderFulfillmentStatus = "NOT_STARTED" And orderPaymentStatus = "PAID" and BuyerEmail is not null

    //                foreach (var item in UnshippedItems.orders)
    //                {

    //                    if (item.orderFulfillmentStatus == "NOT_STARTED" && item.orderPaymentStatus == "PAID" && item.fulfillmentStartInstructions[0].shippingStep.shipTo.email != "")

    //                    {
    //                        if (item.lineItems.Count > 0)

    //                        {
    //                            //SalesOrderDetails ObjSalesOrderDetails = new SalesOrderDetails();

    //                            if (item.lineItems.Count > 0)
    //                            {

    //                                foreach (var LIten in item.lineItems)
    //                                {
    //                                    SaleOrderHelperClass ObjSalesOrderDetails = new SaleOrderHelperClass();
    //                                    ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
    //                                    ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
    //                                    ObjSalesOrderDetails.BuyerFullName = item.buyer.username;
    //                                    ObjSalesOrderDetails.SaleDate = item.creationDate;
    //                                    ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
    //                                    ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
    //                                    ObjSalesOrderDetails.BuyerFullName = item.buyer.username;
    //                                    ObjSalesOrderDetails.SaleDate = item.creationDate;
    //                                    ObjSalesOrderDetails.legacyOrderId = item.legacyOrderId;
    //                                    ObjSalesOrderDetails.SKU = LIten.sku;
    //                                    ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
    //                                    ObjSalesOrderDetails.ItemTitle = LIten.title;
    //                                    ObjSalesOrderDetails.Quantity = LIten.quantity;
    //                                    ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
    //                                    ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
    //                                    if (LIten.taxes.Count > 0)

    //                                    {
    //                                        ObjSalesOrderDetails.SKU = LIten.sku;
    //                                        ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
    //                                        ObjSalesOrderDetails.ItemTitle = LIten.title;
    //                                        ObjSalesOrderDetails.Quantity = LIten.quantity;
    //                                        ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
    //                                        ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
    //                                        if (LIten.taxes.Count > 0)
    //                                        {
    //                                            foreach (var itemTax in LIten.taxes)
    //                                            {
    //                                                ObjSalesOrderDetails.US_TaX = Convert.ToDouble(itemTax.value);
    //                                            }
    //                                        }

    //                                        lst.Add(ObjSalesOrderDetails);

    //                                        var GetResult = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == ObjSalesOrderDetails.SalesRecordNumber
    //                                        && x.SKU == ObjSalesOrderDetails.SKU && x.BuyerFullName == ObjSalesOrderDetails.BuyerFullName &&
    //                                        x.ItemNumber == ObjSalesOrderDetails.ItemNumber).Select(x => new { x.SalesRecordNumber }).OrderByDescending(x => x.SalesRecordNumber).FirstOrDefault();
    //                                        SalesOrderDetails saleOrder = new SalesOrderDetails();
    //                                        EbaySales ebaySales = new EbaySales();
    //                                        if (GetResult == null)
    //                                        {
    //                                            if (GetResult == null)
    //                                            {

    //                                                saleOrder.SalesRecordNumber = ObjSalesOrderDetails.SalesRecordNumber;
    //                                                saleOrder.SKU = ObjSalesOrderDetails.SKU;
    //                                                saleOrder.BuyerFullName = ObjSalesOrderDetails.BuyerFullName;
    //                                                saleOrder.ItemNumber = ObjSalesOrderDetails.ItemNumber;
    //                                                saleOrder.ItemTitle = ObjSalesOrderDetails.ItemTitle;
    //                                                saleOrder.Quantity = ObjSalesOrderDetails.Quantity;
    //                                                saleOrder.SalePrice = ObjSalesOrderDetails.SalePrice;
    //                                                saleOrder.PaymentMethod = ObjSalesOrderDetails.PaymentMethod;
    //                                                saleOrder.TotalPrice = ObjSalesOrderDetails.TotalPrice;
    //                                                saleOrder.IsProcessed = true;
    //                                                saleOrder.US_TaX = ObjSalesOrderDetails.US_TaX;
    //                                                saleOrder.AddedDateTime = System.DateTime.Now;
    //                                                saleOrder.SaleDate = ObjSalesOrderDetails.SaleDate;
    //                                                //Ebay Sales
    //                                                ebaySales.SalesRecordNumber = ObjSalesOrderDetails.SalesRecordNumber;
    //                                                ebaySales.SKU = ObjSalesOrderDetails.SKU;
    //                                                ebaySales.BuyerFullName = ObjSalesOrderDetails.BuyerFullName;
    //                                                ebaySales.ItemNumber = ObjSalesOrderDetails.ItemNumber;
    //                                                ebaySales.legacyOrderId = ObjSalesOrderDetails.legacyOrderId;
    //                                                ebaySales.ItemTitle = ObjSalesOrderDetails.ItemTitle;
    //                                                ebaySales.Quantity = ObjSalesOrderDetails.Quantity;
    //                                                ebaySales.SalePrice = ObjSalesOrderDetails.SalePrice;
    //                                                ebaySales.PaymentMethod = ObjSalesOrderDetails.PaymentMethod;
    //                                                ebaySales.TotalPrice = ObjSalesOrderDetails.TotalPrice;
    //                                                ebaySales.IsProcessed = true;
    //                                                ebaySales.US_TaX = ObjSalesOrderDetails.US_TaX;
    //                                                ebaySales.AddedDateTime = System.DateTime.Now;
    //                                                ebaySales.SaleDate = ObjSalesOrderDetails.SaleDate;
    //                                                //dbContext.SalesOrderDetails.Add(saleOrder);
    //                                                //dbContext.SaveChanges();
    //                                                var GetLogId = dbContext.Logs.Select(x => x.LogId).Max();
    //                                                if (GetLogId != null)
    //                                                {

    //                                                    var SkudbData = dbContext.SKUDb.Where(x => x.SKU == ObjSalesOrderDetails.SKU).FirstOrDefault();
    //                                                    var UPCScrapedDataTable = dbContext.UPCScrapedData.Where(x => x.UniqueID == SkudbData.UniqueId).FirstOrDefault();

    //                                                    var newLog = new Models.Logs();

    //                                                    newLog.LogId = GetLogId + 1;
    //                                                    newLog.ProductName = ObjSalesOrderDetails.ItemTitle;
    //                                                    newLog.SKU = ObjSalesOrderDetails.SKU;
    //                                                    newLog.SalePrice = ObjSalesOrderDetails.SalePrice;
    //                                                    newLog.Quantity = Convert.ToDouble("-" + ObjSalesOrderDetails.Quantity);
    //                                                    newLog.Status = true;
    //                                                    newLog.TransactionType = "Sold";
    //                                                    newLog.UniqueID = SkudbData.UniqueId;
    //                                                    newLog.Category = UPCScrapedDataTable.Category;
    //                                                    newLog.UPC = UPCScrapedDataTable.UPC;

    //                                                    switch (SkudbData.Condition)
    //                                                    {
    //                                                        case "RC":
    //                                                            saleOrder.Condition = "Refurbished Complete";
    //                                                            newLog.Condition = "Refurbished Complete";
    //                                                            ebaySales.Condition = "Refurbished Complete";
    //                                                            break;
    //                                                        case "N":
    //                                                            saleOrder.Condition = "New";
    //                                                            newLog.Condition = "New";
    //                                                            ebaySales.Condition = "New";
    //                                                            break;
    //                                                        case "NO":
    //                                                            saleOrder.Condition = "New Other";
    //                                                            newLog.Condition = "New Other";
    //                                                            ebaySales.Condition = "New Other";
    //                                                            break;
    //                                                        case "GA":
    //                                                            saleOrder.Condition = "Grade A";
    //                                                            newLog.Condition = "Grade A";
    //                                                            ebaySales.Condition = "Grade A";
    //                                                            break;
    //                                                        case "GB":
    //                                                            saleOrder.Condition = "Grade B";
    //                                                            newLog.Condition = "Grade B";
    //                                                            ebaySales.Condition = "Grade B";
    //                                                            break;
    //                                                        case "GC":
    //                                                            saleOrder.Condition = "Grade C";
    //                                                            newLog.Condition = "Grade C";
    //                                                            ebaySales.Condition = "Grade C";
    //                                                            break;
    //                                                        default:
    //                                                            saleOrder.Condition = "Other";
    //                                                            newLog.Condition = "Other";
    //                                                            ebaySales.Condition = "Other";
    //                                                            break;
    //                                                    }
    //                                                    //var Logd = dbContext.Logs.Where(x => x.SKU == ObjSalesOrderDetails.SKU).Select(x => new { x.Location, x.Quantity }).GroupBy(x => new { x.Location }).FirstOrDefault();
    //                                                    var LogData = dbContext.Logs.Where(x => x.SKU == ObjSalesOrderDetails.SKU && x.Quantity > 0 && x.Location != "TEMP").Select(x => new { x.Location }).FirstOrDefault();

    //                                                    if (LogData != null)
    //                                                    {
    //                                                        saleOrder.Location = LogData.Location;
    //                                                        newLog.Location = LogData.Location;
    //                                                        ebaySales.Location = LogData.Location;
    //                                                        //if (LogData.Sum(z => z.Quantity) > 0)
    //                                                        //{
    //                                                        //    saleOrder.Location = LogData.Select(y => y.Location).FirstOrDefault();
    //                                                        //}
    //                                                    }

    //                                                    saleOrder.UPC = newLog.UPC;
    //                                                    ebaySales.UPC = newLog.UPC;
    //                                                    dbContext.SalesOrderDetails.Add(saleOrder);
    //                                                    dbContext.SaveChanges();
    //                                                    dbContext.Logs.Add(newLog);
    //                                                    dbContext.SaveChanges();
    //                                                    dbContext.EbaySales.Add(ebaySales);
    //                                                    dbContext.SaveChanges();
    //                                                };
    //                                            }
    //                                        }

    //                                    }
    //                                    lst.Add(ObjSalesOrderDetails);


    //                                }
    //                            }

    //                        }
    //                    }

    //                }

    //            }
    //        }
    //        catch (Exception ex)
    //        {

    //            var err = ex;

    //        }
    //    }
    //    public void CancelOrders(ApplicationDbContext dbContext)
    //    {
    //        try
    //        { 
    //            eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
    //            var CancelOrder = eBayAPIsHelperObj.EbayGetCancelOrders();
    //            List<OrderCancelHelper> lst = new List<OrderCancelHelper>();
    //            if (CancelOrder.cancellations.Count > 0)
    //            {
    //                foreach (var item in CancelOrder.cancellations)
    //                {

    //                    if (item.lineItems.Count > 0)
    //                    {
    //                        foreach (var LIten in item.lineItems)
    //                        {
    //                            OrderCancelHelper OrderCancelHelperObj = new OrderCancelHelper();
    //                            OrderCancelHelperObj.legacyOrderId = item.legacyOrderId;
    //                            OrderCancelHelperObj.cancelId = long.Parse(item.cancelId);
    //                            OrderCancelHelperObj.itemId = LIten.itemId;
    //                            lst.Add(OrderCancelHelperObj);
    //                            // Compare Data between API and EbaySales Table on the basis of legacyOrderId
    //                            var GetResult = dbContext.EbaySales.Where(x => x.legacyOrderId == OrderCancelHelperObj.legacyOrderId
    //                            && x.ItemNumber == OrderCancelHelperObj.itemId && x.IsCancelled == false).Select(x => new
    //                            {
    //                                x.legacyOrderId,
    //                                x.SKU,
    //                                x.ItemTitle,
    //                                x.ItemNumber,
    //                                x.SalePrice,
    //                                x.Quantity,
    //                                x.Condition,
    //                                x.Location
    //                            }).FirstOrDefault();
    //                            //SalesOrderDetails saleOrder = new SalesOrderDetails();
    //                            OrderCancelHelper OrderCancellst = new OrderCancelHelper();
    //                            if (GetResult != null)
    //                            {

    //                                OrderCancellst.legacyOrderId = OrderCancelHelperObj.legacyOrderId;
    //                                OrderCancellst.cancelId = OrderCancelHelperObj.cancelId;
    //                                OrderCancellst.itemId = OrderCancelHelperObj.itemId;

    //                                var GetLogId = dbContext.Logs.Select(x => x.LogId).Max();
    //                                if (GetLogId != null)
    //                                {
    //                                    var SkudbData = dbContext.SKUDb.Where(x => x.SKU == GetResult.SKU).FirstOrDefault();
    //                                    var UPCScrapedDataTable = dbContext.UPCScrapedData.Where(x => x.UniqueID == SkudbData.UniqueId).FirstOrDefault();

    //                                    var newLog = new Models.Logs

    //                                    {

    //                                        LogId = GetLogId + 1,
    //                                        ProductName = GetResult.ItemTitle,
    //                                        SKU = GetResult.SKU,
    //                                        SalePrice = GetResult.SalePrice,
    //                                        Quantity = Convert.ToDouble(GetResult.Quantity),
    //                                        Status = true,
    //                                        TransactionType = "Sold",
    //                                        UniqueID = SkudbData.UniqueId,
    //                                        Category = UPCScrapedDataTable.Category,
    //                                        UPC = UPCScrapedDataTable.UPC,
    //                                        Condition = GetResult.Condition,
    //                                        Location = GetResult.Location
    //                                    };

    //                                    dbContext.Logs.Add(newLog);
    //                                    dbContext.SaveChanges();
    //                                    var R = dbContext.EbaySales.Where(x => x.legacyOrderId == OrderCancelHelperObj.legacyOrderId
    //                           && x.ItemNumber == OrderCancelHelperObj.itemId && x.IsCancelled == false).FirstOrDefault();
    //                                    R.IsCancelled = true;
    //                                    dbContext.SaveChanges();
    //                                    eBayAPIsHelper GetItemById = new eBayAPIsHelper();
    //                                    var GetItemInfo = GetItemById.getItemById("", OrderCancellst.itemId);
    //                                    var UpdatedQty = Convert.ToDouble(GetItemInfo.Item.Quantity) + newLog.Quantity;
    //                                    eBayAPIsHelper CancelUpdate = new eBayAPIsHelper();
    //                                    //var CancelOrderUpdate = CancelUpdate.EbayCancelQtyUpdate(OrderCancellst.itemId, Convert.ToInt32(UpdatedQty));

    //                                }

    //                            }

    //                        }
    //                    } 
    //                } 
    //            } 
    //        }
    //        catch (Exception ex)
    //        {

    //            var err = ex;

    //        }
    //    } 


    //}
}
//saqib
//using SkuScanningApp.Controllers;
//using Microsoft.AspNetCore.Mvc;
//using Sku_scanning_app.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Sku_scanning_app.Data;
//using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore;
//using static Sku_scanning_app.Models.Helpers.SalesOrderHelper;
//using System.Text.RegularExpressions;
//using System.Data;
//using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
//using Microsoft.AspNetCore.Hosting;
//using Sku_scanning_app.Models.Helpers;
//using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
//using Quartz;

//namespace Sku_scanning_app.Models.JobSchedular
//{
//    public class ScheduleAddJob
//    {



//        //public static ApplicationDbContext dbContext;
//        //private IJobExecutionContext context;


//        //public ScheduleAddJob(ApplicationDbContext context)
//        //{
//        //    dbContext = context;

//        //}



//        public void AddJob(ApplicationDbContext dbContext, int limit = 100, int offset = 0, string orderfulfillmentstatus = "NOT_STARTED", string fieldGroups = "TAX_BREAKDOWN", string token = "")
//        {
//            try
//            {
//                limit = 200;
//                var MaxRecord = 0;
//                do
//                {
//                    eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
//                    var UnshippedItems = eBayAPIsHelperObj.EbayGetOrders(limit, offset, orderfulfillmentstatus, fieldGroups, token);
//                    SalesOrderDetails salesOrderDetailsObj = new SalesOrderDetails();
//                    List<SaleOrderHelperClass> lst = new List<SaleOrderHelperClass>();
//                    if (UnshippedItems.orders.Count > 0)
//                    {
//                        MaxRecord = UnshippedItems.total;
//                        //orderFulfillmentStatus = "NOT_STARTED" And orderPaymentStatus = "PAID" and BuyerEmail is not null

//                        foreach (var item in UnshippedItems.orders)
//                        {

//                            if (/*item.orderFulfillmentStatus == "NOT_STARTED" && */item.orderPaymentStatus == "PAID" && item.fulfillmentStartInstructions[0].shippingStep.shipTo.email != "")

//                            {
//                                if (item.lineItems.Count > 0)

//                                {
                                   
//                                    //SalesOrderDetails ObjSalesOrderDetails = new SalesOrderDetails();

//                                    if (item.lineItems.Count > 0)
//                                    {

//                                        foreach (var LIten in item.lineItems)
//                                        {
//                                            SaleOrderHelperClass ObjSalesOrderDetails = new SaleOrderHelperClass();
//                                            ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
//                                            ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
//                                            ObjSalesOrderDetails.BuyerFullName = item.buyer.username;
//                                            ObjSalesOrderDetails.SaleDate = item.creationDate;
//                                            ObjSalesOrderDetails.SalesRecordNumber = Convert.ToInt32(item.salesRecordReference);
//                                            ObjSalesOrderDetails.PaymentMethod = item.paymentSummary.payments[0].paymentMethod;
//                                            ObjSalesOrderDetails.BuyerFullName = item.buyer.username;
//                                            ObjSalesOrderDetails.SaleDate = item.creationDate;
//                                            ObjSalesOrderDetails.legacyOrderId = item.legacyOrderId;
//                                            ObjSalesOrderDetails.SKU = LIten.sku;
//                                            ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
//                                            ObjSalesOrderDetails.ItemTitle = LIten.title;
//                                            ObjSalesOrderDetails.Quantity = LIten.quantity;
//                                            ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
//                                            ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
//                                            ObjSalesOrderDetails.orderFulfillmentStatus = item.orderFulfillmentStatus;
//                                            if (LIten.taxes.Count > 0)

//                                            {
//                                                ObjSalesOrderDetails.SKU = LIten.sku;
//                                                ObjSalesOrderDetails.ItemNumber = LIten.legacyItemId;
//                                                ObjSalesOrderDetails.ItemTitle = LIten.title;
//                                                ObjSalesOrderDetails.Quantity = LIten.quantity;
//                                                ObjSalesOrderDetails.SalePrice = Convert.ToDouble(LIten.lineItemCost.value);
//                                                ObjSalesOrderDetails.TotalPrice = Convert.ToDouble(LIten.total.value);
//                                                if (LIten.taxes.Count > 0)
//                                                {
//                                                    foreach (var itemTax in LIten.taxes)
//                                                    {
//                                                        ObjSalesOrderDetails.US_TaX = Convert.ToDouble(itemTax.value);
//                                                    }
//                                                }

//                                                lst.Add(ObjSalesOrderDetails);

//                                                var GetResult = dbContext.EbaySales.Where(x => x.SalesRecordNumber == ObjSalesOrderDetails.SalesRecordNumber
//                                                && x.SKU == ObjSalesOrderDetails.SKU && x.BuyerFullName == ObjSalesOrderDetails.BuyerFullName &&
//                                                x.ItemNumber == ObjSalesOrderDetails.ItemNumber).Select(x => new { x.SalesRecordNumber }).OrderByDescending(x => x.SalesRecordNumber).FirstOrDefault();
//                                                SalesOrderDetails saleOrder = new SalesOrderDetails();
//                                                EbaySales ebaySales = new EbaySales();
//                                                if (GetResult == null)
//                                                {

//                                                    saleOrder.SalesRecordNumber = ObjSalesOrderDetails.SalesRecordNumber;
//                                                    saleOrder.SKU = ObjSalesOrderDetails.SKU;
//                                                    saleOrder.BuyerFullName = ObjSalesOrderDetails.BuyerFullName;
//                                                    saleOrder.ItemNumber = ObjSalesOrderDetails.ItemNumber;
//                                                    saleOrder.ItemTitle = ObjSalesOrderDetails.ItemTitle;
//                                                    saleOrder.Quantity = ObjSalesOrderDetails.Quantity;
//                                                    saleOrder.SalePrice = ObjSalesOrderDetails.SalePrice;
//                                                    saleOrder.PaymentMethod = ObjSalesOrderDetails.PaymentMethod;
//                                                    saleOrder.TotalPrice = ObjSalesOrderDetails.TotalPrice;
//                                                    saleOrder.IsProcessed = true;
//                                                    saleOrder.US_TaX = ObjSalesOrderDetails.US_TaX;
//                                                    saleOrder.AddedDateTime = System.DateTime.Now;
//                                                    saleOrder.SaleDate = ObjSalesOrderDetails.SaleDate;
//                                                    //Ebay Sales
//                                                    ebaySales.SalesRecordNumber = ObjSalesOrderDetails.SalesRecordNumber;
//                                                    ebaySales.SKU = ObjSalesOrderDetails.SKU;
//                                                    ebaySales.BuyerFullName = ObjSalesOrderDetails.BuyerFullName;
//                                                    ebaySales.ItemNumber = ObjSalesOrderDetails.ItemNumber;
//                                                    ebaySales.legacyOrderId = ObjSalesOrderDetails.legacyOrderId;
//                                                    ebaySales.ItemTitle = ObjSalesOrderDetails.ItemTitle;
//                                                    ebaySales.Quantity = ObjSalesOrderDetails.Quantity;
//                                                    ebaySales.SalePrice = ObjSalesOrderDetails.SalePrice;
//                                                    ebaySales.PaymentMethod = ObjSalesOrderDetails.PaymentMethod;
//                                                    ebaySales.TotalPrice = ObjSalesOrderDetails.TotalPrice;
//                                                    ebaySales.IsProcessed = true;
//                                                    ebaySales.US_TaX = ObjSalesOrderDetails.US_TaX;
//                                                    ebaySales.AddedDateTime = System.DateTime.Now;
//                                                    ebaySales.SaleDate = ObjSalesOrderDetails.SaleDate;
//                                                    if (ObjSalesOrderDetails.orderFulfillmentStatus == "FULFILLED")
//                                                    {
//                                                        ebaySales.IsFulFilled = true;
//                                                    }
//                                                    else
//                                                    {
//                                                        ebaySales.IsFulFilled = false;
//                                                    }
//                                                    //dbContext.SalesOrderDetails.Add(saleOrder);
//                                                    //dbContext.SaveChanges();
//                                                    var GetLogId = dbContext.Logs.Select(x => x.LogId).Max();
//                                                    if (GetLogId != null)
//                                                    {

//                                                        var SkudbData = dbContext.SKUDb.Where(x => x.SKU == ObjSalesOrderDetails.SKU).FirstOrDefault();
//                                                        if (SkudbData != null)
//                                                        {
//                                                            var UPCScrapedDataTable = dbContext.UPCScrapedData.Where(x => x.UniqueID == SkudbData.UniqueId).FirstOrDefault();
//                                                            if (UPCScrapedDataTable != null)
//                                                            {
//                                                                var newLog = new Models.Logs();





//                                                                newLog.LogId = GetLogId + 1;
//                                                                newLog.ProductName = ObjSalesOrderDetails.ItemTitle;
//                                                                newLog.SKU = ObjSalesOrderDetails.SKU;
//                                                                newLog.SalePrice = ObjSalesOrderDetails.SalePrice;
//                                                                newLog.Quantity = Convert.ToDouble("-" + ObjSalesOrderDetails.Quantity);
//                                                                newLog.Status = true;
//                                                                newLog.TransactionType = "Sold";
//                                                                newLog.UniqueID = SkudbData.UniqueId;
//                                                                newLog.Category = UPCScrapedDataTable.Category;
//                                                                newLog.UPC = UPCScrapedDataTable.UPC;


//                                                                //var Logd = dbContext.Logs.Where(x => x.SKU == ObjSalesOrderDetails.SKU).Select(x => new { x.Location, x.Quantity }).GroupBy(x => new { x.Location }).FirstOrDefault();



//                                                                saleOrder.UPC = newLog.UPC;
//                                                                ebaySales.UPC = newLog.UPC;
//                                                                //dbContext.SalesOrderDetails.Add(saleOrder);
//                                                                //dbContext.SaveChanges();
//                                                                //dbContext.Logs.Add(newLog);
//                                                                //dbContext.SaveChanges();

//                                                                switch (SkudbData.Condition)
//                                                                {
//                                                                    case "RC":
//                                                                        saleOrder.Condition = "Refurbished Complete";
//                                                                        newLog.Condition = "Refurbished Complete";
//                                                                        ebaySales.Condition = "Refurbished Complete";
//                                                                        break;
//                                                                    case "N":
//                                                                        saleOrder.Condition = "New";
//                                                                        newLog.Condition = "New";
//                                                                        ebaySales.Condition = "New";
//                                                                        break;
//                                                                    case "NO":
//                                                                        saleOrder.Condition = "New Other";
//                                                                        newLog.Condition = "New Other";
//                                                                        ebaySales.Condition = "New Other";
//                                                                        break;
//                                                                    case "GA":
//                                                                        saleOrder.Condition = "Grade A";
//                                                                        newLog.Condition = "Grade A";
//                                                                        ebaySales.Condition = "Grade A";
//                                                                        break;
//                                                                    case "GB":
//                                                                        saleOrder.Condition = "Grade B";
//                                                                        newLog.Condition = "Grade B";
//                                                                        ebaySales.Condition = "Grade B";
//                                                                        break;
//                                                                    case "GC":
//                                                                        saleOrder.Condition = "Grade C";
//                                                                        newLog.Condition = "Grade C";
//                                                                        ebaySales.Condition = "Grade C";
//                                                                        break;
//                                                                    case "NW":
//                                                                        saleOrder.Condition = "New";
//                                                                        newLog.Condition = "New";
//                                                                        ebaySales.Condition = "New";
//                                                                        break;

//                                                                    default:
//                                                                        saleOrder.Condition = "Other";
//                                                                        newLog.Condition = "Other";
//                                                                        ebaySales.Condition = "Other";
//                                                                        break;
//                                                                }
//                                                                dbContext.EbaySales.Add(ebaySales);
//                                                                dbContext.SaveChanges();
//                                                            }

//                                                        }


//                                                    };
//                                                }


//                                            }
//                                            lst.Add(ObjSalesOrderDetails);


//                                        }
//                                    }

//                                }
//                            }

//                        }

//                    }
//                    offset = offset + limit;
//                } while (MaxRecord > offset);
               
//            }
//            catch (Exception ex)
//            {

//                var err = ex;

//            }
//        }
//        public void CancelOrders(ApplicationDbContext dbContext)
//        {
//            try
//            {

//                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
//                var CancelOrder = eBayAPIsHelperObj.EbayGetCancelOrders();
//                List<OrderCancelHelper> lst = new List<OrderCancelHelper>();
//                if (CancelOrder.cancellations.Count > 0)
//                {
//                    foreach (var item in CancelOrder.cancellations)
//                    {

//                        if (item.lineItems.Count > 0)
//                        {
//                            foreach (var LIten in item.lineItems)
//                            {
//                                OrderCancelHelper OrderCancelHelperObj = new OrderCancelHelper();
//                                OrderCancelHelperObj.legacyOrderId = item.legacyOrderId;
//                                OrderCancelHelperObj.cancelId =long.Parse(item.cancelId);
//                                OrderCancelHelperObj.itemId = LIten.itemId;
//                                lst.Add(OrderCancelHelperObj);
//                                // Compare Data between API and EbaySales Table on the basis of legacyOrderId
//                                var GetResult = dbContext.EbaySales.Where(x => x.legacyOrderId == OrderCancelHelperObj.legacyOrderId
//                                && x.ItemNumber == OrderCancelHelperObj.itemId && x.IsCancelled == false).Select(x => new { x.legacyOrderId, x.SKU,x.ItemTitle,
//                                x.ItemNumber,x.SalePrice,x.Quantity,x.Condition,x.Location}).FirstOrDefault();
//                                //SalesOrderDetails saleOrder = new SalesOrderDetails();
//                                OrderCancelHelper OrderCancellst = new OrderCancelHelper();
//                                if (GetResult != null)
//                                {
                                    
//                                    OrderCancellst.legacyOrderId = OrderCancelHelperObj.legacyOrderId;
//                                    OrderCancellst.cancelId = OrderCancelHelperObj.cancelId;
//                                    OrderCancellst.itemId = OrderCancelHelperObj.itemId;

//                                    var GetLogId = dbContext.Logs.Select(x => x.LogId).Max();
//                                    if (GetLogId != null)
//                                    {
//                                        var SkudbData = dbContext.SKUDb.Where(x => x.SKU == GetResult.SKU).FirstOrDefault();
//                                        var UPCScrapedDataTable = dbContext.UPCScrapedData.Where(x => x.UniqueID == SkudbData.UniqueId).FirstOrDefault();

//                                        var newLog = new Models.Logs

//                                        {

//                                            LogId = GetLogId + 1,
//                                            ProductName = GetResult.ItemTitle,
//                                            SKU = GetResult.SKU,
//                                            SalePrice = GetResult.SalePrice,
//                                            Quantity = Convert.ToDouble(GetResult.Quantity),
//                                            Status = true,
//                                            TransactionType = "Sold",
//                                            UniqueID = SkudbData.UniqueId,
//                                            Category = UPCScrapedDataTable.Category,
//                                            UPC = UPCScrapedDataTable.UPC,
//                                            Condition = GetResult.Condition,
//                                            Location = GetResult.Location
//                                        };
                                        
//                                        dbContext.Logs.Add(newLog);
//                                        dbContext.SaveChanges();
//                                        var R = dbContext.EbaySales.Where(x => x.legacyOrderId == OrderCancelHelperObj.legacyOrderId
//                               && x.ItemNumber == OrderCancelHelperObj.itemId && x.IsCancelled == false).FirstOrDefault();
//                                        R.IsCancelled = true;
//                                        dbContext.SaveChanges();
//                                        eBayAPIsHelper GetItemById = new eBayAPIsHelper();
//                                        var GetItemInfo = GetItemById.getItemById("",OrderCancellst.itemId);
//                                        var UpdatedQty =Convert.ToDouble(GetItemInfo.Item.Quantity) + newLog.Quantity;
//                                        eBayAPIsHelper CancelUpdate = new eBayAPIsHelper();
//                                        //var CancelOrderUpdate = CancelUpdate.EbayCancelQtyUpdate(OrderCancellst.itemId, Convert.ToInt32(UpdatedQty));

//                                    }

//                                }

//                            }
//                        }

//                    }

//                }


//            }
//            catch (Exception ex)
//            {

//                var err = ex;

//            }
//        }


//    }
//}
 
