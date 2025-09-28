using Ionic.Zip;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper;
using Sku_scanning_app.Models.Helpers.ShippingHelper;
using Sku_scanning_app.Models.Helpers.ShippingHelper.HelpingClasses;
using Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers;
using Sku_scanning_app.Models.Shipping;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ImagesJson;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.CreateShipmentRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.GetShipmentRatesRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.ShipEngineGetLabelRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.CreateManifestResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.GetShipmentRatesResponse;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.VoidLabelResponse;
using static Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers.ValidateAnAddress;

namespace Sku_scanning_app.Controllers
{
    public class ShipmentController : Controller
    {
        public ApplicationDbContext dbContext;
        ShipEngineAPI shipEngineAPI = new ShipEngineAPI();
        public static string baseUrl = "https://idreamtechnology.io";
        public static string APIName = "Shipment/";
        ShipmentHelper shipmentHelper = new ShipmentHelper();
        FromAddress fromAddress = new FromAddress();
        public IWebHostEnvironment _webHostEnvironment;
        private IHubContext<chathub> _HubContext;
        SortedList<double, double> SortedListForGirth = new SortedList<double, double>();
        string LimitMessage = "";
        string mailHeight = "22\"";
        string mailLength = "18\"";
        string mailWidth = "15\"";


        public ShipmentController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context, IHubContext<chathub> HubContext)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
            _HubContext = HubContext;
        }
        public IActionResult Index()
        {
            ViewBag.UPSCheckBOx = dbContext.Settings.Where(x=>x.Id==1).Select(x=>x.UPSCheck).FirstOrDefault();
            var a = ViewBag.UPSCheckBOx;
            return View();
        }

        public PartialViewResult GetSalesDataForLabelPrinting(bool? IsCombined, string SortingOrder, string SortingType,bool? CheckStatus)
        {
            APIName += "GetSalesDataForLabelPrinting";
            List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
            if (SortingType == null)
            {
                SortingType = "Asc";
            }
            SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
            DataForLabelPrinting dataForLabelPrinting = new DataForLabelPrinting
            {
                SalesDataForLabelPrintingList = new List<SalesDataForLabelPrinting>(),
            };
            int CombineCount = 0;
            bool RecordCombined = false;
            string OrderIdToView = "";
            try
            {

                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, null, 1 }).ToList();
                if (CheckStatus != null)
                {
                    var UPSData = SalesDataForLabelPrinting_Result.Where(x => x.ShippingService.ToUpper().Contains("UPS")).Select(x=>x.Id).ToList();
                    if (UPSData!=null && UPSData.Count>0)
                    {
                        var Ids = "";
                        foreach (var item in UPSData)
                        {
                            Ids += item + ",";
                        }
                        if (Ids.Contains(","))
                        {
                            Ids = Ids.Remove(Ids.Length - 1);
                        }
                        if (CheckStatus == true)
                        {
                            var SalesData = dbContext.SalesOrderDetails.FromSqlRaw("SpUPSORDERSHIPPINGSERVICE @p0,@p1", parameters: new object[] { Ids,true }).ToList();
                        }
                        else
                        {
                            var SalesData = dbContext.SalesOrderDetails.FromSqlRaw("SpUPSORDERSHIPPINGSERVICE @p0,@p1", parameters: new object[] { Ids, false }).ToList();
                        }

                    }
                    SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, null, 1 }).ToList();
                }
                var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();

                double Girth = 0;
                if (IsCombined == true)
                {

                    CombineCount = 0;
                    //foreach (var item in SalesDataForLabelPrinting_ResultGroupBy)
                    //{
                    //    if (item.Count() > 1)
                    //    {
                    //        CombineCount++;
                    //    }
                    //}
                    foreach (var address in SalesDataForLabelPrinting_ResultGroupBy)
                    {
                        try
                        {
                            List<ItemData> ItemDataList = new List<ItemData>();
                            var AddressList = SalesDataForLabelPrinting_Result.Where(x => x.UserId == address.Key.UserId && x.Address == address.Key.Address).ToList();
                            if (AddressList.Count > 0)
                            {
                                string Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                if (Service == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "16")
                                {
                                    AddressList[0].SkuWeightMinor = "15.99";
                                }
                                else if (Service == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "0" && AddressList[0].SkuWeightMajor == "1")
                                {
                                    AddressList[0].SkuWeightMinor = "15.99";
                                    AddressList[0].SkuWeightMajor = "0";
                                }
                                bool ErrorStatus = false;
                                var AddressObj = JsonConvert.DeserializeObject<ToAddress>(AddressList[0].Address);
                                double Weight = Convert.ToDouble(AddressList[0].SkuWeightMajor) * 16 + (Convert.ToDouble(AddressList[0].SkuWeightMinor));

                                var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();

                                if (ShippingServicesLimitation != null)
                                {
                                    AddressList[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                                }
                                Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(AddressList[0].SkuPackageDepth), Convert.ToDouble(AddressList[0].SkuPackageWidth), Convert.ToDouble(AddressList[0].SkuPackageLength));
                                var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                                var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                                if (Girth > maxLimitGirth || Weight >= maxLimit)
                                {
                                    ErrorStatus = true;
                                }
                                OrderIdToView = "";
                                var DistinctOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                foreach (var OrderId in DistinctOrderId)
                                {
                                    OrderIdToView += OrderId + ",";
                                }
                                foreach (var item in AddressList)
                                {
                                    if (AddressList.Count > 1)
                                    {
                                        RecordCombined = true;
                                    }
                                    else
                                    {
                                        RecordCombined = false;
                                    }

                                }
                                if (DistinctOrderId.Count == 1)
                                {
                                    var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                    foreach (var DataItem in ItemData)
                                    {
                                        var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                        ItemData itemData = new ItemData();
                                        //if (DistinctOrderId.Count > 1)
                                        //{
                                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                        if (imagesArray != null && imagesArray.Count > 0)
                                        {
                                            Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        }
                                        // {
                                        itemData.Images = Result[0].Images;
                                        itemData.ProductTitle = Result[0].ItemTitle;

                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                        itemData.SalePrice = TotalPrice.ToString();
                                        itemData.SKU = Result[0].SKU;
                                        itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();
                                        //}
                                        // }

                                        ItemDataList.Add(itemData);
                                        //var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == Result[0].Id).FirstOrDefault();
                                        ////salesOrdersToCombine.PackingInfo = null;
                                        //dbContext.SaveChanges();
                                    }
                                }
                                else
                                {
                                    foreach (var item in AddressList)
                                    {

                                        if (AddressList.Count > 1)
                                        {
                                            item.IsCombined = true;
                                            RecordCombined = true;
                                            var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                            salesOrdersToCombine.IsCombined = true;
                                            //salesOrdersToCombine.PackingInfo = null;
                                            //salesOrdersToCombine.LabelAmount = null;
                                            //salesOrdersToCombine.EstimatedDeliveryDate = null;
                                            salesOrdersToCombine.CarrierID = null;
                                            salesOrdersToCombine.ShipmentID = null;
                                            dbContext.SaveChanges();
                                        }
                                        else
                                        {
                                            RecordCombined = false;
                                        }
                                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                        if (imagesArray != null && imagesArray.Count > 0)
                                        {
                                            item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        }
                                        ItemData itemData = new ItemData
                                        {
                                            Images = item.Images,
                                            ProductTitle = item.ItemTitle,
                                            SalePrice = item.SalePrice.ToString(),
                                            Quantity = item.Quantity.ToString(),
                                            SKU = item.SKU
                                        };
                                        ItemDataList.Add(itemData);

                                    }
                                    //var UniqueOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                }

                                salesDataForLabel = new SalesDataForLabelPrinting
                                {
                                    Id = AddressList[0].Id,
                                    SalesRecordNumber = AddressList[0].SalesRecordNumber,
                                    UserId = AddressList[0].UserId,
                                    BuyerFullName = AddressList[0].BuyerFullName,
                                    ItemNumber = AddressList[0].ItemNumber,
                                    ItemTitle = AddressList[0].ItemTitle,
                                    SKU = AddressList[0].SKU,
                                    UPC = AddressList[0].UPC,
                                    Quantity = AddressList[0].Quantity,
                                    SalePrice = AddressList[0].SalePrice,
                                    ShippingAndHandling = AddressList[0].ShippingAndHandling,
                                    US_TaX = AddressList[0].US_TaX,
                                    TotalPrice = AddressList[0].TotalPrice,
                                    PaymentMethod = AddressList[0].PaymentMethod,
                                    SaleDate = AddressList[0].SaleDate,
                                    PaidOnDate = AddressList[0].PaidOnDate,
                                    ShippedOnDate = AddressList[0].ShippedOnDate,
                                    ShippedOnDateString = AddressList[0].ShippedOnDateString,
                                    SaleDateConverted = AddressList[0].SaleDateConverted,
                                    Condition = AddressList[0].Condition,
                                    Location = AddressList[0].Location,
                                    IsProcessed = AddressList[0].IsProcessed,
                                    AddedDateTime = AddressList[0].AddedDateTime,
                                    IsMissing = AddressList[0].IsMissing,
                                    NotFoundInInventory = AddressList[0].NotFoundInInventory,
                                    EbaySalesId = AddressList[0].EbaySalesId,
                                    Address = AddressList[0].Address,
                                    IslabelPrint = AddressList[0].IslabelPrint,
                                    ShippingService = AddressList[0].ShippingService,
                                    LabelURL = AddressList[0].LabelURL,
                                    PackingInfo = AddressList[0].PackingInfo,
                                    TrackingId = AddressList[0].TrackingId,
                                    LabelId = AddressList[0].LabelId,
                                    ShippingCost = AddressList[0].ShippingCost,
                                    LabelAmount = AddressList[0].LabelAmount,
                                    EstimatedDeliveryDate = AddressList[0].EstimatedDeliveryDate,
                                    ShipmentID = AddressList[0].ShipmentID,
                                    CarrierID = AddressList[0].CarrierID,
                                    IsScanLabel = AddressList[0].IsScanLabel,
                                    IsCombined = AddressList[0].IsCombined,
                                    IsManifestPrint = AddressList[0].IsManifestPrint,
                                    StoreName = AddressList[0].StoreName,
                                    SkuPackageDepth = AddressList[0].SkuPackageDepth,
                                    SkuPackageLength = AddressList[0].SkuPackageLength,
                                    SkuPackageType = AddressList[0].SkuPackageType,
                                    SkuPackageWidth = AddressList[0].SkuPackageWidth,
                                    SkuShippingProfile = AddressList[0].SkuShippingProfile,
                                    SkuTitle = AddressList[0].SkuTitle,
                                    SkuWeightMajor = AddressList[0].SkuWeightMajor,
                                    SkuWeightMinor = AddressList[0].SkuWeightMinor,
                                    SkuWeightUnit = AddressList[0].SkuWeightUnit,
                                    Images = AddressList[0].Images,
                                    OrderId = AddressList[0].OrderId,
                                    AddressLine1 = AddressObj.addressLine1,
                                    AddressLine2 = AddressObj.addressLine2,
                                    postalCode = AddressObj.postalCode,
                                    City = AddressObj.city,
                                    StateOrProvince = AddressObj.stateOrProvince,
                                    CountryCode = AddressObj.countryCode,
                                    TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                    Girth = Girth,
                                    ErrorStatus = ErrorStatus,
                                    LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                    RecordCombined = RecordCombined,
                                    OrderIdToView = OrderIdToView.Remove(OrderIdToView.Length - 1),
                                    ItemDataList = new List<ItemData>()
                                };
                                if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                                {
                                    salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                    if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                    {
                                        List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                        SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                        salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                        salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                        salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                        if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                        {
                                            salesDataForLabel.ErrorStatus = true;
                                        }

                                    }
                                    if (DistinctOrderId.Count == 1 && salesDataForLabel.IsCombined == true)
                                    {
                                        salesDataForLabel.isMultipleOrder = true;
                                    }
                                    salesDataForLabel.AllItemsTotalPrice = salesDataForLabel.ItemDataList.Sum(x => Convert.ToDouble(x.SalePrice)); salesDataForLabel.AllItemsTotalPrice = salesDataForLabel.ItemDataList.Sum(x => Convert.ToDouble(x.SalePrice));
                                    salesDataForLabel.ItemDataList = ItemDataList;
                                    salesDataForLabelPrinting.Add(salesDataForLabel);

                                    //salesDataForLabelPrinting.Add(salesDataForLabel);
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                else if (IsCombined == false)
                {
                    var CountVombineFalse = SalesDataForLabelPrinting_Result.Where(x => x.IsCombined == true).GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                    var dup = CountVombineFalse.GroupBy(x => x.Key.UserId)
                                        .Where(g => g.Count() > 1).ToList();

                    CombineCount = dup.Count();
                    //foreach (var item in SalesDataForLabelPrinting_ResultGroupBy)
                    //{
                    //    if (item.Count() > 1)
                    //    {
                    //        CombineCount++;
                    //    }
                    //}

                    foreach (var item in SalesDataForLabelPrinting_Result)
                    {
                        OrderIdToView = "";
                        try
                        {
                            bool ErrorStatus = false;
                            var AddressObj = JsonConvert.DeserializeObject<ToAddress>(item.Address);

                            double Weight = Convert.ToDouble(item.SkuWeightMajor) * 16 + (Convert.ToDouble(item.SkuWeightMinor));
                            string Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                            var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();

                            if (ShippingServicesLimitation != null)
                            {
                                item.ShippingService = ShippingServicesLimitation.ServiceCode;
                            }
                            Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(item.SkuPackageDepth), Convert.ToDouble(item.SkuPackageWidth), Convert.ToDouble(item.SkuPackageLength));
                            var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                            var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                            if (Girth > maxLimitGirth || Weight >= maxLimit)
                            {
                                ErrorStatus = true;
                            }
                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                            if (imagesArray != null && imagesArray.Count > 0)
                            {
                                item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            }
                            var GetCountData = SalesDataForLabelPrinting_Result.Where(x => x.UserId == item.UserId && x.OrderId != item.OrderId).ToList();
                            if (GetCountData.Count > 0 && GetCountData != null)
                            {
                                var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                salesOrdersToCombine.IsCombined = false;

                                dbContext.SaveChanges();
                                item.IsCombined = false;
                            }

                            ItemData itemData = new ItemData
                            {
                                Images = item.Images,
                                ProductTitle = item.ItemTitle,
                                SalePrice = item.SalePrice.ToString(),
                                Quantity = item.Quantity.ToString(),
                                SKU = item.SKU
                            };
                            OrderIdToView = item.OrderId;
                            salesDataForLabel = new SalesDataForLabelPrinting
                            {
                                Id = item.Id,
                                SalesRecordNumber = item.SalesRecordNumber,
                                UserId = item.UserId,
                                BuyerFullName = item.BuyerFullName,
                                ItemNumber = item.ItemNumber,
                                ItemTitle = item.ItemTitle,
                                SKU = item.SKU,
                                UPC = item.UPC,
                                Quantity = item.Quantity,
                                SalePrice = item.SalePrice,
                                ShippingAndHandling = item.ShippingAndHandling,
                                US_TaX = item.US_TaX,
                                TotalPrice = item.TotalPrice,
                                PaymentMethod = item.PaymentMethod,
                                SaleDate = item.SaleDate,
                                PaidOnDate = item.PaidOnDate,
                                ShippedOnDate = item.ShippedOnDate,
                                ShippedOnDateString = item.ShippedOnDateString,
                                SaleDateConverted = item.SaleDateConverted,
                                Condition = item.Condition,
                                Location = item.Location,
                                IsProcessed = item.IsProcessed,
                                AddedDateTime = item.AddedDateTime,
                                IsMissing = item.IsMissing,
                                NotFoundInInventory = item.NotFoundInInventory,
                                EbaySalesId = item.EbaySalesId,
                                Address = item.Address,
                                IslabelPrint = item.IslabelPrint,
                                ShippingService = item.ShippingService,
                                LabelURL = item.LabelURL,
                                PackingInfo = item.PackingInfo,
                                TrackingId = item.TrackingId,
                                LabelId = item.LabelId,
                                ShippingCost = item.ShippingCost,
                                LabelAmount = item.LabelAmount,
                                EstimatedDeliveryDate = item.EstimatedDeliveryDate,
                                ShipmentID = item.ShipmentID,
                                CarrierID = item.CarrierID,
                                IsScanLabel = item.IsScanLabel,
                                IsCombined = item.IsCombined,
                                IsManifestPrint = item.IsManifestPrint,
                                StoreName = item.StoreName,
                                SkuPackageDepth = item.SkuPackageDepth,
                                SkuPackageLength = item.SkuPackageLength,
                                SkuPackageType = item.SkuPackageType,
                                SkuPackageWidth = item.SkuPackageWidth,
                                SkuShippingProfile = item.SkuShippingProfile,
                                SkuTitle = item.SkuTitle,
                                SkuWeightMajor = item.SkuWeightMajor,
                                SkuWeightMinor = item.SkuWeightMinor,
                                SkuWeightUnit = item.SkuWeightUnit,

                                Images = item.Images,
                                OrderId = item.OrderId,
                                AddressLine1 = AddressObj.addressLine1,
                                AddressLine2 = AddressObj.addressLine2,
                                postalCode = AddressObj.postalCode,
                                City = AddressObj.city,
                                StateOrProvince = AddressObj.stateOrProvince,
                                CountryCode = AddressObj.countryCode,
                                TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                Girth = Girth,
                                ErrorStatus = ErrorStatus,
                                LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                RecordCombined = RecordCombined,
                                OrderIdToView = OrderIdToView,
                                AddressResultCode = item.ErrorCode,
                                AddressResultCodeDescription = item.ErrorDescription,
                                ItemDataList = new List<ItemData>
                                {
                                    itemData
                                }
                            };
                            if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                            {
                                salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                {
                                    List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                    SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                    salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                    salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                    salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                    if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                    {
                                        salesDataForLabel.ErrorStatus = true;
                                    }

                                }
                                salesDataForLabel.AllItemsTotalPrice = salesDataForLabel.ItemDataList.Sum(x => Convert.ToDouble(x.SalePrice)); salesDataForLabel.AllItemsTotalPrice = salesDataForLabel.ItemDataList.Sum(x => Convert.ToDouble(x.SalePrice));
                                salesDataForLabelPrinting.Add(salesDataForLabel);
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                else
                {
                    var SalesDataForLabelPrintingToCombine = SalesDataForLabelPrinting_Result.Where(x => x.IsCombined == true).ToList();
                    if (SalesDataForLabelPrintingToCombine.Count > 0)
                    {
                        SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrintingToCombine.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                        foreach (var address in SalesDataForLabelPrinting_ResultGroupBy)
                        {
                            try
                            {
                                List<ItemData> ItemDataList = new List<ItemData>();
                                var AddressList = SalesDataForLabelPrinting_Result.Where(x => x.UserId == address.Key.UserId && x.Address == address.Key.Address).ToList();
                                if (AddressList.Count > 0)
                                {
                                    string Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                    if (Service == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "16")
                                    {
                                        AddressList[0].SkuWeightMinor = "15.99";
                                    }
                                    else if (Service == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "0" && AddressList[0].SkuWeightMajor == "1")
                                    {
                                        AddressList[0].SkuWeightMinor = "15.99";
                                        AddressList[0].SkuWeightMajor = "0";
                                    }
                                    bool ErrorStatus = false;
                                    var AddressObj = JsonConvert.DeserializeObject<ToAddress>(AddressList[0].Address);

                                    double Weight = Convert.ToDouble(AddressList[0].SkuWeightMajor) * 16 + (Convert.ToDouble(AddressList[0].SkuWeightMinor));

                                    var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                                    Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(AddressList[0].SkuPackageDepth), Convert.ToDouble(AddressList[0].SkuPackageWidth), Convert.ToDouble(AddressList[0].SkuPackageLength));
                                    var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                                    var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                                    if (ShippingServicesLimitation != null && AddressList[0].ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                                    {
                                        AddressList[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                                    }
                                    if (Girth > maxLimitGirth || Weight >= maxLimit)
                                    {


                                        ErrorStatus = true;
                                    }
                                    OrderIdToView = "";
                                    var DistinctOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                    foreach (var OrderId in DistinctOrderId)
                                    {
                                        OrderIdToView += OrderId + ",";
                                    }
                                    foreach (var item in AddressList)
                                    {
                                        if (AddressList.Count > 1)
                                        {
                                            RecordCombined = true;
                                        }
                                        else
                                        {
                                            RecordCombined = false;
                                        }
                                        //ItemData itemData = new ItemData();
                                        //if (DistinctOrderId.Count > 1)
                                        //{
                                        //    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                        //    if (imagesArray != null && imagesArray.Count > 0)
                                        //    {
                                        //        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        //    }
                                        //    {
                                        //        itemData.Images = item.Images;
                                        //        itemData.ProductTitle = item.ItemTitle;
                                        //        itemData.SalePrice = item.SalePrice.ToString();
                                        //        itemData.Quantity = item.Quantity.ToString();
                                        //        itemData.SKU = item.SKU;
                                        //        itemData.salesRecordNo = item.SalesRecordNumber.ToString();
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                        //    if (imagesArray != null && imagesArray.Count > 0)
                                        //    {
                                        //        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        //    }
                                        //    {
                                        //        itemData.Images = item.Images;
                                        //        itemData.ProductTitle = item.ItemTitle;
                                        //        itemData.SalePrice = item.SalePrice.ToString();
                                        //        itemData.Quantity = item.Quantity.ToString();
                                        //        itemData.SKU = item.SKU;
                                        //        itemData.salesRecordNo = item.SalesRecordNumber.ToString();
                                        //    }
                                        //}

                                        //ItemDataList.Add(itemData);
                                        //var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                        //salesOrdersToCombine.PackingInfo = null;
                                        //dbContext.SaveChanges();
                                    }
                                    if (DistinctOrderId.Count == 1)
                                    {
                                        var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                        foreach (var DataItem in ItemData)
                                        {
                                            var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                            ItemData itemData = new ItemData();
                                            //if (DistinctOrderId.Count > 1)
                                            //{
                                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                            if (imagesArray != null && imagesArray.Count > 0)
                                            {
                                                Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                            }
                                            // {
                                            itemData.Images = Result[0].Images;
                                            itemData.ProductTitle = Result[0].ItemTitle;
                                            //itemData.SalePrice = Result[0].SalePrice.ToString();

                                            itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                            var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                            itemData.SalePrice = TotalPrice.ToString();
                                            itemData.SKU = Result[0].SKU;
                                            itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();
                                            //}
                                            // }

                                            ItemDataList.Add(itemData);

                                        }
                                    }
                                    else
                                    {
                                        var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                        foreach (var DataItem in ItemData)
                                        {
                                            var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                            ItemData itemData = new ItemData();
                                            //if (DistinctOrderId.Count > 1)
                                            //{
                                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                            if (imagesArray != null && imagesArray.Count > 0)
                                            {
                                                Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                            }
                                            // {
                                            itemData.Images = Result[0].Images;
                                            itemData.ProductTitle = Result[0].ItemTitle;
                                            //itemData.SalePrice = Result[0].SalePrice.ToString();

                                            itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                            var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                            itemData.SalePrice = Math.Round(TotalPrice, 2).ToString();
                                            itemData.SKU = Result[0].SKU;
                                            itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();
                                            //}
                                            // }

                                            ItemDataList.Add(itemData);

                                        }

                                        //foreach (var item in AddressList)
                                        //{

                                        //    if (AddressList.Count > 1)
                                        //    {
                                        //        item.IsCombined = true;
                                        //        RecordCombined = true;
                                        //        var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                        //        salesOrdersToCombine.IsCombined = true;
                                        //        //salesOrdersToCombine.PackingInfo = null;
                                        //        //salesOrdersToCombine.LabelAmount = null;
                                        //        //salesOrdersToCombine.EstimatedDeliveryDate = null;
                                        //        salesOrdersToCombine.CarrierID = null;
                                        //        salesOrdersToCombine.ShipmentID = null;
                                        //        //dbContext.SaveChanges();
                                        //    }
                                        //    else
                                        //    {
                                        //        RecordCombined = false;
                                        //    }
                                        //    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                        //    if (imagesArray != null && imagesArray.Count > 0)
                                        //    {
                                        //        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        //    }
                                        //    ItemData itemData = new ItemData
                                        //    {
                                        //        Images = item.Images,
                                        //        ProductTitle = item.ItemTitle,
                                        //        SalePrice = item.SalePrice.ToString(),
                                        //        Quantity = item.Quantity.ToString(),
                                        //        SKU = item.SKU
                                        //    };
                                        //    ItemDataList.Add(itemData);

                                        //}
                                        //var UniqueOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                    }



                                    salesDataForLabel = new SalesDataForLabelPrinting
                                    {
                                        Id = AddressList[0].Id,
                                        SalesRecordNumber = AddressList[0].SalesRecordNumber,
                                        UserId = AddressList[0].UserId,
                                        BuyerFullName = AddressList[0].BuyerFullName,
                                        ItemNumber = AddressList[0].ItemNumber,
                                        ItemTitle = AddressList[0].ItemTitle,
                                        SKU = AddressList[0].SKU,
                                        UPC = AddressList[0].UPC,
                                        Quantity = AddressList[0].Quantity,
                                        SalePrice = AddressList[0].SalePrice,
                                        ShippingAndHandling = AddressList[0].ShippingAndHandling,
                                        US_TaX = AddressList[0].US_TaX,
                                        TotalPrice = AddressList[0].TotalPrice,
                                        PaymentMethod = AddressList[0].PaymentMethod,
                                        SaleDate = AddressList[0].SaleDate,
                                        PaidOnDate = AddressList[0].PaidOnDate,
                                        ShippedOnDate = AddressList[0].ShippedOnDate,
                                        ShippedOnDateString = AddressList[0].ShippedOnDateString,
                                        SaleDateConverted = AddressList[0].SaleDateConverted,
                                        Condition = AddressList[0].Condition,
                                        Location = AddressList[0].Location,
                                        IsProcessed = AddressList[0].IsProcessed,
                                        AddedDateTime = AddressList[0].AddedDateTime,
                                        IsMissing = AddressList[0].IsMissing,
                                        NotFoundInInventory = AddressList[0].NotFoundInInventory,
                                        EbaySalesId = AddressList[0].EbaySalesId,
                                        Address = AddressList[0].Address,
                                        IslabelPrint = AddressList[0].IslabelPrint,
                                        ShippingService = AddressList[0].ShippingService,
                                        LabelURL = AddressList[0].LabelURL,
                                        PackingInfo = AddressList[0].PackingInfo,
                                        TrackingId = AddressList[0].TrackingId,
                                        LabelId = AddressList[0].LabelId,
                                        ShippingCost = AddressList[0].ShippingCost,
                                        LabelAmount = AddressList[0].LabelAmount,
                                        EstimatedDeliveryDate = AddressList[0].EstimatedDeliveryDate,
                                        ShipmentID = AddressList[0].ShipmentID,
                                        CarrierID = AddressList[0].CarrierID,
                                        IsScanLabel = AddressList[0].IsScanLabel,
                                        IsCombined = AddressList[0].IsCombined,
                                        IsManifestPrint = AddressList[0].IsManifestPrint,
                                        StoreName = AddressList[0].StoreName,
                                        SkuPackageDepth = AddressList[0].SkuPackageDepth,
                                        SkuPackageLength = AddressList[0].SkuPackageLength,
                                        SkuPackageType = AddressList[0].SkuPackageType,
                                        SkuPackageWidth = AddressList[0].SkuPackageWidth,
                                        SkuShippingProfile = AddressList[0].SkuShippingProfile,
                                        SkuTitle = AddressList[0].SkuTitle,
                                        SkuWeightMajor = AddressList[0].SkuWeightMajor,
                                        SkuWeightMinor = AddressList[0].SkuWeightMinor,
                                        SkuWeightUnit = AddressList[0].SkuWeightUnit,
                                        Images = AddressList[0].Images,
                                        OrderId = AddressList[0].OrderId,
                                        AddressLine1 = AddressObj.addressLine1,
                                        AddressLine2 = AddressObj.addressLine2,
                                        City = AddressObj.city,
                                        postalCode = AddressObj.postalCode,
                                        StateOrProvince = AddressObj.stateOrProvince,
                                        CountryCode = AddressObj.countryCode,
                                        TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                        Girth = Girth,
                                        ErrorStatus = ErrorStatus,
                                        LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                        RecordCombined = RecordCombined,
                                        OrderIdToView = OrderIdToView.Remove(OrderIdToView.Length - 1),
                                        ItemDataList = new List<ItemData>()
                                    };

                                    var ShipingService = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == salesDataForLabel.SalesRecordNumber).Select(x => x.PackingInfo).FirstOrDefault();
                                    if (ShipingService != null)
                                    {
                                        var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(ShipingService); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);

                                        var PackageInfo = ShippingPackingInfoUpdated.PackageType;

                                    }
                                    salesDataForLabel.ItemDataList = ItemDataList;
                                    if (salesDataForLabel.IsCombined == true)
                                    {
                                        salesDataForLabel.LabelAmount = null;
                                    }
                                    if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                                    {

                                        salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                        if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                        {
                                            List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                            SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                            salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                            salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                            salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                            if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                            {
                                                salesDataForLabel.ErrorStatus = true;
                                            }

                                        }
                                    }

                                    if (DistinctOrderId.Count == 1 && salesDataForLabel.IsCombined == true)
                                    {
                                        salesDataForLabel.isMultipleOrder = true;
                                    }
                                    salesDataForLabel.AllItemsTotalPrice = salesDataForLabel.ItemDataList.Sum(x => Convert.ToDouble(x.SalePrice));
                                    salesDataForLabelPrinting.Add(salesDataForLabel);
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.Where(x => x.IsCombined != true).GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                    var dup = SalesDataForLabelPrinting_ResultGroupBy.GroupBy(x => x.Key.UserId)
                                        .Where(g => g.Count() > 1).ToList();

                    CombineCount = dup.Count();

                    foreach (var item in SalesDataForLabelPrinting_Result.Where(x => x.IsCombined != true).ToList())
                    {
                        OrderIdToView = "";
                        try
                        {

                            string Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                            if (item.PackingInfo != null)
                            {
                                var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(item.PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                                item.SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                                item.SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                                item.SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                                item.ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                                item.SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                                item.SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;
                                item.SkuPackageType = ShippingPackingInfoUpdated.PackageType;
                                Service = ShippingPackingInfoUpdated.ServiceCode;
                            }
                            if (Service == "usps_first_class_mail" && item.SkuWeightMinor == "16")
                            {
                                item.SkuWeightMinor = "15.99";
                            }
                            else if (Service == "usps_first_class_mail" && item.SkuWeightMinor == "0" && item.SkuWeightMajor == "1")
                            {
                                item.SkuWeightMinor = "15.99";
                                item.SkuWeightMajor = "0";
                            }

                            bool ErrorStatus = false;
                            var AddressObj = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                            double Weight = Convert.ToDouble(item.SkuWeightMajor) * 16 + (Convert.ToDouble(item.SkuWeightMinor));

                            var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                            Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(item.SkuPackageDepth), Convert.ToDouble(item.SkuPackageWidth), Convert.ToDouble(item.SkuPackageLength));
                            var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                            var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                            if (ShippingServicesLimitation != null &&(item.ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope" || item.ShippingService != "USPSPriorityFlatRateBox"))
                            {
                                item.ShippingService = ShippingServicesLimitation.ServiceCode;
                            }
                            if (Girth > maxLimitGirth || Weight >= maxLimit)
                            {
                                ErrorStatus = true;
                            }
                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                            if (imagesArray != null && imagesArray.Count > 0)
                            {
                                item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            }
                            ItemData itemData = new ItemData
                            {
                                Images = item.Images,
                                ProductTitle = item.ItemTitle,
                                SalePrice = item.SalePrice.ToString(),
                                Quantity = item.Quantity.ToString(),
                                SKU = item.SKU
                            };
                            var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();

                            LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";
                            OrderIdToView = item.OrderId;
                            salesDataForLabel = new SalesDataForLabelPrinting
                            {
                                Id = item.Id,
                                SalesRecordNumber = item.SalesRecordNumber,
                                UserId = item.UserId,
                                BuyerFullName = item.BuyerFullName,
                                ItemNumber = item.ItemNumber,
                                ItemTitle = item.ItemTitle,
                                SKU = item.SKU,
                                UPC = item.UPC,
                                Quantity = item.Quantity,
                                SalePrice = item.SalePrice,
                                ShippingAndHandling = item.ShippingAndHandling,
                                US_TaX = item.US_TaX,
                                TotalPrice = item.TotalPrice,
                                PaymentMethod = item.PaymentMethod,
                                SaleDate = item.SaleDate,
                                PaidOnDate = item.PaidOnDate,
                                ShippedOnDate = item.ShippedOnDate,
                                ShippedOnDateString = item.ShippedOnDateString,
                                SaleDateConverted = item.SaleDateConverted,
                                Condition = item.Condition,
                                Location = item.Location,
                                IsProcessed = item.IsProcessed,
                                AddedDateTime = item.AddedDateTime,
                                IsMissing = item.IsMissing,
                                NotFoundInInventory = item.NotFoundInInventory,
                                EbaySalesId = item.EbaySalesId,
                                Address = item.Address,
                                IslabelPrint = item.IslabelPrint,
                                ShippingService = item.ShippingService,
                                LabelURL = item.LabelURL,
                                PackingInfo = item.PackingInfo,
                                TrackingId = item.TrackingId,
                                LabelId = item.LabelId,
                                ShippingCost = item.ShippingCost,
                                LabelAmount = item.LabelAmount,
                                EstimatedDeliveryDate = item.EstimatedDeliveryDate,
                                ShipmentID = item.ShipmentID,
                                CarrierID = item.CarrierID,
                                IsScanLabel = item.IsScanLabel,
                                IsCombined = item.IsCombined,
                                IsManifestPrint = item.IsManifestPrint,
                                StoreName = item.StoreName,
                                SkuPackageDepth = item.SkuPackageDepth,
                                SkuPackageLength = item.SkuPackageLength,
                                SkuPackageType = item.SkuPackageType,
                                SkuPackageWidth = item.SkuPackageWidth,
                                SkuShippingProfile = item.SkuShippingProfile,
                                SkuTitle = item.SkuTitle,
                                SkuWeightMajor = item.SkuWeightMajor,
                                SkuWeightMinor = item.SkuWeightMinor,
                                SkuWeightUnit = item.SkuWeightUnit,
                                Images = item.Images,
                                OrderId = item.OrderId,
                                AddressLine1 = AddressObj.addressLine1,
                                AddressLine2 = AddressObj.addressLine2,
                                City = AddressObj.city,
                                postalCode = AddressObj.postalCode,
                                StateOrProvince = AddressObj.stateOrProvince,
                                CountryCode = AddressObj.countryCode,
                                TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                Girth = Girth,
                                ErrorStatus = ErrorStatus,
                                LimitMessage = LimitMessage,
                                RecordCombined = RecordCombined,
                                OrderIdToView = OrderIdToView,
                                AddressResultCode = item.ErrorCode,
                                AddressResultCodeDescription = item.ErrorDescription,
                                ItemDataList = new List<ItemData>
                                {
                                    itemData
                                }
                            };
                            if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                            {
                                salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                {
                                    List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                    SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                    salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                    salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                    salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                    salesDataForLabel.isDimensionsSorted = true;
                                    if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                    {
                                        salesDataForLabel.ErrorStatus = true;
                                    }

                                }
                            }
                            salesDataForLabel.AllItemsTotalPrice = salesDataForLabel.ItemDataList.Sum(x => Convert.ToDouble(x.SalePrice));
                            salesDataForLabelPrinting.Add(salesDataForLabel);
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            dataForLabelPrinting.SalesDataForLabelPrintingList = salesDataForLabelPrinting;
            dataForLabelPrinting.CombineCount = CombineCount;
            if (!string.IsNullOrEmpty(SortingOrder))
            {
                if (SortingOrder == "Combined")
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.IsCombined).ThenBy(x => x.isMultipleOrder).ToList();
                }
                else if(SortingOrder == "USPS")
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.ShippingService.ToUpper().Contains("USPS")).ToList();
                }
                else if (SortingOrder == "UPS")
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.ShippingService.ToUpper().Contains("UPS")).ToList();
                }
                else if (SortingOrder == "Multiple")
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.isMultipleOrder).ToList();
                }
                else if (SortingOrder == "Error")
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.AddressResultCode != "200").ThenBy(x => x.AddressResultCode == null).ToList();
                }
                else if (SortingOrder == "Individual")
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => x.IsCombined).ToList();
                }
                else if (SortingOrder == "OrderDate")
                {
                    if (SortingType == "Asc")
                    {

                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => x.SaleDate).ToList();
                    }
                    else
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.SaleDate).ToList();
                    }

                }
                else if (SortingOrder == "OrderPrice")
                {
                    if (SortingType == "Asc")
                    {

                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => x.AllItemsTotalPrice).ToList();
                    }
                    else
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.AllItemsTotalPrice).ToList();
                    }

                }
                else if (SortingOrder == "Weight")
                {
                    if (SortingType == "Asc")
                    {

                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => Convert.ToDouble(x.SkuWeightMajor) * 16 + Convert.ToDouble(x.SkuWeightMinor)).ToList();
                    }
                    else
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => Convert.ToDouble(x.SkuWeightMajor) * 16 + Convert.ToDouble(x.SkuWeightMinor)).ToList();
                    }

                }
                else if (SortingOrder == "ShippingPrice")
                {
                    if (SortingType == "Asc")
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => x.LabelAmount).ToList();
                    }
                    else
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.LabelAmount).ToList();
                    }
                }
                else if (SortingOrder == "ShippedOnDate")
                {
                    if (SortingType == "Asc")
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => x.ShippedOnDate).ToList();
                    }
                    else
                    {
                        dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderByDescending(x => x.ShippedOnDate).ToList();
                    }
                }
                else
                {
                    dataForLabelPrinting.SalesDataForLabelPrintingList = dataForLabelPrinting.SalesDataForLabelPrintingList.OrderBy(x => x.Id).ToList();
                }
            }
            return PartialView("_GetSalesDataForLabelPrinting", dataForLabelPrinting);
        }
        public PartialViewResult UnCombineOrders(string OrderIds)
        {
            APIName += "UnCombineOrders";
            int CombineCount = 0;
            List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
            SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
            DataForLabelPrinting dataForLabelPrinting = new DataForLabelPrinting
            {
                SalesDataForLabelPrintingList = new List<SalesDataForLabelPrinting>(),
            };
            bool RecordCombined = false;
            string OrderIdToView = "";
            try
            {
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, null, null, null, 1 }).ToList();

                foreach (var item in SalesDataForLabelPrinting_Result.ToList())
                {
                    if (!string.IsNullOrEmpty(item.PackingInfo))
                    {
                        string Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                        var PackingInfo = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(item.PackingInfo);
                        if (PackingInfo != null && PackingInfo.ServiceCode != null)
                        {
                            item.SkuPackageDepth = PackingInfo.SkuPackageDepth;
                            item.SkuPackageWidth = PackingInfo.SkuPackageWidth;
                            item.SkuPackageLength = PackingInfo.SkuPackageLength;
                            item.ShippingService = PackingInfo.ServiceCode;
                            item.SkuWeightMajor = PackingInfo.SkuWeightMajor;
                            item.SkuWeightMinor = PackingInfo.SkuWeightMinor;
                            Service = PackingInfo.ServiceCode;
                        }
                        if (Service == "usps_first_class_mail" && item.SkuWeightMinor == "16")
                        {
                            item.SkuWeightMinor = "15.99";
                        }
                        else if (Service == "usps_first_class_mail" && item.SkuWeightMinor == "0" && item.SkuWeightMajor == "1")
                        {
                            item.SkuWeightMinor = "15.99";
                            item.SkuWeightMajor = "0";
                        }
                    }
                    double Girth = 0;
                    OrderIdToView = "";
                    try
                    {
                        bool ErrorStatus = false;
                        var AddressObj = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                        double Weight = Convert.ToDouble(item.SkuWeightMajor) + (Convert.ToDouble(item.SkuWeightMinor) * 0.0625);
                        string Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                        var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                        Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(item.SkuPackageDepth), Convert.ToDouble(item.SkuPackageWidth), Convert.ToDouble(item.SkuPackageLength));
                        if (ShippingServicesLimitation != null)
                        {
                            item.ShippingService = ShippingServicesLimitation.ServiceCode;
                        }
                        if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                        {
                            ErrorStatus = true;
                        }
                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                        if (imagesArray != null && imagesArray.Count > 0)
                        {
                            item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                        }
                        var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                        salesOrdersToCombine.IsCombined = false;
                        dbContext.SaveChanges();
                        item.IsCombined = false;
                        ItemData itemData = new ItemData
                        {
                            Images = item.Images,
                            ProductTitle = item.ItemTitle,
                            SalePrice = item.SalePrice.ToString(),
                            Quantity = item.Quantity.ToString(),
                            SKU = item.SKU
                        };
                        OrderIdToView += item.OrderId;
                        salesDataForLabel = new SalesDataForLabelPrinting
                        {
                            Id = item.Id,
                            SalesRecordNumber = item.SalesRecordNumber,
                            UserId = item.UserId,
                            BuyerFullName = item.BuyerFullName,
                            ItemNumber = item.ItemNumber,
                            ItemTitle = item.ItemTitle,
                            SKU = item.SKU,
                            UPC = item.UPC,
                            Quantity = item.Quantity,
                            SalePrice = item.SalePrice,
                            ShippingAndHandling = item.ShippingAndHandling,
                            US_TaX = item.US_TaX,
                            TotalPrice = item.TotalPrice,
                            PaymentMethod = item.PaymentMethod,
                            SaleDate = item.SaleDate,
                            PaidOnDate = item.PaidOnDate,
                            ShippedOnDate = item.ShippedOnDate,
                            ShippedOnDateString = item.ShippedOnDateString,
                            SaleDateConverted = item.SaleDateConverted,
                            Condition = item.Condition,
                            Location = item.Location,
                            IsProcessed = item.IsProcessed,
                            AddedDateTime = item.AddedDateTime,
                            IsMissing = item.IsMissing,
                            NotFoundInInventory = item.NotFoundInInventory,
                            EbaySalesId = item.EbaySalesId,
                            Address = item.Address,
                            IslabelPrint = item.IslabelPrint,
                            ShippingService = item.ShippingService,
                            LabelURL = item.LabelURL,
                            PackingInfo = item.PackingInfo,
                            TrackingId = item.TrackingId,
                            LabelId = item.LabelId,
                            ShippingCost = item.ShippingCost,
                            LabelAmount = item.LabelAmount,
                            EstimatedDeliveryDate = item.EstimatedDeliveryDate,
                            ShipmentID = item.ShipmentID,
                            CarrierID = item.CarrierID,
                            IsScanLabel = item.IsScanLabel,
                            IsCombined = item.IsCombined,
                            IsManifestPrint = item.IsManifestPrint,
                            StoreName = item.StoreName,
                            SkuPackageDepth = item.SkuPackageDepth,
                            SkuPackageLength = item.SkuPackageLength,
                            SkuPackageType = item.SkuPackageType,
                            SkuPackageWidth = item.SkuPackageWidth,
                            SkuShippingProfile = item.SkuShippingProfile,
                            SkuTitle = item.SkuTitle,
                            SkuWeightMajor = item.SkuWeightMajor,
                            SkuWeightMinor = item.SkuWeightMinor,
                            SkuWeightUnit = item.SkuWeightUnit,
                            Images = item.Images,
                            OrderId = item.OrderId,
                            AddressLine1 = AddressObj.addressLine1,
                            AddressLine2 = AddressObj.addressLine2,
                            City = AddressObj.city,
                            postalCode = AddressObj.postalCode,
                            StateOrProvince = AddressObj.stateOrProvince,
                            CountryCode = AddressObj.countryCode,
                            TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                            Girth = Girth,
                            ErrorStatus = ErrorStatus,
                            LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                            RecordCombined = RecordCombined,
                            OrderIdToView = OrderIdToView,
                            ItemDataList = new List<ItemData>
                            {
                                itemData
                            }
                        };
                        if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                        {
                            salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                            if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                            {
                                List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                salesDataForLabel.isDimensionsSorted = true;
                                if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                {
                                    salesDataForLabel.ErrorStatus = true;
                                }

                            }
                        }
                        salesDataForLabelPrinting.Add(salesDataForLabel);
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            var CountData = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, null, null, null, 1 }).ToList();
            var dup = CountData.GroupBy(x => x.UserId)
                                        .Where(g => g.Count() > 1).ToList();

            CombineCount = dup.Count();
            dataForLabelPrinting.SalesDataForLabelPrintingList = salesDataForLabelPrinting;
            dataForLabelPrinting.CombineCount = CombineCount;
            return PartialView("_UnCombinedOrders", dataForLabelPrinting);
        }

        //[HttpGet]
        //public object ValidateAddressesAndGetShippingRates(string SalesRecordNumbers, bool IsPackingUpdate = false)
        //{
        //    APIName += "ValidateAddressesAndGetShippingRates";
        //    try
        //    {
        //        return shipmentHelper.ValidateAddressAndGetPrice(SalesRecordNumbers, null, dbContext, IsPackingUpdate);
        //    }
        //    catch (Exception ex)
        //    {
        //        ConstantHelpers.ApiLogs(APIName, ex.Message, false);
        //        return new List<SalesDataForLabelPrinting>();
        //    }
        //}
        [HttpPost]
        public object GetAllRates(string OrderId, ShippingPackingInfoUpdated shippingPackingInfoUpdated)
        {

            List<GetAllRatesHelper> lst = new List<GetAllRatesHelper>();
            try
            {
                var ShipmentMetaData = dbContext.ShipmentMeta.Where(x => x.OrderId == OrderId).ToList();
                if (ShipmentMetaData != null && ShipmentMetaData.Count > 0)
                {
                    foreach (var ShipmentMeta in ShipmentMetaData)
                    {
                        var ShipmentRates = JsonConvert.DeserializeObject<List<GetShipmentRatesResponseParent>>(ShipmentMeta.ShipmentRates);
                        ShipmentRates = ShipmentRates.OrderByDescending(x => x.shipping_amount.amount).ToList();
                        foreach (var item in ShipmentRates)
                        {
                            GetAllRatesHelper Obj = new GetAllRatesHelper();
                            Obj.amount = item.shipping_amount.amount;
                            Obj.service_type = item.service_type;
                            Obj.package_type = item.package_type;
                            Obj.carrier_id = item.carrier_id;
                            Obj.service_code = item.service_code;
                            Obj.deliverydate = Convert.ToDateTime(item.estimated_delivery_date).ToString("MMM dd");
                            lst.Add(Obj);
                        }
                    }
                }

                //List<GetShipmentRatesResponseParent> shipmentRates = new List<GetShipmentRatesResponseParent>();
                //if (SalesDataForLabelPrinting_Result != null && SalesDataForLabelPrinting_Result.Count > 0)
                //{
                //    var SalesDataForLabelPrinting = SalesDataForLabelPrinting_Result[0];
                //    var ShipmentMetaData = dbContext.ShipmentMeta.Where(x => x.OrderId == SalesDataForLabelPrinting.OrderId).ToList();
                //    if (ShipmentMetaData != null && ShipmentMetaData.Count > 0)
                //    {
                //        var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(ShipmentMetaData[0].OrderDimensions); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                //        if (ShippingPackingInfoUpdated.SkuWeightMajor == shippingPackingInfoUpdated.SkuWeightMajor && ShippingPackingInfoUpdated.SkuWeightMinor == shippingPackingInfoUpdated.SkuWeightMinor && ShippingPackingInfoUpdated.SkuPackageLength == shippingPackingInfoUpdated.SkuPackageLength && ShippingPackingInfoUpdated.SkuPackageWidth == shippingPackingInfoUpdated.SkuPackageWidth && ShippingPackingInfoUpdated.SkuPackageDepth == shippingPackingInfoUpdated.SkuPackageDepth)
                //        {
                //            foreach (var ShipmentMeta in ShipmentMetaData)
                //            {
                //                var ShipmentRates = JsonConvert.DeserializeObject<List<GetShipmentRatesResponseParent>>(ShipmentMeta.ShipmentRates);
                //                ShipmentRates = ShipmentRates.OrderByDescending(x => x.shipping_amount.amount).ToList();
                //                foreach (var item in ShipmentRates)
                //                {
                //                    GetAllRatesHelper Obj = new GetAllRatesHelper();
                //                    Obj.amount = item.shipping_amount.amount;
                //                    Obj.service_type = item.service_type;
                //                    Obj.package_type = item.package_type;
                //                    Obj.carrier_id = item.carrier_id;
                //                    Obj.service_code = item.service_code;
                //                    Obj.deliverydate =Convert.ToDateTime(item.estimated_delivery_date).ToString("MMM dd");
                //                    lst.Add(Obj);
                //                }
                //                //var ShipmentRates = JsonConvert.DeserializeObject<List<GetShipmentRatesResponseParent>>(ShipmentMeta.ShipmentRates);
                //                //ShipmentRates = ShipmentRates.GroupBy(item => item.service_type).Select(grp => grp.Aggregate((min, cur) =>
                //                //    (min == null || cur.shipping_amount.amount < min.shipping_amount.amount) ? cur : min)).OrderByDescending(x => x.shipping_amount.amount).ToList();
                //                //shipmentRates.Add(ShipmentRates);
                //            }

                //        }
                //        else
                //        {
                //            ToAddress toAddress = JsonConvert.DeserializeObject<ToAddress>(SalesDataForLabelPrinting.Address);
                //            List<ShipEngineValidateAddressRequest> addressesToShip = new List<ShipEngineValidateAddressRequest>();
                //            ShipEngineValidateAddressRequest objAddressToShip = new ShipEngineValidateAddressRequest()
                //            {
                //                address_line1 = toAddress.addressLine1,
                //                city_locality = toAddress.city,
                //                state_province = toAddress.stateOrProvince,
                //                postal_code = toAddress.postalCode,
                //                country_code = toAddress.countryCode,
                //            };
                //            addressesToShip.Add(objAddressToShip);

                //            var result = shipEngineAPI.ShipEngineValidateAddress(addressesToShip);//call to api 1   
                //            if (result != null && result.Count > 0)
                //            {
                //                if (result[0].status == "verified")
                //                {
                //                    var ServiceTypes = ConstantHelpers.ServiceTypes;
                //                    foreach (var ServiceType in ServiceTypes)
                //                    {
                //                        GetShipmentRatesRequestParent getShipmentRatesRequestParent = new GetShipmentRatesRequestParent
                //                        {
                //                            carrier_id = ServiceType,
                //                            from_country_code = fromAddress.country_code,
                //                            from_postal_code = fromAddress.postal_code,
                //                            to_country_code = "US",
                //                            to_postal_code = toAddress.postalCode,
                //                            to_city_locality = toAddress.city,
                //                            to_state_province = toAddress.stateOrProvince,
                //                            weight = new RatesWeight()
                //                            {

                //                                value = (double.Parse(shippingPackingInfoUpdated.SkuWeightMajor) * 16) + double.Parse(shippingPackingInfoUpdated.SkuWeightMinor),
                //                                unit = "ounce",
                //                            },
                //                            dimensions = new RatesDimensions()
                //                            {
                //                                unit = "inch",
                //                                length = double.Parse(shippingPackingInfoUpdated.SkuPackageLength),
                //                                width = double.Parse(shippingPackingInfoUpdated.SkuPackageWidth),
                //                                height = double.Parse(shippingPackingInfoUpdated.SkuPackageDepth),
                //                            },
                //                            confirmation = "none",
                //                            address_residential_indicator = "no"
                //                        };
                //                        var GetShipmentRatesResponseParent = shipEngineAPI.GetShipmentRates(getShipmentRatesRequestParent);
                //                        var Service = ShipEngineAPI.GetServiceTypeEnum(SalesDataForLabelPrinting.ShippingService);
                //                        var NewRate = shipmentRates.Find(x => x.service_code == Service);

                //                        GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.OrderByDescending(x => x.shipping_amount.amount).ToList();

                //                        //GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.Where(x=>x.package_type== "package" || x.package_type== null).GroupBy(item => item.service_type)
                //                        //    .Select(grp => grp.Aggregate((min, cur) =>
                //                        //    (min == null || cur.shipping_amount.amount < min.shipping_amount.amount) ? cur : min)).OrderByDescending(x => x.shipping_amount.amount).ToList();

                //                        if (GetShipmentRatesResponseParent != null && GetShipmentRatesResponseParent.Count > 0)
                //                        {
                //                            var jsonString = JsonConvert.SerializeObject(GetShipmentRatesResponseParent);
                //                            var shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                //                            var ShipmentMeta = dbContext.ShipmentMeta.Where(x => x.OrderId == SalesDataForLabelPrinting.OrderId && x.CarrierId == ServiceType).FirstOrDefault();
                //                            if (ShipmentMeta != null)
                //                            {
                //                                ShipmentMeta.ShipmentRates = jsonString;
                //                                ShipmentMeta.OrderDimensions = shippingPackingInfoUpdatedJson;
                //                            }
                //                            else
                //                            {
                //                                ShipmentMeta = new ShipmentMeta
                //                                {
                //                                    OrderId = SalesDataForLabelPrinting.OrderId,
                //                                    ShipmentRates = jsonString,
                //                                    CarrierId = ServiceType,
                //                                    OrderDimensions = shippingPackingInfoUpdatedJson,
                //                                };
                //                                dbContext.ShipmentMeta.Add(ShipmentMeta);
                //                            }
                //                            dbContext.SaveChanges();
                //                            foreach (var item in GetShipmentRatesResponseParent)
                //                            {
                //                                GetAllRatesHelper Obj = new GetAllRatesHelper();
                //                                Obj.amount = item.shipping_amount.amount;
                //                                Obj.service_type = item.service_type;
                //                                Obj.package_type = item.package_type;
                //                                Obj.carrier_id = item.carrier_id;
                //                                Obj.service_code = item.service_code;
                //                                Obj.deliverydate = Convert.ToDateTime(item.estimated_delivery_date).ToString("MMM dd");
                //                                lst.Add(Obj);
                //                            }
                //                            //shipmentRates.AddRange(GetShipmentRatesResponseParent);
                //                        }
                //                    }
                //                }
                //            }
                //        }

                //    }
                //    else
                //    {

                //        ToAddress toAddress = JsonConvert.DeserializeObject<ToAddress>(SalesDataForLabelPrinting.Address);
                //        List<ShipEngineValidateAddressRequest> addressesToShip = new List<ShipEngineValidateAddressRequest>();
                //        ShipEngineValidateAddressRequest objAddressToShip = new ShipEngineValidateAddressRequest()
                //        {
                //            address_line1 = toAddress.addressLine1,
                //            city_locality = toAddress.city,
                //            state_province = toAddress.stateOrProvince,
                //            postal_code = toAddress.postalCode,
                //            country_code = toAddress.countryCode,
                //        };
                //        addressesToShip.Add(objAddressToShip);

                //        var result = shipEngineAPI.ShipEngineValidateAddress(addressesToShip);//call to api 1   
                //        if (result != null && result.Count > 0)
                //        {
                //            if (result[0].status == "verified")
                //            {
                //                var ServiceTypes = ConstantHelpers.ServiceTypes;
                //                foreach (var ServiceType in ServiceTypes)
                //                {
                //                    if (SalesDataForLabelPrinting.PackingInfo != null)
                //                    {
                //                        var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(SalesDataForLabelPrinting.PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                //                        SalesDataForLabelPrinting.SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                //                        SalesDataForLabelPrinting.SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                //                        SalesDataForLabelPrinting.SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                //                        SalesDataForLabelPrinting.ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                //                        SalesDataForLabelPrinting.SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                //                        SalesDataForLabelPrinting.SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;


                //                    }
                //                    GetShipmentRatesRequestParent getShipmentRatesRequestParent = new GetShipmentRatesRequestParent
                //                    {
                //                        carrier_id = ServiceType,
                //                        from_country_code = fromAddress.country_code,
                //                        from_postal_code = fromAddress.postal_code,
                //                        to_country_code = "US",
                //                        to_postal_code = toAddress.postalCode,
                //                        to_city_locality = toAddress.city,
                //                        to_state_province = toAddress.stateOrProvince,
                //                        weight = new RatesWeight()
                //                        {

                //                            value = (double.Parse(shippingPackingInfoUpdated.SkuWeightMajor) * 16) + double.Parse(shippingPackingInfoUpdated.SkuWeightMinor),
                //                            unit = "ounce",
                //                        },
                //                        dimensions = new RatesDimensions()
                //                        {
                //                            unit = "inch",
                //                            length = double.Parse(shippingPackingInfoUpdated.SkuPackageLength),
                //                            width = double.Parse(shippingPackingInfoUpdated.SkuPackageWidth),
                //                            height = double.Parse(shippingPackingInfoUpdated.SkuPackageDepth),
                //                        },
                //                        confirmation = "none",
                //                        address_residential_indicator = "no"
                //                    };
                //                    var GetShipmentRatesResponseParent = shipEngineAPI.GetShipmentRates(getShipmentRatesRequestParent);
                //                    var Service = ShipEngineAPI.GetServiceTypeEnum(SalesDataForLabelPrinting.ShippingService);
                //                    var NewRate = shipmentRates.Find(x => x.service_code == Service);

                //                    GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.OrderByDescending(x => x.shipping_amount.amount).ToList();

                //                    //GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.Where(x=>x.package_type== "package" || x.package_type== null).GroupBy(item => item.service_type)
                //                    //    .Select(grp => grp.Aggregate((min, cur) =>
                //                    //    (min == null || cur.shipping_amount.amount < min.shipping_amount.amount) ? cur : min)).OrderByDescending(x => x.shipping_amount.amount).ToList();

                //                    if (GetShipmentRatesResponseParent != null && GetShipmentRatesResponseParent.Count > 0)
                //                    {
                //                        var jsonString = JsonConvert.SerializeObject(GetShipmentRatesResponseParent);
                //                        var shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                //                        var ShipmentMeta = dbContext.ShipmentMeta.Where(x => x.OrderId == SalesDataForLabelPrinting.OrderId && x.CarrierId == ServiceType).FirstOrDefault();
                //                        if (ShipmentMeta != null)
                //                        {
                //                            ShipmentMeta.ShipmentRates = jsonString;
                //                            ShipmentMeta.OrderDimensions = shippingPackingInfoUpdatedJson;
                //                        }
                //                        else
                //                        {
                //                            ShipmentMeta = new ShipmentMeta
                //                            {
                //                                OrderId = SalesDataForLabelPrinting.OrderId,
                //                                ShipmentRates = jsonString,
                //                                CarrierId = ServiceType,
                //                                OrderDimensions = shippingPackingInfoUpdatedJson,
                //                            };
                //                            dbContext.ShipmentMeta.Add(ShipmentMeta);
                //                        }
                //                        dbContext.SaveChanges();
                //                        foreach (var item in GetShipmentRatesResponseParent)
                //                        {
                //                            GetAllRatesHelper Obj = new GetAllRatesHelper();
                //                            Obj.amount = item.shipping_amount.amount;
                //                            Obj.service_type = item.service_type;
                //                            Obj.package_type = item.package_type;
                //                            Obj.carrier_id = item.carrier_id;
                //                            Obj.service_code = item.service_code;
                //                            Obj.deliverydate = Convert.ToDateTime(item.estimated_delivery_date).ToString("MMM dd");
                //                            lst.Add(Obj);
                //                        }
                //                        //shipmentRates.AddRange(GetShipmentRatesResponseParent);
                //                    }
                //                }
                //            }
                //        }
                //    }
                //}
            }
            catch (Exception e)
            {

            }
            return lst;
        }

        public object GetAddress(string OrderId)
        {
            try
            {
                APIName += "GetAddress";
                //OrderId = OrderId.Remove(OrderId.Length - 1);
                var OrderIdArr = OrderId.Split(",");
                var OrderNo = "";
                if (OrderIdArr != null && OrderIdArr.Length > 0)
                {
                    foreach (var item in OrderIdArr)
                    {
                        OrderNo = item;
                        break;
                    }
                }
                var Result = dbContext.EbaySales.Where(x => x.OrderId == OrderNo).FirstOrDefault();
                if (Result != null)
                {
                    ToAddress toAddress = JsonConvert.DeserializeObject<ToAddress>(Result.Address);

                    AddressToShip objAddressToShip = new AddressToShip()
                    {
                        address_line1 = toAddress.addressLine1,
                        address_line2 = toAddress.addressLine2,
                        city = toAddress.city,
                        state_province = toAddress.stateOrProvince,
                        country_code = toAddress.countryCode,
                        postal_code = toAddress.postalCode,
                        name = Result.BuyerFullName
                    };
                    return Json(objAddressToShip);
                }
                return new AddressToShip();
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
                return new AddressToShip();
            }

        }
        [HttpPost]
        public object UpdateAddress(AddressToShipUpdate ObjAddressToShipUpdate)
        {
            APIName += "UpdateAddress";
            var SalesRecordNumberList = "";
            try
            {
                ToAddress ObjToAddress = new ToAddress();
                List<SalesDataForLabelPrinting1> dtosList = new List<SalesDataForLabelPrinting1>();
                ObjToAddress.addressLine1 = ObjAddressToShipUpdate.address_line1;
                ObjToAddress.addressLine2 = ObjAddressToShipUpdate.address_line2;
                ObjToAddress.city = ObjAddressToShipUpdate.city;
                ObjToAddress.postalCode = ObjAddressToShipUpdate.postal_code;
                ObjToAddress.countryCode = ObjAddressToShipUpdate.country_code;
                ObjToAddress.stateOrProvince = ObjAddressToShipUpdate.state_province;
                var jsonString = JsonConvert.SerializeObject(ObjToAddress);
                ObjAddressToShipUpdate.Address = jsonString;
                //OrderId = OrderId.Remove(OrderId.Length - 1);
                var OrderIdArr = ObjAddressToShipUpdate.OrderId.Split(",");
                if (OrderIdArr.Length > 0 && OrderIdArr != null)
                {
                    foreach (var item in OrderIdArr)
                    {
                        var Result = dbContext.SalesRecordNumberAddress.FromSqlRaw("Sp_Update_Address_Shipment @p0,@p1", parameters: new object[] { item, ObjAddressToShipUpdate.Address }).ToList();
                        if (Result.Count > 0 && Result != null)
                        {
                            SalesRecordNumberList = SalesRecordNumberList + Result[0].SalesRecordNumber + ",";
                            var MetaData = dbContext.ShipmentMeta.Where(x => x.OrderId == item).ToList();
                            dbContext.ShipmentMeta.RemoveRange(MetaData);
                            dbContext.SaveChanges();
                        }
                    }
                    //SalesRecordNumberList = SalesRecordNumberList.Remove(SalesRecordNumberList.Length - 1);
                }

                return SalesRecordNumberList;
            }
            catch (Exception ex)
            {

                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
                return SalesRecordNumberList;
            }


        }

        [HttpPost]
        public object ShippingPackingInfoUpdate(ShippingPackingInfoUpdated shippingPackingInfoUpdated, string ServiceCode, string OrderIds,double? amount = null)
        {
            APIName += "ShippingPackingInfoUpdate";
            List<SalesDataForLabelPrinting> salesDataForLabelPrintings = new List<SalesDataForLabelPrinting>();
            try
            {
                double Girth = 0;
                bool ErrorStatus = false;
                var salesDataForLabel = new SalesDataForLabelPrinting();
                var UPSCheck = false;
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, null, null, null, 1 }).ToList();
                foreach (var salesDataForLabelPrinting in SalesDataForLabelPrinting_Result)
                {
                    try
                    {
                        CreateShipmentRequestParent CreateShipmentRequestParentObj = new CreateShipmentRequestParent
                        {
                            shipments = new List<CreateShipmentShipment>()
                        };
                        var shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(shippingPackingInfoUpdated);

                        var ShippingServicesLimitation = dbContext.Shipping_Services_Limitations.Where(x => x.ServiceCode == ServiceCode).FirstOrDefault();
                        if (ShippingServicesLimitation != null)
                        {
                            double Weight = Convert.ToDouble(shippingPackingInfoUpdated.SkuWeightMajor) * 16 + (Convert.ToDouble(shippingPackingInfoUpdated.SkuWeightMinor));
                            Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageDepth), Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageWidth), Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageLength));
                            var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                            var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                            if (Girth > maxLimitGirth || Weight > maxLimit)
                            {
                                ErrorStatus = true;
                            }
                            else
                            {
                                //var ebaySales = dbContext.EbaySales.Where(x => x.OrderId == OrderIds).Select(x => x.Id).ToList();
                                var SalesOrderDetails = dbContext.SalesOrderDetails.Where(x => x.Id == salesDataForLabelPrinting.Id).ToList();
                                var SettingResult = dbContext.Settings.Where(x => x.Id == 1).FirstOrDefault();
                                if (shippingPackingInfoUpdated.ServiceCode.Contains("ups") && SettingResult.UPSCheck == true)
                                {
                                    UPSCheck = true;
                                }
                                foreach (var SalesOrderDetail in SalesOrderDetails)
                                {
                                    SalesOrderDetail.PackingInfo = shippingPackingInfoUpdatedJson;
                                    SalesOrderDetail.CarrierID = null;
                                    SalesOrderDetail.ShipmentID = null;
                                    SalesOrderDetail.ShippingService = shippingPackingInfoUpdated.ServiceCode;
                                    if (UPSCheck)
                                    {
                                        
                                        SalesOrderDetail.IsCombined = true;
                                        SalesOrderDetail.LabelAmount = amount;
                                    }
                                    else
                                    {
                                        SalesOrderDetail.IsCombined = false;
                                    }
                                }
                                dbContext.SaveChanges();
                            }
                            //ItemData itemData = new ItemData
                            //{
                            //    Images = salesDataForLabelPrinting.Images,
                            //    ProductTitle = salesDataForLabelPrinting.ItemTitle,
                            //    SalePrice = salesDataForLabelPrinting.SalePrice.ToString(),
                            //    Quantity = salesDataForLabelPrinting.Quantity.ToString(),
                            //    SKU = salesDataForLabelPrinting.SKU
                            //};
                            //var AddressObj = JsonConvert.DeserializeObject<ToAddress>(salesDataForLabelPrinting.Address);
                            LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";
                            salesDataForLabel = new SalesDataForLabelPrinting
                            {
                                Id = salesDataForLabelPrinting.Id,
                                SalesRecordNumber = salesDataForLabelPrinting.SalesRecordNumber,
                                LimitMessage = LimitMessage,
                                Girth = Girth,
                                ErrorStatus = ErrorStatus,

                                //UserId = salesDataForLabelPrinting.UserId,
                                //BuyerFullName = salesDataForLabelPrinting.BuyerFullName,
                                //ItemNumber = salesDataForLabelPrinting.ItemNumber,
                                //ItemTitle = salesDataForLabelPrinting.ItemTitle,
                                //SKU = salesDataForLabelPrinting.SKU,
                                //UPC = salesDataForLabelPrinting.UPC,
                                //Quantity = salesDataForLabelPrinting.Quantity,
                                //SalePrice = salesDataForLabelPrinting.SalePrice,
                                //ShippingAndHandling = salesDataForLabelPrinting.ShippingAndHandling,
                                //US_TaX = salesDataForLabelPrinting.US_TaX,
                                //TotalPrice = salesDataForLabelPrinting.TotalPrice,
                                //PaymentMethod = salesDataForLabelPrinting.PaymentMethod,
                                //SaleDate = salesDataForLabelPrinting.SaleDate,
                                //PaidOnDate = salesDataForLabelPrinting.PaidOnDate,
                                //ShippedOnDate = salesDataForLabelPrinting.ShippedOnDate,
                                //ShippedOnDateString = salesDataForLabelPrinting.ShippedOnDateString,
                                //SaleDateConverted = salesDataForLabelPrinting.SaleDateConverted,
                                //Condition = salesDataForLabelPrinting.Condition,
                                //Location = salesDataForLabelPrinting.Location,
                                //IsProcessed = salesDataForLabelPrinting.IsProcessed,
                                //AddedDateTime = salesDataForLabelPrinting.AddedDateTime,
                                //IsMissing = salesDataForLabelPrinting.IsMissing,
                                //NotFoundInInventory = salesDataForLabelPrinting.NotFoundInInventory,
                                //EbaySalesId = salesDataForLabelPrinting.EbaySalesId,
                                //Address = salesDataForLabelPrinting.Address,
                                //IslabelPrint = salesDataForLabelPrinting.IslabelPrint,
                                //ShippingService = salesDataForLabelPrinting.ShippingService,
                                //LabelURL = salesDataForLabelPrinting.LabelURL,
                                //PackingInfo = salesDataForLabelPrinting.PackingInfo,
                                //TrackingId = salesDataForLabelPrinting.TrackingId,
                                //LabelId = salesDataForLabelPrinting.LabelId,
                                //ShippingCost = salesDataForLabelPrinting.ShippingCost,
                                //LabelAmount = salesDataForLabelPrinting.LabelAmount,
                                //EstimatedDeliveryDate = salesDataForLabelPrinting.EstimatedDeliveryDate,
                                //ShipmentID = salesDataForLabelPrinting.ShipmentID,
                                //CarrierID = salesDataForLabelPrinting.CarrierID,
                                //IsScanLabel = salesDataForLabelPrinting.IsScanLabel,
                                //IsCombined = false,
                                //IsManifestPrint = salesDataForLabelPrinting.IsManifestPrint,
                                //StoreName = salesDataForLabelPrinting.StoreName,
                                //SkuPackageDepth = salesDataForLabelPrinting.SkuPackageDepth,
                                //SkuPackageLength = salesDataForLabelPrinting.SkuPackageLength,
                                //SkuPackageType = salesDataForLabelPrinting.SkuPackageType,
                                //SkuPackageWidth = salesDataForLabelPrinting.SkuPackageWidth,
                                //SkuShippingProfile = salesDataForLabelPrinting.SkuShippingProfile,
                                //SkuTitle = salesDataForLabelPrinting.SkuTitle,
                                //SkuWeightMajor = salesDataForLabelPrinting.SkuWeightMajor,
                                //SkuWeightMinor = salesDataForLabelPrinting.SkuWeightMinor,
                                //SkuWeightUnit = salesDataForLabelPrinting.SkuWeightUnit,
                                //Images = salesDataForLabelPrinting.Images,
                                //OrderId = salesDataForLabelPrinting.OrderId,
                                //AddressLine1 = AddressObj.addressLine1,
                                //AddressLine2 = AddressObj.addressLine2,
                                //City = AddressObj.city,
                                //StateOrProvince = AddressObj.stateOrProvince,
                                //CountryCode = AddressObj.countryCode,
                                //TotalRecord = SalesDataForLabelPrinting_Result.Count(),


                                //RecordCombined = false,
                                //OrderIdToView = salesDataForLabelPrinting.OrderId,
                                //ItemDataList = new List<ItemData>
                                //{
                                //    itemData
                                //}
                            };
                            var MetaData = dbContext.ShipmentMeta.Where(x => x.OrderId == salesDataForLabel.OrderId).ToList();
                            dbContext.ShipmentMeta.RemoveRange(MetaData);
                            dbContext.SaveChanges();
                            if (shippingPackingInfoUpdated.ServiceCode == "usps_first_class_mail")
                            {
                                salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                if (Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageLength) > 22 || Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageWidth) > 18 || Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageDepth) > 15)
                                {
                                    salesDataForLabel.ErrorStatus = true;
                                }
                            }
                            salesDataForLabelPrintings.Add(salesDataForLabel);
                        }
                    }
                    catch (Exception ex)
                    {
                        ConstantHelpers.ApiLogs(APIName + "/SalesDataForLabelPrinting_Result", ex.Message, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            return salesDataForLabelPrintings;
        }
        // Void Label
        [HttpPost]
        public IActionResult VoidLabel(String TrackingId)
        {
            VoidLabelResponseParent ObjVoidLabelResponseParent = new VoidLabelResponseParent();
            List<string> lst = new List<string>();
            List<string> OrderIdlst = new List<string>();
            var Result = dbContext.SalesOrderDetails.Where(x => x.TrackingId == TrackingId).ToList();
            if (Result != null && Result.Count > 0)
            {
                var UniqueResult = Result.GroupBy(x => x.SalesRecordNumber).ToList();
                if (UniqueResult != null && UniqueResult.Count > 0)
                {
                    foreach (var item in UniqueResult)
                    {
                        var sodResult = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == item.Key && x.TrackingId == TrackingId).FirstOrDefault();
                        if (sodResult != null)
                        {
                            ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                            var ApiResponse = ObjshipEngineAPI.voidLabel(sodResult.LabelId);
                            ObjVoidLabelResponseParent.message = ApiResponse.message;
                            ObjVoidLabelResponseParent.approved = ApiResponse.approved;

                        }
                    }
                    if (ObjVoidLabelResponseParent.approved == true)
                    {
                        VoidingLabel ObjVoidingLabel = new VoidingLabel();
                        ObjVoidingLabel.VoidLabelDate = System.DateTime.Now;
                        ObjVoidingLabel.TrackingId = Result[0].TrackingId;
                        ObjVoidingLabel.ShippingService = Result[0].ShippingService;
                        ObjVoidingLabel.LabelUrl = Result[0].LabelURL;
                        ObjVoidingLabel.BuyerFullName = Result[0].BuyerFullName;
                        ObjVoidingLabel.Address = Result[0].Address;

                        foreach (var itemSKU in Result)
                        {
                            lst.Add(itemSKU.SKU);
                        }
                        var SkuResult = lst.GroupBy(x => x).ToList();
                        foreach (var itemSkuResult in SkuResult)
                        {
                            ObjVoidingLabel.SKU += itemSkuResult.Key + ",";
                        }
                        ObjVoidingLabel.SKU = ObjVoidingLabel.SKU.Remove(ObjVoidingLabel.SKU.Length - 1);
                        foreach (var eBayOrderIdlst in UniqueResult)
                        {
                            var OrderId = dbContext.EbaySales.Where(x => x.SalesRecordNumber == eBayOrderIdlst.Key).Select(x => x.OrderId).ToList();
                            foreach (var a in OrderId)
                            {
                                OrderIdlst.Add(a);
                            }
                        }
                        var OrderIdResult = OrderIdlst.GroupBy(x => x).ToList();
                        foreach (var itemOrderIdResult in OrderIdResult)
                        {
                            ObjVoidingLabel.OrderId += itemOrderIdResult.Key + ",";
                        }
                        ObjVoidingLabel.OrderId = ObjVoidingLabel.OrderId.Remove(ObjVoidingLabel.SKU.Length - 1);
                        dbContext.VoidingLabel.Add(ObjVoidingLabel);
                        dbContext.SaveChanges();
                        foreach (var itemObj in Result)
                        {
                            itemObj.CarrierID = null;
                            //itemObj.EstimatedDeliveryDate = null;
                            itemObj.IsScanLabel = null;
                            itemObj.IslabelPrint = false;
                            //itemObj.LabelAmount = null;
                            itemObj.LabelURL = null;
                            itemObj.ShipmentID = null;
                            itemObj.TrackingId = null;
                            itemObj.IsShipped = false;
                            itemObj.IsComplete = null;
                            itemObj.LabelId = null;
                            dbContext.SaveChanges();
                        }
                    }

                }
            }

            return Json(ObjVoidLabelResponseParent);
        }

        [HttpPost]
        public async Task BuyLabels(string Ids)
        {
            await Task.Run(() =>
            {
                try
                {
                    List<BuyLabelError> ErrorList = new List<BuyLabelError>();
                    int SuccessCount = 0;
                    string SuccessOrderId = "";

                    int FailureCount = 0;
                    string FailureOrderId = "";
                    Guid TransactionId = Guid.NewGuid();
                    int Counter = 0;
                    double TotalPercentage = 0;
                    var FolderName = "/Shipping-labels/" + DateTime.Now.ToString("yyyy-MMM-dd-HH-mm-ss");
                    string FolderPath = _webHostEnvironment.WebRootPath + FolderName;
                    var getSouceFolder = Directory.CreateDirectory(FolderPath);
                    if (Ids.Contains(","))
                    {
                        Ids = Ids.Remove(Ids.Length - 1);
                    }
                    var SalesIdsArr = Ids.Split(",");
                    int[] SalesIdsIntArr = Array.ConvertAll(SalesIdsArr, s => int.Parse(s));
                    var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                    ApplicationDbContext _context = new ApplicationDbContext(Conn);
                    var SalesDataForLabelPrinting_Result = _context.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, Ids, null, 1 }).ToList();
                   
                    var NCounter = _context.Settings.FirstOrDefault();
                    var NotifyCounter = NCounter.Notify + 1;
                    var rendomname = _context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                    rendomname.Notify = NotifyCounter;
                    _context.SaveChanges();

                    _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                    foreach (var SalesDataForLabelPrinting in SalesDataForLabelPrinting_Result)
                    {
                        var UPSPortoRico = false;
                        var PackageInfo = "";
                        if (SalesDataForLabelPrinting.ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                        {
                            PackageInfo = "flat_rate_padded_envelope";
                        }
                        else
                        {
                            PackageInfo = "package";
                        }
                        try
                        {
                            Counter++;
                            if (!string.IsNullOrEmpty(SalesDataForLabelPrinting.PackingInfo))
                            {
                                var PackingInfo = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(SalesDataForLabelPrinting.PackingInfo);
                                if (PackingInfo != null && PackingInfo.ServiceCode != null)
                                {
                                    SalesDataForLabelPrinting.SkuPackageDepth = PackingInfo.SkuPackageDepth;
                                    SalesDataForLabelPrinting.SkuPackageWidth = PackingInfo.SkuPackageWidth;
                                    SalesDataForLabelPrinting.SkuPackageLength = PackingInfo.SkuPackageLength;
                                    SalesDataForLabelPrinting.ShippingService = PackingInfo.ServiceCode;
                                    SalesDataForLabelPrinting.SkuWeightMajor = PackingInfo.SkuWeightMajor;
                                    SalesDataForLabelPrinting.SkuWeightMinor = PackingInfo.SkuWeightMinor;
                                    PackageInfo = PackingInfo.PackageType;
                                    if (PackageInfo == null || PackageInfo == "null")
                                    {
                                        PackageInfo = "package";
                                    }
                                    if (SalesDataForLabelPrinting.ShippingService == "usps_first_class_mail" && SalesDataForLabelPrinting.SkuWeightMinor == "16")
                                    {
                                        SalesDataForLabelPrinting.SkuWeightMinor = "15.99";
                                    }
                                    else if (SalesDataForLabelPrinting.ShippingService == "usps_first_class_mail" && SalesDataForLabelPrinting.SkuWeightMinor == "0" && SalesDataForLabelPrinting.SkuWeightMajor == "1")
                                    {
                                        SalesDataForLabelPrinting.SkuWeightMinor = "15.99";
                                        SalesDataForLabelPrinting.SkuWeightMajor = "0";
                                    }
                                }
                            }
                            else
                            {
                                SalesDataForLabelPrinting.ShippingService = ShipEngineAPI.GetServiceTypeEnum(SalesDataForLabelPrinting.ShippingService);
                            }
                            //var RateValue = Math.Round((Convert.ToDouble(SalesDataForLabelPrinting.SkuWeightMajor) + Convert.ToDouble(SalesDataForLabelPrinting.SkuWeightMinor) / 16));
                            var RateValue = (Convert.ToDouble(SalesDataForLabelPrinting.SkuWeightMajor) * 16) + Convert.ToDouble(SalesDataForLabelPrinting.SkuWeightMinor);
                            if (RateValue < 1)
                            {
                                RateValue = 1;
                            }
                            var toAddress = JsonConvert.DeserializeObject<ToAddress>(SalesDataForLabelPrinting.Address);
                            if (toAddress.stateOrProvince != null)
                            {
                                if ((toAddress.stateOrProvince.ToLower() == "puerto rico" || toAddress.stateOrProvince.ToLower() == "pr") && SalesDataForLabelPrinting.ShippingService.ToLower().Contains("usps"))
                                {
                                    toAddress.stateOrProvince = "PR";
                                    toAddress.countryCode = "US";
                                }
                            }
                            if (toAddress.stateOrProvince != null)
                            {
                                if ((toAddress.stateOrProvince.ToLower() == "puerto rico" || toAddress.stateOrProvince.ToLower() == "pr") && SalesDataForLabelPrinting.ShippingService.ToLower().Contains("ups"))
                                {
                                    toAddress.stateOrProvince = "PR";
                                    toAddress.countryCode = "PR";
                                    UPSPortoRico = true;
                                }
                            }
                            if (toAddress.countryCode.ToLower() == "pr" && SalesDataForLabelPrinting.ShippingService.ToLower().Contains("usps"))
                            {
                                toAddress.stateOrProvince = "PR";
                                toAddress.countryCode = "US";
                            }
                            if (toAddress.countryCode.ToLower() == "gu" && SalesDataForLabelPrinting.ShippingService.ToLower().Contains("usps"))
                            {
                                toAddress.stateOrProvince = "GU";
                                toAddress.countryCode = "US";
                            }
                            
                            if (SalesDataForLabelPrinting.ShippingService == "usps_first_class_mail")
                            {

                                if (Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageLength) > 22 || Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageWidth) > 18 || Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageDepth) > 15)
                                {
                                    List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageLength),
                                                Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageWidth),
                                                Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageDepth)
                                            };
                                    SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                    SalesDataForLabelPrinting.SkuPackageLength = SortedListForGirth[0].ToString();
                                    SalesDataForLabelPrinting.SkuPackageWidth = SortedListForGirth[1].ToString();
                                    SalesDataForLabelPrinting.SkuPackageDepth = SortedListForGirth[2].ToString();


                                }

                            }
                            Shipment shipment = new Shipment
                            {
                                service_code = SalesDataForLabelPrinting.ShippingService,
                                packageType = PackageInfo,
                                ship_to = new ShipTo
                                {
                                    name = SalesDataForLabelPrinting.BuyerFullName,
                                    address_line1 = toAddress.addressLine1,
                                    address_line2 = toAddress.addressLine2,
                                    city_locality = toAddress.city,
                                    state_province = toAddress.stateOrProvince,
                                    postal_code = toAddress.postalCode,
                                    country_code = toAddress.countryCode,
                                    address_residential_indicator = "yes",
                                    PhoneNo = SalesDataForLabelPrinting.PhoneNo
                                },
                                ship_from = new ShipFrom
                                {
                                    name = fromAddress.name,
                                    company_name = fromAddress.company_name,
                                    phone = fromAddress.phone,
                                    address_line1 = fromAddress.addressLine1,
                                    city_locality = fromAddress.city,
                                    state_province = fromAddress.state_province,
                                    postal_code = fromAddress.postal_code,
                                    country_code = fromAddress.country_code,
                                    address_residential_indicator = "no"
                                },
                                Price = SalesDataForLabelPrinting.SalePrice,
                                Quantity = SalesDataForLabelPrinting.Quantity,
                                packages = new List<Package>
                                {
                                    new Package
                                    {
                                        weight = new Weight()
                                        {
                                            value = Convert.ToDouble(RateValue),
                                            unit = "ounce"
                                        },
                                        dimensions = new Dimensions()
                                        {
                                            height = Convert.ToInt32(Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageDepth)),
                                            width = Convert.ToInt32(Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageWidth)),
                                            length = Convert.ToInt32(Convert.ToDouble(SalesDataForLabelPrinting.SkuPackageLength)),
                                            unit = "inch"
                                        }
                                    }
                                }
                            };
                            if (shipment.ship_to.PhoneNo == null)
                            {
                                shipment.ship_to.PhoneNo = shipment.ship_from.phone;
                            }
                            var BuyLabelResponse = shipEngineAPI.ShipEngineBuyLabel(shipment, UPSPortoRico);
                            if (BuyLabelResponse != null && BuyLabelResponse.shipment_cost != null)
                            {
                                var basePath = FolderName + "/" + SalesDataForLabelPrinting.OrderId + ".pdf";
                                string webRootPath = getSouceFolder + "/" + SalesDataForLabelPrinting.OrderId + ".pdf";

                                using (WebClient webClient = new WebClient())
                                {
                                    byte[] data = webClient.DownloadData(BuyLabelResponse.label_download.pdf);
                                    System.IO.File.WriteAllBytes(webRootPath, data);
                                }

                                var SalesOrderDetails = _context.SalesOrderDetails.Where(x => x.Id == SalesDataForLabelPrinting.Id).FirstOrDefault();
                                if (SalesOrderDetails != null)
                                {
                                    SalesOrderDetails.TrackingId = BuyLabelResponse.tracking_number;
                                    SalesOrderDetails.LabelId = BuyLabelResponse.label_id;
                                    SalesOrderDetails.LabelURL = basePath;
                                    SalesOrderDetails.LabelAmount = BuyLabelResponse.shipment_cost.amount;
                                }
                                _context.SaveChanges();
                                AppNotifications appNote = new AppNotifications
                                {
                                    Date = Convert.ToString(DateTime.Now),
                                    Action = "Label buy successfully",
                                    TransactionId = TransactionId,
                                    IsSuccess = true,
                                    OrderId = SalesDataForLabelPrinting.OrderId,
                                    Description = "Label buy against Order No " + SalesDataForLabelPrinting.OrderId
                                };
                                _context.AppNotifications.Add(appNote);
                                _context.SaveChanges();
                                SuccessCount++;
                                SuccessOrderId += SalesDataForLabelPrinting.OrderId + ",";
                            }
                            else
                            {
                                var GetData = _context.SalesOrderDetails.Where(x => x.Id == SalesDataForLabelPrinting.Id).FirstOrDefault();
                                GetData.ErrorDescription = BuyLabelResponse.ErrorMessage;
                                _context.SaveChanges();
                                AppNotifications appNote = new AppNotifications
                                {
                                    Date = Convert.ToString(DateTime.Now),
                                    Action = "Error",
                                    TransactionId = TransactionId,
                                    IsSuccess = false,
                                    OrderId = SalesDataForLabelPrinting.OrderId,
                                    Description = BuyLabelResponse.ErrorMessage
                                };
                                _context.AppNotifications.Add(appNote);
                                _context.SaveChanges();
                                FailureCount++;
                                FailureOrderId += SalesDataForLabelPrinting.OrderId + ",";

                            }
                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / SalesDataForLabelPrinting_Result.Count() * 100);
                            _HubContext.Clients.All.SendAsync("BuyShippingLabel", TotalPercentage);
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    if (SuccessCount > 0)
                    {
                        Notifications notifications = new Notifications
                        {
                            Detail = SuccessCount + " Order(s) Label buy successfully ",
                            IsSeen = false,
                            status = "Success",
                            IterationId = 0,
                            NotificationDate = DateTime.Now,
                            TransactionId = TransactionId.ToString()

                        };
                        _context.Notifications.Add(notifications);
                        _context.SaveChanges();
                    }
                    if (FailureCount > 0)
                    {
                        Notifications notifications = new Notifications
                        {
                            Detail = FailureCount + " Order Label buy failed due to error.",
                            IsSeen = false,
                            status = "Failed",
                            IterationId = 0,
                            TransactionId = TransactionId.ToString(),
                            NotificationDate = DateTime.Now
                        };
                        _context.Notifications.Add(notifications);
                        _context.SaveChanges();
                    }
                    //string DownloadingPath = "/Shipment/DownloadLabelsZip?Path=" + getSouceFolder + "";
                    _HubContext.Clients.All.SendAsync("BuyShippingLabelCompleted", 100);
                    var CNCounter = _context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = _context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    _context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);

                }
                catch (Exception ex)
                {

                }

            });
        }

        public IActionResult DownloadLabelsZip()
        {
            try
            {
                var FolderName = "/Shipping-labels/";
                string FolderPath = _webHostEnvironment.WebRootPath + FolderName;

                DirectoryInfo dinfo = new DirectoryInfo(FolderPath);
                var Path = "";
                DirectoryInfo latestdir = dinfo.GetDirectories().OrderByDescending(f => f.CreationTime).FirstOrDefault();
                if (latestdir != null)

                {

                    //latestdir is the Directory created last

                    Path = latestdir.FullName;

                }
                string zipName = "";
                using ZipFile zip = new ZipFile();
                zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                string webRootPath1 = Path;
                var getSouceFolder = Directory.CreateDirectory(webRootPath1);
                zip.AddDirectory(webRootPath1);
                zipName = string.Format("Shipping-labels.zip", DateTime.Now.ToString("MM-dd-yyyy hh/mm/ss"));
                using MemoryStream memoryStream = new MemoryStream();
                zip.Save(memoryStream);
                return File(memoryStream.ToArray(), "application/zip", zipName);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IActionResult PrintLabelView()
        {
            return View();
        }
        public PartialViewResult GetOrdersForPrinting(int? Status = 1, string ShipmentCategory = "Both", string StartDate = null, string EndDate = null)
        {
            APIName += "GetOrdersForPrinting";
            List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
            SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
            bool RecordCombined = false;
            double Girth = 0;
            string OrderIdToView = "";
            try
            {
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, true, Status }).ToList();
                if (StartDate != null && Status == 5)
                {
                    var sDAte = Convert.ToDateTime(StartDate).Date;
                    var EDate = Convert.ToDateTime(EndDate).Date;
                    SalesDataForLabelPrinting_Result = SalesDataForLabelPrinting_Result.Where(x => Convert.ToDateTime(x.TrackingUploadDate).Date >= Convert.ToDateTime(StartDate).Date && Convert.ToDateTime(x.TrackingUploadDate).Date <= Convert.ToDateTime(EndDate).Date).ToList();
                }
                //var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address }).ToList();
                var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                var SalesDataForLabelPrintingToCombine = SalesDataForLabelPrinting_Result.Where(x => x.IsCombined == true).ToList();
                if (SalesDataForLabelPrintingToCombine.Count > 0)
                {
                    SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrintingToCombine.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                    foreach (var address in SalesDataForLabelPrinting_ResultGroupBy)
                    {
                        try
                        {
                            Girth = 0;
                            string Service = "";
                            List<ItemData> ItemDataList = new List<ItemData>();
                            var AddressList = SalesDataForLabelPrinting_Result.Where(x => x.UserId == address.Key.UserId && x.Address == address.Key.Address).ToList();
                            if (AddressList.Count > 0)
                            {
                                bool ErrorStatus = false;

                                if (AddressList[0].PackingInfo != null)
                                {
                                    //Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                    var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(AddressList[0].PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                                    AddressList[0].SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                                    AddressList[0].SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                                    AddressList[0].SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                                    AddressList[0].ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                                    AddressList[0].SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                                    AddressList[0].SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;
                                    AddressList[0].SkuPackageType = ShippingPackingInfoUpdated.PackageType;
                                    Service = ShippingPackingInfoUpdated.ServiceCode;
                                }
                                else
                                {
                                    Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                }
                                if (AddressList[0].ShippingService == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "16")
                                {
                                    AddressList[0].SkuWeightMinor = "15.99";
                                }
                                else if (AddressList[0].ShippingService == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "0" && AddressList[0].SkuWeightMajor == "1")
                                {
                                    AddressList[0].SkuWeightMinor = "15.99";
                                    AddressList[0].SkuWeightMajor = "0";
                                }

                                var AddressObj = JsonConvert.DeserializeObject<ToAddress>(AddressList[0].Address);

                                double Weight = Convert.ToDouble(AddressList[0].SkuWeightMajor) + (Convert.ToDouble(AddressList[0].SkuWeightMinor) * 0.0625);

                                var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                                Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(AddressList[0].SkuPackageDepth), Convert.ToDouble(AddressList[0].SkuPackageWidth), Convert.ToDouble(AddressList[0].SkuPackageLength));
                                if (ShippingServicesLimitation != null && AddressList[0].ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                                {
                                    AddressList[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                                }
                                if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                                {
                                    ErrorStatus = true;
                                }

                                OrderIdToView = "";
                                var DistinctOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                foreach (var OrderId in DistinctOrderId)
                                {
                                    OrderIdToView += OrderId + ",";
                                }
                                foreach (var item in AddressList)
                                {
                                    if (AddressList.Count > 1)
                                    {
                                        RecordCombined = true;
                                    }
                                    else
                                    {
                                        RecordCombined = false;
                                    }

                                }

                                if (DistinctOrderId.Count == 1)
                                {
                                    var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                    foreach (var DataItem in ItemData)
                                    {
                                        var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                        ItemData itemData = new ItemData();

                                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                        if (imagesArray != null && imagesArray.Count > 0)
                                        {
                                            Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        }

                                        itemData.Images = Result[0].Images;
                                        itemData.ProductTitle = Result[0].ItemTitle;
                                        //itemData.SalePrice = Result[0].SalePrice.ToString();
                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                        itemData.SalePrice = TotalPrice.ToString();
                                        itemData.SKU = Result[0].SKU;
                                        itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();

                                        ItemDataList.Add(itemData);

                                    }
                                }
                                else
                                {
                                    var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                    foreach (var DataItem in ItemData)
                                    {
                                        var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                        ItemData itemData = new ItemData();
                                        //if (DistinctOrderId.Count > 1)
                                        //{
                                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                        if (imagesArray != null && imagesArray.Count > 0)
                                        {
                                            Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        }
                                        // {
                                        itemData.Images = Result[0].Images;
                                        itemData.ProductTitle = Result[0].ItemTitle;
                                        //itemData.SalePrice = Result[0].SalePrice.ToString();

                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                        itemData.SalePrice = TotalPrice.ToString();
                                        itemData.SKU = Result[0].SKU;
                                        itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();
                                        //}
                                        // }

                                        ItemDataList.Add(itemData);

                                    }
                                    //foreach (var item in AddressList)
                                    //{
                                    //    if (AddressList.Count > 1)
                                    //    {
                                    //        item.IsCombined = true;
                                    //        RecordCombined = true;
                                    //        var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id && x.LabelURL == null).FirstOrDefault();
                                    //        if (salesOrdersToCombine != null)
                                    //        {
                                    //            salesOrdersToCombine.IsCombined = true;
                                    //            //salesOrdersToCombine.PackingInfo = null;
                                    //            //salesOrdersToCombine.LabelAmount = null;
                                    //            //salesOrdersToCombine.EstimatedDeliveryDate = null;
                                    //            salesOrdersToCombine.CarrierID = null;
                                    //            salesOrdersToCombine.ShipmentID = null;
                                    //            dbContext.SaveChanges();
                                    //        }

                                    //    }
                                    //    else
                                    //    {
                                    //        RecordCombined = false;
                                    //    }
                                    //    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                    //    if (imagesArray != null && imagesArray.Count > 0)
                                    //    {
                                    //        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                    //    }
                                    //    ItemData itemData = new ItemData
                                    //    {
                                    //        Images = item.Images,
                                    //        ProductTitle = item.ItemTitle,
                                    //        SalePrice = item.SalePrice.ToString(),
                                    //        Quantity = item.Quantity.ToString(),
                                    //        SKU = item.SKU
                                    //    };
                                    //    ItemDataList.Add(itemData);

                                    //}
                                    //var UniqueOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                }
                                salesDataForLabel = new SalesDataForLabelPrinting
                                {
                                    Id = AddressList[0].Id,
                                    SalesRecordNumber = AddressList[0].SalesRecordNumber,
                                    UserId = AddressList[0].UserId,
                                    BuyerFullName = AddressList[0].BuyerFullName,
                                    ItemNumber = AddressList[0].ItemNumber,
                                    ItemTitle = AddressList[0].ItemTitle,
                                    SKU = AddressList[0].SKU,
                                    UPC = AddressList[0].UPC,
                                    IsShipped = AddressList[0].IsShipped,
                                    Quantity = AddressList[0].Quantity,
                                    SalePrice = AddressList[0].SalePrice,
                                    ShippingAndHandling = AddressList[0].ShippingAndHandling,
                                    US_TaX = AddressList[0].US_TaX,
                                    TotalPrice = AddressList[0].TotalPrice,
                                    PaymentMethod = AddressList[0].PaymentMethod,
                                    SaleDate = AddressList[0].SaleDate,
                                    PaidOnDate = AddressList[0].PaidOnDate,
                                    ShippedOnDate = AddressList[0].ShippedOnDate,
                                    ShippedOnDateString = AddressList[0].ShippedOnDateString,
                                    SaleDateConverted = AddressList[0].SaleDateConverted,
                                    Condition = AddressList[0].Condition,
                                    Location = AddressList[0].Location,
                                    IsProcessed = AddressList[0].IsProcessed,
                                    AddedDateTime = AddressList[0].AddedDateTime,
                                    IsMissing = AddressList[0].IsMissing,
                                    NotFoundInInventory = AddressList[0].NotFoundInInventory,
                                    EbaySalesId = AddressList[0].EbaySalesId,
                                    Address = AddressList[0].Address,
                                    IslabelPrint = AddressList[0].IslabelPrint,
                                    ShippingService = AddressList[0].ShippingService,
                                    LabelURL = AddressList[0].LabelURL,
                                    PackingInfo = AddressList[0].PackingInfo,
                                    TrackingId = AddressList[0].TrackingId,
                                    LabelId = AddressList[0].LabelId,
                                    ShippingCost = AddressList[0].ShippingCost,
                                    LabelAmount = AddressList[0].LabelAmount,
                                    EstimatedDeliveryDate = AddressList[0].EstimatedDeliveryDate,
                                    ShipmentID = AddressList[0].ShipmentID,
                                    CarrierID = AddressList[0].CarrierID,
                                    IsScanLabel = AddressList[0].IsScanLabel,
                                    IsCombined = AddressList[0].IsCombined,
                                    IsManifestPrint = AddressList[0].IsManifestPrint,
                                    StoreName = AddressList[0].StoreName,
                                    SkuPackageDepth = AddressList[0].SkuPackageDepth,
                                    SkuPackageLength = AddressList[0].SkuPackageLength,
                                    SkuPackageType = AddressList[0].SkuPackageType,
                                    SkuPackageWidth = AddressList[0].SkuPackageWidth,
                                    SkuShippingProfile = AddressList[0].SkuShippingProfile,
                                    SkuTitle = AddressList[0].SkuTitle,
                                    SkuWeightMajor = AddressList[0].SkuWeightMajor,
                                    SkuWeightMinor = AddressList[0].SkuWeightMinor,
                                    SkuWeightUnit = AddressList[0].SkuWeightUnit,
                                    Images = AddressList[0].Images,
                                    OrderId = AddressList[0].OrderId,
                                    AddressLine1 = AddressObj.addressLine1,
                                    AddressLine2 = AddressObj.addressLine2,
                                    City = AddressObj.city,
                                    postalCode = AddressObj.postalCode,
                                    StateOrProvince = AddressObj.stateOrProvince,
                                    CountryCode = AddressObj.countryCode,
                                    TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                    Girth = Girth,
                                    ErrorStatus = ErrorStatus,
                                    LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                    RecordCombined = RecordCombined,
                                    OrderIdToView = OrderIdToView.Remove(OrderIdToView.Length - 1),
                                    ItemDataList = new List<ItemData>()
                                };
                                if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                                {
                                    salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                    if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                    {
                                        List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                        SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                        salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                        salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                        salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                        if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                        {
                                            salesDataForLabel.ErrorStatus = true;
                                        }

                                    }
                                    if (DistinctOrderId.Count == 1 && salesDataForLabel.IsCombined == true)
                                    {
                                        salesDataForLabel.isMultipleOrder = true;
                                    }
                                    salesDataForLabel.ItemDataList = ItemDataList;

                                }
                                if (DistinctOrderId.Count == 1 && salesDataForLabel.IsCombined == true)
                                {
                                    salesDataForLabel.isMultipleOrder = true;
                                }
                                salesDataForLabel.ItemDataList = ItemDataList;
                                salesDataForLabelPrinting.Add(salesDataForLabel);
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }

                foreach (var item in SalesDataForLabelPrinting_Result.Where(x => x.IsCombined != true).ToList())
                {
                    OrderIdToView = "";
                    Girth = 0;
                    try
                    {
                        bool ErrorStatus = false;
                        var AddressObj = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                        string Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                        if (!string.IsNullOrEmpty(item.PackingInfo))
                        {
                            var PackingInfo = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(item.PackingInfo);
                            if (PackingInfo != null && PackingInfo.ServiceCode != null)
                            {
                                item.SkuPackageDepth = PackingInfo.SkuPackageDepth;
                                item.SkuPackageWidth = PackingInfo.SkuPackageWidth;
                                item.SkuPackageLength = PackingInfo.SkuPackageLength;
                                item.ShippingService = PackingInfo.ServiceCode;
                                item.SkuWeightMajor = PackingInfo.SkuWeightMajor;
                                item.SkuWeightMinor = PackingInfo.SkuWeightMinor;
                                Service = PackingInfo.ServiceCode;
                            }
                        }
                        double Weight = Convert.ToDouble(item.SkuWeightMajor) + (Convert.ToDouble(item.SkuWeightMinor) * 0.0625);

                        var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                        Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(item.SkuPackageDepth), Convert.ToDouble(item.SkuPackageWidth), Convert.ToDouble(item.SkuPackageLength));
                        if (ShippingServicesLimitation != null && item.ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                        {
                            item.ShippingService = ShippingServicesLimitation.ServiceCode;
                        }
                        if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                        {
                            ErrorStatus = true;
                        }
                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                        if (imagesArray != null && imagesArray.Count > 0)
                        {
                            item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                        }
                        ItemData itemData = new ItemData
                        {
                            Images = item.Images,
                            ProductTitle = item.ItemTitle,
                            SalePrice = item.SalePrice.ToString(),
                            Quantity = item.Quantity.ToString(),
                            SKU = item.SKU
                        };

                        LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";
                        OrderIdToView = item.OrderId;
                        salesDataForLabel = new SalesDataForLabelPrinting
                        {
                            Id = item.Id,
                            SalesRecordNumber = item.SalesRecordNumber,
                            UserId = item.UserId,
                            BuyerFullName = item.BuyerFullName,
                            ItemNumber = item.ItemNumber,
                            ItemTitle = item.ItemTitle,
                            SKU = item.SKU,
                            UPC = item.UPC,
                            Quantity = item.Quantity,
                            IsShipped = item.IsShipped,
                            SalePrice = item.SalePrice,
                            ShippingAndHandling = item.ShippingAndHandling,
                            US_TaX = item.US_TaX,
                            TotalPrice = item.TotalPrice,
                            PaymentMethod = item.PaymentMethod,
                            SaleDate = item.SaleDate,
                            PaidOnDate = item.PaidOnDate,
                            ShippedOnDate = item.ShippedOnDate,
                            ShippedOnDateString = item.ShippedOnDateString,
                            SaleDateConverted = item.SaleDateConverted,
                            Condition = item.Condition,
                            Location = item.Location,
                            IsProcessed = item.IsProcessed,
                            AddedDateTime = item.AddedDateTime,
                            IsMissing = item.IsMissing,
                            NotFoundInInventory = item.NotFoundInInventory,
                            EbaySalesId = item.EbaySalesId,
                            Address = item.Address,
                            IslabelPrint = item.IslabelPrint,
                            ShippingService = item.ShippingService,
                            LabelURL = item.LabelURL,
                            PackingInfo = item.PackingInfo,
                            TrackingId = item.TrackingId,
                            LabelId = item.LabelId,
                            ShippingCost = item.ShippingCost,
                            LabelAmount = item.LabelAmount,
                            EstimatedDeliveryDate = item.EstimatedDeliveryDate,
                            ShipmentID = item.ShipmentID,
                            CarrierID = item.CarrierID,
                            IsScanLabel = item.IsScanLabel,
                            IsCombined = item.IsCombined,
                            IsManifestPrint = item.IsManifestPrint,
                            StoreName = item.StoreName,
                            SkuPackageDepth = item.SkuPackageDepth,
                            SkuPackageLength = item.SkuPackageLength,
                            SkuPackageType = item.SkuPackageType,
                            SkuPackageWidth = item.SkuPackageWidth,
                            SkuShippingProfile = item.SkuShippingProfile,
                            SkuTitle = item.SkuTitle,
                            SkuWeightMajor = item.SkuWeightMajor,
                            SkuWeightMinor = item.SkuWeightMinor,
                            SkuWeightUnit = item.SkuWeightUnit,
                            Images = item.Images,
                            OrderId = item.OrderId,
                            AddressLine1 = AddressObj.addressLine1,
                            AddressLine2 = AddressObj.addressLine2,
                            City = AddressObj.city,
                            postalCode = AddressObj.postalCode,
                            StateOrProvince = AddressObj.stateOrProvince,
                            CountryCode = AddressObj.countryCode,
                            TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                            Girth = Girth,
                            ErrorStatus = ErrorStatus,
                            LimitMessage = LimitMessage,
                            RecordCombined = RecordCombined,
                            OrderIdToView = OrderIdToView,
                            ItemDataList = new List<ItemData>
                            {
                                itemData
                            }
                        };
                        if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                        {
                            salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                            if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                            {
                                List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                {
                                    salesDataForLabel.ErrorStatus = true;
                                }

                            }
                        }
                        salesDataForLabelPrinting.Add(salesDataForLabel);
                    }
                    catch (Exception ex)
                    {

                    }
                }
                salesDataForLabelPrinting = salesDataForLabelPrinting.OrderBy(x => x.LabelURL).ToList();
                if (ShipmentCategory == "Combined")
                {
                    salesDataForLabelPrinting = salesDataForLabelPrinting.Where(x => x.IsCombined == true).ToList();
                }
                else if (ShipmentCategory == "Individual")
                {
                    salesDataForLabelPrinting = salesDataForLabelPrinting.Where(x => x.IsCombined != true).ToList();
                }

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            return PartialView("_GetOrdersForPrinting", salesDataForLabelPrinting);
        }

        public PartialViewResult GetOrdersForPrintingOld()
        {
            APIName += "GetOrdersForPrinting";
            List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
            SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
            bool RecordCombined = false;
            string OrderIdToView = "";
            try
            {
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrinting_PrintScrene @p0, @p1, @p2", parameters: new object[] { null, null, null }).ToList();
                var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address }).ToList();
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                int CombineCount = 0;
                double Girth = 0;
                foreach (var address in SalesDataForLabelPrinting_ResultGroupBy)
                {
                    try
                    {
                        List<ItemData> ItemDataList = new List<ItemData>();
                        var AddressList = SalesDataForLabelPrinting_Result.Where(x => x.UserId == address.Key.UserId && x.Address == address.Key.Address).ToList();
                        if (AddressList.Count > 0)
                        {
                            bool ErrorStatus = false;
                            var AddressObj = JsonConvert.DeserializeObject<ToAddress>(AddressList[0].Address);
                            double Weight = Convert.ToDouble(AddressList[0].SkuWeightMajor) + (Convert.ToDouble(AddressList[0].SkuWeightMinor) * 0.0625);
                            string Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                            var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();

                            if (ShippingServicesLimitation != null)
                            {
                                AddressList[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                            }
                            Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(AddressList[0].SkuPackageDepth), Convert.ToDouble(AddressList[0].SkuPackageWidth), Convert.ToDouble(AddressList[0].SkuPackageLength));
                            if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                            {
                                ErrorStatus = true;
                            }
                            OrderIdToView = "";
                            foreach (var item in AddressList)
                            {
                                if (AddressList.Count > 1)
                                {
                                    item.IsCombined = true;
                                    RecordCombined = true;
                                    var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                    salesOrdersToCombine.IsCombined = true;
                                    dbContext.SaveChanges();
                                }
                                else
                                {
                                    RecordCombined = false;
                                }
                                var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                if (imagesArray != null && imagesArray.Count > 0)
                                {
                                    item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                }
                                ItemData itemData = new ItemData
                                {
                                    Images = item.Images,
                                    ProductTitle = item.ItemTitle,
                                    SalePrice = item.SalePrice.ToString(),
                                    Quantity = item.Quantity.ToString(),
                                    SKU = item.SKU
                                };
                                ItemDataList.Add(itemData);

                            }
                            var DistinctOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();
                            foreach (var OrderId in DistinctOrderId)
                            {
                                OrderIdToView += OrderId + ",";
                            }
                            salesDataForLabel = new SalesDataForLabelPrinting
                            {
                                Id = AddressList[0].Id,
                                SalesRecordNumber = AddressList[0].SalesRecordNumber,
                                UserId = AddressList[0].UserId,
                                BuyerFullName = AddressList[0].BuyerFullName,
                                ItemNumber = AddressList[0].ItemNumber,
                                ItemTitle = AddressList[0].ItemTitle,
                                SKU = AddressList[0].SKU,
                                UPC = AddressList[0].UPC,
                                Quantity = AddressList[0].Quantity,
                                SalePrice = AddressList[0].SalePrice,
                                ShippingAndHandling = AddressList[0].ShippingAndHandling,
                                US_TaX = AddressList[0].US_TaX,
                                TotalPrice = AddressList[0].TotalPrice,
                                PaymentMethod = AddressList[0].PaymentMethod,
                                SaleDate = AddressList[0].SaleDate,
                                PaidOnDate = AddressList[0].PaidOnDate,
                                ShippedOnDate = AddressList[0].ShippedOnDate,
                                ShippedOnDateString = AddressList[0].ShippedOnDateString,
                                SaleDateConverted = AddressList[0].SaleDateConverted,
                                Condition = AddressList[0].Condition,
                                Location = AddressList[0].Location,
                                IsProcessed = AddressList[0].IsProcessed,
                                AddedDateTime = AddressList[0].AddedDateTime,
                                IsMissing = AddressList[0].IsMissing,
                                NotFoundInInventory = AddressList[0].NotFoundInInventory,
                                EbaySalesId = AddressList[0].EbaySalesId,
                                Address = AddressList[0].Address,
                                IslabelPrint = AddressList[0].IslabelPrint,
                                ShippingService = AddressList[0].ShippingService,
                                LabelURL = AddressList[0].LabelURL,
                                PackingInfo = AddressList[0].PackingInfo,
                                TrackingId = AddressList[0].TrackingId,
                                LabelId = AddressList[0].LabelId,
                                ShippingCost = AddressList[0].ShippingCost,
                                LabelAmount = AddressList[0].LabelAmount,
                                EstimatedDeliveryDate = AddressList[0].EstimatedDeliveryDate,
                                ShipmentID = AddressList[0].ShipmentID,
                                CarrierID = AddressList[0].CarrierID,
                                IsScanLabel = AddressList[0].IsScanLabel,
                                IsCombined = AddressList[0].IsCombined,
                                IsManifestPrint = AddressList[0].IsManifestPrint,
                                StoreName = AddressList[0].StoreName,
                                SkuPackageDepth = AddressList[0].SkuPackageDepth,
                                SkuPackageLength = AddressList[0].SkuPackageLength,
                                SkuPackageType = AddressList[0].SkuPackageType,
                                SkuPackageWidth = AddressList[0].SkuPackageWidth,
                                SkuShippingProfile = AddressList[0].SkuShippingProfile,
                                SkuTitle = AddressList[0].SkuTitle,
                                SkuWeightMajor = AddressList[0].SkuWeightMajor,
                                SkuWeightMinor = AddressList[0].SkuWeightMinor,
                                SkuWeightUnit = AddressList[0].SkuWeightUnit,
                                Images = AddressList[0].Images,
                                OrderId = AddressList[0].OrderId,
                                AddressLine1 = AddressObj.addressLine1,
                                AddressLine2 = AddressObj.addressLine2,
                                City = AddressObj.city,
                                StateOrProvince = AddressObj.stateOrProvince,
                                CountryCode = AddressObj.countryCode,
                                TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                Girth = Girth,
                                ErrorStatus = ErrorStatus,
                                LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                RecordCombined = RecordCombined,
                                OrderIdToView = OrderIdToView.Remove(OrderIdToView.Length - 1),
                                ItemDataList = new List<ItemData>()
                            };
                            salesDataForLabel.ItemDataList = ItemDataList;
                            salesDataForLabelPrinting.Add(salesDataForLabel);
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }

                salesDataForLabelPrinting = salesDataForLabelPrinting.OrderBy(x => x.LabelURL).ToList();
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            return PartialView("_GetOrdersForPrinting", salesDataForLabelPrinting);
        }

        [HttpGet]
        public object ValidateAddressesAndGetShippingRatesCombined(string SaleRecordNo, bool IsPackingUpdate = false)
        {
            APIName += "ValidateAddressesAndGetShippingRatesCombined";
            try
            {
                return shipmentHelper.ValidateAddressAndGetPrice(SaleRecordNo, null, dbContext, IsPackingUpdate);
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
                return new List<SalesDataForLabelPrinting>();
            }
        }
        [HttpPost]
        public object ShippingPackingInfoUpdateCombined(ShippingPackingInfoUpdated shippingPackingInfoUpdated, string ServiceCode, string OrderIds)
        {
            APIName += "ShippingPackingInfoUpdateCombined";
            if (shippingPackingInfoUpdated.PackageType == "" || shippingPackingInfoUpdated.PackageType == null)
            {
                shippingPackingInfoUpdated.PackageType = "package";
            }
            List<SalesDataForLabelPrinting> salesDataForLabelPrintings = new List<SalesDataForLabelPrinting>();
            try
            {
                if (shippingPackingInfoUpdated.ServiceCode == "usps_first_class_mail" && shippingPackingInfoUpdated.SkuWeightMinor == "16")
                {
                    shippingPackingInfoUpdated.SkuWeightMinor = "15.99";
                }
                else if (shippingPackingInfoUpdated.ServiceCode == "usps_first_class_mail" && shippingPackingInfoUpdated.SkuWeightMinor == "0" && shippingPackingInfoUpdated.SkuWeightMajor == "1")
                {
                    shippingPackingInfoUpdated.SkuWeightMinor = "15.99";
                    shippingPackingInfoUpdated.SkuWeightMajor = "0";
                }
                if (shippingPackingInfoUpdated.ServiceCode == "USPSPriorityMailPaddedFlatRateEnvelope")
                {
                    shippingPackingInfoUpdated.ServiceCode = "usps_priority_mail";
                    shippingPackingInfoUpdated.PackageType = "flat_rate_padded_envelope";
                    ServiceCode = "usps_priority_mail";
                }
                double Girth = 0;
                bool ErrorStatus = false;
                var salesDataForLabel = new SalesDataForLabelPrinting();
                var ShippingServicesLimitation = dbContext.Shipping_Services_Limitations.Where(x => x.ServiceCode == ServiceCode).FirstOrDefault();
                if (ShippingServicesLimitation != null)
                {
                    double Weight = Convert.ToDouble(shippingPackingInfoUpdated.SkuWeightMajor) * 16 + (Convert.ToDouble(shippingPackingInfoUpdated.SkuWeightMinor));
                    Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageDepth), Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageWidth), Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageLength));
                    var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                    var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                    if (Girth > maxLimitGirth || Weight >= maxLimit)
                    {
                        ErrorStatus = true;


                        LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";


                        salesDataForLabel = new SalesDataForLabelPrinting
                        {
                            ErrorStatus = ErrorStatus,
                            LimitMessage = LimitMessage,
                            OrderIdToView = OrderIds
                        };
                        if (shippingPackingInfoUpdated.ServiceCode == "usps_first_class_mail")
                        {
                            salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                        }
                        salesDataForLabelPrintings.Add(salesDataForLabel);
                    }
                    else
                    {
                        var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, null, null, null, 1 }).ToList();
                        var shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                        foreach (var salesDataForLabelPrinting in SalesDataForLabelPrinting_Result)
                        {
                            try
                            {
                                CreateShipmentRequestParent CreateShipmentRequestParentObj = new CreateShipmentRequestParent
                                {
                                    shipments = new List<CreateShipmentShipment>()
                                };

                                var ebaySales = dbContext.EbaySales.Where(x => x.OrderId == salesDataForLabelPrinting.OrderId).Select(x => x.Id).ToList();
                                var SalesOrderDetails = dbContext.SalesOrderDetails.Where(x => ebaySales.Contains((long)x.EbaySalesId)).ToList();
                                foreach (var SalesOrderDetail in SalesOrderDetails)
                                {
                                    SalesOrderDetail.PackingInfo = shippingPackingInfoUpdatedJson;
                                    SalesOrderDetail.CarrierID = null;
                                    SalesOrderDetail.ShipmentID = null;
                                }
                                dbContext.SaveChanges();

                                ItemData itemData = new ItemData
                                {
                                    Images = salesDataForLabelPrinting.Images,
                                    ProductTitle = salesDataForLabelPrinting.ItemTitle,
                                    SalePrice = salesDataForLabelPrinting.SalePrice.ToString(),
                                    Quantity = salesDataForLabelPrinting.Quantity.ToString(),
                                    SKU = salesDataForLabelPrinting.SKU
                                };
                                var AddressObj = JsonConvert.DeserializeObject<ToAddress>(salesDataForLabelPrinting.Address);
                                LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";
                                salesDataForLabel = new SalesDataForLabelPrinting
                                {
                                    Id = salesDataForLabelPrinting.Id,
                                    SalesRecordNumber = salesDataForLabelPrinting.SalesRecordNumber,
                                    UserId = salesDataForLabelPrinting.UserId,
                                    BuyerFullName = salesDataForLabelPrinting.BuyerFullName,
                                    ItemNumber = salesDataForLabelPrinting.ItemNumber,
                                    ItemTitle = salesDataForLabelPrinting.ItemTitle,
                                    SKU = salesDataForLabelPrinting.SKU,
                                    UPC = salesDataForLabelPrinting.UPC,
                                    Quantity = salesDataForLabelPrinting.Quantity,
                                    SalePrice = salesDataForLabelPrinting.SalePrice,
                                    ShippingAndHandling = salesDataForLabelPrinting.ShippingAndHandling,
                                    US_TaX = salesDataForLabelPrinting.US_TaX,
                                    TotalPrice = salesDataForLabelPrinting.TotalPrice,
                                    PaymentMethod = salesDataForLabelPrinting.PaymentMethod,
                                    SaleDate = salesDataForLabelPrinting.SaleDate,
                                    PaidOnDate = salesDataForLabelPrinting.PaidOnDate,
                                    ShippedOnDate = salesDataForLabelPrinting.ShippedOnDate,
                                    ShippedOnDateString = salesDataForLabelPrinting.ShippedOnDateString,
                                    SaleDateConverted = salesDataForLabelPrinting.SaleDateConverted,
                                    Condition = salesDataForLabelPrinting.Condition,
                                    Location = salesDataForLabelPrinting.Location,
                                    IsProcessed = salesDataForLabelPrinting.IsProcessed,
                                    AddedDateTime = salesDataForLabelPrinting.AddedDateTime,
                                    IsMissing = salesDataForLabelPrinting.IsMissing,
                                    NotFoundInInventory = salesDataForLabelPrinting.NotFoundInInventory,
                                    EbaySalesId = salesDataForLabelPrinting.EbaySalesId,
                                    Address = salesDataForLabelPrinting.Address,
                                    IslabelPrint = salesDataForLabelPrinting.IslabelPrint,
                                    ShippingService = shippingPackingInfoUpdated.ServiceCode,
                                    LabelURL = salesDataForLabelPrinting.LabelURL,
                                    PackingInfo = salesDataForLabelPrinting.PackingInfo,
                                    TrackingId = salesDataForLabelPrinting.TrackingId,
                                    LabelId = salesDataForLabelPrinting.LabelId,
                                    ShippingCost = salesDataForLabelPrinting.ShippingCost,
                                    LabelAmount = salesDataForLabelPrinting.LabelAmount,
                                    EstimatedDeliveryDate = salesDataForLabelPrinting.EstimatedDeliveryDate,
                                    ShipmentID = salesDataForLabelPrinting.ShipmentID,
                                    CarrierID = salesDataForLabelPrinting.CarrierID,
                                    IsScanLabel = salesDataForLabelPrinting.IsScanLabel,
                                    IsCombined = false,
                                    IsManifestPrint = salesDataForLabelPrinting.IsManifestPrint,
                                    StoreName = salesDataForLabelPrinting.StoreName,
                                    SkuPackageDepth = shippingPackingInfoUpdated.SkuPackageDepth,
                                    SkuPackageLength = shippingPackingInfoUpdated.SkuPackageLength,
                                    SkuPackageType = salesDataForLabelPrinting.SkuPackageType,
                                    SkuPackageWidth = shippingPackingInfoUpdated.SkuPackageWidth,
                                    SkuShippingProfile = salesDataForLabelPrinting.SkuShippingProfile,
                                    SkuTitle = salesDataForLabelPrinting.SkuTitle,
                                    SkuWeightMajor = shippingPackingInfoUpdated.SkuWeightMajor,
                                    SkuWeightMinor = shippingPackingInfoUpdated.SkuWeightMinor,
                                    SkuWeightUnit = salesDataForLabelPrinting.SkuWeightUnit,
                                    Images = salesDataForLabelPrinting.Images,
                                    OrderId = salesDataForLabelPrinting.OrderId,
                                    AddressLine1 = AddressObj.addressLine1,
                                    AddressLine2 = AddressObj.addressLine2,
                                    City = AddressObj.city,
                                    StateOrProvince = AddressObj.stateOrProvince,
                                    CountryCode = AddressObj.countryCode,
                                    TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                    Girth = Girth,
                                    ErrorStatus = ErrorStatus,
                                    LimitMessage = LimitMessage,
                                    RecordCombined = false,
                                    OrderIdToView = salesDataForLabelPrinting.OrderId,
                                    ItemDataList = new List<ItemData>
                                    {
                                        itemData
                                    }
                                };
                                var MetaData = dbContext.ShipmentMeta.Where(x => x.OrderId == salesDataForLabel.OrderId).ToList();
                                dbContext.ShipmentMeta.RemoveRange(MetaData);
                                dbContext.SaveChanges();
                                if (shippingPackingInfoUpdated.ServiceCode == "usps_first_class_mail")
                                {
                                    salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                    if (Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageLength) > 22 || Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageWidth) > 18 || Convert.ToDouble(shippingPackingInfoUpdated.SkuPackageDepth) > 15)
                                    {
                                        salesDataForLabel.ErrorStatus = true;
                                    }
                                }
                                salesDataForLabelPrintings.Add(salesDataForLabel);
                            }
                            catch (Exception ex)
                            {
                                ConstantHelpers.ApiLogs(APIName + "/SalesDataForLabelPrinting_Result", ex.Message, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            return salesDataForLabelPrintings;
        }
        [HttpPost]
        public string BuyLabelCombined(string OrderIds)
        {
            string ReturnPath = "";
            try
            {
                var FolderName = "/Shipping-labels/" + DateTime.Now.ToString("yyyy-MMM-dd-HH-mm-ss");
                string FolderPath = _webHostEnvironment.WebRootPath + FolderName;
                var getSouceFolder = Directory.CreateDirectory(FolderPath);
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext _context = new ApplicationDbContext(Conn);
                var SalesDataForLabelPrinting_Result = _context.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, null, null, null, 1 }).ToList();
               
                var BuyLable = SalesDataForLabelPrinting_Result.FirstOrDefault();
                if (BuyLable != null)
                {
                    var UPSPortoRico = false;
                    var PackageInfo = "";
                    if (BuyLable.ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                    {
                        PackageInfo = "flat_rate_padded_envelope";
                    }
                    else
                    {
                        PackageInfo = "package";
                    }
                    var PackingInfo = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(BuyLable.PackingInfo);
                    if (PackingInfo != null && PackingInfo.ServiceCode != null)
                    {
                        
                        BuyLable.SkuPackageDepth = PackingInfo.SkuPackageDepth;
                        BuyLable.SkuPackageWidth = PackingInfo.SkuPackageWidth;
                        BuyLable.SkuPackageLength = PackingInfo.SkuPackageLength;
                        BuyLable.ShippingService = PackingInfo.ServiceCode;
                        BuyLable.SkuWeightMajor = PackingInfo.SkuWeightMajor;
                        BuyLable.SkuWeightMinor = PackingInfo.SkuWeightMinor;
                        BuyLable.PackingInfo = PackingInfo.PackageType;
                        PackageInfo = PackingInfo.PackageType;
                        if (BuyLable.ShippingService == "usps_first_class_mail" && BuyLable.SkuWeightMinor == "16")
                        {
                            BuyLable.SkuWeightMinor = "15.99";
                        }
                        else if (BuyLable.ShippingService == "usps_first_class_mail" && BuyLable.SkuWeightMinor == "0" && BuyLable.SkuWeightMajor == "1")
                        {
                            BuyLable.SkuWeightMinor = "15.99";
                            BuyLable.SkuWeightMajor = "0";
                        }
                        var RateValue = (Convert.ToDouble(BuyLable.SkuWeightMajor) * 16) + Convert.ToDouble(BuyLable.SkuWeightMinor);

                        if (RateValue < 1)
                        {
                            RateValue = 1;
                        }
                        var toAddress = JsonConvert.DeserializeObject<ToAddress>(BuyLable.Address);
                        if (toAddress.stateOrProvince != null)
                        {
                            if ((toAddress.stateOrProvince.ToLower() == "puerto rico" || toAddress.stateOrProvince.ToLower() == "pr") && BuyLable.ShippingService.ToLower().Contains("usps"))
                            {
                                toAddress.stateOrProvince = "PR";
                                toAddress.countryCode = "US";
                            }
                        }
                        if (toAddress.stateOrProvince != null)
                        {
                            if ((toAddress.stateOrProvince.ToLower() == "puerto rico" || toAddress.stateOrProvince.ToLower() == "pr") && BuyLable.ShippingService.ToLower().Contains("ups"))
                            {
                                toAddress.stateOrProvince = "PR";
                                toAddress.countryCode = "PR";
                                UPSPortoRico = true;
                            }
                        }
                        Shipment shipment = new Shipment
                        {
                            service_code = BuyLable.ShippingService,
                            packageType = PackageInfo,
                            ship_to = new ShipTo
                            {
                                name = BuyLable.BuyerFullName,
                                address_line1 = toAddress.addressLine1,
                                address_line2 = toAddress.addressLine2,
                                city_locality = toAddress.city,
                                state_province = toAddress.stateOrProvince,
                                postal_code = toAddress.postalCode,
                                country_code = toAddress.countryCode,
                                address_residential_indicator = "yes",
                            },
                            ship_from = new ShipFrom
                            {
                                name = fromAddress.name,
                                company_name = fromAddress.company_name,
                                phone = fromAddress.phone,
                                address_line1 = fromAddress.addressLine1,
                                city_locality = fromAddress.city,
                                state_province = fromAddress.state_province,
                                postal_code = fromAddress.postal_code,
                                country_code = fromAddress.country_code,
                                address_residential_indicator = "no"
                            },
                            Price = BuyLable.SalePrice,
                            Quantity = BuyLable.Quantity,
                            packages = new List<Package>
                            {
                                new Package
                                {
                                    weight = new Weight()
                                    {
                                        value = Convert.ToDouble(RateValue),
                                        unit = "ounce"
                                    },
                                    dimensions = new Dimensions()
                                    {
                                        height = Convert.ToInt32(Convert.ToDouble(BuyLable.SkuPackageDepth)),
                                        width = Convert.ToInt32(Convert.ToDouble(BuyLable.SkuPackageWidth)),
                                        length = Convert.ToInt32(Convert.ToDouble(BuyLable.SkuPackageLength)),
                                        unit = "inch"
                                    }
                                }
                            }
                        };
                        if (shipment.ship_to.PhoneNo == null)
                        {
                            shipment.ship_to.PhoneNo = shipment.ship_from.phone;
                        }
                        var BuyLabelResponse = shipEngineAPI.ShipEngineBuyLabel(shipment, UPSPortoRico);
                        if (BuyLabelResponse != null && BuyLabelResponse.shipment_cost != null)
                        {
                            var basePath = FolderName + "/" + OrderIds + ".pdf";
                            string webRootPath = getSouceFolder + "/" + OrderIds + ".pdf";

                            using (WebClient webClient = new WebClient())
                            {
                                byte[] data = webClient.DownloadData(BuyLabelResponse.label_download.pdf);
                                System.IO.File.WriteAllBytes(webRootPath, data);
                            }
                            BuyLable.TrackingId = BuyLabelResponse.tracking_number;
                            BuyLable.LabelId = BuyLabelResponse.label_id;
                            BuyLable.LabelURL = basePath;
                            BuyLable.LabelAmount = BuyLabelResponse.shipment_cost.amount;
                            ReturnPath = basePath;
                        }
                    }
                }
                foreach (var SalesDataForLabelPrinting in SalesDataForLabelPrinting_Result)
                {
                    try
                    {
                        var SalesOrderDetails = _context.SalesOrderDetails.Where(x => x.Id == SalesDataForLabelPrinting.Id).FirstOrDefault();
                        if (SalesOrderDetails != null)
                        {
                            SalesOrderDetails.TrackingId = BuyLable.TrackingId;
                            SalesOrderDetails.LabelId = BuyLable.LabelId;
                            SalesOrderDetails.LabelURL = BuyLable.LabelURL;
                            SalesOrderDetails.LabelAmount = BuyLable.LabelAmount;
                            SalesOrderDetails.IsShipped = true;
                            SalesOrderDetails.IsComplete = false;

                        }
                        _context.SaveChanges();
                    }
                    catch (Exception ex)
                    {

                    }
                }
                string DownloadingPath = "/Shipment/DownloadLabelsZip?Path=" + getSouceFolder + "";
            }
            catch (Exception ex)
            {

            }
            return ReturnPath;
        }

        public object ScanSKUForPrintingSingleOrCombined(string SKU)
        {
            List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
            SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
            double Girth = 0;
            string OrderIdToView = "";
            try
            {
                if (SKU.All(char.IsDigit))
                {
                    ConstantHelpers constantHelpers = new ConstantHelpers();
                    SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                    var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                    var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, true, 1 }).ToList();
                    SalesDataForLabelPrinting_Result = SalesDataForLabelPrinting_Result.Where(x => x.IslabelPrint == false).OrderByDescending(x=>x.Id).ToList();
                    var SalesDataForLabelPrinting = SalesDataForLabelPrinting_Result.Where(x => x.IslabelPrint == false && x.SKU == SKU && x.IsCombined != true).OrderByDescending(x => x.Id).FirstOrDefault();
                    if (SalesDataForLabelPrinting != null)
                    {
                        salesDataForLabel = new SalesDataForLabelPrinting
                        {
                            IsScanLabel = true,
                            LabelURL = SalesDataForLabelPrinting.LabelURL,
                            BuyerFullName= SalesDataForLabelPrinting.BuyerFullName

                        };
                        var SalesOrderDetail = dbContext.SalesOrderDetails.Where(x => x.Id == SalesDataForLabelPrinting.Id).FirstOrDefault();
                        SalesOrderDetail.IslabelPrint = true;
                        SalesOrderDetail.IsShipped = true;
                        SalesOrderDetail.IsComplete = false;
                        dbContext.SaveChanges();
                    }
                    else
                    {
                        var CombinedLabelToBuy = SalesDataForLabelPrinting_Result.Where(x => x.IsCombined == true && string.IsNullOrEmpty(x.LabelURL)).ToList();
                        if (CombinedLabelToBuy.Any(x => x.SKU == SKU))
                        {
                            var CombinedLabelToBuyGroupBy = CombinedLabelToBuy.GroupBy(x => new { x.UserId, x.Address }).ToList();
                            foreach (var item in CombinedLabelToBuyGroupBy)
                            {
                                if (item.Any(x => x.SKU == SKU))
                                {
                                    Girth = 0;
                                    List<ItemData> ItemDataList = new List<ItemData>();
                                    var AddressList = SalesDataForLabelPrinting_Result.Where(x => x.UserId == item.Key.UserId && x.Address == item.Key.Address).ToList();
                                    if (AddressList.Count > 0)
                                    {
                                        bool ErrorStatus = false;
                                        var AddressObj = JsonConvert.DeserializeObject<ToAddress>(AddressList[0].Address);
                                        double Weight = Convert.ToDouble(AddressList[0].SkuWeightMajor) + (Convert.ToDouble(AddressList[0].SkuWeightMinor) * 0.0625);
                                        string Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                        var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();

                                        if (ShippingServicesLimitation != null && AddressList[0].ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                                        {
                                            AddressList[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                                        }
                                        Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(AddressList[0].SkuPackageDepth), Convert.ToDouble(AddressList[0].SkuPackageWidth), Convert.ToDouble(AddressList[0].SkuPackageLength));
                                        if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                                        {
                                            ErrorStatus = true;
                                        }
                                        OrderIdToView = "";
                                        foreach (var items in AddressList)
                                        {
                                            if (AddressList.Count > 1)
                                            {
                                                var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == items.Id).FirstOrDefault();
                                                salesOrdersToCombine.IsCombined = true;
                                                //salesOrdersToCombine.PackingInfo = null;
                                                dbContext.SaveChanges();
                                            }
                                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(items.Images);
                                            if (imagesArray != null && imagesArray.Count > 0)
                                            {
                                                items.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                            }
                                            ItemData itemData = new ItemData
                                            {
                                                Images = items.Images,
                                                ProductTitle = items.ItemTitle,
                                                SalePrice = String.Format("{0:.##}", items.SalePrice.ToString()),
                                                Quantity = items.Quantity.ToString(),
                                                SKU = items.SKU
                                            };
                                            ItemDataList.Add(itemData);
                                        }
                                        var DistinctOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();
                                        foreach (var OrderId in DistinctOrderId)
                                        {
                                            OrderIdToView += OrderId + ",";
                                        }
                                        salesDataForLabel = new SalesDataForLabelPrinting
                                        {
                                            Id = AddressList[0].Id,
                                            SalesRecordNumber = AddressList[0].SalesRecordNumber,
                                            UserId = AddressList[0].UserId,
                                            BuyerFullName = AddressList[0].BuyerFullName,
                                            ItemNumber = AddressList[0].ItemNumber,
                                            ItemTitle = AddressList[0].ItemTitle,
                                            SKU = AddressList[0].SKU,
                                            UPC = AddressList[0].UPC,
                                            Quantity = AddressList[0].Quantity,
                                            SalePrice = AddressList[0].SalePrice,
                                            ShippingAndHandling = AddressList[0].ShippingAndHandling,
                                            US_TaX = AddressList[0].US_TaX,
                                            TotalPrice = AddressList[0].TotalPrice,
                                            PaymentMethod = AddressList[0].PaymentMethod,
                                            SaleDate = AddressList[0].SaleDate,
                                            PaidOnDate = AddressList[0].PaidOnDate,
                                            ShippedOnDate = AddressList[0].ShippedOnDate,
                                            ShippedOnDateString = AddressList[0].ShippedOnDateString,
                                            SaleDateConverted = AddressList[0].SaleDateConverted,
                                            Condition = AddressList[0].Condition,
                                            Location = AddressList[0].Location,
                                            IsProcessed = AddressList[0].IsProcessed,
                                            AddedDateTime = AddressList[0].AddedDateTime,
                                            IsMissing = AddressList[0].IsMissing,
                                            NotFoundInInventory = AddressList[0].NotFoundInInventory,
                                            EbaySalesId = AddressList[0].EbaySalesId,
                                            Address = AddressList[0].Address,
                                            IslabelPrint = AddressList[0].IslabelPrint,
                                            ShippingService = AddressList[0].ShippingService,
                                            LabelURL = AddressList[0].LabelURL,
                                            PackingInfo = AddressList[0].PackingInfo,
                                            TrackingId = AddressList[0].TrackingId,
                                            LabelId = AddressList[0].LabelId,
                                            ShippingCost = AddressList[0].ShippingCost,
                                            LabelAmount = AddressList[0].LabelAmount,
                                            EstimatedDeliveryDate = AddressList[0].EstimatedDeliveryDate,
                                            ShipmentID = AddressList[0].ShipmentID,
                                            CarrierID = AddressList[0].CarrierID,
                                            IsScanLabel = AddressList[0].IsScanLabel,
                                            IsCombined = AddressList[0].IsCombined,
                                            IsManifestPrint = AddressList[0].IsManifestPrint,
                                            StoreName = AddressList[0].StoreName,
                                            SkuPackageDepth = AddressList[0].SkuPackageDepth,
                                            SkuPackageLength = AddressList[0].SkuPackageLength,
                                            SkuPackageType = AddressList[0].SkuPackageType,
                                            SkuPackageWidth = AddressList[0].SkuPackageWidth,
                                            SkuShippingProfile = AddressList[0].SkuShippingProfile,
                                            SkuTitle = AddressList[0].SkuTitle,
                                            SkuWeightMajor = Convert.ToString(AddressList.Select(x => Convert.ToDecimal(x.SkuWeightMajor)).Sum()),
                                            SkuWeightMinor = Convert.ToString(AddressList.Select(x => Convert.ToDecimal(x.SkuWeightMinor)).Sum()),
                                            SkuWeightUnit = AddressList[0].SkuWeightUnit,
                                            Images = AddressList[0].Images,
                                            OrderId = AddressList[0].OrderId,
                                            AddressLine1 = AddressObj.addressLine1,
                                            AddressLine2 = AddressObj.addressLine2,
                                            City = AddressObj.city,
                                            postalCode = AddressObj.postalCode,
                                            StateOrProvince = AddressObj.stateOrProvince,
                                            CountryCode = AddressObj.countryCode,
                                            TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                            Girth = Girth,
                                            ErrorStatus = ErrorStatus,
                                            LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                            OrderIdToView = OrderIdToView.Remove(OrderIdToView.Length - 1),
                                            ItemDataList = new List<ItemData>()
                                        };
                                        var CheckLength = salesDataForLabel.OrderIdToView.Split(",");
                                        if (CheckLength.Length > 1)
                                        {
                                            salesDataForLabel.isMultipleOrder = false;
                                        }
                                        else
                                        {
                                            salesDataForLabel.isMultipleOrder = true;
                                        }
                                        var WM = AddressList.Select(x => Convert.ToDecimal(x.SkuWeightMinor)).Sum();
                                        if (WM > 16)
                                        {
                                            WM = WM / 16;
                                            WM = Math.Round(Convert.ToDecimal(WM), 1);
                                            var VMArray = Convert.ToString(WM).Split(".");
                                            salesDataForLabel.SkuWeightMajor = VMArray[0];
                                            var weight = "." + VMArray[1];
                                            int LResult = Convert.ToInt32(Convert.ToDecimal(weight) * 16);
                                            //int LResult =Convert.ToInt32(salesDataForLabel.SkuWeightMinor);
                                            salesDataForLabel.SkuWeightMinor = Convert.ToString(LResult);
                                        }
                                        if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                                        {
                                            salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                            if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                            {
                                                List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                                SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                                salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                                salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                                salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                                if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                                {
                                                    salesDataForLabel.ErrorStatus = true;
                                                }

                                            }
                                        }

                                        salesDataForLabel.ItemDataList = ItemDataList;

                                        return PartialView("_ScanSKUForPrintingSingleOrCombined", salesDataForLabel);
                                    }
                                }
                            }

                        }
                        else
                        {
                            var Result = dbContext.SalesOrderDetails.Where(x => x.IsShipped == true && x.IsCancel == false).ToList();
                            if (Result != null && Result.Count > 0)
                            {
                                var indudialCheck = Result.Where(x => x.SKU == SKU && x.IslabelPrint == true).ToList();
                                if (indudialCheck != null && indudialCheck.Count > 0)
                                {
                                    salesDataForLabel = new SalesDataForLabelPrinting
                                    {
                                        IsScanLabel = false
                                    };
                                }
                                else
                                {
                                    return false;
                                }
                            }


                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return salesDataForLabel;
        }

        public IActionResult MultiShipmentBaseOnSKUSearch(string SKU)
        {
            try
            {
                var HostPath = _webHostEnvironment.WebRootPath;
                //var SKUDatalist = new List<ShippingOrderLableSKU>();
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("Sp_Get_Data_For_Order_Label_Print_By_SKU @p0,@p1", parameters: new object[] { SKU, null }).ToList();
                var AddressList = SalesDataForLabelPrinting_Result.Select(x => x.Address).Distinct().ToList();

                var PrvCount = 1;
                ShippingOrderLabelSKUDTO dto = new ShippingOrderLabelSKUDTO();
                if (SalesDataForLabelPrinting_Result != null && SalesDataForLabelPrinting_Result.Count > 0)
                {
                    SalesDataForLabelPrinting_Result SKUData = new SalesDataForLabelPrinting_Result();
                    var count = 0;
                    foreach (var Item in SalesDataForLabelPrinting_Result)
                    {
                        if (SalesDataForLabelPrinting_Result[0].LabelURL == null)
                        {
                            count = dbContext.SalesOrderDetails.AsQueryable().Where(x => x.Address == Item.Address && x.BuyerFullName == Item.BuyerFullName).ToList().Count();
                            PrvCount = count;
                        }
                        if (count <= PrvCount)
                        {
                            PrvCount = count;
                            SKUData = Item;
                        }

                    }

                    //ShippingOrderLableSKU SKUData = new ShippingOrderLableSKU();

                    string baseUrl = "https://idreamtechnology.io";
                    if (PrvCount > 1)
                    {

                        if (SKUData != null)
                        {
                            dto.IsMultiItems = true;
                            dto.SalesRecordNumber = SKUData.SalesRecordNumber;
                            dto.Address = SKUData.Address;
                        }
                    }
                    else
                    {
                        if (SKUData != null)
                        {
                            //if (SKUData.IsCombined > 0)
                            //{

                            //}
                            dto.IsMultiItems = false;
                            dto.BuyerName = SKUData.BuyerFullName;
                            dto.SalesRecordNumber = SKUData.SalesRecordNumber;
                            dto.OrderId = SKUData.OrderId.ToString();
                            dto.SalePrice = SKUData.SalePrice.ToString();
                            dto.TotalPrice = SKUData.TotalPrice.ToString();
                            dto.SKU = SKUData.SKU;
                            dto.IsMultiItems = false;
                            dto.Quantity = SKUData.Quantity.ToString();
                            dto.addressLine1 = JsonConvert.DeserializeObject<ToAddress>(SKUData.Address).addressLine1;
                            dto.addressLine2 = JsonConvert.DeserializeObject<ToAddress>(SKUData.Address).addressLine2;
                            dto.city = JsonConvert.DeserializeObject<ToAddress>(SKUData.Address).city;
                            dto.stateOrProvince = JsonConvert.DeserializeObject<ToAddress>(SKUData.Address).stateOrProvince;
                            dto.countryCode = JsonConvert.DeserializeObject<ToAddress>(SKUData.Address).countryCode;
                            dto.ProductTitle = SKUData.ItemTitle;
                            dto.AddedDateTime = SKUData.AddedDateTime.ToString();
                            dto.SkuWeightMajor = SKUData.SkuWeightMajor;
                            dto.SkuWeightMinor = SKUData.SkuWeightMinor;
                            dto.SkuWeightUnit = SKUData.SkuWeightUnit;
                            dto.ShippingService = SKUData.ShippingService;
                            dto.PckageDimensions_Length = SKUData.SkuPackageLength;
                            dto.PckageDimensions_Width = SKUData.SkuPackageWidth;
                            dto.PckageDimensions_Height = SKUData.SkuPackageDepth;
                            dto.ShippingOn = SKUData.ShippedOnDateString.ToString();
                            dto.LabelURL = SKUData.LabelURL;
                            dto.LabelId = SKUData.LabelId;
                            dto.LabelAmount = SKUData.LabelAmount;
                            dto.EstimatedDeliveryDate = SKUData.EstimatedDeliveryDate;

                            if (SKUData.ShippingCost != null)
                            {
                                dto.ShipmentCost = (SKUData.ShippingCost).ToString();
                            }
                            else
                            {
                                dto.ShipmentCost = "0";
                            }
                            dto.ItemDatalst = new List<ItemData>();

                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(SKUData.Images);
                            if (imagesArray != null && imagesArray.Count > 0)
                            {
                                SKUData.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            }
                            dto.Images = SKUData.Images;
                            List<ItemData> lst = new List<ItemData>();
                            ItemData ObjItemData = new ItemData
                            {
                                Images = SKUData.Images,
                                ProductTitle = SKUData.ItemTitle,
                                SalePrice = SKUData.SalePrice.ToString(),
                                Quantity = SKUData.Quantity.ToString(),
                                SKU = SKUData.SKU
                            };
                            lst.Add(ObjItemData);
                            dto.ItemDatalst.Add(ObjItemData);
                            //var DataList = dbContext.SalesOrderDetails.FromSqlRaw("Sp_Update_Label_Print_SalesOrderDetails @p0,@p1", parameters: new object[] { dto.SalesRecordNumber, "true" }).ToList();

                        }
                    }
                    return Json(dto);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public IActionResult GetMultiItemDataBaseOnSKU(string SaleRecordNumber, string Address)
        {
            try
            {
                List<SalesDataForLabelPrinting> dtosList = new List<SalesDataForLabelPrinting>();
                var GetResult = dbContext.Shipping_Services_Limitations.ToList();
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                string baseUrl = "https://idreamtechnology.io";
                var SOShipmentList = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("Sp_Get_Data_For_Order_Label_Print_By_SKU @p0,@p1", parameters: new object[] { null, Address }).ToList();
                var AddressList = SOShipmentList.Select(x => x.Address).Distinct().ToList();
                double Girth = 0;
                if (AddressList != null && AddressList.Count > 0)
                {
                    //var SaleOrderData = dbContext.SalesOrderDetails.FromSqlRaw("Update_SOD_For_Scan_ITEM @p0", parameters: new object[] { SOShipmentList[0].Id }).ToList();
                    foreach (var itemList in AddressList)
                    {
                        bool ErrorStatus = false;
                        var ListByAddress = SOShipmentList.Where(x => x.Address == itemList).ToList();
                        SalesDataForLabelPrinting dto = new SalesDataForLabelPrinting();
                        var Service = ShipEngineAPI.GetServiceTypeEnum(ListByAddress[0].ShippingService);
                        double Weight = Convert.ToDouble(ListByAddress[0].SkuWeightMajor) + (Convert.ToDouble(ListByAddress[0].SkuWeightMinor) * 0.0625);
                        var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();

                        if (ShippingServicesLimitation != null)
                        {
                            ListByAddress[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                        }
                        Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(ListByAddress[0].SkuPackageDepth), Convert.ToDouble(ListByAddress[0].SkuPackageWidth), Convert.ToDouble(ListByAddress[0].SkuPackageLength));
                        if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                        {
                            ErrorStatus = true;
                        }
                        dto.BuyerFullName = ListByAddress[0].BuyerFullName;
                        dto.SalesRecordNumber = ListByAddress[0].SalesRecordNumber;
                        dto.OrderId = ListByAddress[0].OrderId.ToString();
                        dto.SalePrice = ListByAddress[0].SalePrice;
                        dto.TotalPrice = ListByAddress[0].TotalPrice;
                        dto.SKU = ListByAddress[0].SKU;
                        dto.Quantity = ListByAddress[0].Quantity;
                        dto.AddressLine1 = JsonConvert.DeserializeObject<ToAddress>(ListByAddress[0].Address).addressLine1;
                        dto.AddressLine2 = JsonConvert.DeserializeObject<ToAddress>(ListByAddress[0].Address).addressLine2;
                        dto.City = JsonConvert.DeserializeObject<ToAddress>(ListByAddress[0].Address).city;
                        dto.StateOrProvince = JsonConvert.DeserializeObject<ToAddress>(ListByAddress[0].Address).stateOrProvince;
                        dto.CountryCode = JsonConvert.DeserializeObject<ToAddress>(ListByAddress[0].Address).countryCode;
                        dto.ItemTitle = ListByAddress[0].ItemTitle;
                        dto.SkuWeightMajor = ListByAddress[0].SkuWeightMajor;
                        dto.SkuWeightMinor = ListByAddress[0].SkuWeightMinor;
                        dto.SkuWeightUnit = ListByAddress[0].SkuWeightUnit;
                        dto.ShippingService = ListByAddress[0].ShippingService;

                        dto.SkuPackageLength = ListByAddress[0].SkuPackageLength;
                        dto.SkuPackageWidth = ListByAddress[0].SkuPackageWidth;
                        dto.SkuPackageDepth = ListByAddress[0].SkuPackageDepth;

                        dto.ShippedOnDateString = ListByAddress[0].ShippedOnDateString.ToString();
                        dto.LabelAmount = ListByAddress[0].LabelAmount;
                        dto.EstimatedDeliveryDate = ListByAddress[0].EstimatedDeliveryDate;
                        if (ListByAddress[0].ShippingCost != null)
                        {
                            dto.ShippingCost = ListByAddress[0].ShippingCost;
                        }
                        else
                        {
                            dto.ShippingCost = 0.00;
                        }
                        dto.ItemDataList = new List<ItemData>();

                        foreach (var itemListImage in ListByAddress)
                        {
                            var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(itemListImage.Images);
                            if (imagesArray != null && imagesArray.Count > 0)
                            {
                                itemListImage.Images = baseUrl + imagesArray[0].EditedImageUrl;
                            }
                            dto.Images = itemListImage.Images;
                            List<ItemData> lst = new List<ItemData>();
                            ItemData ObjItemData = new ItemData
                            {
                                Images = itemListImage.Images,
                                ProductTitle = itemListImage.ItemTitle,
                                SalePrice = itemListImage.SalePrice.ToString(),
                                Quantity = itemListImage.Quantity.ToString(),
                                SKU = itemListImage.SKU,
                                Id = itemListImage.Id
                            };
                            lst.Add(ObjItemData);
                            dto.ItemDataList.Add(ObjItemData);
                        }
                        dtosList.Add(dto);
                    }
                }

                return PartialView("_SaleOrdersShipmentDetail", dtosList);
            }
            catch (Exception ex)
            {

                return Json(ex.ToString());
            }

        }
        public IActionResult VerfiySKUAgainstSaleOrder(string SKU, int SaleRecordNumber)
        {
            bool SKUExist = false;
            var data = dbContext.SalesOrderDetails.AsQueryable().Where(x => x.SalesRecordNumber == SaleRecordNumber && x.IsScanLabel == false).ToList();
            if (data != null && data.Count() >= 1)
            {
                data = dbContext.SalesOrderDetails.AsQueryable().Where(x => x.Address == data[0].Address && x.SKU == SKU && x.IsScanLabel == false).ToList();
                //var SaleOrderData = dbContext.SalesOrderDetails.FromSqlRaw("Update_SOD_For_Scan_ITEM @p0", parameters: new object[] { data[0].Id }).ToList();
                var SaleOrderData = dbContext.SalesOrderDetails.Where(x => x.Id == data[0].Id).ToList();
                SKUExist = true;
                return Json(SaleOrderData);
            }
            return Json(SKUExist);
        }
        [HttpGet]
        public async Task PrintManifest()
        {
            await Task.Run(() =>
            {
                APIName += "PrintManifest";
                var Conn = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("ConnectionStrings")["DefaultConnection"];
                ApplicationDbContext _context = new ApplicationDbContext(Conn);
                List<CreateManifestRequest> ManifestList = new List<CreateManifestRequest>();
                List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
                SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
                CreateManifestResponseParent ObjCreateManifestResponseParent = new CreateManifestResponseParent();
                ShipEngineAPI ObjShipEngineAPI = new ShipEngineAPI();
                var NewCombineList = new List<SalesDataForLabelPrinting_Result>();
                var NewCombineListUPS = new List<SalesDataForLabelPrinting_Result>();
                int Counter = 0;
                double TotalPercentage = 0;
                var EbayStores = _context.EbayStores.Where(x => x.IsActive == true).FirstOrDefault();
                var NCounter = _context.Settings.FirstOrDefault();
                var NotifyCounter = NCounter.Notify + 1;
                var rendomname = _context.Settings.Where(x => x.Id == NCounter.Id).FirstOrDefault();
                rendomname.Notify = NotifyCounter;
                _context.SaveChanges();

                _HubContext.Clients.All.SendAsync("notify", NotifyCounter);
                var OrderIdToView = "";

                try
                {
                    var SalesDataForLabelPrinting_Result = _context.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, true, 2 }).ToList();
                    var UPS = SalesDataForLabelPrinting_Result.Where(x => x.ShippingService.Contains("UPS") == true).ToList();
                    if (UPS.Count > 0 && UPS != null)
                    {
                        foreach (var item in UPS)
                        {
                            Counter++;
                            //CreateManifestRequest ObjCreateManifestRequest = new CreateManifestRequest();
                            if (item.IsCombined == false)
                            {
                                List<string> OrderList = new List<string>();
                                ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                                OrderIdToView += item.OrderId + ",";
                                var Result = _context.SalesOrderDetails.FromSqlRaw("Sp_Shipment_Order_Fullfilled @p0,@p1", parameters: new object[] { item.SalesRecordNumber, item.Id }).ToList();
                                var GetDataForUpload = Result.FirstOrDefault();
                                //ObjCreateManifestRequest.label_ids = item.LabelId;
                                //ObjCreateManifestRequest.Order_Id = item.OrderId;
                                //ManifestList.Add(ObjCreateManifestRequest);
                                //string Service = ShipEngineAPI.GetServiceTypeEnum(GetDataForUpload.ShippingService);
                                string Service = "";
                                if (GetDataForUpload.ShippingService.Contains("USPS"))
                                {
                                    Service = "se-2181513";
                                }
                                if (GetDataForUpload.ShippingService.Contains("UPS"))
                                {
                                    Service = "se-2181520";
                                }
                                var OrderIdEbay = _context.EbaySales.Where(x => x.SalesRecordNumber == GetDataForUpload.SalesRecordNumber).FirstOrDefault();
                                OrderList.Add(OrderIdEbay.lineItemId);
                                var APIResult = ObjshipEngineAPI.UploadTrackingNo(OrderList, Service, GetDataForUpload.TrackingId, EbayStores.AccessToken, OrderIdEbay.OrderId.ToString());
                            }
                            else
                            {
                                NewCombineListUPS.Add(item);
                            }
                        }
                        if (NewCombineListUPS != null && NewCombineListUPS.Count > 0)
                        {

                            var AddressList = NewCombineListUPS.Select(x => x.TrackingId).Distinct().ToList();

                            ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                            foreach (var itemList in AddressList)
                            {
                                List<string> OrderList = new List<string>();

                                var ListByAddress = NewCombineListUPS.Where(x => x.TrackingId == itemList).ToList();
                                foreach (var OrderId in ListByAddress)
                                {

                                    var Result = _context.SalesOrderDetails.FromSqlRaw("Sp_Shipment_Order_Fullfilled @p0,@p1", parameters: new object[] { OrderId.SalesRecordNumber, null }).ToList();
                                    OrderList.Add(OrderId.OrderId);
                                }
                                OrderList = OrderList.Distinct().ToList();
                                foreach (var itemOrder in OrderList)
                                {
                                    OrderIdToView += itemOrder + ",";
                                }
                                if (ListByAddress != null && ListByAddress.Count > 0)
                                {
                                    foreach (var item in ListByAddress)
                                    {
                                        var ListLineItem = _context.EbaySales.Where(x => x.SalesRecordNumber == item.SalesRecordNumber).ToList();
                                        string Service = "";
                                        if (item.ShippingService.Contains("USPS"))
                                        {
                                            Service = "se-2181513";
                                        }
                                        if (item.ShippingService.Contains("UPS"))
                                        {
                                            Service = "se-2181520";
                                        }
                                        string TrackingId = ListByAddress[0].TrackingId;
                                        if (ListLineItem != null && ListLineItem.Count > 0)
                                        {
                                            foreach (var itemL in ListLineItem)
                                            {
                                                List<string> LineItemList = new List<string>();
                                                LineItemList.Add(itemL.lineItemId);
                                                var APIResult = ObjshipEngineAPI.UploadTrackingNo(LineItemList, Service, TrackingId, EbayStores.AccessToken, itemL.OrderId.ToString());
                                            }
                                        }
                                    }
                                }
                                //CreateManifestRequest ObjCreateManifestRequest = new CreateManifestRequest();
                                //ObjCreateManifestRequest.label_ids = ListByAddress[0].LabelId;
                                //ObjCreateManifestRequest.Order_Id = OrderIdToView;
                                //ManifestList.Add(ObjCreateManifestRequest);
                                //var LineItem = _context.EbaySales.Where(x => x.SalesRecordNumber == ListByAddress[0].SalesRecordNumber).FirstOrDefault();
                                //var ListLineItem = _context.EbaySales.Where(x => x.SalesRecordNumber == ListByAddress[0].SalesRecordNumber).ToList();

                                ////string Service = ShipEngineAPI.GetServiceTypeEnum(ListByAddress[0].ShippingService);
                                //string Service = "";
                                //if (ListByAddress[0].ShippingService.Contains("USPS"))
                                //{
                                //    Service = "se-2181513";
                                //}
                                //if (ListByAddress[0].ShippingService.Contains("UPS"))
                                //{
                                //    Service = "se-2181520";
                                //}
                                //string TrackingId = ListByAddress[0].TrackingId;
                                //if (ListLineItem != null && ListLineItem.Count > 0)
                                //{
                                //    foreach (var itemL in ListLineItem)
                                //    {
                                //        List<string> LineItemList = new List<string>();
                                //        LineItemList.Add(itemL.lineItemId);
                                //        var APIResult = ObjshipEngineAPI.UploadTrackingNo(LineItemList, Service, TrackingId, EbayStores.AccessToken, LineItem.OrderId.ToString());
                                //    }
                                //}

                            }
                        }
                    }
                    SalesDataForLabelPrinting_Result = SalesDataForLabelPrinting_Result.Where(x => x.ShippingService.Contains("UPS") == false).ToList();
                    if (SalesDataForLabelPrinting_Result.Count > 0 && SalesDataForLabelPrinting_Result != null)
                    {

                        _HubContext.Clients.All.SendAsync("PrintManifestLabel", 1);
                        foreach (var item in SalesDataForLabelPrinting_Result)
                        {
                            Counter++;
                            CreateManifestRequest ObjCreateManifestRequest = new CreateManifestRequest();
                            if (item.IsCombined == false)
                            {
                                List<string> OrderList = new List<string>();
                                ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                                OrderIdToView += item.OrderId + ",";
                                var Result = _context.SalesOrderDetails.FromSqlRaw("Sp_Shipment_Order_Fullfilled @p0,@p1", parameters: new object[] { item.SalesRecordNumber, item.Id }).ToList();
                                var GetDataForUpload = Result.FirstOrDefault();
                                ObjCreateManifestRequest.label_ids = item.LabelId;
                                ObjCreateManifestRequest.Order_Id = item.OrderId;
                                ManifestList.Add(ObjCreateManifestRequest);
                                //string Service = ShipEngineAPI.GetServiceTypeEnum(GetDataForUpload.ShippingService);
                                string Service = "";
                                if (GetDataForUpload.ShippingService.Contains("USPS"))
                                {
                                    Service = "se-2181513";
                                }
                                if (GetDataForUpload.ShippingService.Contains("UPS"))
                                {
                                    Service = "se-2181520";
                                }
                                var OrderIdEbay = _context.EbaySales.Where(x => x.SalesRecordNumber == GetDataForUpload.SalesRecordNumber).FirstOrDefault();
                                OrderList.Add(OrderIdEbay.lineItemId);
                                var APIResult = ObjshipEngineAPI.UploadTrackingNo(OrderList, Service, GetDataForUpload.TrackingId, EbayStores.AccessToken, OrderIdEbay.OrderId.ToString());
                            }
                            else
                            {
                                NewCombineList.Add(item);
                            }
                            TotalPercentage = Math.Round(Convert.ToDouble(Counter) / SalesDataForLabelPrinting_Result.Count() * 100);
                            _HubContext.Clients.All.SendAsync("PrintManifestLabel", TotalPercentage);
                        }
                        if (NewCombineList != null && NewCombineList.Count > 0)
                        {

                            var AddressList = NewCombineList.Select(x => x.TrackingId).Distinct().ToList();

                            ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                            foreach (var itemList in AddressList)
                            {
                                List<string> OrderList = new List<string>();

                                var ListByAddress = NewCombineList.Where(x => x.TrackingId == itemList).ToList();
                                foreach (var OrderId in ListByAddress)
                                {

                                    var Result = _context.SalesOrderDetails.FromSqlRaw("Sp_Shipment_Order_Fullfilled @p0,@p1", parameters: new object[] { OrderId.SalesRecordNumber, null }).ToList();
                                    OrderList.Add(OrderId.OrderId);
                                }
                                OrderList = OrderList.Distinct().ToList();
                                foreach (var itemOrder in OrderList)
                                {
                                    OrderIdToView += itemOrder + ",";
                                }

                                CreateManifestRequest ObjCreateManifestRequest = new CreateManifestRequest();
                                ObjCreateManifestRequest.label_ids = ListByAddress[0].LabelId;
                                ObjCreateManifestRequest.Order_Id = OrderIdToView;
                                ManifestList.Add(ObjCreateManifestRequest);
                                if (ListByAddress!= null && ListByAddress.Count>0)
                                {
                                    foreach (var item in ListByAddress)
                                    {
                                        var ListLineItem = _context.EbaySales.Where(x => x.SalesRecordNumber == item.SalesRecordNumber).ToList();
                                        string Service = "";
                                        if (item.ShippingService.Contains("USPS"))
                                        {
                                            Service = "se-2181513";
                                        }
                                        if (item.ShippingService.Contains("UPS"))
                                        {
                                            Service = "se-2181520";
                                        }
                                        string TrackingId = ListByAddress[0].TrackingId;
                                        if (ListLineItem != null && ListLineItem.Count > 0)
                                        {
                                            foreach (var itemL in ListLineItem)
                                            {
                                                List<string> LineItemList = new List<string>();
                                                LineItemList.Add(itemL.lineItemId);
                                                var APIResult = ObjshipEngineAPI.UploadTrackingNo(LineItemList, Service, TrackingId, EbayStores.AccessToken, itemL.OrderId.ToString());
                                            }
                                        }
                                    }
                                }
                                //var LineItem = _context.EbaySales.Where(x => x.SalesRecordNumber == ListByAddress[0].SalesRecordNumber).FirstOrDefault();
                                

                                //string Service = ShipEngineAPI.GetServiceTypeEnum(ListByAddress[0].ShippingService);

                                
                                
                                

                            }
                        }

                    }
                    // Print Manifest Call
                    if (ManifestList.Count>0 && ManifestList!=null)
                    {
                        ObjCreateManifestResponseParent = ObjShipEngineAPI.CreateManifest(ManifestList);
                        // Save Manifest
                        var FolderName = "/ShipmentManifest/" + DateTime.Now.ToString("yyyy-MMM-dd-HH-mm-ss");
                        string FolderPath = _webHostEnvironment.WebRootPath + FolderName;
                        var getSouceFolder = Directory.CreateDirectory(FolderPath);
                        var RootPath = "/Manifest " + DateTime.Now.ToString("yyyy-MMM-dd-HH-mm-ss") + ".pdf";
                        var basePath = FolderName + RootPath;
                        string webRootPath = getSouceFolder + "/" + RootPath;

                        using (WebClient webClient = new WebClient())
                        {
                            byte[] data = webClient.DownloadData(ObjCreateManifestResponseParent.manifest_download.href);
                            System.IO.File.WriteAllBytes(webRootPath, data);
                        }
                        
                        if (ManifestList != null && ManifestList.Count > 0)
                        {
                            foreach (var item in ManifestList)
                            {
                                ShipmentManifest ObjShipmentManifest = new ShipmentManifest();

                                ObjShipmentManifest.OrderId = item.Order_Id;
                                ObjShipmentManifest.ManifestUrl = basePath;
                                ObjShipmentManifest.ManifestDate = System.DateTime.Now;
                                _context.Add(ObjShipmentManifest);
                                _context.SaveChanges();
                            }
                        }
                        //var ManifestUrldata = dbContext.ShipmentManifest.OrderByDescending(x => x.Id).Select(x => x.ManifestUrl).FirstOrDefault();
                        //_HubContext.Clients.All.SendAsync("PrintManifestCompleted", ManifestUrldata);
                        _HubContext.Clients.All.SendAsync("PrintManifestLabelCompleted", 100);
                        string DownloadingPath = "/Shipment/DownLoadManifest?Path=" + getSouceFolder + "";
                        _HubContext.Clients.All.SendAsync("PrintManifestCompleted", DownloadingPath);
                    }
                    
                    var CNCounter = _context.Settings.FirstOrDefault();
                    var CNotifyCounter = CNCounter.Notify - 1;
                    var Crendomname = _context.Settings.Where(x => x.Id == CNCounter.Id).FirstOrDefault();
                    Crendomname.Notify = CNotifyCounter;
                    _context.SaveChanges();
                    _HubContext.Clients.All.SendAsync("notify", CNotifyCounter);
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs(APIName, ex.Message, false);
                }
            });
        }
        public IActionResult DownLoadManifest(string Path)
        {
            try
            {
                string RootPath = _webHostEnvironment.WebRootPath;
                string zipName = "";
                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                    string webRootPath = Path;
                    var getSouceFolder = Directory.CreateDirectory(webRootPath);
                    zip.AddDirectory(webRootPath);
                    zipName = String.Format("Manifest-file.zip", DateTime.Now.ToString("MM-dd-yyyy hh/mm/ss"));
                    using (MemoryStream memoryStream = new MemoryStream())

                    {
                        zip.Save(memoryStream);
                        //PrintLabel(memoryStream, zipName);
                        return File(memoryStream.ToArray(), "application/zip", zipName);
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }

        }
        public object GetPackingInfo(string OrderId)
        {
            try
            {
                APIName += "GetPackingInfo";
                if (!string.IsNullOrEmpty(OrderId))
                {
                    if (OrderId.Contains(","))
                    {
                        OrderId = OrderId.Remove(OrderId.Length - 1);
                    }
                }
                var ArrOrderId = OrderId.Split(",");
                var PricingInfo = new SkuPackingInfo();
                var Result = "";
                var PackageCategories = new List<PackageCategories>();
                var Packages = new List<Packages>();
                var FindData = false;
                PresetsInfo ObjPresetsInfo = new PresetsInfo();
                var GetSKUEbay = dbContext.EbaySales.Where(x => x.OrderId == ArrOrderId[0]).FirstOrDefault();
                var GetSKU = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == GetSKUEbay.SalesRecordNumber).FirstOrDefault();
                
                    if (GetSKU.PackingInfo != null)
                    {
                        var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(GetSKU.PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                        var ResultSet = dbContext.Packages.Where(x => x.PackageDepth == ShippingPackingInfoUpdated.SkuPackageDepth && x.PackageLength == ShippingPackingInfoUpdated.SkuPackageLength && x.PackageWidth == ShippingPackingInfoUpdated.SkuPackageWidth).FirstOrDefault();
                        if (ResultSet != null)
                        {
                            ObjPresetsInfo.PresetsInfoDepth = ResultSet.PackageDepth;
                            ObjPresetsInfo.PresetsInfoLength = ResultSet.PackageLength;
                            ObjPresetsInfo.PresetsInfoWidth = ResultSet.PackageWidth;
                            ObjPresetsInfo.PresetsInfoName = ResultSet.PackageName;
                            ObjPresetsInfo.PresetsInfoCategoryName = dbContext.PackageCategories.Where(x => x.Id == ResultSet.PackageCategoryId).Select(x => x.CategoryName).FirstOrDefault();
                        }

                    }
                    if (ObjPresetsInfo != null)
                    {
                        ConstantHelpers.ApiLogs(APIName, "Get Data Successfully againt SKU= " + GetSKU, true);
                        return ObjPresetsInfo;
                    }
                    else
                    {
                        ConstantHelpers.ApiLogs(APIName, "No Data Found", false);
                        return false;
                    }
                
                //else
                //{
                //    if (GetSKU != null)
                //    {
                //        PricingInfo = dbContext.SkuPackingInfo.Where(x => x.SkuTitle == GetSKU.SKU).FirstOrDefault();
                //    }
                //    if (PricingInfo != null)
                //    {

                //        PackageCategories = dbContext.PackageCategories.Where(x => x.CategoryName != null).ToList();
                //        if (PackageCategories != null && PackageCategories.Count > 0)
                //        {
                //            foreach (var PackageCategoriesList in PackageCategories)
                //            {
                //                if (FindData == false)
                //                {

                //                    var ResultSet = dbContext.Packages.Where(x => x.PackageDepth == PricingInfo.SkuPackageDepth && x.PackageLength == PricingInfo.SkuPackageLength && x.PackageWidth == PricingInfo.SkuPackageWidth).FirstOrDefault();
                //                    if (ResultSet != null)
                //                    {
                //                        ObjPresetsInfo.PresetsInfoDepth = ResultSet.PackageDepth;
                //                        ObjPresetsInfo.PresetsInfoLength = ResultSet.PackageLength;
                //                        ObjPresetsInfo.PresetsInfoWidth = ResultSet.PackageWidth;
                //                        ObjPresetsInfo.PresetsInfoName = ResultSet.PackageName;
                //                        ObjPresetsInfo.PresetsInfoCategoryName = dbContext.PackageCategories.Where(x => x.Id == ResultSet.PackageCategoryId).Select(x => x.CategoryName).FirstOrDefault();
                //                    }

                //                }
                //            }
                //        }

                //    }
                //    if (ObjPresetsInfo != null)
                //    {
                //        ConstantHelpers.ApiLogs(APIName, "Get Data Successfully againt SKU= " + GetSKU, true);
                //        return ObjPresetsInfo;
                //    }
                //    else
                //    {
                //        ConstantHelpers.ApiLogs(APIName, "No Data Found", false);
                //        return false;
                //    }
                //}


            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
                return false;
            }

        }
        public IActionResult TotalCounts()
        {
            var UnBuyed_Results = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, null, 1 }).ToList();
            var Buyed_Results = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, null, null, true, 1 }).ToList();
            int UnBuyedCount = UnBuyed_Results.Where(x => x.IsCombined != true).Count();
            int BuyedCount = Buyed_Results.Where(x => !string.IsNullOrEmpty(x.LabelURL)).GroupBy(x => new { x.UserId, x.Address }).Count();
            var TotalCounts = new
            {
                UnBuyedCount,
                BuyedCount
            };
            return Json(TotalCounts);
        }
        public IActionResult GetManifest()
        {
            try
            {
                var Result = dbContext.ShipmentManifest.OrderByDescending(x => x.Id).ToList();
                return View(Result);
            }
            catch (Exception ex)
            {

                return View(ex.ToString());
            }

        }
        public IActionResult VoidLabelHistory()
        {
            try
            {
                var Result = dbContext.VoidingLabel.Select(x => x.ShippingService).Distinct().ToList();
                return View(Result);
            }
            catch (Exception ex)
            {

                return View(ex.ToString());
            }
        }
        //public IActionResult VoidLabelHistoryPartial()
        //    {
        //        try
        //        {
        //            var Result = dbContext.VoidingLabel.OrderByDescending(x => x.Id).ToList();
        //            return PartialView("_VoidLabelHistory", Result);
        //        }
        //        catch (Exception ex)
        //        {

        //            return View(ex.ToString());
        //        }

        //    }
        public IActionResult FilterVoidLabelHistoryPartial(string Shipping, string startdate, string EndDate)
        {
            try
            {

                var lst = new List<SalesDataForLabelPrintingVoid>();
                if (Shipping == "")
                {
                    Shipping = null;
                }
                var Result = dbContext.VoidingLabelHelper.FromSqlRaw("SpGetVoidLabelData @p0, @p1, @p2", parameters: new object[] { Shipping, startdate, EndDate }).ToList();
                if (Result != null && Result.Count > 0)
                {

                    foreach (var item in Result)
                    {
                        List<ItemDataa> ItemDataList = new List<ItemDataa>();
                        SalesDataForLabelPrintingVoid Obj = new SalesDataForLabelPrintingVoid();
                        Obj.VoidLabelDate = item.VoidLabelDate.ToShortDateString();
                        Obj.TrackingId = item.TrackingId;
                        Obj.ShippingService = item.ShippingService;
                        Obj.LabelURL = item.LabelURL;
                        Obj.BuyerFullName = item.BuyerFullName;
                        var AddressObj = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                        Obj.AddressLine1 = AddressObj.addressLine1;
                        Obj.CountryCode = AddressObj.countryCode;
                        Obj.City = AddressObj.city;
                        Obj.StateOrProvince = AddressObj.stateOrProvince;
                        Obj.postalCode = AddressObj.postalCode;
                        Obj.ItemDataList = new List<ItemDataa>();
                        var SKUSplit = item.SKU.Split(",");
                        if (SKUSplit.Length > 0)
                        {

                            foreach (var SKUSplititem in SKUSplit)
                            {
                                var Name = dbContext.SalesOrderDetails.Where(x => x.SKU == SKUSplititem).Select(x => x.ItemTitle).FirstOrDefault();
                                ItemDataa itemData = new ItemDataa
                                {
                                    ProductTitle = Name,
                                    SKU = SKUSplititem
                                };
                                ItemDataList.Add(itemData);
                            }
                        }
                        Obj.ItemDataList = ItemDataList;
                        lst.Add(Obj);
                    }

                }
                return PartialView("_VoidLabelHistory", lst);
            }
            catch (Exception ex)
            {

                return View(ex.ToString());
            }

        }
        public object GetDimensions(bool IsSorted = false, string SaleRecordNumber = null)
        {
            try
            {
                bool ErrorStatus = false;
                List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
                double Girth = 0;
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, SaleRecordNumber, null, null, 1 }).ToList();
                //var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                if (SalesDataForLabelPrinting_Result != null && SalesDataForLabelPrinting_Result.Count > 0)
                {
                    string Service = ShipEngineAPI.GetServiceTypeEnum(SalesDataForLabelPrinting_Result[0].ShippingService);
                    if (Service == "usps_first_class_mail")
                    {
                        if (IsSorted == false)
                        {
                            List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(SalesDataForLabelPrinting_Result[0].SkuPackageLength),
                                                Convert.ToDouble(SalesDataForLabelPrinting_Result[0].SkuPackageWidth),
                                                Convert.ToDouble(SalesDataForLabelPrinting_Result[0].SkuPackageDepth)
                                            };
                            SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                            salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                            salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                            salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                            salesDataForLabel.isDimensionsSorted = true;


                        }
                        else
                        {
                            salesDataForLabel.SkuPackageLength = SalesDataForLabelPrinting_Result[0].SkuPackageLength.ToString();
                            salesDataForLabel.SkuPackageWidth = SalesDataForLabelPrinting_Result[0].SkuPackageWidth.ToString();
                            salesDataForLabel.SkuPackageDepth = SalesDataForLabelPrinting_Result[0].SkuPackageDepth.ToString();
                            salesDataForLabel.isDimensionsSorted = false;
                        }
                        salesDataForLabel.SalesRecordNumber = SalesDataForLabelPrinting_Result[0].SalesRecordNumber;
                        if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                        {
                            salesDataForLabel.ErrorStatus = true;
                        }
                    }
                    salesDataForLabelPrinting.Add(salesDataForLabel);

                }

                return salesDataForLabelPrinting;
            }
            catch (Exception ex)
            {

                return (ex.ToString());
            }

        }
        public object BulkVoidAndPrintLabel(string order_no, int VoidPrint)
        {
            try
            {
                order_no = order_no.Remove(order_no.Length - 1);
                var SaleNo = order_no.Split(",");
                if (SaleNo != null && SaleNo.Length > 0)
                {
                    // VoidPrint = 2 Then Void label
                    if (VoidPrint == 2)
                    {

                        foreach (var itemList in SaleNo)
                        {
                            List<string> lst = new List<string>();
                            VoidLabelResponseParent ObjVoidLabelResponseParent = new VoidLabelResponseParent();
                            var Result = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber.ToString() == itemList).FirstOrDefault();
                            if (Result != null)
                            {
                                ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                                var ApiResponse = ObjshipEngineAPI.voidLabel(Result.LabelId);
                                ObjVoidLabelResponseParent.message = ApiResponse.message;
                                ObjVoidLabelResponseParent.approved = ApiResponse.approved;
                                var TrackResult = dbContext.SalesOrderDetails.Where(x => x.TrackingId == Result.TrackingId).ToList();
                                if (TrackResult.Count > 0 && TrackResult != null)
                                {
                                    var Title = "";
                                    VoidingLabel ObjVoidingLabel = new VoidingLabel();


                                    ObjVoidingLabel.VoidLabelDate = System.DateTime.Now;
                                    ObjVoidingLabel.TrackingId = Result.TrackingId;
                                    ObjVoidingLabel.ShippingService = Result.ShippingService;
                                    ObjVoidingLabel.LabelUrl = Result.LabelURL;
                                    ObjVoidingLabel.BuyerFullName = Result.BuyerFullName;
                                    ObjVoidingLabel.Address = Result.Address;
                                    foreach (var item in TrackResult)
                                    {
                                        lst.Add(item.SKU);
                                    }
                                    var SkuResult = lst.GroupBy(x => x).ToList();
                                    foreach (var itemSkuResult in SkuResult)
                                    {
                                        ObjVoidingLabel.SKU += itemSkuResult.Key + ",";
                                    }
                                    ObjVoidingLabel.SKU = ObjVoidingLabel.SKU.Remove(ObjVoidingLabel.SKU.Length - 1);
                                    dbContext.VoidingLabel.Add(ObjVoidingLabel);
                                    dbContext.SaveChanges();
                                    var Obj = dbContext.SalesOrderDetails.Where(x => x.TrackingId == Result.TrackingId).ToList();
                                    foreach (var itemObj in Obj)
                                    {
                                        itemObj.CarrierID = null;
                                        //itemObj.EstimatedDeliveryDate = null;
                                        itemObj.IsScanLabel = null;
                                        itemObj.IslabelPrint = false;
                                        //itemObj.LabelAmount = null;
                                        itemObj.LabelURL = null;
                                        itemObj.ShipmentID = null;
                                        itemObj.TrackingId = null;
                                        itemObj.IsShipped = false;
                                        itemObj.IsComplete = null;
                                        itemObj.LabelId = null;
                                        dbContext.SaveChanges();
                                    }




                                }
                                // var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpVoidingLabelPrint @p0", parameters: new object[] { Result.TrackingId }).ToList();
                                //var OrderId = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == Result.EbaySalesId).Select(x => x.OrderId).ToList();
                                ////var OrderGroupBy = OrderId.GroupBy(x => new {OrderId}).ToList();
                                //foreach (var item in OrderId)
                                //{
                                //    VoidingLabel ObjVoidingLabel = new VoidingLabel();
                                //    ObjVoidingLabel.OrderId = item;
                                //    ObjVoidingLabel.SKU = Result.SKU;
                                //    ObjVoidingLabel.VoidLabelDate = System.DateTime.Now;
                                //    ObjVoidingLabel.TrackingId = Result.TrackingId;
                                //    ObjVoidingLabel.ShippingService = Result.ShippingService;
                                //    ObjVoidingLabel.LabelUrl = Result.LabelURL;
                                //    ObjVoidingLabel.BuyerFullName = Result.BuyerFullName;

                                //    dbContext.VoidingLabel.Add(ObjVoidingLabel);
                                //    dbContext.SaveChanges();
                                //}
                                //var LabelId = Result.LabelId;
                                //ShipEngineAPI ObjshipEngineAPI = new ShipEngineAPI();
                                //var ApiResponse = ObjshipEngineAPI.voidLabel(LabelId);
                                //ObjVoidLabelResponseParent.message = ApiResponse.message;
                                //ObjVoidLabelResponseParent.approved = ApiResponse.approved;

                            }
                        }

                        return ("2");
                    }
                    if (VoidPrint == 1)
                    {
                        var FolderName = "/BulkPrintLabels/" + DateTime.Now.ToString("yyyy-MMM-dd-HH-mm-ss");
                        string FolderPath = _webHostEnvironment.WebRootPath + FolderName;
                        var getSouceFolder = Directory.CreateDirectory(FolderPath);
                        foreach (var itemList in SaleNo)
                        {
                            var Result = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber.ToString() == itemList).FirstOrDefault();
                            string sourceFile = _webHostEnvironment.WebRootPath + Result.LabelURL;
                            string destinationFile = FolderPath + "/" + Result.SalesRecordNumber + ".pdf";
                            System.IO.File.Copy(sourceFile, destinationFile);
                        }
                        string DownloadingPath = "/Shipment/DownLoadBulkLabel?Path=" + FolderPath + "";
                        _HubContext.Clients.All.SendAsync("PrintBulkkCompleted", DownloadingPath);
                    }
                }


                return true;
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }

        }
        public IActionResult DownLoadBulkLabel(string Path)
        {
            try
            {
                string RootPath = _webHostEnvironment.WebRootPath;
                string zipName = "";
                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                    string webRootPath = Path;
                    var getSouceFolder = Directory.CreateDirectory(webRootPath);
                    zip.AddDirectory(webRootPath);
                    zipName = String.Format("Labels.zip", DateTime.Now.ToString("MM-dd-yyyy hh/mm/ss"));
                    using (MemoryStream memoryStream = new MemoryStream())

                    {
                        zip.Save(memoryStream);
                        //PrintLabel(memoryStream, zipName);
                        return File(memoryStream.ToArray(), "application/zip", zipName);
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }

        }
        public object DownLoadLabelZipFile()
        {
            return true;
        }
        [HttpPost]
        public object RemoveRecords(string Ids)
        {
            try
            {
                if (Ids != null)
                {
                    Ids = Ids.Remove(Ids.Length - 1);
                    var OrderId = Ids.Split(",");
                    if (OrderId != null)
                    {
                        foreach (var item in OrderId)
                        {
                            var EbaysalesData = dbContext.EbaySales.Where(x => x.OrderId == item).Select(x => x.SalesRecordNumber).FirstOrDefault();
                            if (EbaysalesData != null)
                            {
                                var SaleOrderDetailsData = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == EbaysalesData).ToList();
                                if (SaleOrderDetailsData != null && SaleOrderDetailsData.Count > 0)
                                {
                                    foreach (var lst in SaleOrderDetailsData)
                                    {
                                        var Result = dbContext.SalesOrderDetails.Where(x => x.Id == lst.Id).FirstOrDefault();
                                        Result.BuyFromEbay = true;
                                        dbContext.SaveChanges();
                                    }

                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }

        }
        public object GetRatesforOrders(string SalesRecordNumbers)
        {
            try
            {
                APIName += "GetRatesforOrders";
                if (!string.IsNullOrEmpty(SalesRecordNumbers))
                {
                    if (SalesRecordNumbers.Contains(","))
                    {
                        SalesRecordNumbers = SalesRecordNumbers.Remove(SalesRecordNumbers.Length - 1);
                    }
                }

                List<SalesDataForLabelPrinting> SalesDataForLabelPrintingList = new List<SalesDataForLabelPrinting>();
                ToAddress toAddress = new ToAddress();
                ShipmentHelper Obj = new ShipmentHelper();
                Obj.GetRatesWhilePicking(SalesRecordNumbers, dbContext, false);
                var data = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, SalesRecordNumbers, null, null, 1 }).ToList();
                var UniqueData = data.FirstOrDefault();
                if (UniqueData != null)
                {
                    toAddress = JsonConvert.DeserializeObject<ToAddress>(UniqueData.Address);
                    ShipEngineValidateAddressRequest objAddressToShip = new ShipEngineValidateAddressRequest()
                    {
                        address_line1 = toAddress.addressLine1,
                        address_line2 = toAddress.addressLine2,
                        city_locality = toAddress.city,
                        state_province = toAddress.stateOrProvince,
                        postal_code = toAddress.postalCode,
                        country_code = toAddress.countryCode,
                    };
                    if (UniqueData.PackingInfo != null)
                    {
                        var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(UniqueData.PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                        UniqueData.SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                        UniqueData.SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                        UniqueData.SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                        UniqueData.ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                        UniqueData.SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                        UniqueData.SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;


                        //SaveAllRates(dbContext,item.Address, item.PackingInfo,item.OrderId);
                    }
                    SalesDataForLabelPrinting salesDataForLabelPrinting = new SalesDataForLabelPrinting();
                    salesDataForLabelPrinting = new SalesDataForLabelPrinting
                    {
                        BuyerFullName = UniqueData.BuyerFullName,
                        SalesRecordNumber = UniqueData.SalesRecordNumber,
                        OrderId = UniqueData.OrderId.ToString(),
                        SalePrice = UniqueData.SalePrice,
                        TotalPrice = UniqueData.TotalPrice,
                        SKU = UniqueData.SKU,
                        Quantity = UniqueData.Quantity,
                        AddressLine1 = objAddressToShip.address_line1,
                        AddressLine2 = objAddressToShip.address_line2,
                        City = objAddressToShip.city_locality,
                        StateOrProvince = objAddressToShip.state_province,
                        ItemTitle = UniqueData.ItemTitle,
                        CountryCode = objAddressToShip.country_code,
                        AddedDateTime = UniqueData.AddedDateTime,
                        SkuWeightMajor = UniqueData.SkuWeightMajor,
                        SkuWeightMinor = UniqueData.SkuWeightMinor,
                        SkuWeightUnit = UniqueData.SkuWeightUnit,
                        SkuPackageDepth = UniqueData.SkuPackageDepth,
                        SkuPackageWidth = UniqueData.SkuPackageWidth,
                        SkuPackageLength = UniqueData.SkuPackageLength,
                        ShippingService = UniqueData.ShippingService,
                        AddressResultCode = UniqueData.ErrorCode,
                        AddressResultCodeDescription = UniqueData.ErrorDescription,
                        ShippingCost = UniqueData.LabelAmount,
                        EstimatedDeliveryDate = UniqueData.EstimatedDeliveryDate,
                        OrderIdToView = UniqueData.OrderId
                    };
                    SalesDataForLabelPrintingList.Add(salesDataForLabelPrinting);
                }
                ConstantHelpers.ApiLogs(APIName, "Get Data Successfully", true);
                return SalesDataForLabelPrintingList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, "error " + ex.ToString() + " ", false);
                return false;
            }


        }
        [HttpGet]
        public object GetPresetValue(int IdValue)
        {
            try
            {
                var lst = new List<Packages>();
                lst = dbContext.Packages.Where(x => x.PackageCategoryId == IdValue).ToList();
                if (lst != null && lst.Count > 0)
                {
                    return lst;
                }
                else
                {
                    return lst;
                }
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }

        }
        [HttpGet]
        public object GetPresetValueWithData(int IdValue)
        {
            try
            {
                var lst = new List<Packages>();
                lst = dbContext.Packages.Where(x => x.Id == IdValue).ToList();
                if (lst != null && lst.Count > 0)
                {
                    return lst;
                }
                else
                {
                    return lst;
                }
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }

        }
        public PartialViewResult GetSearchedResult(int? Status = 1, string ShipmentCategory = "Both", string SearchQuery = null)
        {
            APIName += "GetSearchedResult";
            List<SalesDataForLabelPrinting> salesDataForLabelPrinting = new List<SalesDataForLabelPrinting>();
            SalesDataForLabelPrinting salesDataForLabel = new SalesDataForLabelPrinting();
            bool RecordCombined = false;
            double Girth = 0;
            string OrderIdToView = "";
            try
            {
                var SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4,@p5", parameters: new object[] { null, null, null, true, Status, SearchQuery }).ToList();
                //if (StartDate != null && Status == 5)
                //{
                //    var sDAte = Convert.ToDateTime(StartDate).Date;
                //    var EDate = Convert.ToDateTime(EndDate).Date;
                //    SalesDataForLabelPrinting_Result = SalesDataForLabelPrinting_Result.Where(x => Convert.ToDateTime(x.TrackingUploadDate).Date >= Convert.ToDateTime(StartDate).Date && Convert.ToDateTime(x.TrackingUploadDate).Date <= Convert.ToDateTime(EndDate).Date).ToList();
                //}
                //var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address }).ToList();
                var SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrinting_Result.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                var SalesDataForLabelPrintingToCombine = SalesDataForLabelPrinting_Result.Where(x => x.IsCombined == true).ToList();
                if (SalesDataForLabelPrintingToCombine.Count > 0)
                {
                    SalesDataForLabelPrinting_ResultGroupBy = SalesDataForLabelPrintingToCombine.GroupBy(x => new { x.UserId, x.Address, x.SalesRecordNumber }).ToList();
                    foreach (var address in SalesDataForLabelPrinting_ResultGroupBy)
                    {
                        try
                        {
                            Girth = 0;
                            string Service = "";
                            List<ItemData> ItemDataList = new List<ItemData>();
                            var AddressList = SalesDataForLabelPrinting_Result.Where(x => x.UserId == address.Key.UserId && x.Address == address.Key.Address).ToList();
                            if (AddressList.Count > 0)
                            {
                                bool ErrorStatus = false;

                                if (AddressList[0].PackingInfo != null)
                                {
                                    //Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                    var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(AddressList[0].PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                                    AddressList[0].SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                                    AddressList[0].SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                                    AddressList[0].SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                                    AddressList[0].ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                                    AddressList[0].SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                                    AddressList[0].SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;
                                    AddressList[0].SkuPackageType = ShippingPackingInfoUpdated.PackageType;
                                    Service = ShippingPackingInfoUpdated.ServiceCode;
                                }
                                else
                                {
                                    Service = ShipEngineAPI.GetServiceTypeEnum(AddressList[0].ShippingService);
                                }
                                if (AddressList[0].ShippingService == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "16")
                                {
                                    AddressList[0].SkuWeightMinor = "15.99";
                                }
                                else if (AddressList[0].ShippingService == "usps_first_class_mail" && AddressList[0].SkuWeightMinor == "0" && AddressList[0].SkuWeightMajor == "1")
                                {
                                    AddressList[0].SkuWeightMinor = "15.99";
                                    AddressList[0].SkuWeightMajor = "0";
                                }

                                var AddressObj = JsonConvert.DeserializeObject<ToAddress>(AddressList[0].Address);

                                double Weight = Convert.ToDouble(AddressList[0].SkuWeightMajor) + (Convert.ToDouble(AddressList[0].SkuWeightMinor) * 0.0625);

                                var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                                Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(AddressList[0].SkuPackageDepth), Convert.ToDouble(AddressList[0].SkuPackageWidth), Convert.ToDouble(AddressList[0].SkuPackageLength));
                                if (ShippingServicesLimitation != null && AddressList[0].ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                                {
                                    AddressList[0].ShippingService = ShippingServicesLimitation.ServiceCode;
                                }
                                if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                                {
                                    ErrorStatus = true;
                                }

                                OrderIdToView = "";
                                var DistinctOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                foreach (var OrderId in DistinctOrderId)
                                {
                                    OrderIdToView += OrderId + ",";
                                }
                                foreach (var item in AddressList)
                                {
                                    if (AddressList.Count > 1)
                                    {
                                        RecordCombined = true;
                                    }
                                    else
                                    {
                                        RecordCombined = false;
                                    }

                                }

                                if (DistinctOrderId.Count == 1)
                                {
                                    var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                    foreach (var DataItem in ItemData)
                                    {
                                        var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                        ItemData itemData = new ItemData();

                                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                        if (imagesArray != null && imagesArray.Count > 0)
                                        {
                                            Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        }

                                        itemData.Images = Result[0].Images;
                                        itemData.ProductTitle = Result[0].ItemTitle;
                                        //itemData.SalePrice = Result[0].SalePrice.ToString();
                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                        itemData.SalePrice = TotalPrice.ToString();
                                        itemData.SKU = Result[0].SKU;
                                        itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();

                                        ItemDataList.Add(itemData);

                                    }
                                }
                                else
                                {
                                    var ItemData = AddressList.GroupBy(x => x.ItemNumber).Select(x => x.Key).ToList();
                                    foreach (var DataItem in ItemData)
                                    {
                                        var Result = AddressList.Where(x => x.ItemNumber == DataItem).ToList();
                                        ItemData itemData = new ItemData();
                                        //if (DistinctOrderId.Count > 1)
                                        //{
                                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(Result[0].Images);
                                        if (imagesArray != null && imagesArray.Count > 0)
                                        {
                                            Result[0].Images = baseUrl + imagesArray[0].EditedImageUrl;
                                        }
                                        // {
                                        itemData.Images = Result[0].Images;
                                        itemData.ProductTitle = Result[0].ItemTitle;
                                        //itemData.SalePrice = Result[0].SalePrice.ToString();

                                        itemData.Quantity = Result.Select(x => x.Quantity).Sum().ToString();
                                        var TotalPrice = Convert.ToDouble(itemData.Quantity) * Convert.ToDouble(Result[0].SalePrice);
                                        itemData.SalePrice = TotalPrice.ToString();
                                        itemData.SKU = Result[0].SKU;
                                        itemData.salesRecordNo = Result[0].SalesRecordNumber.ToString();
                                        //}
                                        // }

                                        ItemDataList.Add(itemData);

                                    }
                                    //foreach (var item in AddressList)
                                    //{
                                    //    if (AddressList.Count > 1)
                                    //    {
                                    //        item.IsCombined = true;
                                    //        RecordCombined = true;
                                    //        var salesOrdersToCombine = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id && x.LabelURL == null).FirstOrDefault();
                                    //        if (salesOrdersToCombine != null)
                                    //        {
                                    //            salesOrdersToCombine.IsCombined = true;
                                    //            //salesOrdersToCombine.PackingInfo = null;
                                    //            //salesOrdersToCombine.LabelAmount = null;
                                    //            //salesOrdersToCombine.EstimatedDeliveryDate = null;
                                    //            salesOrdersToCombine.CarrierID = null;
                                    //            salesOrdersToCombine.ShipmentID = null;
                                    //            dbContext.SaveChanges();
                                    //        }

                                    //    }
                                    //    else
                                    //    {
                                    //        RecordCombined = false;
                                    //    }
                                    //    var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                                    //    if (imagesArray != null && imagesArray.Count > 0)
                                    //    {
                                    //        item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                                    //    }
                                    //    ItemData itemData = new ItemData
                                    //    {
                                    //        Images = item.Images,
                                    //        ProductTitle = item.ItemTitle,
                                    //        SalePrice = item.SalePrice.ToString(),
                                    //        Quantity = item.Quantity.ToString(),
                                    //        SKU = item.SKU
                                    //    };
                                    //    ItemDataList.Add(itemData);

                                    //}
                                    //var UniqueOrderId = AddressList.GroupBy(x => x.OrderId).Select(x => x.Key).ToList();

                                }
                                salesDataForLabel = new SalesDataForLabelPrinting
                                {
                                    Id = AddressList[0].Id,
                                    SalesRecordNumber = AddressList[0].SalesRecordNumber,
                                    UserId = AddressList[0].UserId,
                                    BuyerFullName = AddressList[0].BuyerFullName,
                                    ItemNumber = AddressList[0].ItemNumber,
                                    ItemTitle = AddressList[0].ItemTitle,
                                    SKU = AddressList[0].SKU,
                                    UPC = AddressList[0].UPC,
                                    IsShipped = AddressList[0].IsShipped,
                                    Quantity = AddressList[0].Quantity,
                                    SalePrice = AddressList[0].SalePrice,
                                    ShippingAndHandling = AddressList[0].ShippingAndHandling,
                                    US_TaX = AddressList[0].US_TaX,
                                    TotalPrice = AddressList[0].TotalPrice,
                                    PaymentMethod = AddressList[0].PaymentMethod,
                                    SaleDate = AddressList[0].SaleDate,
                                    PaidOnDate = AddressList[0].PaidOnDate,
                                    ShippedOnDate = AddressList[0].ShippedOnDate,
                                    ShippedOnDateString = AddressList[0].ShippedOnDateString,
                                    SaleDateConverted = AddressList[0].SaleDateConverted,
                                    Condition = AddressList[0].Condition,
                                    Location = AddressList[0].Location,
                                    IsProcessed = AddressList[0].IsProcessed,
                                    AddedDateTime = AddressList[0].AddedDateTime,
                                    IsMissing = AddressList[0].IsMissing,
                                    NotFoundInInventory = AddressList[0].NotFoundInInventory,
                                    EbaySalesId = AddressList[0].EbaySalesId,
                                    Address = AddressList[0].Address,
                                    IslabelPrint = AddressList[0].IslabelPrint,
                                    ShippingService = AddressList[0].ShippingService,
                                    LabelURL = AddressList[0].LabelURL,
                                    PackingInfo = AddressList[0].PackingInfo,
                                    TrackingId = AddressList[0].TrackingId,
                                    LabelId = AddressList[0].LabelId,
                                    ShippingCost = AddressList[0].ShippingCost,
                                    LabelAmount = AddressList[0].LabelAmount,
                                    EstimatedDeliveryDate = AddressList[0].EstimatedDeliveryDate,
                                    ShipmentID = AddressList[0].ShipmentID,
                                    CarrierID = AddressList[0].CarrierID,
                                    IsScanLabel = AddressList[0].IsScanLabel,
                                    IsCombined = AddressList[0].IsCombined,
                                    IsManifestPrint = AddressList[0].IsManifestPrint,
                                    StoreName = AddressList[0].StoreName,
                                    SkuPackageDepth = AddressList[0].SkuPackageDepth,
                                    SkuPackageLength = AddressList[0].SkuPackageLength,
                                    SkuPackageType = AddressList[0].SkuPackageType,
                                    SkuPackageWidth = AddressList[0].SkuPackageWidth,
                                    SkuShippingProfile = AddressList[0].SkuShippingProfile,
                                    SkuTitle = AddressList[0].SkuTitle,
                                    SkuWeightMajor = AddressList[0].SkuWeightMajor,
                                    SkuWeightMinor = AddressList[0].SkuWeightMinor,
                                    SkuWeightUnit = AddressList[0].SkuWeightUnit,
                                    Images = AddressList[0].Images,
                                    OrderId = AddressList[0].OrderId,
                                    AddressLine1 = AddressObj.addressLine1,
                                    AddressLine2 = AddressObj.addressLine2,
                                    City = AddressObj.city,
                                    postalCode = AddressObj.postalCode,
                                    StateOrProvince = AddressObj.stateOrProvince,
                                    CountryCode = AddressObj.countryCode,
                                    TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                                    Girth = Girth,
                                    ErrorStatus = ErrorStatus,
                                    LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)",
                                    RecordCombined = RecordCombined,
                                    OrderIdToView = OrderIdToView.Remove(OrderIdToView.Length - 1),
                                    ItemDataList = new List<ItemData>()
                                };
                                if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                                {
                                    salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                                    if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                    {
                                        List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                        SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                        salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                        salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                        salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                        if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                        {
                                            salesDataForLabel.ErrorStatus = true;
                                        }

                                    }
                                    if (DistinctOrderId.Count == 1 && salesDataForLabel.IsCombined == true)
                                    {
                                        salesDataForLabel.isMultipleOrder = true;
                                    }
                                    salesDataForLabel.ItemDataList = ItemDataList;

                                }
                                if (DistinctOrderId.Count == 1 && salesDataForLabel.IsCombined == true)
                                {
                                    salesDataForLabel.isMultipleOrder = true;
                                }
                                salesDataForLabel.ItemDataList = ItemDataList;
                                salesDataForLabelPrinting.Add(salesDataForLabel);
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }

                foreach (var item in SalesDataForLabelPrinting_Result.Where(x => x.IsCombined != true).ToList())
                {
                    OrderIdToView = "";
                    Girth = 0;
                    try
                    {
                        bool ErrorStatus = false;
                        var AddressObj = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                        string Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                        if (!string.IsNullOrEmpty(item.PackingInfo))
                        {
                            var PackingInfo = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(item.PackingInfo);
                            if (PackingInfo != null && PackingInfo.ServiceCode != null)
                            {
                                item.SkuPackageDepth = PackingInfo.SkuPackageDepth;
                                item.SkuPackageWidth = PackingInfo.SkuPackageWidth;
                                item.SkuPackageLength = PackingInfo.SkuPackageLength;
                                item.ShippingService = PackingInfo.ServiceCode;
                                item.SkuWeightMajor = PackingInfo.SkuWeightMajor;
                                item.SkuWeightMinor = PackingInfo.SkuWeightMinor;
                                Service = PackingInfo.ServiceCode;
                            }
                        }
                        double Weight = Convert.ToDouble(item.SkuWeightMajor) + (Convert.ToDouble(item.SkuWeightMinor) * 0.0625);

                        var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();
                        Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(item.SkuPackageDepth), Convert.ToDouble(item.SkuPackageWidth), Convert.ToDouble(item.SkuPackageLength));
                        if (ShippingServicesLimitation != null && item.ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                        {
                            item.ShippingService = ShippingServicesLimitation.ServiceCode;
                        }
                        if (Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                        {
                            ErrorStatus = true;
                        }
                        var imagesArray = JsonConvert.DeserializeObject<List<MyArray>>(item.Images);
                        if (imagesArray != null && imagesArray.Count > 0)
                        {
                            item.Images = baseUrl + imagesArray[0].EditedImageUrl;
                        }
                        ItemData itemData = new ItemData
                        {
                            Images = item.Images,
                            ProductTitle = item.ItemTitle,
                            SalePrice = item.SalePrice.ToString(),
                            Quantity = item.Quantity.ToString(),
                            SKU = item.SKU
                        };

                        LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";
                        OrderIdToView = item.OrderId;
                        salesDataForLabel = new SalesDataForLabelPrinting
                        {
                            Id = item.Id,
                            SalesRecordNumber = item.SalesRecordNumber,
                            UserId = item.UserId,
                            BuyerFullName = item.BuyerFullName,
                            ItemNumber = item.ItemNumber,
                            ItemTitle = item.ItemTitle,
                            SKU = item.SKU,
                            UPC = item.UPC,
                            Quantity = item.Quantity,
                            IsShipped = item.IsShipped,
                            SalePrice = item.SalePrice,
                            ShippingAndHandling = item.ShippingAndHandling,
                            US_TaX = item.US_TaX,
                            TotalPrice = item.TotalPrice,
                            PaymentMethod = item.PaymentMethod,
                            SaleDate = item.SaleDate,
                            PaidOnDate = item.PaidOnDate,
                            ShippedOnDate = item.ShippedOnDate,
                            ShippedOnDateString = item.ShippedOnDateString,
                            SaleDateConverted = item.SaleDateConverted,
                            Condition = item.Condition,
                            Location = item.Location,
                            IsProcessed = item.IsProcessed,
                            AddedDateTime = item.AddedDateTime,
                            IsMissing = item.IsMissing,
                            NotFoundInInventory = item.NotFoundInInventory,
                            EbaySalesId = item.EbaySalesId,
                            Address = item.Address,
                            IslabelPrint = item.IslabelPrint,
                            ShippingService = item.ShippingService,
                            LabelURL = item.LabelURL,
                            PackingInfo = item.PackingInfo,
                            TrackingId = item.TrackingId,
                            LabelId = item.LabelId,
                            ShippingCost = item.ShippingCost,
                            LabelAmount = item.LabelAmount,
                            EstimatedDeliveryDate = item.EstimatedDeliveryDate,
                            ShipmentID = item.ShipmentID,
                            CarrierID = item.CarrierID,
                            IsScanLabel = item.IsScanLabel,
                            IsCombined = item.IsCombined,
                            IsManifestPrint = item.IsManifestPrint,
                            StoreName = item.StoreName,
                            SkuPackageDepth = item.SkuPackageDepth,
                            SkuPackageLength = item.SkuPackageLength,
                            SkuPackageType = item.SkuPackageType,
                            SkuPackageWidth = item.SkuPackageWidth,
                            SkuShippingProfile = item.SkuShippingProfile,
                            SkuTitle = item.SkuTitle,
                            SkuWeightMajor = item.SkuWeightMajor,
                            SkuWeightMinor = item.SkuWeightMinor,
                            SkuWeightUnit = item.SkuWeightUnit,
                            Images = item.Images,
                            OrderId = item.OrderId,
                            AddressLine1 = AddressObj.addressLine1,
                            AddressLine2 = AddressObj.addressLine2,
                            City = AddressObj.city,
                            postalCode = AddressObj.postalCode,
                            StateOrProvince = AddressObj.stateOrProvince,
                            CountryCode = AddressObj.countryCode,
                            TotalRecord = SalesDataForLabelPrinting_Result.Count(),
                            Girth = Girth,
                            ErrorStatus = ErrorStatus,
                            LimitMessage = LimitMessage,
                            RecordCombined = RecordCombined,
                            OrderIdToView = OrderIdToView,
                            ItemDataList = new List<ItemData>
                            {
                                itemData
                            }
                        };
                        if (salesDataForLabel.ShippingService == "usps_first_class_mail")
                        {
                            salesDataForLabel.LimitMessage = "Max weight 15.99 oz | Max dimensions " + mailHeight + " x " + mailLength + " x " + mailWidth + "";
                            if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                            {
                                List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(salesDataForLabel.SkuPackageLength),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageWidth),
                                                Convert.ToDouble(salesDataForLabel.SkuPackageDepth)
                                            };
                                SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                salesDataForLabel.SkuPackageLength = SortedListForGirth[0].ToString();
                                salesDataForLabel.SkuPackageWidth = SortedListForGirth[1].ToString();
                                salesDataForLabel.SkuPackageDepth = SortedListForGirth[2].ToString();
                                if (Convert.ToDouble(salesDataForLabel.SkuPackageLength) > 22 || Convert.ToDouble(salesDataForLabel.SkuPackageWidth) > 18 || Convert.ToDouble(salesDataForLabel.SkuPackageDepth) > 15)
                                {
                                    salesDataForLabel.ErrorStatus = true;
                                }

                            }
                        }
                        salesDataForLabelPrinting.Add(salesDataForLabel);
                    }
                    catch (Exception ex)
                    {

                    }
                }
                salesDataForLabelPrinting = salesDataForLabelPrinting.OrderBy(x => x.LabelURL).ToList();
                if (ShipmentCategory == "Combined")
                {
                    salesDataForLabelPrinting = salesDataForLabelPrinting.Where(x => x.IsCombined == true).ToList();
                }
                else if (ShipmentCategory == "Individual")
                {
                    salesDataForLabelPrinting = salesDataForLabelPrinting.Where(x => x.IsCombined != true).ToList();
                }

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
            }
            return PartialView("_GetOrdersForPrinting", salesDataForLabelPrinting);
        }
        // Get Empty rates for Popup View
        [HttpGet]
        public object GetEmptyRatesForPopUp()
        {

            List<GetAllRatesHelper> lst = new List<GetAllRatesHelper>();
            try
            {
                var ShipmentMetaData = dbContext.ShipmentMeta.Take(2).ToList();
                if (ShipmentMetaData != null && ShipmentMetaData.Count > 0)
                {
                    foreach (var ShipmentMeta in ShipmentMetaData)
                    {
                        var ShipmentRates = JsonConvert.DeserializeObject<List<GetShipmentRatesResponseParent>>(ShipmentMeta.ShipmentRates);
                        ShipmentRates = ShipmentRates.OrderByDescending(x => x.shipping_amount.amount).ToList();
                        foreach (var item in ShipmentRates)
                        {
                            GetAllRatesHelper Obj = new GetAllRatesHelper();
                            Obj.amount = item.shipping_amount.amount;
                            Obj.service_type = item.service_type;
                            Obj.package_type = item.package_type;
                            Obj.carrier_id = item.carrier_id;
                            Obj.service_code = item.service_code;
                            Obj.deliverydate = Convert.ToDateTime(item.estimated_delivery_date).ToString("MMM dd");
                            lst.Add(Obj);
                        }
                    }
                }

            }
            catch (Exception e)
            {

            }
            return lst;
        }
        [HttpGet]
        public object ChangeShippingService(int salesRecordNumber,string shippingCode)
        {
            var Result = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == salesRecordNumber).ToList();
            if (Result!= null && Result.Count>0)
            {
                foreach (var item in Result)
                {
                    item.IsCombined = true;
                    item.ShippingService = shippingCode;
                    dbContext.SaveChanges();
                }
            }
            return true;
        }

    }
}