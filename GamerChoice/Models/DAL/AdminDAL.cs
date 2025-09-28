using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Controllers;
using Sku_scanning_app.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class AdminDAL
    {
      public static int DeleteNotificationDAL(int Id, ApplicationDbContext dbContext, IWebHostEnvironment _WebHostEnviroment)
      {
            var record = dbContext.Notifications.Where(p => p.Id == Id).FirstOrDefault();        
            if(record !=null)
            {
                DeleteIteration(record.IterationId, dbContext, _WebHostEnviroment.WebRootPath,record.Id);
                dbContext.Notifications.Remove(record);
                dbContext.SaveChanges();
                return 1;
            }
            else
            {
                return 0;
            }

      }
        public static void DeleteIteration(int Id, ApplicationDbContext dbContext,string rootpath,int NotificationId)
        {
            try
            {
                var GetRootPath = rootpath;
                var GetIteration = dbContext.ManifestIterationList.Where(p => p.Id == Id).FirstOrDefault();
                var GetPdfFile = dbContext.ManifestPdf.Where(p => p.ManifestIterationID == GetIteration.Id).ToList();
                var GetExcelFile = dbContext.ManifestExcel.Where(p => p.ManifestIterationID == GetIteration.Id).ToList();
                var GetManifestDb = dbContext.ManifestDB.Where(p => p.IterationID == GetIteration.Id).ToList();
                var GetNotification = dbContext.Notifications.Where(p => p.Id == NotificationId).FirstOrDefault();
                if(GetNotification.status == "Failed")
                {
                    dbContext.ManifestDB.RemoveRange(GetManifestDb);
                    foreach (var inc in GetPdfFile)
                    {
                        var FileName = GetRootPath + inc.PdfSource;
                        if (System.IO.File.Exists(FileName))
                        {
                            System.IO.File.Delete(FileName);
                        }
                        var getIndivisualFIle = dbContext.ManifestPdf.Where(p => p.Id == inc.Id).FirstOrDefault();
                        dbContext.ManifestPdf.Remove(getIndivisualFIle);
                    }
                    foreach (var inc in GetExcelFile)
                    {
                        var FileName = GetRootPath + inc.Excelource;
                        if (System.IO.File.Exists(FileName))
                        {
                            System.IO.File.Delete(FileName);
                        }
                        var getIndivisualFIle = dbContext.ManifestExcel.Where(p => p.Id == inc.Id).FirstOrDefault();
                        dbContext.ManifestExcel.Remove(getIndivisualFIle);
                    }

                    dbContext.ManifestIterationList.Remove(GetIteration);
                    dbContext.SaveChanges();
                } 
                else
                {
                    if(GetIteration ==null)
                    {
                        foreach (var inc in GetPdfFile)
                        {
                            var FileName = GetRootPath + inc.PdfSource;
                            if (System.IO.File.Exists(FileName))
                            {
                                System.IO.File.Delete(FileName);
                            }
                            var getIndivisualFIle = dbContext.ManifestPdf.Where(p => p.Id == inc.Id).FirstOrDefault();
                            dbContext.ManifestPdf.Remove(getIndivisualFIle);
                        }
                        foreach (var inc in GetExcelFile)
                        {
                            var FileName = GetRootPath + inc.Excelource;
                            if (System.IO.File.Exists(FileName))
                            {
                                System.IO.File.Delete(FileName);
                            }
                            var getIndivisualFIle = dbContext.ManifestExcel.Where(p => p.Id == inc.Id).FirstOrDefault();
                            dbContext.ManifestExcel.Remove(getIndivisualFIle);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}
