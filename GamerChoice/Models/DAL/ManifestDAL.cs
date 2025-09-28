using Microsoft.EntityFrameworkCore;
using Sku_scanning_app.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
namespace Sku_scanning_app.Models.DAL
{
    public class ManifestDAL
    {

        public static List<ManifestDBFiltersData> GetManifestDBData(ApplicationDbContext dbContext)
        {
            List<ManifestDBFiltersData> customerData = dbContext.ManifestDBFiltersData.FromSqlRaw("Get_ManifestDB_Data @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8,@p9", parameters: new object[] { "", "", "", "", "", "", 0, 0, 0, 0 }).ToList();
            return customerData;
        }

        public static List<ManifestIterationFooterData> GetFooterData(ApplicationDbContext dbContext)
        {
            List<ManifestIterationFooterData> data = dbContext.ManifestIterationFooterData.FromSqlRaw("GetFooterData").ToList();

            return data;
        }

        public void UpdateTitleFromManifestDB(ApplicationDbContext dbContext)
        {
            var listedSkuTitles = dbContext.listedSkuTitles.FromSqlRaw("ManifestTitleUpdateMultiple").ToList();

            
            SkuDAL skuDAL = new SkuDAL();
            string APIName = "api/Sku/UpdateSku";
             
             var SKU = skuDAL.UpdateSkuTitle(dbContext, listedSkuTitles, APIName);
            
        }

        public static string DonwoadAndSaveImage(string CoverPicture, string UPC, ApplicationDbContext dbContext)
        {

            var record = dbContext.UPCScrapedData.Where(p => p.UPC == UPC).FirstOrDefault();
            var path = Helpers.ConstantHelpers.DownloadImageFromURL(CoverPicture, "/ScrapedUPCImages/" + UPC + "_" + DateTime.Now.ToString("yyyy_MM_dd_ss") + ".jpg");

            if (path != "")
            {
                record.CoverPicture = path;
                dbContext.Database.ExecuteSqlCommand("SET IDENTITY_INSERT dbo.UPCScrapedData ON");
                dbContext.SaveChanges();
                dbContext.Database.ExecuteSqlCommand("SET IDENTITY_INSERT dbo.UPCScrapedData OFF");
                return path;
            }
            else
            {
                return path;
            }
        }
    }
}
