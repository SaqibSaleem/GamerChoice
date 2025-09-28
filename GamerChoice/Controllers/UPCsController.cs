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
using static Sku_scanning_app.Models.Helpers.UPC_Helpers;

namespace Sku_scanning_app.Controllers
{
    [Route("api/upc")]
    [ApiController]
    public class UPCsController : ControllerBase
    {
        protected readonly ApplicationDbContext dbContext;
        [Obsolete]
        public static IHostingEnvironment _environment;
        public UPCsController(ApplicationDbContext context, IHostingEnvironment environment)
        {
            dbContext = context;
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/upc/";
        string LogMessage = "";

        ReturnMessage returnMessage = new ReturnMessage();
        ConstantHelpers constantHelpers = new ConstantHelpers();

        [Route("AddUPCandSKU")]
        public object AddUPCandSKU(Helper_UPCs UPCobject)
        {
            try
            {
                APIName = APIName + "AddUPCandSKU";
                LogMessage = ConstantHelpers.AddData;

                string Sku_string = UPCobject.SKU == null ? null : UPCobject.SKU.ToString();
                Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                UPCobject.SKU = Sku_string;

                var UPC = dbContext.UPCs.Where(x => x.UPC == UPCobject.UPC).FirstOrDefault();
                if (UPC != null)
                {
                    var sku = dbContext.SKUs.Where(x => x.UPC == UPCobject.UPC && x.SKU == Sku_string).FirstOrDefault();
                    if (sku == null) // upc already exist but sku not exist then add only sku 
                    {
                        sku = new SKUs()
                        {
                            UPC = UPCobject.UPC,
                            UniqueID = UPCobject.UniqueID,
                            Condition = UPCobject.Condition,
                            SKU = Sku_string,
                            SkuTitle = UPCobject.ProductName,
                        };
                        dbContext.SKUs.Add(sku);
                        dbContext.SaveChanges();
                        returnMessage.Message = "UPC already exists. New SKU is added for UPC.";
                    }
                    else // upc and sku already exist
                    {
                        returnMessage.Message = "UPC and SKU already Exist";
                    }
                }
                else //if (UPC == null)
                {
                    UPC = new UPCs()
                    {
                        UPC = UPCobject.UPC,
                        SKU = Sku_string,
                        UniqueID = UPCobject.UniqueID,
                        ProductName = UPCobject.ProductName,
                        Platform = UPCobject.Platform,
                        Category = UPCobject.Category,
                        Condition = UPCobject.Condition,
                        ASIN = UPCobject.ASIN,
                        EPID = UPCobject.EPID,
                        ProductShortName = UPCobject.ProductShortName,
                        RealeaseYear = UPCobject.RealeaseYear,
                        Verified = UPCobject.Verified,
                        GameName = UPCobject.GameName,
                        CoverPicture = UPCobject.CoverPicture,
                        Brand = UPCobject.Brand,
                        CompatibleProduct = UPCobject.CompatibleProduct,
                        Type = UPCobject.Type,
                        Connectivity = UPCobject.Connectivity,
                        CompatibleModel = UPCobject.CompatibleModel,
                        Color = UPCobject.Color,
                        Material = UPCobject.Material,
                        CableLength = UPCobject.CableLength,
                        MPN = UPCobject.MPN,
                        Features = UPCobject.Features,
                        WirelessRange = UPCobject.WirelessRange,
                        BundleDescription = UPCobject.BundleDescription
                    };
                    dbContext.UPCs.Add(UPC);
                    var sku = new SKUs()
                    {
                        UPC = UPCobject.UPC,
                        UniqueID = UPCobject.UniqueID,
                        Condition = UPCobject.Condition,
                        SKU = Sku_string,
                        SkuTitle = UPCobject.ProductName
                    };
                    dbContext.SKUs.Add(sku);
                    dbContext.SaveChanges();
                    returnMessage.Message = "UPC added successfully";
                }
                ConstantHelpers.ApiLogs(APIName, returnMessage.Message, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("UpdateUPCandSKU")]
        public object UpdateUPCandSKU(Helper_UPCs UPCobject)
        {
            try
            {
                APIName = APIName + "UpdateUPCandSKU";
                LogMessage = ConstantHelpers.UpdateData;

                string Sku_string = UPCobject.SKU == null ? null : UPCobject.SKU.ToString();
                Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                UPCobject.SKU = Sku_string;

                var UPC = dbContext.UPCs.Where(x => x.UPC == UPCobject.UPC).FirstOrDefault();
                if (UPC != null)
                {
                    UPC.UPC = UPCobject.UPC ?? UPC.UPC;
                    UPC.SKU = Sku_string ?? UPC.SKU;
                    UPC.UniqueID = UPCobject.UniqueID ?? UPC.UniqueID;
                    UPC.ProductName = UPCobject.ProductName ?? UPC.ProductName;
                    UPC.Platform = UPCobject.Platform ?? UPC.Platform;
                    UPC.Category = UPCobject.Category ?? UPC.Category;
                    UPC.Condition = UPCobject.Condition ?? UPC.Condition;
                    UPC.ASIN = UPCobject.ASIN ?? UPC.ASIN;
                    UPC.EPID = UPCobject.EPID ?? UPC.EPID;
                    UPC.ProductShortName = UPCobject.ProductShortName ?? UPC.ProductShortName;
                    UPC.RealeaseYear = UPCobject.RealeaseYear ?? UPC.RealeaseYear;
                    UPC.Verified = UPCobject.Verified ?? UPC.Verified;
                    UPC.GameName = UPCobject.GameName ?? UPC.GameName;
                    UPC.CoverPicture = UPCobject.CoverPicture ?? UPC.CoverPicture;
                    UPC.Brand = UPCobject.Brand ?? UPC.Brand;
                    UPC.CompatibleProduct = UPCobject.CompatibleProduct ?? UPC.CompatibleProduct;
                    UPC.Type = UPCobject.Type ?? UPC.Type;
                    UPC.Connectivity = UPCobject.Connectivity ?? UPC.Connectivity;
                    UPC.CompatibleModel = UPCobject.CompatibleModel ?? UPC.CompatibleModel;
                    UPC.Color = UPCobject.Color ?? UPC.Color;
                    UPC.Material = UPCobject.Material ?? UPC.Material;
                    UPC.CableLength = UPCobject.CableLength ?? UPC.CableLength;
                    UPC.MPN = UPCobject.MPN ?? UPC.MPN;
                    UPC.Features = UPCobject.Features ?? UPC.Features;
                    UPC.WirelessRange = UPCobject.WirelessRange ?? UPC.WirelessRange;
                    UPC.BundleDescription = UPCobject.BundleDescription ?? UPC.BundleDescription;
                    UPC.UpdatedDateTime = DateTime.Now;

                    dbContext.SaveChanges();
                    var sku = dbContext.SKUs.Where(x => x.UPC == UPCobject.UPC && x.SKU == Sku_string).FirstOrDefault();
                    if (sku != null)
                    {
                        sku.SkuTitle = UPCobject.ProductName ?? sku.SkuTitle;
                        sku.Condition = UPCobject.Condition ?? sku.Condition;
                        sku.UniqueID = UPCobject.UniqueID ?? sku.UniqueID;
                    }
                    dbContext.SaveChanges();
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return UPC;
                }
                else
                {
                    returnMessage.Message = "UPC already exist.";
                    ConstantHelpers.ApiLogs(APIName, returnMessage.Message, true);
                    return returnMessage;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteUPC")]
        public object DeleteUPC(UPCs UPCobject)
        {
            try
            {
                APIName = APIName + "DeleteUPC";
                LogMessage = ConstantHelpers.DeleteData;
                var Upc = dbContext.UPCs.Where(x => x.UPC == UPCobject.UPC).FirstOrDefault();
                if (Upc != null)
                {
                    var SKUs = dbContext.SKUs.Where(x => x.UPC == UPCobject.UPC).ToList();
                    foreach (var sku in SKUs)
                    {
                        dbContext.SKUs.Remove(sku);
                    }
                    dbContext.SaveChanges();
                    returnMessage.Message = "UPC and SKUs deleted successfully";
                }
                else
                {
                    returnMessage.Message = "Invalid UPC.";
                }
                ConstantHelpers.ApiLogs(APIName, returnMessage.Message, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("DeleteSKU")]
        public object DeleteSKU(Helper_UPCs UPCobject)
        {
            try
            {
                string Sku_string = UPCobject.SKU == null ? null : UPCobject.SKU.ToString();
                Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                UPCobject.SKU = Sku_string;

                APIName = APIName + "DeleteSKU";
                LogMessage = ConstantHelpers.DeleteData;
                var SKU = dbContext.SKUs.Where(x => x.SKU == Sku_string).FirstOrDefault();
                dbContext.SKUs.Remove(SKU);
                dbContext.SaveChanges();
                returnMessage.Message = "SKU deleted successfully";
                ConstantHelpers.ApiLogs(APIName, returnMessage.Message, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetUPCsByUPC")]
        public object GetUPCsByUPC(string upc)
        {
            try
            {
               
                APIName = APIName + "GetUPCsByUPC";
                LogMessage = ConstantHelpers.GetData;
                List<UPCandSKU> UPC_List = new List<UPCandSKU>();
                List<UPCs> UPCs = new List<UPCs>();
                if (upc != null)
                {
                    UPCs = dbContext.UPCs.Where(x => x.UPC == upc).ToList();
                }
                else
                {
                    UPCs = dbContext.UPCs.ToList();
                }
                if (UPCs != null && UPCs.Count > 0)
                {
                    foreach (var UPCobject in UPCs)
                    {
                        UPCandSKU UPC = new UPCandSKU();
                        UPC.Id = UPCobject.Id;
                        UPC.UPC = UPCobject.UPC;
                        UPC.SKU = UPCobject.SKU;
                        UPC.UniqueID = UPCobject.UniqueID;
                        UPC.ProductName = UPCobject.ProductName;
                        UPC.Platform = UPCobject.Platform;
                        UPC.Category = UPCobject.Category;
                        UPC.Condition = UPCobject.Condition;
                        UPC.ASIN = UPCobject.ASIN;
                        UPC.EPID = UPCobject.EPID;
                        UPC.ProductShortName = UPCobject.ProductShortName;
                        UPC.RealeaseYear = UPCobject.RealeaseYear;
                        UPC.Verified = UPCobject.Verified;
                        UPC.GameName = UPCobject.GameName;
                        UPC.CoverPicture = UPCobject.CoverPicture;
                        UPC.Brand = UPCobject.Brand;
                        UPC.CompatibleProduct = UPCobject.CompatibleProduct;
                        UPC.Type = UPCobject.Type;
                        UPC.Connectivity = UPCobject.Connectivity;
                        UPC.CompatibleModel = UPCobject.CompatibleModel;
                        UPC.Color = UPCobject.Color;
                        UPC.Material = UPCobject.Material;
                        UPC.CableLength = UPCobject.CableLength;
                        UPC.MPN = UPCobject.MPN;
                        UPC.Features = UPCobject.Features;
                        UPC.WirelessRange = UPCobject.WirelessRange;
                        UPC.BundleDescription = UPCobject.BundleDescription;
                        UPC.AaddedDateTime = UPCobject.AaddedDateTime;
                        UPC.UpdatedDateTime = UPCobject.UpdatedDateTime;
                        UPC.SkuList = dbContext.SKUs.Where(x => x.UPC == UPCobject.UPC).ToList();
                        UPC_List.Add(UPC);
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return UPC_List;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetUPCsBySKU")]
        public object GetUPCsBySKU(string SKU)
        {
            try
            {
                if (SKU != null)
                {
                    SKU = constantHelpers.GetSevenDigitSkuString(SKU);
                }
                APIName = APIName + "GetUPCsBySKU";
                LogMessage = ConstantHelpers.GetData;
                if (SKU != null)
                {
                    var sku = dbContext.SKUs.Where(x => x.SKU == SKU).FirstOrDefault();
                    if (sku != null)
                    {
                        var UPC = dbContext.UPCs.Where(x => x.UPC == sku.UPC).FirstOrDefault();
                        if (UPC != null)
                        {
                            UPC.ProductName = sku.SkuTitle;
                            UPC.UniqueID = sku.UniqueID;
                            UPC.Condition = sku.Condition;
                            UPC.SKU = sku.SKU;
                        }
                        ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                        return UPC;
                    }
                    else
                    {
                        returnMessage.Message = "Invalid SKU.";
                        return returnMessage;
                    }
                }
                else
                {
                    var skus = dbContext.SKUs.ToList();
                    List<UPCs> UPCsList = new List<UPCs>();
                    if (skus != null && skus.Count > 0)
                    {
                        foreach (var sku in skus)
                        {
                            UPCs UPCobj = new UPCs();
                            UPCobj = dbContext.UPCs.Where(x => x.UPC == sku.UPC).FirstOrDefault();
                            if (UPCobj != null)
                            {
                                UPCobj.ProductName = sku.SkuTitle;
                                UPCobj.UniqueID = sku.UniqueID;
                                UPCobj.Condition = sku.Condition;
                                UPCobj.SKU = sku.SKU;
                                UPCsList.Add(UPCobj);
                            }
                        }
                    }
                    ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                    return UPCsList;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        [Route("GetSKUs")]
        public object GetSKUs(string SKU)
        {
            try
            {
                string Sku_string = SKU == null ? null : SKU.ToString();
                if (Sku_string != null)
                {
                    Sku_string = constantHelpers.GetSevenDigitSkuString(Sku_string);
                }

                APIName = APIName + "GetSKUs";
                LogMessage = ConstantHelpers.GetData;
                var data = new object();
                if (Sku_string != null)
                {
                    data = dbContext.SKUs.Where(x => x.SKU == Sku_string).FirstOrDefault();
                }
                else
                {
                    data = dbContext.SKUs.ToList();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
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
