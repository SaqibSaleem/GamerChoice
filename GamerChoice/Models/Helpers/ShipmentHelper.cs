using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper;
using Sku_scanning_app.Models.Helpers.ShippingHelper;
using Sku_scanning_app.Models.Helpers.ShippingHelper.HelpingClasses;
using Sku_scanning_app.Models.Helpers.ShippingHelper.RequestHelpers;
using Sku_scanning_app.Models.Shipping;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.BulkRateShipmentRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.CreateShipmentRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineRequestHelper.GetShipmentRatesRequest;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.GetRatesResponce;
using static Sku_scanning_app.Models.Helpers.ShipEngineHelper.ShipEngineResponseHelper.ShipEngineValidateAddressResponse;

namespace Sku_scanning_app.Models.Helpers
{
    public class ShipmentHelper
    {
        ShipEngineAPI shipEngineAPI = new ShipEngineAPI();
        FromAddress fromAddress = new FromAddress();
        public List<SalesDataForLabelPrinting> ValidateAddressAndGetPrice(string SalesRecordNumbers, string OrderIds, ApplicationDbContext dbContext, bool IsPackingUpdate = false)
        {
            var PackageInfo = "";
            var ShippingService = "";
            var SalesDataForLabelPrinting_Result = new List<SalesDataForLabelPrinting_Result>();
            if (!string.IsNullOrEmpty(SalesRecordNumbers))
            {
                if (SalesRecordNumbers.Contains(","))
                {
                    SalesRecordNumbers = SalesRecordNumbers.Remove(SalesRecordNumbers.Length - 1);
                }
                SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, SalesRecordNumbers, null, null, 1 }).ToList();
            }
            else
            {
                SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { OrderIds, SalesRecordNumbers, null, null, 1 }).ToList();
            }

            string APIName = "ShipmentHelper/ValidateAddressesAndGetShippingRates";
            double Girth = 0;
            try
            {
                var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();

                List<SalesDataForLabelPrinting> SalesDataForLabelPrintingList = new List<SalesDataForLabelPrinting>();
                ToAddress toAddress = new ToAddress();
                List<ItemReteAndDate> ItemReteAndDateList = new List<ItemReteAndDate>();
                CreateShipmentRequestParent CreateShipmentRequestParentObj = new CreateShipmentRequestParent
                {
                    shipments = new List<CreateShipmentShipment>()
                };

                #region Address & Shipment Rate Changes New
                foreach (var item in SalesDataForLabelPrinting_Result)
                {
                    ShippingService = item.ShippingService;
                    var ServiceType = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                    if (IsPackingUpdate)
                    {
                        var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(item.PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                        item.SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                        item.SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                        item.SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                        item.ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                        item.SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                        item.SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;
                        ServiceType = ShippingPackingInfoUpdated.ServiceCode;
                        PackageInfo = ShippingPackingInfoUpdated.PackageType;
                        //SaveAllRates(dbContext,item.Address, item.PackingInfo,item.OrderId);
                    }
                    else
                    {
                        ShippingPackingInfoUpdated Obj = new ShippingPackingInfoUpdated();
                        var Service = ShipEngineAPI.GetServiceTypeEnum(item.ShippingService);
                        if (Service == "usps_first_class_mail" && item.SkuWeightMinor == "16")
                        {
                            item.SkuWeightMinor = "15.99";
                        }
                        else if (Service == "usps_first_class_mail" && item.SkuWeightMinor == "0" && item.SkuWeightMajor == "1")
                        {
                            item.SkuWeightMinor = "15.99";
                            item.SkuWeightMajor = "0";
                        }
                        if (item.ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                        {
                            Obj.ServiceCode = "usps_priority_mail";
                            Obj.PackageType = "flat_rate_padded_envelope";
                        }
                        else
                        {
                            Obj.ServiceCode = Service;
                            Obj.PackageType = "package";
                        }
                        Obj.SkuPackageDepth = item.SkuPackageDepth;
                        Obj.SkuPackageLength = item.SkuPackageLength;
                        Obj.SkuPackageWidth = item.SkuPackageWidth;
                        Obj.SkuWeightMajor = item.SkuWeightMajor;
                        Obj.SkuWeightMinor = item.SkuWeightMinor;
                        var shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(Obj);
                        SaveAllRates(dbContext, item.Address, shippingPackingInfoUpdatedJson, item.OrderId);
                    }
                    SalesDataForLabelPrinting salesDataForLabelPrinting = new SalesDataForLabelPrinting();
                    double? ShippingRate = null;
                    string ShippingExpectedDate = null;
                    string AddressResultCode = null;
                    string AddressResultCodeDescription = null;
                    if (item.CarrierID != null && item.ShipmentID != null)
                    {
                        List<BulkRateShipment> BulkRateShipmentlst = new List<BulkRateShipment>();
                        BulkRateShipment ObjBulkRateShipment = new BulkRateShipment
                        {
                            shipment_ids = item.ShipmentID,
                            carrier_ids = item.CarrierID
                        };
                        BulkRateShipmentlst.Add(ObjBulkRateShipment);

                        var BulkShipmentRate = shipEngineAPI.BulkRateShipment(BulkRateShipmentlst);
                        Thread.Sleep(1000);
                        if (BulkShipmentRate != null && BulkShipmentRate.Count > 0)
                        {
                            var GetShipmentRateResponse = shipEngineAPI.GetRates(item.ShipmentID);
                            foreach (var GetRate in GetShipmentRateResponse)
                            {
                                if (PackageInfo == "" || PackageInfo == null)
                                {

                                    PackageInfo = "package";
                                }
                                if (PackageInfo == "null" || (GetRate.rates.Count > 0 && GetRate.rates[0].carrier_code == "ups"))
                                {
                                    var rate = GetRate.rates.Find(x => x.service_code == ServiceType);
                                    if (rate != null)
                                    {
                                        ShippingRate = Convert.ToDouble(rate.shipping_amount.amount);
                                        ShippingExpectedDate = Convert.ToDateTime(rate.estimated_delivery_date).ToString("MMM dd");
                                        break;
                                    }
                                }
                                else
                                {
                                    if (ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                                    {
                                        PackageInfo = "flat_rate_padded_envelope";
                                    }
                                    var rate = GetRate.rates.Find(x => x.service_code == ServiceType && x.package_type == PackageInfo);
                                    if (rate != null)
                                    {
                                        ShippingRate = Convert.ToDouble(rate.shipping_amount.amount);
                                        ShippingExpectedDate = Convert.ToDateTime(rate.estimated_delivery_date).ToString("MMM dd");
                                        break;
                                    }
                                }
                            }
                        }
                        var sod = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                        if (sod != null)
                        {
                            sod.LabelAmount = ShippingRate;
                            sod.EstimatedDeliveryDate = ShippingExpectedDate;
                            dbContext.SaveChanges();
                        }
                        var ToAddressDetails = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                        if (string.IsNullOrEmpty(AddressResultCodeDescription))
                        {
                            AddressResultCode = "200";
                            AddressResultCodeDescription = "Address Verified Successfully";
                        }
                        if (ToAddressDetails != null)
                        {
                            salesDataForLabelPrinting = new SalesDataForLabelPrinting
                            {
                                BuyerFullName = item.BuyerFullName,
                                SalesRecordNumber = item.SalesRecordNumber,
                                OrderId = item.OrderId.ToString(),
                                SalePrice = item.SalePrice,
                                TotalPrice = item.TotalPrice,
                                SKU = item.SKU,
                                Quantity = item.Quantity,
                                AddressLine1 = ToAddressDetails.addressLine1,
                                AddressLine2 = ToAddressDetails.addressLine2,
                                City = ToAddressDetails.city,
                                StateOrProvince = ToAddressDetails.stateOrProvince,
                                ItemTitle = item.ItemTitle,
                                CountryCode = ToAddressDetails.countryCode,
                                AddedDateTime = item.AddedDateTime,
                                SkuWeightMajor = item.SkuWeightMajor,
                                SkuWeightMinor = item.SkuWeightMinor,
                                SkuWeightUnit = item.SkuWeightUnit,
                                SkuPackageDepth = item.SkuPackageDepth,
                                SkuPackageWidth = item.SkuPackageWidth,
                                SkuPackageLength = item.SkuPackageLength,
                                EstimatedDeliveryDate = ShippingExpectedDate,
                                ShippingService = ServiceType,
                                ShippingCost = ShippingRate,
                                AddressResultCode = AddressResultCode,
                                AddressResultCodeDescription = AddressResultCodeDescription,
                            };
                        }
                    }
                    else
                    {
                        List<ShipEngineValidateAddressRequest> addressesToShip = new List<ShipEngineValidateAddressRequest>();
                        if (item != null)
                        {
                            toAddress = JsonConvert.DeserializeObject<ToAddress>(item.Address);
                            ShipEngineValidateAddressRequest objAddressToShip = new ShipEngineValidateAddressRequest()
                            {
                                address_line1 = toAddress.addressLine1,
                                city_locality = toAddress.city,
                                state_province = toAddress.stateOrProvince,
                                postal_code = toAddress.postalCode,
                                country_code = toAddress.countryCode,
                            };
                            addressesToShip.Add(objAddressToShip);
                        }
                        //Validate Address
                        var resultlist = shipEngineAPI.ShipEngineValidateAddress(addressesToShip);
                        if (resultlist != null && resultlist.Count > 0)
                        {
                            var AddressData = resultlist[0];
                            if (item.SkuWeightMajor == "")
                            {
                                item.SkuWeightMajor = "0";
                            }
                            if (item.SkuWeightMinor == "")
                            {
                                item.SkuWeightMinor = "0";
                            }
                            //var RateValue = Math.Round((Convert.ToDouble(item.SkuWeightMajor) + Convert.ToDouble(item.SkuWeightMinor) / 16));
                            var RateValue = (Convert.ToDouble(item.SkuWeightMajor) * 16) + Convert.ToDouble(item.SkuWeightMinor);
                            if (RateValue < 1)
                            {
                                RateValue = 1;
                            }
                            CreateShipmentRequestParent CreateShipmentRequestParentlist = new CreateShipmentRequestParent
                            {
                                shipments = new List<CreateShipmentShipment>()
                            };
                            CreateShipmentShipment ObjCreateShipmentShipment = new CreateShipmentShipment
                            {
                                validate_address = "no_validation",
                                service_code = ServiceType,
                                ship_to = new CreateShipmentShipTo
                                {
                                    name = item.BuyerFullName,
                                    phone = "123456798",
                                    address_line1 = AddressData.original_address.address_line1,
                                    city_locality = AddressData.original_address.city_locality,
                                    state_province = AddressData.original_address.state_province,
                                    postal_code = AddressData.original_address.postal_code,
                                    country_code = AddressData.original_address.country_code,
                                    address_residential_indicator = "yes"
                                },
                                ship_from = new CreateShipmentShipFrom
                                {
                                    company_name = fromAddress.company_name,
                                    name = fromAddress.name,
                                    phone = fromAddress.phone,
                                    address_line1 = fromAddress.addressLine1,
                                    city_locality = fromAddress.city,
                                    state_province = fromAddress.state_province,
                                    postal_code = fromAddress.postal_code,
                                    country_code = fromAddress.country_code,
                                    address_residential_indicator = "no"
                                },
                                confirmation = "none",
                                insurance_provider = "none",
                                packages = new List<CreateShipmentPackage>
                                {
                                    new CreateShipmentPackage
                                    {
                                        weight = new CreateShipmentWeight()
                                        {
                                            value = Convert.ToDouble(RateValue),
                                            unit = "ounce"
                                        }
                                    }
                                }
                            };

                            CreateShipmentRequestParentlist.shipments.Add(ObjCreateShipmentShipment);
                            var ShipmentResult = shipEngineAPI.CreateShipment(CreateShipmentRequestParentlist);
                            if (ShipmentResult.shipments != null)
                            {
                                List<BulkRateShipment> BulkRateShipmentlst = new List<BulkRateShipment>();
                                foreach (var ShipmentResultitem in ShipmentResult.shipments)
                                {
                                    BulkRateShipment ObjBulkRateShipment = new BulkRateShipment
                                    {
                                        shipment_ids = ShipmentResultitem.shipment_id,
                                        carrier_ids = ShipmentResultitem.carrier_id
                                    };
                                    BulkRateShipmentlst.Add(ObjBulkRateShipment);

                                    var SaleOrderDetails = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == item.SalesRecordNumber && x.SKU == item.SKU).FirstOrDefault();
                                    if (SaleOrderDetails != null)
                                    {
                                        SaleOrderDetails.ShipmentID = ShipmentResultitem.shipment_id;
                                        SaleOrderDetails.CarrierID = ShipmentResultitem.carrier_id;
                                        dbContext.SaveChanges();
                                    }
                                }
                                var BulkShipmentRate = shipEngineAPI.BulkRateShipment(BulkRateShipmentlst);

                                if (BulkShipmentRate != null && BulkShipmentRate.Count > 0)
                                {
                                    var test = BulkShipmentRate[0].shipment_id;
                                    var GetShipmentRateResponse = new List<GetRatesResponceParent>();
                                    GetShipmentRateResponse = shipEngineAPI.GetRates(ShipmentResult.shipments[0].shipment_id);
                                    var Count = 1;
                                    while (GetShipmentRateResponse[0].rates.Count == 0)
                                    {
                                        Count++;
                                        GetShipmentRateResponse = shipEngineAPI.GetRates(ShipmentResult.shipments[0].shipment_id);
                                        Thread.Sleep(800);
                                        if (Count == 5)
                                        {
                                            break;
                                        }
                                    }

                                    foreach (var GetRate in GetShipmentRateResponse)
                                    {
                                        if (PackageInfo == "" || PackageInfo == null)
                                        {
                                            PackageInfo = "package";
                                        }
                                        if (PackageInfo == "null" || (GetRate.rates.Count > 0 && GetRate.rates[0].carrier_code == "ups"))
                                        {
                                            var rate = GetRate.rates.Find(x => x.service_code == ServiceType);
                                            if (rate != null)
                                            {
                                                ShippingRate = Convert.ToDouble(rate.shipping_amount.amount);
                                                ShippingExpectedDate = Convert.ToDateTime(rate.estimated_delivery_date).ToString("MMM dd");
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            if (ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                                            {
                                                PackageInfo = "flat_rate_padded_envelope";
                                            }
                                            var rate = GetRate.rates.Find(x => x.service_code == ServiceType && x.package_type == PackageInfo);
                                            if (rate != null)
                                            {
                                                ShippingRate = Convert.ToDouble(rate.shipping_amount.amount);
                                                ShippingExpectedDate = Convert.ToDateTime(rate.estimated_delivery_date).ToString("MMM dd");
                                                break;
                                            }
                                        }

                                    }


                                }
                            }
                            else
                            {
                                AddressResultCode = "400";
                                AddressResultCodeDescription = ShipmentResult.errors[0].message;
                            }
                            var sod = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();

                            if (resultlist[0].status == "unverified" || resultlist[0].status == "error")
                            {
                                AddressResultCode = resultlist[0].messages[0].code;
                                AddressResultCodeDescription = resultlist[0].messages[0].message;
                                if (sod != null)
                                {
                                    sod.ShipmentID = null;
                                    sod.CarrierID = null;
                                }
                            }
                            dbContext.SaveChanges();
                            if (string.IsNullOrEmpty(AddressResultCodeDescription))
                            {
                                AddressResultCode = "200";
                                AddressResultCodeDescription = "Address Verified Successfully";
                            }
                            if (sod != null && AddressResultCode == "200")
                            {
                                if (IsPackingUpdate == false)
                                {
                                    sod.LabelAmount = ShippingRate;
                                    sod.EstimatedDeliveryDate = ShippingExpectedDate;
                                    dbContext.SaveChanges();
                                }

                            }
                            salesDataForLabelPrinting = new SalesDataForLabelPrinting
                            {
                                BuyerFullName = item.BuyerFullName,
                                SalesRecordNumber = item.SalesRecordNumber,
                                OrderId = item.OrderId.ToString(),
                                SalePrice = item.SalePrice,
                                TotalPrice = item.TotalPrice,
                                SKU = item.SKU,
                                Quantity = item.Quantity,
                                AddressLine1 = resultlist[0].original_address.address_line1,
                                AddressLine2 = resultlist[0].original_address.address_line2,
                                City = resultlist[0].original_address.city_locality,
                                StateOrProvince = resultlist[0].original_address.state_province,
                                ItemTitle = item.ItemTitle,
                                CountryCode = resultlist[0].original_address.country_code,
                                AddedDateTime = item.AddedDateTime,
                                SkuWeightMajor = item.SkuWeightMajor,
                                SkuWeightMinor = item.SkuWeightMinor,
                                SkuWeightUnit = item.SkuWeightUnit,
                                SkuPackageDepth = item.SkuPackageDepth,
                                SkuPackageWidth = item.SkuPackageWidth,
                                SkuPackageLength = item.SkuPackageLength,
                                ShippingService = ServiceType,
                                AddressResultCode = AddressResultCode,
                                AddressResultCodeDescription = AddressResultCodeDescription,
                                ShippingCost = ShippingRate,
                                EstimatedDeliveryDate = ShippingExpectedDate,
                            };
                        }
                    }
                    if (salesDataForLabelPrinting != null)
                    {
                        var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == salesDataForLabelPrinting.ShippingService).FirstOrDefault();
                        if (ShippingServicesLimitation != null)
                        {
                            double Weight = Convert.ToDouble(salesDataForLabelPrinting.SkuWeightMajor) + (Convert.ToDouble(salesDataForLabelPrinting.SkuWeightMinor) * 0.0625);

                            Girth = CalculateGirth(Convert.ToDouble(salesDataForLabelPrinting.SkuPackageDepth), Convert.ToDouble(salesDataForLabelPrinting.SkuPackageWidth), Convert.ToDouble(salesDataForLabelPrinting.SkuPackageLength));
                            salesDataForLabelPrinting.Girth = Girth;
                            salesDataForLabelPrinting.ShippingService = ShippingServicesLimitation.ServiceCode;

                            if (salesDataForLabelPrinting.Girth > Convert.ToDouble(ShippingServicesLimitation.LengthGirth) || Weight > Convert.ToDouble(ShippingServicesLimitation.MaxWeight))
                            {
                                salesDataForLabelPrinting.ErrorStatus = true;
                            }
                            salesDataForLabelPrinting.LimitMessage = "Max weight " + ShippingServicesLimitation.MaxWeight + " lbs | Max dimensions " + ShippingServicesLimitation.LengthGirth + " (length + girth)";
                        }
                        salesDataForLabelPrinting.OrderIdToView = salesDataForLabelPrinting.OrderId;
                        SalesDataForLabelPrintingList.Add(salesDataForLabelPrinting);
                    }
                }
                #endregion

                return SalesDataForLabelPrintingList;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.Message, false);
                return new List<SalesDataForLabelPrinting>();
            }
        }

        public double CalculateGirth(double SkuPackageDepth, double SkuPackageWidth, double SkuPackageLength)
        {
            List<double> SortedListForGirth = new List<double>
            {
                SkuPackageDepth,
                SkuPackageWidth,
                SkuPackageLength
            };
            SortedListForGirth = SortedListForGirth.OrderBy(x => x).ToList();
            var Girth = (SortedListForGirth[0] + SortedListForGirth[1]) * 2;
            return Girth;
        }

        private void SaveAllRates(ApplicationDbContext dbContext, string Address, string PackingInfo, string OrderId)
        {
            ToAddress toAddress = JsonConvert.DeserializeObject<ToAddress>(Address);
            List<ShipEngineValidateAddressRequest> addressesToShip = new List<ShipEngineValidateAddressRequest>();
            ShipEngineValidateAddressRequest objAddressToShip = new ShipEngineValidateAddressRequest()
            {
                address_line1 = toAddress.addressLine1,
                city_locality = toAddress.city,
                state_province = toAddress.stateOrProvince,
                postal_code = toAddress.postalCode,
                country_code = toAddress.countryCode,
            };
            addressesToShip.Add(objAddressToShip);
            var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);

            var ServiceTypes = ConstantHelpers.ServiceTypes;
            foreach (var ServiceType in ServiceTypes)
            {
                GetShipmentRatesRequestParent getShipmentRatesRequestParent = new GetShipmentRatesRequestParent
                {
                    carrier_id = ServiceType,
                    from_country_code = fromAddress.country_code,
                    from_postal_code = fromAddress.postal_code,
                    to_country_code = "US",
                    to_postal_code = toAddress.postalCode,
                    to_city_locality = toAddress.city,
                    to_state_province = toAddress.stateOrProvince,
                    weight = new RatesWeight()
                    {

                        value = (double.Parse(ShippingPackingInfoUpdated.SkuWeightMajor) * 16) + double.Parse(ShippingPackingInfoUpdated.SkuWeightMinor),
                        unit = "ounce",
                    },
                    dimensions = new RatesDimensions()
                    {
                        unit = "inch",
                        length = double.Parse(ShippingPackingInfoUpdated.SkuPackageLength),
                        width = double.Parse(ShippingPackingInfoUpdated.SkuPackageWidth),
                        height = double.Parse(ShippingPackingInfoUpdated.SkuPackageDepth),
                    },
                    confirmation = "none",
                    address_residential_indicator = "no"
                };
                var GetShipmentRatesResponseParent = shipEngineAPI.GetShipmentRates(getShipmentRatesRequestParent);
                ////var Service = ShipEngineAPI.GetServiceTypeEnum(SalesDataForLabelPrinting.ShippingService);
                ////var NewRate = shipmentRates.Find(x => x.service_code == Service);

                GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.OrderByDescending(x => x.shipping_amount.amount).ToList();

                //GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.Where(x=>x.package_type== "package" || x.package_type== null).GroupBy(item => item.service_type)
                //    .Select(grp => grp.Aggregate((min, cur) =>
                //    (min == null || cur.shipping_amount.amount < min.shipping_amount.amount) ? cur : min)).OrderByDescending(x => x.shipping_amount.amount).ToList();

                if (GetShipmentRatesResponseParent != null && GetShipmentRatesResponseParent.Count > 0)
                {
                    var jsonString = JsonConvert.SerializeObject(GetShipmentRatesResponseParent);
                    var ShipmentMeta = dbContext.ShipmentMeta.Where(x => x.OrderId == OrderId && x.CarrierId == ServiceType).FirstOrDefault();
                    if (ShipmentMeta != null)
                    {
                        ShipmentMeta.ShipmentRates = jsonString;
                        ShipmentMeta.OrderDimensions = PackingInfo;
                    }
                    else
                    {
                        ShipmentMeta = new ShipmentMeta
                        {
                            OrderId = OrderId,
                            ShipmentRates = jsonString,
                            CarrierId = ServiceType,
                            OrderDimensions = PackingInfo
                        };
                        dbContext.ShipmentMeta.Add(ShipmentMeta);
                    }
                    dbContext.SaveChanges();
                }
            }
        }

        public object GetRatesWhilePicking(string SalesRecordNumbers, ApplicationDbContext dbContext, bool IsPackingUpdate = false)
        {
            try
            {
                var SalesDataForLabelPrinting_Result = new List<SalesDataForLabelPrinting_Result>();
                var CarrierUSPS = ConstantHelpersShippingLabels.USPS;
                var CarrierUPS = ConstantHelpersShippingLabels.UPS;
                var resultlist = new List<ParentValidateAddress>();
                //var ShippingServicesLimitations = dbContext.Shipping_Services_Limitations.ToList();
                ToAddress toAddress = new ToAddress();
                ShipmentHelper shipmentHelper = new ShipmentHelper();
                string AddressResultCode = null;
                double Girth = 0;
                var shippingPackingInfoUpdatedJson = "";
                string AddressResultCodeDescription = null;
                //if (!string.IsNullOrEmpty(SalesRecordNumbers))
                //{
                //    if (SalesRecordNumbers.Contains(","))
                //    {
                //        SalesRecordNumbers = SalesRecordNumbers.Remove(SalesRecordNumbers.Length - 1);
                //    }
                //    SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, SalesRecordNumbers, null, null, 1 }).ToList();
                //}
                //else
                //{
                SalesDataForLabelPrinting_Result = dbContext.SalesDataForLabelPrinting_Result.FromSqlRaw("SpGetDataForOrderLabelPrint @p0, @p1, @p2, @p3,@p4", parameters: new object[] { null, SalesRecordNumbers, null, null, 1 }).ToList();
                //}
                if (SalesDataForLabelPrinting_Result != null && SalesDataForLabelPrinting_Result.Count > 0)
                {
                    var DistinctResult = SalesDataForLabelPrinting_Result.FirstOrDefault();
                    var Package = "";
                    var Service = "";
                    AddressResultCode = DistinctResult.ErrorCode;
                    if (DistinctResult != null)
                    {
                        if (DistinctResult.PackingInfo != null)
                        {
                            var ShippingPackingInfoUpdated = JsonConvert.DeserializeObject<ShippingPackingInfoUpdated>(DistinctResult.PackingInfo); //JsonConvert.SerializeObject(shippingPackingInfoUpdated);
                            DistinctResult.SkuPackageDepth = ShippingPackingInfoUpdated.SkuPackageDepth;
                            DistinctResult.SkuPackageWidth = ShippingPackingInfoUpdated.SkuPackageWidth;
                            DistinctResult.SkuPackageLength = ShippingPackingInfoUpdated.SkuPackageLength;
                            DistinctResult.ShippingService = ShippingPackingInfoUpdated.ServiceCode;
                            DistinctResult.SkuWeightMajor = ShippingPackingInfoUpdated.SkuWeightMajor;
                            DistinctResult.SkuWeightMinor = ShippingPackingInfoUpdated.SkuWeightMinor;
                            Package = ShippingPackingInfoUpdated.PackageType;
                            Service = DistinctResult.ShippingService;
                            shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(ShippingPackingInfoUpdated);
                        }
                        else
                        {
                            Service = ShipEngineAPI.GetServiceTypeEnum(DistinctResult.ShippingService);
                            ShippingPackingInfoUpdated Obj = new ShippingPackingInfoUpdated();
                            Obj.SkuPackageDepth = DistinctResult.SkuPackageDepth;
                            Obj.SkuPackageWidth = DistinctResult.SkuPackageWidth;
                            Obj.SkuPackageLength = DistinctResult.SkuPackageLength;
                            Obj.ServiceCode = Service;
                            Obj.SkuWeightMajor = DistinctResult.SkuWeightMajor;
                            Obj.SkuWeightMinor = DistinctResult.SkuWeightMinor;
                            if (DistinctResult.ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                            {
                                Package = "flat_rate_padded_envelope";
                            }
                            if (DistinctResult.ShippingService == "USPSPriorityFlatRateBox")
                            {
                                Package = "small_flat_rate_box";
                            }
                            else if (Package == "" || Package == null)
                            {
                                Package = "package";
                            }
                            Obj.PackageType = Package;

                            shippingPackingInfoUpdatedJson = JsonConvert.SerializeObject(Obj);
                        }


                        //var ShippingServicesLimitation = ShippingServicesLimitations.Where(x => x.ServiceCode == Service).FirstOrDefault();

                        var ErrorStatus = false;


                        if (Service == "usps_first_class_mail")
                        {
                            if (DistinctResult.SkuWeightMinor == "16" && DistinctResult.SkuWeightMajor == "0")
                            {
                                DistinctResult.SkuWeightMinor = "15.99";
                                DistinctResult.SkuWeightMajor = "0";
                            }
                            else if (DistinctResult.SkuWeightMinor == "0" && DistinctResult.SkuWeightMajor == "1")
                            {
                                DistinctResult.SkuWeightMinor = "15.99";
                                DistinctResult.SkuWeightMajor = "0";
                            }
                            if (Convert.ToDouble(DistinctResult.SkuPackageLength) > 22 || Convert.ToDouble(DistinctResult.SkuPackageWidth) > 18 || Convert.ToDouble(DistinctResult.SkuPackageDepth) > 15)
                            {
                                List<double> SortedListForGirth = new List<double>
                                            {
                                                Convert.ToDouble(DistinctResult.SkuPackageLength),
                                                Convert.ToDouble(DistinctResult.SkuPackageWidth),
                                                Convert.ToDouble(DistinctResult.SkuPackageDepth)
                                            };
                                SortedListForGirth = SortedListForGirth.OrderByDescending(x => x).ToList();
                                DistinctResult.SkuPackageLength = SortedListForGirth[0].ToString();
                                DistinctResult.SkuPackageWidth = SortedListForGirth[1].ToString();
                                DistinctResult.SkuPackageDepth = SortedListForGirth[2].ToString();

                                if (Convert.ToDouble(DistinctResult.SkuPackageLength) > 22 || Convert.ToDouble(DistinctResult.SkuPackageWidth) > 18 || Convert.ToDouble(DistinctResult.SkuPackageDepth) > 15)
                                {
                                    ErrorStatus = true;
                                }

                            }
                        }
                        else
                        {
                            double Weight = Convert.ToDouble(DistinctResult.SkuWeightMajor) * 16 + (Convert.ToDouble(DistinctResult.SkuWeightMinor));
                            //Girth = shipmentHelper.CalculateGirth(Convert.ToDouble(DistinctResult.SkuPackageDepth), Convert.ToDouble(DistinctResult.SkuPackageWidth), Convert.ToDouble(DistinctResult.SkuPackageLength));
                            //var maxLimit = Convert.ToDouble(ShippingServicesLimitation.MaxWeight) * 16;
                            //var maxLimitGirth = Convert.ToDouble(ShippingServicesLimitation.LengthGirth);
                            //if (DistinctResult.ShippingService != "USPSPriorityMailPaddedFlatRateEnvelope")
                            //{
                            //    DistinctResult.ShippingService = ShippingServicesLimitation.ServiceCode;
                            //}
                            //if (Girth > maxLimitGirth || Weight >= maxLimit)
                            //{
                            //    ErrorStatus = true;
                            //}
                        }
                        if (DistinctResult.ShippingService == "USPSPriorityMailPaddedFlatRateEnvelope")
                        {
                            Package = "flat_rate_padded_envelope";
                        }
                        if (DistinctResult.ShippingService == "USPSPriorityFlatRateBox")
                        {
                            Package = "small_flat_rate_box";
                        }
                        else if (Package == "" || Package == null)
                        {
                            Package = "package";
                        }

                        List<ShipEngineValidateAddressRequest> addressesToShip = new List<ShipEngineValidateAddressRequest>();

                        toAddress = JsonConvert.DeserializeObject<ToAddress>(DistinctResult.Address);
                        ShipEngineValidateAddressRequest objAddressToShip = new ShipEngineValidateAddressRequest()
                        {
                            address_line1 = toAddress.addressLine1,
                            address_line2 = toAddress.addressLine2,
                            city_locality = toAddress.city,
                            state_province = toAddress.stateOrProvince,
                            postal_code = toAddress.postalCode,
                            country_code = toAddress.countryCode,
                        };
                        addressesToShip.Add(objAddressToShip);

                        //Validate Address
                        if (DistinctResult.IsAddressVerified != true)
                        {
                            resultlist = shipEngineAPI.ShipEngineValidateAddress(addressesToShip);
                            if (resultlist[0].status == "unverified" || resultlist[0].status == "error" || (resultlist[0].messages != null && resultlist[0].messages.Count>0))
                            {
                                AddressResultCode = resultlist[0].messages[0].code;
                                AddressResultCodeDescription = resultlist[0].messages[0].message;
                                var GetData = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == DistinctResult.SalesRecordNumber).ToList();
                                if (GetData != null && GetData.Count > 0)
                                {
                                    foreach (var item in GetData)
                                    {
                                        var data = dbContext.SalesOrderDetails.Where(x => x.Id == item.Id).FirstOrDefault();
                                        if (data != null)
                                        {
                                            data.ErrorCode = AddressResultCode;
                                            data.ErrorDescription = AddressResultCodeDescription;
                                            data.IsAddressVerified = false;
                                            data.PackingInfo = shippingPackingInfoUpdatedJson;
                                            dbContext.SaveChanges();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                AddressResultCode = "200";
                                AddressResultCodeDescription = "Address Verified Successfully";

                            }
                        }

                        if (AddressResultCode == "200")
                        {
                            var ServiceTypes = ConstantHelpers.ServiceTypes;

                            GetShipmentRatesRequestParent getShipmentRatesRequestParent = new GetShipmentRatesRequestParent
                            {

                                from_country_code = fromAddress.country_code,
                                from_postal_code = fromAddress.postal_code,
                                to_country_code = toAddress.countryCode,
                                to_postal_code = toAddress.postalCode,
                                to_city_locality = toAddress.city,
                                to_state_province = toAddress.stateOrProvince,
                                weight = new RatesWeight()
                                {

                                    value = (double.Parse(DistinctResult.SkuWeightMajor) * 16) + double.Parse(DistinctResult.SkuWeightMinor),
                                    unit = "ounce",
                                },
                                dimensions = new RatesDimensions()
                                {
                                    unit = "inch",
                                    length = double.Parse(DistinctResult.SkuPackageLength),
                                    width = double.Parse(DistinctResult.SkuPackageWidth),
                                    height = double.Parse(DistinctResult.SkuPackageDepth),
                                },
                                confirmation = "none",
                                address_residential_indicator = "no"
                            };
                            var GetShipmentRatesResponseParent = shipEngineAPI.GetShipmentRates(getShipmentRatesRequestParent);

                            //GetShipmentRatesResponseParent = GetShipmentRatesResponseParent.OrderByDescending(x => x.shipping_amount.amount).ToList();

                            if (GetShipmentRatesResponseParent != null && GetShipmentRatesResponseParent.Count > 0)
                            {
                                var USPS = GetShipmentRatesResponseParent.Where(x => x.carrier_id == CarrierUSPS).ToList();
                                var UPS = GetShipmentRatesResponseParent.Where(x => x.carrier_id == CarrierUPS).ToList();
                                if (USPS != null && USPS.Count > 0)
                                {
                                    var Result = USPS.Where(x => x.service_code == Service && x.package_type == Package).FirstOrDefault();
                                    if (Result != null)
                                    {
                                        var GetData = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == DistinctResult.SalesRecordNumber).ToList();
                                        if (GetData != null && GetData.Count > 0)
                                        {
                                            foreach (var itemdata in GetData)
                                            {
                                                var data = dbContext.SalesOrderDetails.Where(x => x.Id == itemdata.Id).FirstOrDefault();
                                                if (data != null)
                                                {
                                                    data.LabelAmount = Result.shipping_amount.amount;
                                                    data.EstimatedDeliveryDate = Convert.ToDateTime(Result.estimated_delivery_date).ToString("MMM dd");
                                                    data.PackingInfo = shippingPackingInfoUpdatedJson;
                                                    data.ErrorCode = AddressResultCode;
                                                    data.IsAddressVerified = true;
                                                    data.ErrorDescription = AddressResultCodeDescription;
                                                    dbContext.SaveChanges();
                                                }
                                            }
                                        }
                                    }
                                    USPS = USPS.OrderByDescending(x => x.shipping_amount.amount).ToList();
                                    var jsonUSPS = JsonConvert.SerializeObject(USPS);
                                    var ShipmentMetaUSPS = dbContext.ShipmentMeta.Where(x => x.OrderId == DistinctResult.OrderId && x.CarrierId == "se-2181513").FirstOrDefault();
                                    if (ShipmentMetaUSPS != null)
                                    {
                                        ShipmentMetaUSPS.ShipmentRates = jsonUSPS;
                                        ShipmentMetaUSPS.OrderDimensions = shippingPackingInfoUpdatedJson;
                                    }
                                    else
                                    {
                                        ShipmentMetaUSPS = new ShipmentMeta
                                        {
                                            OrderId = DistinctResult.OrderId,
                                            ShipmentRates = jsonUSPS,
                                            CarrierId = CarrierUSPS,
                                            OrderDimensions = shippingPackingInfoUpdatedJson
                                        };
                                        dbContext.ShipmentMeta.Add(ShipmentMetaUSPS);
                                    }
                                    dbContext.SaveChanges();
                                }
                                if (UPS != null && UPS.Count > 0)
                                {
                                    var Result = UPS.Where(x => x.service_code == Service).FirstOrDefault();
                                    if (Result != null)
                                    {
                                        var GetData = dbContext.SalesOrderDetails.Where(x => x.SalesRecordNumber == DistinctResult.SalesRecordNumber).ToList();
                                        if (GetData != null && GetData.Count > 0)
                                        {
                                            foreach (var itemdata in GetData)
                                            {
                                                var data = dbContext.SalesOrderDetails.Where(x => x.Id == itemdata.Id).FirstOrDefault();
                                                if (data != null)
                                                {
                                                    data.LabelAmount = Result.shipping_amount.amount;
                                                    data.EstimatedDeliveryDate = Convert.ToDateTime(Result.estimated_delivery_date).ToString("MMM dd");
                                                    data.PackingInfo = shippingPackingInfoUpdatedJson;
                                                    data.IsAddressVerified = true;
                                                    data.ErrorCode = AddressResultCode;
                                                    data.ErrorDescription = AddressResultCodeDescription;
                                                    dbContext.SaveChanges();
                                                }
                                            }
                                        }
                                    }
                                    UPS = UPS.OrderByDescending(x => x.shipping_amount.amount).ToList();
                                    var jsonString = JsonConvert.SerializeObject(UPS);
                                    var ShipmentMeta = dbContext.ShipmentMeta.Where(x => x.OrderId == DistinctResult.OrderId && x.CarrierId == "se-2181520").FirstOrDefault();
                                    if (ShipmentMeta != null)
                                    {
                                        ShipmentMeta.ShipmentRates = jsonString;
                                        ShipmentMeta.OrderDimensions = shippingPackingInfoUpdatedJson;
                                    }
                                    else
                                    {
                                        ShipmentMeta = new ShipmentMeta
                                        {
                                            OrderId = DistinctResult.OrderId,
                                            ShipmentRates = jsonString,
                                            CarrierId = CarrierUPS,
                                            OrderDimensions = shippingPackingInfoUpdatedJson
                                        };
                                        dbContext.ShipmentMeta.Add(ShipmentMeta);
                                    }
                                    dbContext.SaveChanges();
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
    }
}
