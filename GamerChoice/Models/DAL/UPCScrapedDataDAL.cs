using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RestSharp;
using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;
using static Sku_scanning_app.Models.Helpers.eBayAPIsResponseHelpers.GetMultipleItems;
using static Sku_scanning_app.Models.Helpers.LogsHelper;


namespace Sku_scanning_app.Models.DAL
{
    public class UPCScrapedDataDAL
    {
        ReturnMessage returnMessage = new ReturnMessage();

        public ReturnMessage AddOrUpdateUPCScrapedData(UPCScrapedData AddUPCScrapedDataObj, string APIName, string LogMessage, ApplicationDbContext dbContext)
        {
            bool tryagain = true;
            var responseModel = new UPCScrapedData();
            //  bool isException = false;
            while (tryagain)
            {
                try
                {
                    var UPC = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                    if (UPC == null)
                    {
                        if (AddUPCScrapedDataObj.UniqueID == null)
                        {
                            var UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max();
                            AddUPCScrapedDataObj.UniqueID = UniqueID + 1;
                        }
                        //  UPCScrapedData UpcData = new UPCScrapedData();
                        //if (isException)
                        //{

                        //    dbContext.Entry(UpcData).State = EntityState.Modified;
                        //    dbContext.Remove(UpcData);
                        //    isException = false;
                        //    UpcData = null;
                        //    UpcData = new UPCScrapedData();
                        //}


                        //UpcData.Link = AddUPCScrapedDataObj.Link;
                        //UpcData.ProductName = AddUPCScrapedDataObj.ProductName;
                        //UpcData.UniqueID = AddUPCScrapedDataObj.UniqueID;
                        //UpcData.Category = AddUPCScrapedDataObj.Category;
                        //UpcData.GameName = AddUPCScrapedDataObj.GameName;
                        //UpcData.UPC = AddUPCScrapedDataObj.UPC;
                        //UpcData.Platform = AddUPCScrapedDataObj.Platform;
                        //UpcData.Genre = AddUPCScrapedDataObj.Genre;
                        //UpcData.ASIN = AddUPCScrapedDataObj.ASIN;
                        //UpcData.ePID = AddUPCScrapedDataObj.ePID;
                        //UpcData.PriceChartingID = AddUPCScrapedDataObj.PriceChartingID;
                        //UpcData.ESRB_Rating = AddUPCScrapedDataObj.ESRB_Rating;
                        //UpcData.Publisher = AddUPCScrapedDataObj.Publisher;
                        //UpcData.DiscCount = AddUPCScrapedDataObj.DiscCount;
                        //UpcData.ReleaseYear = AddUPCScrapedDataObj.ReleaseYear;
                        //UpcData.CoverPicture = AddUPCScrapedDataObj.CoverPicture;
                        //UpcData.IsCoverPictureShow = AddUPCScrapedDataObj.IsCoverPictureShow;
                        //UpcData.Isverified = AddUPCScrapedDataObj.Isverified;
                        //UpcData.CategoryID = AddUPCScrapedDataObj.CategoryID;


                        // dbContext.InventoryCorrectionResult.FromSqlRaw("SP_INSERT_UPC_SCRAPED_DATA @p0", parameters: new[] { Location }).ToList();
                        //    dbContext.UPCScrapedData.FromSqlRaw("EXECUTE  dbo.SP_INSERT_UPC_SCRAPED_DATA @ProductName,@UniqueID,@Category,@GameName,@UPC,@Platform,@Genre,@ASIN ,@ePID ,@PriceChartingID ,@ESRB_Rating, @Publisher ,@ReleaseYear ,@CoverPicture ,@IsCoverPictureShow ,@Isverified ,@CategoryID ,@Link ,@AddedDateTime,@UpdatedDateTime , @overrideCoverPicture ,@eggApiResult ,@walMartApiResult ", parameters: new object[] { AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.UniqueID, AddUPCScrapedDataObj.Category, AddUPCScrapedDataObj.GameName, AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.Platform, AddUPCScrapedDataObj.Genre, AddUPCScrapedDataObj.ASIN, AddUPCScrapedDataObj.ePID, AddUPCScrapedDataObj.PriceChartingID, AddUPCScrapedDataObj.ESRB_Rating, AddUPCScrapedDataObj.Publisher, AddUPCScrapedDataObj.ReleaseYear, AddUPCScrapedDataObj.CoverPicture, AddUPCScrapedDataObj.IsCoverPictureShow, AddUPCScrapedDataObj.Isverified, AddUPCScrapedDataObj.CategoryID, AddUPCScrapedDataObj.Link, AddUPCScrapedDataObj.AddedDateTime, AddUPCScrapedDataObj.UpdatedDateTime, null, null,null }).ToList();
                        dbContext.UPCScrapedData.FromSqlRaw("EXECUTE  dbo.SP_INSERT_UPC_SCRAPED_DATA @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7 ,@p8 ,@p9 ,@p10, @p11 ,@p12 ,@p13 ,@p14 ,@p15 ,@p16 ,@p17 ,@p18,@p19 , @p20 ,@p21,@p22,@P23 ", parameters: new object[] { AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.UniqueID, AddUPCScrapedDataObj.Category, AddUPCScrapedDataObj.GameName, AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.Platform, AddUPCScrapedDataObj.Genre, AddUPCScrapedDataObj.ASIN, AddUPCScrapedDataObj.ePID, AddUPCScrapedDataObj.PriceChartingID, AddUPCScrapedDataObj.ESRB_Rating, AddUPCScrapedDataObj.Publisher, AddUPCScrapedDataObj.ReleaseYear, AddUPCScrapedDataObj.DiscCount, AddUPCScrapedDataObj.CoverPicture, AddUPCScrapedDataObj.IsCoverPictureShow, AddUPCScrapedDataObj.Isverified, AddUPCScrapedDataObj.CategoryID, AddUPCScrapedDataObj.Link, AddUPCScrapedDataObj.AddedDateTime, AddUPCScrapedDataObj.UpdatedDateTime, null, null, null }).ToList();
                        //  dbContext.UPCScrapedData.FromSqlRaw("SP_INSERT_UPC_SCRAPED_DATA @ProductName,@UniqueID,@Category,@GameName,@UPC,@Platform,@Genre,@ASIN ,@ePID ,@PriceChartingID ,@ESRB_Rating, @Publisher ,@ReleaseYear ,@CoverPicture ,@IsCoverPictureShow ,@Isverified ,@CategoryID ,@Link ,@AddedDateTime,@UpdatedDateTime , @overrideCoverPicture ,@eggApiResult ,@walMartApiResult ", parameters: new[] { AddUPCScrapedDataObj }).ToList();
                        //  dbContext.UPCScrapedData.Add(UpcData);
                        //  dbContext.SaveChanges();
                        tryagain = false;
                    }
                    else
                    {
                        tryagain = false;
                        if (AddUPCScrapedDataObj.ProductName != UPC.ProductName || AddUPCScrapedDataObj.Category != UPC.Category)
                        {
                            var logs = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_VALUES_IN_LOGS @p0,@p1,@p2", parameters: new object[] { AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.Category }).ToList();
                        }
                        UPC.Link = AddUPCScrapedDataObj.Link ?? UPC.Link;
                        UPC.ProductName = AddUPCScrapedDataObj.ProductName ?? UPC.ProductName;
                        UPC.UniqueID = AddUPCScrapedDataObj.UniqueID ?? UPC.UniqueID;
                        UPC.GameName = AddUPCScrapedDataObj.GameName ?? UPC.GameName;
                        UPC.Platform = AddUPCScrapedDataObj.Platform ?? UPC.Platform;
                        UPC.Genre = AddUPCScrapedDataObj.Genre ?? UPC.Genre;
                        UPC.CategoryID = AddUPCScrapedDataObj.CategoryID ?? UPC.CategoryID;
                        UPC.Category = AddUPCScrapedDataObj.Category ?? UPC.Category;
                        UPC.ESRB_Rating = AddUPCScrapedDataObj.ESRB_Rating ?? UPC.ESRB_Rating;
                        UPC.PriceChartingID = AddUPCScrapedDataObj.PriceChartingID ?? UPC.PriceChartingID;
                        UPC.ePID = AddUPCScrapedDataObj.ePID ?? UPC.ePID;
                        UPC.ASIN = AddUPCScrapedDataObj.ASIN ?? UPC.ASIN;
                        UPC.Publisher = AddUPCScrapedDataObj.Publisher ?? UPC.Publisher;
                        UPC.ReleaseYear = AddUPCScrapedDataObj.ReleaseYear ?? UPC.ReleaseYear;
                        UPC.CoverPicture = AddUPCScrapedDataObj.CoverPicture ?? UPC.CoverPicture;
                        UPC.IsCoverPictureShow = AddUPCScrapedDataObj.IsCoverPictureShow ?? UPC.IsCoverPictureShow;
                        UPC.Isverified = AddUPCScrapedDataObj.Isverified ?? UPC.Isverified;
                        UPC.UpdatedDateTime = DateTime.Now;
                    }
                     

                    responseModel = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                    ApiLogs(APIName, LogMessage, true);
                    returnMessage.Message = "Data added successfully.";
                       returnMessage.code = 200;
                    return returnMessage;
                     
                }
                catch (Exception ex)
                {
                    var keyword = "UC_uniqueid";
                    if ((ex.InnerException != null && ex.InnerException.Message != null && ex.InnerException.Message.Contains(keyword)) || ex.Message.Contains(keyword))
                    {
                        AddUPCScrapedDataObj.UniqueID = null;
                        tryagain = true;
                        // isException = true;
                        // dbContext.Dispose();
                        // dbContext.Remove(UpcData);
                        // goto runAgainUPCScrapedData;
                    }
                    ApiLogs(APIName, ex.ToString(), false);

                    var err = ex;
                    returnMessage.code = 400;
                    returnMessage.Message = ex.ToString();
                    return returnMessage;

                }
            }
            return returnMessage;
            //try
            //{
            //    var UPC = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
            //    if (UPC == null)
            //    {
            //        if (AddUPCScrapedDataObj.UniqueID == null)
            //        {
            //            var UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max();
            //            AddUPCScrapedDataObj.UniqueID = UniqueID + 1;
            //        }
            //        var returnData = CheckUPCandUniqueIdDuplicationInUpcScrapedData(dbContext, AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.UniqueID);
            //        if (returnData != null && returnData.code != null && returnData.code != 200)
            //        {
            //            return returnData;
            //        }
            //        var UpcData = new UPCScrapedData
            //        {
            //            Link = AddUPCScrapedDataObj.Link,
            //            ProductName = AddUPCScrapedDataObj.ProductName,
            //            UniqueID = AddUPCScrapedDataObj.UniqueID,
            //            Category = AddUPCScrapedDataObj.Category,
            //            GameName = AddUPCScrapedDataObj.GameName,
            //            UPC = AddUPCScrapedDataObj.UPC,
            //            Platform = AddUPCScrapedDataObj.Platform,
            //            Genre = AddUPCScrapedDataObj.Genre,
            //            ASIN = AddUPCScrapedDataObj.ASIN,
            //            ePID = AddUPCScrapedDataObj.ePID,
            //            PriceChartingID = AddUPCScrapedDataObj.PriceChartingID,
            //            ESRB_Rating = AddUPCScrapedDataObj.ESRB_Rating,
            //            Publisher = AddUPCScrapedDataObj.Publisher,
            //            DiscCount = AddUPCScrapedDataObj.DiscCount,
            //            ReleaseYear = AddUPCScrapedDataObj.ReleaseYear,
            //            CoverPicture = AddUPCScrapedDataObj.CoverPicture,
            //            IsCoverPictureShow = AddUPCScrapedDataObj.IsCoverPictureShow,
            //            Isverified = AddUPCScrapedDataObj.Isverified,
            //            CategoryID = AddUPCScrapedDataObj.CategoryID
            //        };
            //        dbContext.UPCScrapedData.Add(UpcData);
            //        dbContext.SaveChanges();
            //    }
            //    else
            //    {
            //        if (AddUPCScrapedDataObj.ProductName != UPC.ProductName || AddUPCScrapedDataObj.Category != UPC.Category)
            //        {
            //            dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_VALUES_IN_LOGS @p0,@p1,@p2", parameters: new object[] { AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.Category }).ToList();
            //        }
            //        UPC.Link = AddUPCScrapedDataObj.Link ?? UPC.Link;
            //        UPC.ProductName = AddUPCScrapedDataObj.ProductName ?? UPC.ProductName;
            //        UPC.UniqueID = AddUPCScrapedDataObj.UniqueID ?? UPC.UniqueID;
            //        UPC.GameName = AddUPCScrapedDataObj.GameName ?? UPC.GameName;
            //        UPC.Platform = AddUPCScrapedDataObj.Platform ?? UPC.Platform;
            //        UPC.Genre = AddUPCScrapedDataObj.Genre ?? UPC.Genre;
            //        UPC.CategoryID = AddUPCScrapedDataObj.CategoryID ?? UPC.CategoryID;
            //        UPC.Category = AddUPCScrapedDataObj.Category ?? UPC.Category;
            //        UPC.ESRB_Rating = AddUPCScrapedDataObj.ESRB_Rating ?? UPC.ESRB_Rating;
            //        UPC.PriceChartingID = AddUPCScrapedDataObj.PriceChartingID ?? UPC.PriceChartingID;
            //        UPC.ePID = AddUPCScrapedDataObj.ePID ?? UPC.ePID;
            //        UPC.ASIN = AddUPCScrapedDataObj.ASIN ?? UPC.ASIN;
            //        UPC.Publisher = AddUPCScrapedDataObj.Publisher ?? UPC.Publisher;
            //        UPC.ReleaseYear = AddUPCScrapedDataObj.ReleaseYear ?? UPC.ReleaseYear;
            //        UPC.IsCoverPictureShow = AddUPCScrapedDataObj.IsCoverPictureShow ?? UPC.IsCoverPictureShow;
            //        UPC.Isverified = AddUPCScrapedDataObj.Isverified ?? UPC.Isverified;
            //        UPC.overrideCoverPicture = AddUPCScrapedDataObj.overrideCoverPicture ?? UPC.overrideCoverPicture;
            //        UPC.UpdatedDateTime = DateTime.Now;
            //        //if (UPC.overrideCoverPicture != false)
            //        //{
            //        UPC.CoverPicture = AddUPCScrapedDataObj.CoverPicture ?? UPC.CoverPicture;
            //        //}
            //        dbContext.SaveChanges();

            //    }
            //    ApiLogs(APIName, LogMessage, true);
            //    returnMessage.code = 200;
            //    returnMessage.Message = "Data added successfully.";
            //    return returnMessage;
            //}
            //catch (Exception ex)
            //{
            //    ApiLogs(APIName, ex.ToString(), false);
            //    var err = ex;
            //    returnMessage.code = 400;
            //    returnMessage.Message = ex.ToString();
            //    return returnMessage;
            //}
        }


        public object UPCScrapedData(UPCScrapedDataInfo AddUPCScrapedDataObj, string APIName, string LogMessage, ApplicationDbContext dbContext, string ItemSpecifics = null)
        {
            bool tryagain = true;
            var responseModel = new UPCScrapedData();
          //  bool isException = false;
            while (tryagain)
            {
                try
                {
                    var UPC = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                    if (UPC == null)
                    {
                        if (AddUPCScrapedDataObj.UniqueID == null)
                        {
                            var UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max();
                            AddUPCScrapedDataObj.UniqueID = UniqueID + 1;
                        }
                      //  UPCScrapedData UpcData = new UPCScrapedData();
                        //if (isException)
                        //{
                           
                        //    dbContext.Entry(UpcData).State = EntityState.Modified;
                        //    dbContext.Remove(UpcData);
                        //    isException = false;
                        //    UpcData = null;
                        //    UpcData = new UPCScrapedData();
                        //}
                       
                      
                        //UpcData.Link = AddUPCScrapedDataObj.Link;
                        //UpcData.ProductName = AddUPCScrapedDataObj.ProductName;
                        //UpcData.UniqueID = AddUPCScrapedDataObj.UniqueID;
                        //UpcData.Category = AddUPCScrapedDataObj.Category;
                        //UpcData.GameName = AddUPCScrapedDataObj.GameName;
                        //UpcData.UPC = AddUPCScrapedDataObj.UPC;
                        //UpcData.Platform = AddUPCScrapedDataObj.Platform;
                        //UpcData.Genre = AddUPCScrapedDataObj.Genre;
                        //UpcData.ASIN = AddUPCScrapedDataObj.ASIN;
                        //UpcData.ePID = AddUPCScrapedDataObj.ePID;
                        //UpcData.PriceChartingID = AddUPCScrapedDataObj.PriceChartingID;
                        //UpcData.ESRB_Rating = AddUPCScrapedDataObj.ESRB_Rating;
                        //UpcData.Publisher = AddUPCScrapedDataObj.Publisher;
                        //UpcData.DiscCount = AddUPCScrapedDataObj.DiscCount;
                        //UpcData.ReleaseYear = AddUPCScrapedDataObj.ReleaseYear;
                        //UpcData.CoverPicture = AddUPCScrapedDataObj.CoverPicture;
                        //UpcData.IsCoverPictureShow = AddUPCScrapedDataObj.IsCoverPictureShow;
                        //UpcData.Isverified = AddUPCScrapedDataObj.Isverified;
                        //UpcData.CategoryID = AddUPCScrapedDataObj.CategoryID;


                       // dbContext.InventoryCorrectionResult.FromSqlRaw("SP_INSERT_UPC_SCRAPED_DATA @p0", parameters: new[] { Location }).ToList();
                    //    dbContext.UPCScrapedData.FromSqlRaw("EXECUTE  dbo.SP_INSERT_UPC_SCRAPED_DATA @ProductName,@UniqueID,@Category,@GameName,@UPC,@Platform,@Genre,@ASIN ,@ePID ,@PriceChartingID ,@ESRB_Rating, @Publisher ,@ReleaseYear ,@CoverPicture ,@IsCoverPictureShow ,@Isverified ,@CategoryID ,@Link ,@AddedDateTime,@UpdatedDateTime , @overrideCoverPicture ,@eggApiResult ,@walMartApiResult ", parameters: new object[] { AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.UniqueID, AddUPCScrapedDataObj.Category, AddUPCScrapedDataObj.GameName, AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.Platform, AddUPCScrapedDataObj.Genre, AddUPCScrapedDataObj.ASIN, AddUPCScrapedDataObj.ePID, AddUPCScrapedDataObj.PriceChartingID, AddUPCScrapedDataObj.ESRB_Rating, AddUPCScrapedDataObj.Publisher, AddUPCScrapedDataObj.ReleaseYear, AddUPCScrapedDataObj.CoverPicture, AddUPCScrapedDataObj.IsCoverPictureShow, AddUPCScrapedDataObj.Isverified, AddUPCScrapedDataObj.CategoryID, AddUPCScrapedDataObj.Link, AddUPCScrapedDataObj.AddedDateTime, AddUPCScrapedDataObj.UpdatedDateTime, null, null,null }).ToList();
                        dbContext.UPCScrapedData.FromSqlRaw("EXECUTE  dbo.SP_INSERT_UPC_SCRAPED_DATA @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7 ,@p8 ,@p9 ,@p10, @p11 ,@p12 ,@p13 ,@p14 ,@p15 ,@p16 ,@p17 ,@p18,@p19 , @p20 ,@p21,@p22,@P23 ", parameters: new object[] { AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.UniqueID, AddUPCScrapedDataObj.Category, AddUPCScrapedDataObj.GameName, AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.Platform, AddUPCScrapedDataObj.Genre, AddUPCScrapedDataObj.ASIN, AddUPCScrapedDataObj.ePID, AddUPCScrapedDataObj.PriceChartingID, AddUPCScrapedDataObj.ESRB_Rating, AddUPCScrapedDataObj.Publisher, AddUPCScrapedDataObj.ReleaseYear,AddUPCScrapedDataObj.DiscCount, AddUPCScrapedDataObj.CoverPicture, AddUPCScrapedDataObj.IsCoverPictureShow, AddUPCScrapedDataObj.Isverified, AddUPCScrapedDataObj.CategoryID, AddUPCScrapedDataObj.Link, AddUPCScrapedDataObj.AddedDateTime, AddUPCScrapedDataObj.UpdatedDateTime, null, null,null }).ToList();
                      //  dbContext.UPCScrapedData.FromSqlRaw("SP_INSERT_UPC_SCRAPED_DATA @ProductName,@UniqueID,@Category,@GameName,@UPC,@Platform,@Genre,@ASIN ,@ePID ,@PriceChartingID ,@ESRB_Rating, @Publisher ,@ReleaseYear ,@CoverPicture ,@IsCoverPictureShow ,@Isverified ,@CategoryID ,@Link ,@AddedDateTime,@UpdatedDateTime , @overrideCoverPicture ,@eggApiResult ,@walMartApiResult ", parameters: new[] { AddUPCScrapedDataObj }).ToList();
                      //  dbContext.UPCScrapedData.Add(UpcData);
                      //  dbContext.SaveChanges();
                        tryagain = false;
                    }
                    else
                    {
                        tryagain = false;
                        if (AddUPCScrapedDataObj.ProductName != UPC.ProductName || AddUPCScrapedDataObj.Category != UPC.Category)
                        {
                            var logs = dbContext.Logs.FromSqlRaw("UPDATE_SCRAPED_DATA_VALUES_IN_LOGS @p0,@p1,@p2", parameters: new object[] { AddUPCScrapedDataObj.UPC, AddUPCScrapedDataObj.ProductName, AddUPCScrapedDataObj.Category }).ToList();
                        }
                        UPC.Link = AddUPCScrapedDataObj.Link ?? UPC.Link;
                        UPC.ProductName = AddUPCScrapedDataObj.ProductName ?? UPC.ProductName;
                        UPC.UniqueID = AddUPCScrapedDataObj.UniqueID ?? UPC.UniqueID;
                        UPC.GameName = AddUPCScrapedDataObj.GameName ?? UPC.GameName;
                        UPC.Platform = AddUPCScrapedDataObj.Platform ?? UPC.Platform;
                        UPC.Genre = AddUPCScrapedDataObj.Genre ?? UPC.Genre;
                        UPC.CategoryID = AddUPCScrapedDataObj.CategoryID ?? UPC.CategoryID;
                        UPC.Category = AddUPCScrapedDataObj.Category ?? UPC.Category;
                        UPC.ESRB_Rating = AddUPCScrapedDataObj.ESRB_Rating ?? UPC.ESRB_Rating;
                        UPC.PriceChartingID = AddUPCScrapedDataObj.PriceChartingID ?? UPC.PriceChartingID;
                        UPC.ePID = AddUPCScrapedDataObj.ePID ?? UPC.ePID;
                        UPC.ASIN = AddUPCScrapedDataObj.ASIN ?? UPC.ASIN;
                        UPC.Publisher = AddUPCScrapedDataObj.Publisher ?? UPC.Publisher;
                        UPC.ReleaseYear = AddUPCScrapedDataObj.ReleaseYear ?? UPC.ReleaseYear;
                        UPC.CoverPicture = AddUPCScrapedDataObj.CoverPicture ?? UPC.CoverPicture;
                        UPC.IsCoverPictureShow = AddUPCScrapedDataObj.IsCoverPictureShow ?? UPC.IsCoverPictureShow;
                        UPC.Isverified = AddUPCScrapedDataObj.Isverified ?? UPC.Isverified;
                        UPC.UpdatedDateTime = DateTime.Now;
                    }
                    if (ItemSpecifics != null)
                    {
                        var Specifics = dbContext.UPCFieldsData.Where(x => x.UPC == AddUPCScrapedDataObj.UPC).FirstOrDefault();
                        if (Specifics != null)
                        {
                            Specifics.FieldValues = ItemSpecifics;
                            dbContext.SaveChanges();
                            
                        }
                        else
                        {
                            UPCFieldsData uPCFieldsData = new UPCFieldsData
                            {
                                CategoryId = AddUPCScrapedDataObj.CategoryID,
                                UniqueId = (int)AddUPCScrapedDataObj.UniqueID,
                                UPC = AddUPCScrapedDataObj.UPC,
                                FieldValues = ItemSpecifics,
                                IsScraped = false,
                                UpdatedDateTime = DateTime.Now
                            };
                            dbContext.UPCFieldsData.Add(uPCFieldsData);
                            dbContext.SaveChanges();
                            
                        }
                    }
                   
                    responseModel = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                    ApiLogs(APIName, LogMessage, true);
                    returnMessage.Message = "Data added successfully.";
                   // return UPC;
                }
                catch (Exception ex)
                {
                    var keyword = "UC_uniqueid";
                    if ((ex.InnerException !=null && ex.InnerException.Message!=null && ex.InnerException.Message.Contains(keyword)) || ex.Message.Contains(keyword))
                    {
                        AddUPCScrapedDataObj.UniqueID = null;
                        tryagain = true;
                       // isException = true;
                       // dbContext.Dispose();
                        // dbContext.Remove(UpcData);
                        // goto runAgainUPCScrapedData;
                    }
                    ApiLogs(APIName, ex.ToString(), false);
                   // var err = ex;
                   // return ex.ToString();
                }
            }
            return responseModel;
        }

        public object DeleteUPCScrapedData(UPCScrapedData AddUPCScrapedDataObj, string APIName, string LogMessage, ApplicationDbContext dbContext)
        {
            try
            {
                var UPC = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                if (UPC != null)
                {
                    dbContext.UPCScrapedData.Remove(UPC);
                    dbContext.SaveChanges();
                    var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == AddUPCScrapedDataObj.UPC).FirstOrDefault();
                    if (UPCFieldsData != null)
                    {
                        dbContext.UPCFieldsData.Remove(UPCFieldsData);
                        dbContext.SaveChanges();
                    }
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                returnMessage.Message = "Data deleted successfully.";
                return returnMessage;

            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
        public object GetUPCScrapedData(string UPC, string BaseUrl, string APIName, string LogMessage, ApplicationDbContext dbContext)
        {
            try
            {
                var UPCScrapedData = dbContext.UPCScrapedDataInfo.FromSqlRaw("GET_UPC_SCRAPED_DATA_AND_ITEM_SPECIFICS @p0,@p1", new object[] { UPC, BaseUrl }).ToList();

                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return UPCScrapedData;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        public object AddOrUpdateUPCFieldsData(UPCFieldsData UPCFieldsDataObj, string APIName, string LogMessage, ApplicationDbContext dbContext)
        {
            try
            {
                APIName = APIName + " AddUPCFieldsData";
                var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == UPCFieldsDataObj.UPC && x.CategoryId == UPCFieldsDataObj.CategoryId).FirstOrDefault();
                if (UPCFieldsData == null)
                {
                    var UpcFilds = new UPCFieldsData
                    {
                        UPC = UPCFieldsDataObj.UPC,
                        CategoryId = UPCFieldsDataObj.CategoryId,
                        FieldValues = UPCFieldsDataObj.FieldValues,
                        IsScraped = UPCFieldsDataObj.IsScraped,
                        UniqueId = UPCFieldsDataObj.UniqueId
                    };
                    dbContext.UPCFieldsData.Add(UpcFilds);
                    dbContext.SaveChanges();
                }
                else
                {
                    UPCFieldsData.FieldValues = UPCFieldsDataObj.FieldValues ?? UPCFieldsData.FieldValues;
                    UPCFieldsData.IsScraped = UPCFieldsDataObj.IsScraped ?? UPCFieldsData.IsScraped;
                    UPCFieldsData.UPC = UPCFieldsDataObj.UPC ?? UPCFieldsData.UPC;
                    UPCFieldsData.CategoryId = UPCFieldsDataObj.CategoryId ?? UPCFieldsData.CategoryId;
                    UPCFieldsData.UniqueId = UPCFieldsDataObj.UniqueId;
                    dbContext.SaveChanges();
                }
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return true;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }

        public string GetSkuByUpcAndCondition(string UPC, string condition, ApplicationDbContext dbContext)
        {
            try
            {

                var SKU = dbContext.SKUs.Where(x => x.UPC == UPC && x.Condition == condition).Select(x => x.SKU).FirstOrDefault();
                if (SKU == null)
                {
                    ConstantHelpers constantHelpers = new ConstantHelpers();
                    var MaxSKU = dbContext.SKUs.Select(x => x.SKU).Max();
                    var NewSKU = Int32.Parse(MaxSKU) + 1;
                    var SKU_string = constantHelpers.GetSevenDigitSkuString(NewSKU.ToString());
                    var sku = new SKUs()
                    {
                        UPC = UPC,
                        Condition = condition,
                        SKU = SKU_string
                    };
                    dbContext.SKUs.Add(sku);
                    dbContext.SaveChanges();
                    SKU = dbContext.SKUs.Where(x => x.UPC == UPC && x.Condition == condition).Select(x => x.SKU).FirstOrDefault();
                }
                return SKU;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetLogsSku(string UPC, int? UniqueID, string Condition, ApplicationDbContext dbContext, string ApiName)
        {
            try
            {
                var SKU = dbContext.Logs.Where(x => x.UPC == UPC && x.IsDeleted != true && x.Condition == Condition).Select(x => x.SKU).FirstOrDefault();
            GenerateSkuAgain:
                if (SKU == null)
                {
                    SKU = GetSkuByUniqueIdAndCondition(UniqueID, Condition, dbContext, ApiName);
                }
                if (SKU == null)
                {
                    goto GenerateSkuAgain;
                }
                return SKU;
            }
            catch (Exception ex)
            {
                ApiLogs("GetLogsSku function ", ex.ToString(), false);
                return null;
            }
        }

        public string GetSkuByUniqueIdAndCondition(int? UniqueId, string condition, ApplicationDbContext dbContext, string ApiName)
        {
            try
            {
                var listOfConditionWords = condition.Split(" ");
                string Conditionabbreviation = String.Empty;
                if (listOfConditionWords.Length > 0)
                {
                    foreach (var word in listOfConditionWords)
                    {
                        Conditionabbreviation += word[0];
                    }
                }
                var SKU = dbContext.SKUDb.Where(x => x.UniqueId == UniqueId && x.Condition == Conditionabbreviation).Select(x => x.SKU).FirstOrDefault();
                if (SKU == null)
                {
                    var sku_db = dbContext.SKUDb.FromSqlRaw("SP_INSERT_SKU @p0,@p1,@p2", parameters: new object[] { (int)UniqueId, Conditionabbreviation, UniqueId.ToString() + " " + Conditionabbreviation }).ToList();
                    if (sku_db != null && sku_db.Count > 0)
                    {
                        SKU = sku_db[0].SKU;
                        ApiLogs(ApiName + "/SKU generation function ", "Uniq: " + UniqueId + "SKU: " + SKU, true);
                    }
                }
                return SKU;
            }
            catch (Exception ex)
            {
                ApiLogs(ApiName + "/SKU generation function", ex.ToString(), false);
                return null;
            }
        }

        public bool AddOrUpdateCategorySpecifics(CategorySpecifics categorySpecificsObj, ApplicationDbContext dbContext)
        {
            try
            {
                var eBayCategory = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == categorySpecificsObj.EbayCategoryID).FirstOrDefault();
                if (eBayCategory != null)
                {
                    eBayCategory.Fields = categorySpecificsObj.Fields ?? eBayCategory.Fields;
                    eBayCategory.InternalCategory = categorySpecificsObj.InternalCategory ?? eBayCategory.InternalCategory;
                    eBayCategory.EbayCategoryPath = categorySpecificsObj.EbayCategoryPath ?? eBayCategory.EbayCategoryPath;
                    dbContext.SaveChanges();
                }
                else
                {
                    var categorySpecific = new CategorySpecifics
                    {
                        EbayCategoryID = categorySpecificsObj.EbayCategoryID,
                        Fields = categorySpecificsObj.Fields,
                        InternalCategory = categorySpecificsObj.InternalCategory,
                        EbayCategoryPath = categorySpecificsObj.EbayCategoryPath ?? categorySpecificsObj.InternalCategory,
                        FieldValues = categorySpecificsObj.FieldValues
                    };
                    dbContext.CategorySpecifics.Add(categorySpecific);
                    dbContext.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string GetProductName(List<ProductPoints> AllProductsList, List<ProductPoints> MaximumPointsProductsList)
        {
            try
            {
                List<string> AllWordsList = new List<string>();
                List<string> ValidWordsList = new List<string>();
                string productName = "";
                if (AllProductsList != null && AllProductsList.Count > 0 && MaximumPointsProductsList != null && MaximumPointsProductsList.Count > 0)
                {
                    foreach (var product in AllProductsList)
                    {
                        product.ProductName = RemoveSpecialCharacters(product.ProductName);
                    }
                    foreach (var product in AllProductsList)
                    {
                        var words = product.ProductName.Split(" ").ToList();
                        foreach (var word in words)
                        {
                            var isExist = AllWordsList.Where(x => x != null && x.ToLower() == word.ToLower()).FirstOrDefault();
                            if (isExist == null)
                            {
                                AllWordsList.Add(word);
                                var ProductNameContainingWordList = AllProductsList.Where(x => x.ProductName != null && x.ProductName.ToLower().Contains(word.ToLower()) == true).ToList();
                                if (ProductNameContainingWordList != null && ProductNameContainingWordList.Count > 0)
                                {
                                    if (ProductNameContainingWordList.Count >= AllProductsList.Count / 2)
                                    {
                                        ValidWordsList.Add(word.ToLower());
                                    }
                                }
                            }
                        }
                    }
                    foreach (var MaximumPointsProduct in MaximumPointsProductsList)
                    {
                        var MaximumPointsProductWords = MaximumPointsProduct.ProductName.Split(" ").ToList();
                        foreach (var MaximumPointsProductWord in MaximumPointsProductWords)
                        {
                            if (ValidWordsList.Contains(MaximumPointsProductWord.ToLower()) == true)
                            {
                                MaximumPointsProduct.Point += 1;
                            }
                            else
                            {
                                MaximumPointsProduct.Point -= 1;
                            }
                        }
                    }
                    int max = MaximumPointsProductsList.Max(x => x.Point);
                    productName = MaximumPointsProductsList.Where(x => x.Point == max).Select(x => x.ProductName).FirstOrDefault();
                }
                return productName;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("Product Name generation function", ex.ToString(), false);
                return null;
            }
        }

        public string GetProductNameByOldAlgo(List<ProductPoints> AllProductsList, ApplicationDbContext dbContext)
        {
            try
            {
                List<string> AllWordsList = new List<string>();
                List<CommonWordsPositions> CommonWordsList = new List<CommonWordsPositions>();
                List<string> UncommonWordsList = new List<string>();
                string productName = "";
                var tempName = AllProductsList.Select(x => x.ProductName).ToList();
                if (AllProductsList != null && AllProductsList.Count > 0)
                {
                    foreach (var product in AllProductsList)
                    {
                        product.ProductName = RemoveSpecialCharacters(product.ProductName);
                    }
                    var RestrictedWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                    foreach (var product in AllProductsList)
                    {
                        product.ProductName = ExcludeRestrictedWords(product.ProductName, RestrictedWords);
                    }
                    var tempName2 = AllProductsList.Select(x => x.ProductName).ToList();
                    foreach (var product in AllProductsList)
                    {
                        var words = product.ProductName.Split(" ").ToList();
                        foreach (var word in words)
                        {
                            var isExist = AllWordsList.Where(x => x != null && x.ToLower() == word.ToLower()).FirstOrDefault();
                            if (isExist == null)
                            {
                                AllWordsList.Add(word);
                                var ProductNameContainingWordList = AllProductsList.Where(x => x.ProductName != null && (x.ProductName.ToLower().Split(" ").Contains(word.ToLower()) == true)).ToList(); /*(Regex.IsMatch(x.ProductName.ToLower(), @"\b" + word.ToLower() + "\b", RegexOptions.IgnoreCase) == true)).ToList();*/
                                if (ProductNameContainingWordList != null && ProductNameContainingWordList.Count > 0)
                                {
                                    double ProductsMid = ((double)AllProductsList.Count / 2);
                                    if (ProductNameContainingWordList.Count >= ProductsMid)
                                    {
                                        CommonWordsPositions commonWordsPositions = new CommonWordsPositions();
                                        commonWordsPositions.Word = word;
                                        commonWordsPositions.NumberOfOccurances = ProductNameContainingWordList.Count;
                                        CommonWordsList.Add(commonWordsPositions);
                                    }
                                    else
                                    {
                                        UncommonWordsList.Add(word.ToLower());
                                    }
                                }
                            }
                        }
                    }

                    foreach (var product in AllProductsList)
                    {
                        var words = product.ProductName.Split(" ").ToList();
                        foreach (var UncommonWord in UncommonWordsList)
                        {
                            if (product.ProductName.ToLower().Split(" ").Contains(UncommonWord) == true)
                            {
                                product.ProductName = Regex.Replace(product.ProductName, UncommonWord, string.Empty, RegexOptions.IgnoreCase);
                            }
                        }
                    }
                    foreach (var product in AllProductsList)
                    {
                        var words = product.ProductName.Split(" ").ToList();
                        foreach (var CommonWord in CommonWordsList)
                        {
                            if (product.ProductName.ToLower().Contains(CommonWord.Word.ToLower()) == true)
                            {
                                var tempWordsList = product.ProductName.Split(" ");
                                for (int i = 0; i < tempWordsList.Length; i++)
                                {
                                    if (tempWordsList[i].ToLower() == CommonWord.Word.ToLower())
                                    {
                                        CommonWord.Position += i + 1;
                                        goto breakTheLoop;
                                    }
                                }
                            }
                        breakTheLoop:;
                        }
                    }
                    foreach (var CommonWord in CommonWordsList)
                    {
                        CommonWord.Position = CommonWord.Position / CommonWord.NumberOfOccurances;
                    }
                    CommonWordsList = CommonWordsList.OrderBy(x => x.Position).ToList();
                    for (int i = 0; i < CommonWordsList.Count; i++)
                    {
                        int temp = i;
                        if (i + 1 < CommonWordsList.Count && CommonWordsList[i].Position != CommonWordsList[i + 1].Position)
                        {
                            productName += CommonWordsList[i].Word + " ";
                        }
                        else
                        {
                            List<CommonWordsPositions> tempCommonWordsList = new List<CommonWordsPositions>();
                            tempCommonWordsList.Add(CommonWordsList[i]);
                        recursiveCall:
                            i = i + 1;
                            if (i < CommonWordsList.Count && CommonWordsList[temp].Position == CommonWordsList[i].Position)
                            {
                                tempCommonWordsList.Add(CommonWordsList[i]);
                                goto recursiveCall;
                            }
                            tempCommonWordsList = tempCommonWordsList.OrderBy(x => x.NumberOfOccurances).ToList();
                            foreach (var tempCommonWord in tempCommonWordsList)
                            {
                                productName += tempCommonWord.Word + " ";
                            }
                        }
                    }
                }
                return productName;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("Product Name generation function", ex.ToString(), false);
                return null;
            }
        }

        public string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '\'' || c == ' ' || c == ':')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        public string ExcludeRestrictedWords(string str, List<String> ProdctNameExcludedWords)
        {
            foreach (var word in ProdctNameExcludedWords)
            {
                var tempStr = str.ToLower();
                var tempWord = word.ToLower();
                if (tempStr.Contains(tempWord))
                {
                    str = Regex.Replace(str, word, string.Empty, RegexOptions.IgnoreCase);
                }
            }
            return str;
        }

        public object AddUpcDuplicationData(string UPC, int UniqueId, string SKU, string Description, ApplicationDbContext dbContext)
        {
            try
            {
                var duplicationData = new UpcDuplicationData
                {
                    UPC = UPC,
                    SKU = SKU,
                    UniqueId = UniqueId,
                    Description = Description
                };
                dbContext.UpcDuplicationData.Add(duplicationData);
                dbContext.SaveChanges();
                ConstantHelpers.ApiLogs("AddUpcDuplicationData", "Data added successfully", false);
                return duplicationData;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("AddUpcDuplicationData", ex.ToString(), false);
                return null;
            }
        }

        public ReturnMessage CheckUPCandUniqueIdDuplicationInUpcScrapedData(ApplicationDbContext dbContext, string UPC, double? UniqueId)
        {
            var UPCs = dbContext.UPCScrapedData.Where(x => x.UniqueID == UniqueId && x.UPC != UPC).Select(x => x.UPC).Distinct().ToList();
            if (UPCs != null && UPCs.Count > 0)
            {
                AddUpcDuplicationData(UPC, (int)UniqueId, "", "Unique Id already exist for another  UPC in logs Table", dbContext);
                returnMessage.code = 400;
                returnMessage.Message = "Unique Id already exist for another  UPC in logs Table";
            }
            var UniqueIds = dbContext.UPCScrapedData.Where(x => x.UPC == UPC && x.UniqueID != UniqueId).Select(x => x.UniqueID).Distinct().ToList();
            if (UniqueIds != null && UniqueIds.Count > 1)
            {
                AddUpcDuplicationData(UPC, (int)UniqueId, null, "UPC has already a Unique Id in logs Table", dbContext);

                returnMessage.code = 400;
                returnMessage.Message = "UPC has already a Unique Id in logs Table";
            }
            return returnMessage;
        }

        public object GenerateNewLabelsForUPC(ApplicationDbContext dbContext, string UPC, int? dpi, string Condition = null, string ProductName = null, string Category = null)
        {
            var labels = dbContext.ScannedProductsLabels.Where(x => x.UPC == UPC).ToList();
            if (labels != null && labels.Count > 0)
            {
                foreach (var label in labels)
                {
                    dbContext.ScannedProductsLabels.Remove(label);
                    dbContext.SaveChanges();

                    var SKU = dbContext.SKUDb.Where(x => x.SKU == label.SKU).FirstOrDefault();
                    Condition = GetSkuCondition(SKU.Condition);
                    if (Condition == null)
                    {
                        continue;
                    }
                    SKU_scannedProductLabels sKU_ScannedProductLabels = new SKU_scannedProductLabels();
                    var ScannedProductsLabels = sKU_ScannedProductLabels.PrintLabelsHelper(label.SKU, dbContext, (int)dpi, Condition, ProductName, UPC, Category);
                }
            }
            return true;
        }

        public string GetSkuCondition(string Condition)
        {
            if (Condition == "N" || Condition == "NW")
            {
                return "New";
            }
            else if (Condition == "NO")
            {
                return "New Other";
            }
            else if (Condition == "RC")
            {
                return "Refurbished Complete";
            }
            else if (Condition == "GA")
            {
                return "Grade A";
            }
            else if (Condition == "GB")
            {
                return "Grade B";
            }
            else if (Condition == "GC")
            {
                return "Grade C";
            }
            else
            {
                return Condition;
            }
        }

        public UPCScrapedDataInfo ScrapUPCData(GetLogsForScanningProductHelper Obj, ApplicationDbContext dbContext, string APIName, string LogMessage, bool IgnoreCategory = false)
        {
            UPCScrapedDataInfo uPCScrapedDataInfo = new UPCScrapedDataInfo();
            Controllers_Db Controllers_Db_data = null;
            //var Testdata = dbContext.UPCScrapedData.Where(x => (x.UPC == (Obj.UPC ?? x.UPC) || (x.UPC.Contains("|") && x.UPC.Contains(Obj.UPC))) && (x.ProductName != null ? x.ProductName.Contains(Obj.ProductName ?? x.ProductName) && x.Category == (Obj.Category ?? x.Category) : 0 == 0)).ToList();
            var data = dbContext.UPCScrapedData.Where(x => (x.UPC == (Obj.UPC ?? x.UPC) || (x.UPC.Contains("|") && x.UPC.Contains(Obj.UPC))) && (x.ProductName != null ? x.ProductName.Contains(Obj.ProductName ?? x.ProductName) && x.Category == (Obj.Category ?? x.Category) : 0 == 0)).FirstOrDefault();

            var setting = dbContext.Settings.Select(x => x.MenifestDbSwitch).FirstOrDefault();
            string productName = null;
            if (setting != null && setting == true)
            {
                var Result = dbContext.ManifestDB.Where(x => x.UPC == Obj.UPC).FirstOrDefault();
                if (Result != null)
                {
                    if (Result.NewProductTitle != null)
                    {
                        productName = Result.NewProductTitle;
                    }
                    else
                    {
                        productName = Result.Title;
                    }
                }
            }
            if (data == null || Obj.isForScrap == true || Obj.ScrapPartialData == true || (data != null && data.CategoryID == null))
            {
                if (data == null && Obj.isForScrap != true)
                {
                    Controllers_Db_data = new Controllers_Db();
                    Controllers_Db_data = dbContext.Controllers_Db.Where(x => x.UPC == Obj.UPC).FirstOrDefault();
                    if (Controllers_Db_data != null)
                    {
                        data = new UPCScrapedData
                        {
                            ProductName = Controllers_Db_data.Product_Name,
                            UniqueID = Convert.ToDouble(Controllers_Db_data.UniqueID),
                            UPC = Controllers_Db_data.UPC,
                            CategoryID = Controllers_CategoryID,
                            Category = Controllers_Category
                        };
                    }
                }
                uPCScrapedDataInfo.IsScraped = true;
                eBayAPIsHelper eBayAPIsHelperObj = new eBayAPIsHelper();
                if (Obj.UPC.Contains("|"))
                {

                    Obj.UPC = Obj.UPC.Split("|")[1];
                }
                var item = eBayAPIsHelperObj.FindItemByKeywords(Obj.UPC);
                if (item.Ack == "Success" && item.SearchResult.Item.Count > 0)
                {
                    var GalleryImageUrl = item.SearchResult.Item[0].GalleryURL;
                    List<string> Items = new List<string>();
                    UPCScrapedData AddUPCScrapedDataObj = new UPCScrapedData();
                    if (data != null && (data.CategoryID == null || IgnoreCategory == true))
                    {
                        AddUPCScrapedDataObj.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;
                        AddUPCScrapedDataObj.CategoryID = int.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                        AddUPCScrapedDataObj.UPC = Obj.UPC;
                        var returnValue = AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);

                        CategorySpecificsDAL categorySpecificsDAL = new CategorySpecificsDAL();
                        categorySpecificsDAL.GetCategorySpecifics((int)AddUPCScrapedDataObj.CategoryID, dbContext, APIName, LogMessage);
                        goto OutOfScraping;
                    }
                    if (data != null && Obj.isForScrap != true && Controllers_Db_data != null && data.CoverPicture == null)
                    {
                        Items.Add(item.SearchResult.Item[0].ItemId);
                        goto Controllers_Db_data_scrapping;
                    }

                    AddUPCScrapedDataObj.Category = item.SearchResult.Item[0].PrimaryCategory.CategoryName;
                    AddUPCScrapedDataObj.CategoryID = Int32.Parse(item.SearchResult.Item[0].PrimaryCategory.CategoryId);
                    AddUPCScrapedDataObj.ePID = item.SearchResult.Item[0].ItemId;
                    AddUPCScrapedDataObj.UPC = Obj.UPC;

                    foreach (var Item in item.SearchResult.Item)
                    {
                        Items.Add(Item.ItemId);
                    }
                Controllers_Db_data_scrapping:
                    if (Items != null && Items.Count > 0)
                    {
                        var resultingMessage = eBayAPIsHelperObj.GetMultipleItems(Items);
                        if (resultingMessage.Ack == "Success")
                        {
                            if (resultingMessage.Item.Count > 0)
                            {
                                if (data != null && Obj.isForScrap != true && Controllers_Db_data != null && data.CoverPicture == null)
                                {
                                    data.CoverPicture = resultingMessage.Item[0].PictureURL[0];
                                    goto OutOfScraping;
                                }
                                var ItemImageUrl = resultingMessage.Item[0].PictureURL[0]; // if item image exist then save item image else save UPC gallery picture
                                if (ItemImageUrl != null)
                                {
                                    GalleryImageUrl = ItemImageUrl;
                                }
                                List<ItemSpecifics> itemSpecificsList = new List<ItemSpecifics>();
                                List<string> Publisher_List = new List<string>();
                                List<int> ReleaseYear_List = new List<int>();
                                List<string> Platform_List = new List<string>();
                                List<string> Genre_List = new List<string>();
                                List<string> Rating_List = new List<string>();
                                List<string> UniqueID_List = new List<string>();
                                List<string> PriceChartingID_List = new List<string>();
                                List<string> DiscCount_List = new List<string>();
                                List<ProductPoints> ProductPointsList = new List<ProductPoints>();

                                foreach (var SecondAPIItem in resultingMessage.Item)
                                {
                                    ProductPoints ProductPoints = new ProductPoints();
                                    ProductPoints.ProductID = SecondAPIItem.ItemID;
                                    ProductPoints.ProductName = SecondAPIItem.Title;
                                    if (SecondAPIItem.ItemSpecifics != null)
                                    {
                                        var NameValueList = SecondAPIItem.ItemSpecifics.NameValueList;
                                        if (NameValueList != null && NameValueList.Count > 0)
                                        {
                                            foreach (var NameValue in NameValueList)
                                            {
                                                var isExist = itemSpecificsList.Where(x => x.Name == NameValue.Name).FirstOrDefault();
                                                if (isExist == null)
                                                {
                                                    ItemSpecifics itemSpecificsObj = new ItemSpecifics();
                                                    itemSpecificsObj.Name = NameValue.Name;
                                                    itemSpecificsObj.Value = NameValue.Value;
                                                    if (itemSpecificsObj != null)
                                                    {
                                                        itemSpecificsList.Add(itemSpecificsObj);
                                                    }
                                                }
                                                if (NameValue.Name == "Publisher")
                                                {
                                                    Publisher_List.Add(NameValue.Value);
                                                    ProductPoints.Publisher = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Release Year")
                                                {
                                                    try
                                                    {
                                                        ReleaseYear_List.Add(Int32.Parse(NameValue.Value));
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        //var Year = DateTime.Parse(NameValue.Value).Year;
                                                        //ReleaseYear_List.Add(Year);
                                                    }
                                                    ProductPoints.ReleaseYear = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Platform")
                                                {
                                                    Platform_List.Add(NameValue.Value);
                                                    ProductPoints.Platform = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Genre")
                                                {
                                                    Genre_List.Add(NameValue.Value);
                                                    ProductPoints.Genre = NameValue.Value;
                                                }
                                                else if (NameValue.Name == "Rating")
                                                {
                                                    Rating_List.Add(NameValue.Value);
                                                    ProductPoints.Rating = NameValue.Value;
                                                }
                                                else if (NameValue.Name.Replace(" ", "").ToLower().Contains("pricecharting") == true)
                                                {
                                                    PriceChartingID_List.Add(NameValue.Value.ToString());
                                                    ProductPoints.pricecharting = NameValue.Value;
                                                }
                                                else if (NameValue.Name.Replace(" ", "").ToLower().Contains("disccount") == true) // disc count
                                                {
                                                    DiscCount_List.Add(NameValue.Value.ToString());
                                                    ProductPoints.disccount = NameValue.Value;
                                                }
                                            }
                                        }
                                    }
                                    ProductPointsList.Add(ProductPoints);
                                }
                                if (Publisher_List != null && Publisher_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.Publisher = Publisher_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (ReleaseYear_List != null && ReleaseYear_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.ReleaseYear = ReleaseYear_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (Platform_List != null && Platform_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.Platform = Platform_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                    ProductPointsList.Where(x => x.Platform == AddUPCScrapedDataObj.Platform).ToList().ForEach(x => x.Point += 1);
                                }
                                if (Genre_List != null && Genre_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.Genre = Genre_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (Rating_List != null && Rating_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.ESRB_Rating = Rating_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (PriceChartingID_List != null && PriceChartingID_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.PriceChartingID = PriceChartingID_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (DiscCount_List != null && DiscCount_List.Count > 0)
                                {
                                    AddUPCScrapedDataObj.DiscCount = DiscCount_List.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).First();
                                }
                                if (ProductPointsList != null && ProductPointsList.Count > 0)
                                {
                                    if (Obj.ScrapPartialData != true || (data != null && data.ProductName == null))
                                    {
                                        AddUPCScrapedDataObj.ProductName = GetProductNameByOldAlgo(ProductPointsList, dbContext);
                                    }
                                }

                                UPCFieldsData UPCFieldsDataObj = new UPCFieldsData();
                                if (Obj.ScrapPartialData == true)
                                {
                                    UPCFieldsDataObj = new UPCFieldsData
                                    {
                                        UPC = AddUPCScrapedDataObj.UPC,
                                        CategoryId = AddUPCScrapedDataObj.CategoryID,
                                        IsScraped = true,
                                        FieldValues = JsonConvert.SerializeObject(itemSpecificsList)
                                    };
                                    if (AddUPCScrapedDataObj.UniqueID == null)
                                    {
                                        if (data == null || (data != null && data.UniqueID == null))
                                        {
                                            int UniqueID;
                                            var SKUdb_UniqueID = dbContext.SKUDb.Select(x => x.UniqueId).Max() + 1;
                                            var UPCScrapedData_UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max() + 1;
                                            if (SKUdb_UniqueID > UPCScrapedData_UniqueID)
                                            {
                                                UniqueID = (int)SKUdb_UniqueID;
                                            }
                                            else
                                            {
                                                UniqueID = (int)UPCScrapedData_UniqueID;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = UniqueID;
                                        }
                                        else
                                        {
                                            var returnData = CheckUPCandUniqueIdDuplicationInUpcScrapedData(dbContext, data.UPC, data.UniqueID);
                                            if (returnData != null && returnData.code != null && returnData.code != 200)
                                            {
                                                //return returnData.Message;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = data.UniqueID;
                                        }
                                    }
                                    UPCFieldsDataObj.UniqueId = (int)AddUPCScrapedDataObj.UniqueID;

                                    //uPCScrapedDataDAL.AddOrUpdateUPCFieldsData(UPCFieldsDataObj, APIName, LogMessage, dbContext);
                                    //return UPCFieldsDataObj;

                                    var UPCFieldsData = dbContext.UPCFieldsData.Where(x => x.UPC == UPCFieldsDataObj.UPC && x.CategoryId == UPCFieldsDataObj.CategoryId).FirstOrDefault();
                                    if (UPCFieldsData != null)
                                    {
                                        List<ItemSpecifics> NewList = new List<ItemSpecifics>();
                                        if (UPCFieldsData.FieldValues == null)
                                        {
                                            var NewItemSpecificsListJson = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsDataObj.FieldValues);

                                            foreach (var itemSpecific in NewItemSpecificsListJson)
                                            {
                                                if (itemSpecific.Value.ToLower() == "n/a")
                                                {
                                                    itemSpecific.Value = "";
                                                }
                                                NewList.Add(itemSpecific);
                                            }
                                        }
                                        else
                                        {
                                            var OldItemSpecificsListJson = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsData.FieldValues);
                                            var NewItemSpecificsListJson = JsonConvert.DeserializeObject<List<ItemSpecifics>>(UPCFieldsDataObj.FieldValues);

                                            foreach (var itemSpecific in NewItemSpecificsListJson)
                                            {
                                                var tempOldItemSpecific = OldItemSpecificsListJson.Where(x => x.Name == itemSpecific.Name).FirstOrDefault();
                                                if (tempOldItemSpecific == null)
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(itemSpecific);
                                                }
                                                else if (string.IsNullOrEmpty(tempOldItemSpecific.Value))
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(itemSpecific);
                                                }
                                                else
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(tempOldItemSpecific);
                                                }
                                            }
                                            foreach (var itemSpecific in OldItemSpecificsListJson)
                                            {
                                                var tempNewListItemSpecific = NewList.Where(x => x.Name == itemSpecific.Name).FirstOrDefault();
                                                if (tempNewListItemSpecific == null)
                                                {
                                                    if (itemSpecific.Value.ToLower() == "n/a")
                                                    {
                                                        itemSpecific.Value = "";
                                                    }
                                                    NewList.Add(itemSpecific);
                                                }
                                            }
                                        }

                                        UPCFieldsDataObj.FieldValues = JsonConvert.SerializeObject(NewList);
                                    }
                                    //else
                                    //{
                                    //    UPCFieldsDataObj.FieldValues = JsonConvert.SerializeObject(UPCFieldsData);
                                    //}

                                    uPCScrapedDataInfo.uPCFieldsData = UPCFieldsDataObj;

                                }
                                if (Obj.isForScrap == true)
                                {
                                    string UpcItemSpecificNameAndValues = JsonConvert.SerializeObject(itemSpecificsList);
                                    UPCFieldsDataObj = new UPCFieldsData
                                    {
                                        UPC = AddUPCScrapedDataObj.UPC,
                                        CategoryId = AddUPCScrapedDataObj.CategoryID,
                                        FieldValues = UpcItemSpecificNameAndValues,
                                        IsScraped = true
                                    };
                                    if (AddUPCScrapedDataObj.UniqueID == null)
                                    {
                                        if (data == null || (data != null && data.UniqueID == null))
                                        {
                                            int UniqueID;
                                            var SKUdb_UniqueID = dbContext.SKUDb.Select(x => x.UniqueId).Max() + 1;
                                            var UPCScrapedData_UniqueID = dbContext.UPCScrapedData.Select(x => x.UniqueID).Max() + 1;
                                            if (SKUdb_UniqueID > UPCScrapedData_UniqueID)
                                            {
                                                UniqueID = (int)SKUdb_UniqueID;
                                            }
                                            else
                                            {
                                                UniqueID = (int)UPCScrapedData_UniqueID;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = UniqueID;
                                        }
                                        else
                                        {
                                            var returnData = CheckUPCandUniqueIdDuplicationInUpcScrapedData(dbContext, data.UPC, data.UniqueID);
                                            if (returnData != null && returnData.code != null && returnData.code != 200)
                                            {
                                                //return returnData.Message;
                                            }
                                            AddUPCScrapedDataObj.UniqueID = data.UniqueID;
                                        }
                                    }
                                    UPCFieldsDataObj.UniqueId = (int)AddUPCScrapedDataObj.UniqueID;
                                    //AddUPCScrapedDataObj.ProductName = item.SearchResult.Item[0].Title;
                                    if (data.CoverPicture == null && !File.Exists(BaseUrl+data.CoverPicture))
                                    {
                                        AddUPCScrapedDataObj.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                                    }
                                    else
                                    {
                                        AddUPCScrapedDataObj.CoverPicture = data.CoverPicture;
                                    }
                                    //uPCScrapedDataDAL.AddOrUpdateUPCFieldsData(UPCFieldsDataObj, APIName, LogMessage, dbContext);
                                    //return UPCFieldsDataObj;
                                    uPCScrapedDataInfo.uPCFieldsData = UPCFieldsDataObj;

                                }
                                if (data == null)
                                {
                                    AddOrUpdateUPCFieldsData(UPCFieldsDataObj, APIName, LogMessage, dbContext);
                                }
                                CategorySpecifics categorySpecificsObj = new CategorySpecifics
                                {
                                    EbayCategoryID = AddUPCScrapedDataObj.CategoryID,
                                    InternalCategory = AddUPCScrapedDataObj.Category
                                };
                                if (data != null && data.CoverPicture == null)
                                {
                                    data.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                                }
                                AddOrUpdateCategorySpecifics(categorySpecificsObj, dbContext);
                            }
                        }
                        //var returnValue = uPCScrapedDataDAL.AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);

                        data = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                        if (data == null)
                        {
                            if (productName != null)
                            {
                                AddUPCScrapedDataObj.ProductName = productName;
                            }
                            //AddUPCScrapedDataObj.ProductName = item.SearchResult.Item[0].Title;
                            AddUPCScrapedDataObj.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                            var returnValue = AddOrUpdateUPCScrapedData(AddUPCScrapedDataObj, APIName, LogMessage, dbContext);

                            if (returnValue != null && returnValue != null && returnValue.code != 200)
                            {
                                //return returnValue.Message;
                            }
                            data = dbContext.UPCScrapedData.Where(x => (x.UPC == AddUPCScrapedDataObj.UPC || (x.UPC.Contains("|") && x.UPC.Contains(AddUPCScrapedDataObj.UPC)))).FirstOrDefault();
                        }
                        else if (data != null && Obj.isForScrap == true) // in full scrapping we will return scraped name and cover picture 
                        {
                            data.ProductName = AddUPCScrapedDataObj.ProductName;
                            if (!File.Exists(BaseUrl + data.CoverPicture))
                            {
                                data.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                            }
                        }
                        else if (data.ProductName == null)
                        {
                            data.ProductName = AddUPCScrapedDataObj.ProductName;
                        }
                        else if (data.CoverPicture == null || !File.Exists(BaseUrl + data.CoverPicture))
                        {
                            data.CoverPicture = DownloadImageFromURL(GalleryImageUrl ?? "", "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");
                        }
                        
                    }
                }
                else
                {
                    ApiLogs(APIName, "item.ack_failure against " + Obj.UPC + " UPC", true);

                }
            }
        OutOfScraping:
            if (data != null)
            {
                var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
                string negativeWordsList = "";
                foreach (var negativeWord in negativeWords)
                {
                    negativeWordsList += "+-" + negativeWord;
                }


                if (Obj.IsExludedNegativeWords == true)
                {
                    //item.eBaySalesUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebaySalesRemainderUrl;
                    uPCScrapedDataInfo.eBaySalesUrl = GetEbaySalesUrl(Obj.UPC, Obj.Condition, negativeWordsList);
                    //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                    uPCScrapedDataInfo.eBayMarketUrl = GetEbayMarketUrl(Obj.UPC, Obj.Condition, negativeWordsList);

                    // User Conditions
                    uPCScrapedDataInfo.eBayMarketUrlUsed = GetEbayMarketUrl(Obj.UPC, "Used", negativeWordsList);
                    //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                    uPCScrapedDataInfo.eBaySalesUrlUsed = GetEbaySalesUrl(Obj.UPC, "Used", negativeWordsList);
                }
                else
                {
                    uPCScrapedDataInfo.eBayMarketUrl = GetEbayMarketUrl(Obj.UPC, Obj.Condition);
                    uPCScrapedDataInfo.eBaySalesUrl = GetEbaySalesUrl(Obj.UPC, Obj.Condition, null);
                    // User Conditions
                    uPCScrapedDataInfo.eBayMarketUrlUsed = GetEbayMarketUrl(Obj.UPC, "Used");
                    //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                    uPCScrapedDataInfo.eBaySalesUrlUsed = GetEbaySalesUrl(Obj.UPC, "Used");
                }

                if (data.CoverPicture != null /*&& data.overrideCoverPicture != false*/ && data.CoverPicture.Contains("/ScrapedUPCImages/") == false && Obj.ScrapPartialData != true)
                {
                    var CoverPicture = "";
                    if (!File.Exists(BaseUrl + data.CoverPicture))
                    {
                         CoverPicture = DownloadImageFromURL(data.CoverPicture, "/ScrapedUPCImages/" + Obj.UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");

                    }
                    
                    if (CoverPicture != "" && CoverPicture!=null)
                    {
                        data.CoverPicture = CoverPicture;
                        //dbContext.SaveChanges();
                    }
                }
                if (data.UniqueID != null && Obj.Condition != null)
                {
                    uPCScrapedDataInfo.SKU = GetLogsSku(data.UPC, (int?)data.UniqueID, Obj.Condition, dbContext, "UPCScrapedDataInfo");
                    //if (uPCScrapedDataInfo.SKU != null)
                    //{
                    //    SKU_scannedProductLabels sKU_ScannedProductLabels = new SKU_scannedProductLabels();
                    //    var ScannedProductsLabels = sKU_ScannedProductLabels.PrintLabelsHelper(uPCScrapedDataInfo.SKU, dbContext, Obj.dpi, Obj.Condition, data.ProductName, data.UPC, data.Category);
                    //}
                }
                uPCScrapedDataInfo.Id = data.Id;
                if (productName != null)
                {
                    uPCScrapedDataInfo.ProductName = productName;
                }
                else
                {
                    uPCScrapedDataInfo.ProductName = data.ProductName;
                }
                uPCScrapedDataInfo.UniqueID = data.UniqueID;
                uPCScrapedDataInfo.Category = data.Category;
                uPCScrapedDataInfo.CategoryID = data.CategoryID;
                uPCScrapedDataInfo.GameName = data.GameName;
                uPCScrapedDataInfo.UPC = data.UPC;
                uPCScrapedDataInfo.Platform = data.Platform;
                uPCScrapedDataInfo.Genre = data.Genre;
                uPCScrapedDataInfo.ASIN = data.ASIN;
                uPCScrapedDataInfo.ePID = data.ePID;
                uPCScrapedDataInfo.PriceChartingID = data.PriceChartingID;
                uPCScrapedDataInfo.ESRB_Rating = data.ESRB_Rating;
                uPCScrapedDataInfo.Publisher = data.Publisher;
                uPCScrapedDataInfo.ReleaseYear = data.ReleaseYear;
                uPCScrapedDataInfo.DiscCount = data.DiscCount;
                uPCScrapedDataInfo.CoverPicture = data.CoverPicture;
                uPCScrapedDataInfo.IsCoverPictureShow = data.IsCoverPictureShow;
                uPCScrapedDataInfo.Isverified = data.Isverified;
            }
            return uPCScrapedDataInfo;
        }

        public List<MissingItemListingAppend> MissingItems(GetUnlistItemFilters GetUnlistItemFiltersObj, ApplicationDbContext dbContext)
        {
            List<MissingItemListing> ActiveListingAndLogsList = new List<MissingItemListing>();
            List<MissingItemListing> active_list = new List<MissingItemListing>();
            List<MissingItemListing> ItemsList = new List<MissingItemListing>();
            List<MissingItemListing> tempList = new List<MissingItemListing>();
            int pSize = GetUnlistItemFiltersObj.PageSize;
            List<MissingItemListingAppend> lst = new List<MissingItemListingAppend>();

            ItemsList = dbContext.MissingItemListing.FromSqlRaw("GET_MISSING_UNLISTED_ITEMS @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetUnlistItemFiltersObj.PageNumber, GetUnlistItemFiltersObj.PageSize, GetUnlistItemFiltersObj.SearchQuery, GetUnlistItemFiltersObj.IsExcludeWarehouseQuantity, GetUnlistItemFiltersObj.searchSKU }).ToList();


            if (ItemsList != null && ItemsList.Count > 0)
            {
                foreach (var Item in ItemsList)
                {
                    active_list.Add(Item);

                    if (tempList.Count == pSize)
                    {
                        break;
                    }
                }
            }

            var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
            string negativeWordsList = "";
            foreach (var negativeWord in negativeWords)
            {
                negativeWordsList += "+-" + negativeWord;
            }

            foreach (var item in active_list)
            {
                if (GetUnlistItemFiltersObj.IsExludedNegativeWords == true)
                {
                    //item.eBaySalesUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebaySalesRemainderUrl;
                    item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                    //item.eBayMarketUrl = eBaybaseUrl + item.UPC + negativeWordsList + ebayMarketRemainderUrl;
                    item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                }
                else
                {
                    item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                    item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                }
            }
            var EbayCounter = dbContext.MissingItemListingCount.FromSqlRaw("GET_MISSING_UNLISTED_ITEMS_COUNTER @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetUnlistItemFiltersObj.SearchQuery, GetUnlistItemFiltersObj.IsExcludeWarehouseQuantity, GetUnlistItemFiltersObj.searchSKU, GetUnlistItemFiltersObj.IsTemp, GetUnlistItemFiltersObj.StoreName }).ToList();
            int Counter = 0;
            if (EbayCounter.Count > 0)
            {
                Counter = EbayCounter[0].UnListedCount;
            }
            if (active_list != null)
            {
                foreach (var item in active_list)
                {
                    MissingItemListingAppend Obj = new MissingItemListingAppend();
                    Obj.SKU = null;
                    Obj.ebayCategoryID = item.ebayCategoryId;
                    Obj.location = item.location;
                    Obj.ProductName = item.ProductName;
                    Obj.Category = item.Category;
                    Obj.UniqueID = item.UniqueID;
                    Obj.UPC = item.UPC;
                    Obj.Condition = item.Condition;
                    Obj.Platform = item.Platform;
                    Obj.LogId = item.LogId;
                    Obj.WareHouseQuantity = item.WareHouseQuantity;
                    Obj.ListingId = item.ListingId;
                    Obj.ItemId = item.ItemId;
                    Obj.ListingSKU = item.ListingSKU;
                    Obj.SkuTitle = item.SkuTitle;
                    Obj.Images = item.Images;
                    Obj.FieldValues = item.FieldValues;
                    Obj.ItemSpecUPC = item.ItemSpecUPC;
                    Obj.FinalPrice = item.FinalPrice;
                    Obj.PricingSKU = item.PricingSKU;
                    Obj.CategoryId = Convert.ToInt32(item.ebayCategoryId);
                    Obj.ScrapperUPC = item.ScrappedUPC;
                    Obj.eBaySalesUrl = item.eBaySalesUrl;
                    Obj.eBayMarketUrl = item.eBayMarketUrl;
                    Obj.ActiveListingCount = item.ActiveListingCount;
                    Obj.UnListedCounter = item.UnListedCounter;
                    Obj.TotalCount = Counter;
                    Obj.LogsSKU = item.SKU;
                    Obj.UnlistPrice = item.UnlistPrice;
                    lst.Add(Obj);
                }
            }

            return lst;
        }

        public List<MissingItemListing> MissingItemsForBulk(GetUnlistItemFilters GetUnlistItemFiltersObj, ApplicationDbContext dbContext)
        {
            List<MissingItemListing> ActiveListingAndLogsList = new List<MissingItemListing>();
            List<MissingItemListing> active_list = new List<MissingItemListing>();
            List<MissingItemListing> ItemsList = new List<MissingItemListing>();
            List<MissingItemListing> tempList = new List<MissingItemListing>();
            int pSize = GetUnlistItemFiltersObj.PageSize;
            List<MissingItemListingAppend> lst = new List<MissingItemListingAppend>();

            ItemsList = dbContext.MissingItemListing.FromSqlRaw("GET_MISSING_UNLISTED_ITEMS @p0,@p1,@p2,@p3,@p4,@p5,@p6", parameters: new object[] { GetUnlistItemFiltersObj.PageNumber, GetUnlistItemFiltersObj.PageSize, GetUnlistItemFiltersObj.SearchQuery, GetUnlistItemFiltersObj.IsExcludeWarehouseQuantity, GetUnlistItemFiltersObj.searchSKU, GetUnlistItemFiltersObj.IsTemp, GetUnlistItemFiltersObj.StoreName }).ToList();
            if (ItemsList != null && ItemsList.Count > 0)
            {
                foreach (var Item in ItemsList)
                {
                    active_list.Add(Item);

                    if (tempList.Count == pSize)
                    {
                        break;
                    }
                }
            }
            var negativeWords = dbContext.NegativeWords.Select(x => x.NegativeWord).ToList();
            string negativeWordsList = "";
            foreach (var negativeWord in negativeWords)
            {
                negativeWordsList += "+-" + negativeWord;
            }

            foreach (var item in active_list)
            {
                if (GetUnlistItemFiltersObj.IsExludedNegativeWords == true)
                {
                    item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, negativeWordsList);
                    item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition, negativeWordsList);
                }
                else
                {
                    item.eBayMarketUrl = GetEbayMarketUrl(item.UPC, item.Condition);
                    item.eBaySalesUrl = GetEbaySalesUrl(item.UPC, item.Condition, null);
                }
            }
            var EbayCounter = dbContext.MissingItemListingCount.FromSqlRaw("GET_MISSING_UNLISTED_ITEMS_COUNTER @p0,@p1,@p2,@p3,@p4", parameters: new object[] { GetUnlistItemFiltersObj.SearchQuery, GetUnlistItemFiltersObj.IsExcludeWarehouseQuantity, GetUnlistItemFiltersObj.searchSKU, GetUnlistItemFiltersObj.IsTemp, GetUnlistItemFiltersObj.StoreName }).ToList();
            int Counter = 0;
            if (EbayCounter.Count > 0)
            {
                Counter = EbayCounter[0].UnListedCount;
            }
            if (active_list != null)
            {
                foreach (var item in active_list)
                {
                    MissingItemListingAppend Obj = new MissingItemListingAppend
                    {
                        SKU = null,
                        ebayCategoryID = item.ebayCategoryId,
                        location = item.location,
                        ProductName = item.ProductName,
                        Category = item.Category,
                        UniqueID = item.UniqueID,
                        UPC = item.UPC,
                        Condition = item.Condition,
                        Platform = item.Platform,
                        LogId = item.LogId,
                        WareHouseQuantity = item.WareHouseQuantity,
                        ListingId = item.ListingId,
                        ItemId = item.ItemId,
                        ListingSKU = item.ListingSKU,
                        SkuTitle = item.SkuTitle,
                        Images = item.Images,
                        FieldValues = item.FieldValues,
                        ItemSpecUPC = item.ItemSpecUPC,
                        FinalPrice = item.FinalPrice,
                        PricingSKU = item.PricingSKU,
                        CategoryId = Convert.ToInt32(item.ebayCategoryId),
                        ScrapperUPC = item.ScrappedUPC,
                        eBaySalesUrl = item.eBaySalesUrl,
                        eBayMarketUrl = item.eBayMarketUrl,
                        ActiveListingCount = item.ActiveListingCount,
                        UnListedCounter = item.UnListedCounter,
                        TotalCount = Counter,
                        LogsSKU = item.SKU,
                        UnlistPrice = item.UnlistPrice
                    };
                    lst.Add(Obj);
                }
            }
            return ItemsList;
        }

        public class CommonWordsPositions
        {
            public string Word { get; set; }
            public double Position { get; set; } = 0;
            public double NumberOfOccurances { get; set; } = 0;
        }


    }
}
